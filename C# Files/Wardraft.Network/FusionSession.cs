// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class FusionSession.LobbyListener : INetworkRunnerCallbacks, IPublicFacingInterface // TypeDefIndex: 413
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
[Serializable]
private sealed class FusionSession.<>c // TypeDefIndex: 414
{
	// Fields
	public static readonly FusionSession.<>c <>9; // 0x0
	public static Func<bool> <>9__73_0; // 0x8
	public static Func<Task, AggregateException> <>9__85_0; // 0x10
	public static Func<string> <>9__193_0; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_FusionSession___c_o *this;
		Wardraft_Network_FusionSession___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Network_FusionSession_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Network_FusionSession_<>c.__9 = this;
		pWVar4 = Wardraft_Network_FusionSession_<>c_TypeInfo.static_fields;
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

	internal bool <Start>b__73_0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar2;
		Fusion_NetworkRunner_o *x;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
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

	internal AggregateException <InTime>b__85_0(Task t)
	{
		uint uVar1;
		ulong uVar2;
		System_AggregateException_o *pSVar3;
		System_Threading_Tasks_Task_ContingentProperties_o *pSVar4;
		System_Threading_Tasks_TaskExceptionHolder_o *pSVar5;
		System_Collections_Generic_LowLevelListWithIList_ExceptionDispatchInfo__o *pSVar6;

		uVar1 = t.m_stateFlags;
		func_0x02600a90(t,0);
		if ((uVar1 >> 0x15 & 1) != 0) {
			uVar2 = FUN_04bc9190(t);
			if ((uVar2 & 1) == 0) {
				return 0x0;
			}
			pSVar4 = t.m_contingentProperties;
			func_0x02600a90();
			if (pSVar4 != null) {
				pSVar5 = pSVar4.m_exceptionsHolder;
				func_0x02600a90();
				if (pSVar5 != null) {
					pSVar6 = pSVar5.m_faultExceptions;
					func_0x02600a90();
					FUN_04bc93c4(pSVar5,0);
					pSVar3 = func_0x02600c80(System_AggregateException_TypeInfo);
					FUN_04aa56e0(pSVar3,pSVar6,0);
					return pSVar3;
				}
			}
			ThrowNullReferenceException();
		}
		return 0x0;
	}

	internal string <StartSessionInner>b__193_0()
	{
		System_Random_o *__this_00;
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;
		undefined4 uStack_14;

		__this_00 = func_0x02600c80(System_Random_TypeInfo,method);
		System_Random.ctor(__this_00);
		if (__this_00 != null) {
			uStack_14 = (*(__this_00.klass.vtable)._7_Next.methodPtr) (__this_00,99999,(__this_00.klass.vtable)._7_Next.method);
			pSVar1 = System_Int32.ToString((int)&uStack_14);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <.cctor>b__360_0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar2;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar2 != null) {
				return pWVar2.reconnectSession != 0x0;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	internal bool <.cctor>b__360_1()
	{
		bool bVar1;
		int d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar2;
		Fusion_NetworkRunner_o *x;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if (pWVar2.reconnectSession == null) {
			if ((pWVar2.switching == false) && (pWVar2.starting == false)) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				d = Wardraft_CargoPlane_Destinations.get_Current();
				bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(d);
				if (bVar1) {
					x = pWVar2._Runner_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar1) {
						if (pWVar2._Runner_k__BackingField != null) {
							bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
							return !bVar1;
						}
						ThrowNullReferenceException();
					}
					goto LAB_02758434;
				}
			}
			bVar1 = false;
		}
		else {
		LAB_02758434:
			bVar1 = true;
		}
		return bVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<>c__DisplayClass312_0 // TypeDefIndex: 415
{
	// Fields
	public ReadOnlyDictionary<string, SessionProperty> p; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<FindOpenMatch>d__331 : IAsyncStateMachine // TypeDefIndex: 416
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<string> <>t__builder; // 0x8
	public Destination dest; // 0x20
	public int party; // 0x24
	public string exclude; // 0x28
	public ICollection<string> excludeAlso; // 0x30
	private TaskAwaiter<List<SessionInfo>> <>u__1; // 0x38

	// Methods

	private void MoveNext()
	{
		int party;
		System_Collections_Generic_ICollection_string__o *excludeAlso;
		System_String_o *format;
		bool bVar1;
		int iVar2;
		System_Threading_Tasks_Task_List_SessionInfo___o *__this_00;
		System_Collections_Generic_List_SessionInfo__o *list;
		Fusion_SessionInfo_o *pFVar3;
		System_Object_array *args;
		Il2CppObject *pIVar4;
		long lVar5;
		System_String_o *pSVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		int iStack_58;
		int iStack_54;
		System_Runtime_CompilerServices_TaskAwaiter_object__o SStack_48;

		SStack_48.m_task = 0x0;
		if (this.__1__state == 0) {
			SStack_48.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			}
			__this_00 = Wardraft_Network_FusionSession.ReadLobby("Matchmaking");
			SStack_48.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(__this_00,  Method_System_Threading_Tasks_Task<List<SessionInfo>>_GetAwaiter__);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_48,  Method_System_Runtime_CompilerServices_TaskAwaiter<List<SessionInfo>>_get_IsCompleted__);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_48.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2). cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<FindOpenMatch>d__331>( &this.__t__builder,&SStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_AwaitUnsafeOnCompleted<TaskAwaiter<List<SessionInfo>>,_FusionSession_<FindOpenMatch>d__331>__);
				return;
			}
		}
		list =  System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_48,  Method_System_Runtime_CompilerServices_TaskAwaiter<List<SessionInfo>>_GetResult__);
		if (list == null) {
			pSVar6 = 0x0;
		}
		else {
			iVar2 = this.dest;
			party = this.party;
			pSVar6 = this.exclude;
			excludeAlso = this.excludeAlso;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pFVar3 = Wardraft_Network_FusionSession.BestOpenPub(list,iVar2,party,pSVar6,excludeAlso);
			if (pFVar3 == null) {
				iVar2 = this.dest;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_Destinations.ModeValue(iVar2);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Network_FusionSession.NewerVersionListed(list,iVar2);
				if (bVar1) {
					if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Loading_NetNotice.Show("UPDATE WARDRAFT TO PLAY ONLINE",10.0);
				}
			}
			args = func_0x02600adc(object___TypeInfo,5);
			iStack_54 = this.dest;
			pIVar4 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_54);
			args[0] = pIVar4;
			func_0x026009b8(args.m_Items,pIVar4);
			iStack_58 = this.party;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_58);
			args[1] = pIVar4;
			func_0x026009b8(args.m_Items + 1,pIVar4);
			format = "[Network] Matchmaking {0} (party {1}{2}): {3} sessions listed -> {4}.";
			pSVar6 = "";
			if (this.exclude != null) {
				pSVar6 = System_String.Concat(", not '",this.exclude,"'");
			}
			args[2] = pSVar6;
			func_0x026009b8(args.m_Items + 2,pSVar6);
			iStack_54 = list._size;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_54);
			args[3] = pIVar4;
			func_0x026009b8(args.m_Items + 3,pIVar4);
			pSVar6 = "none open: a new match";
			if (pFVar3 != null) {
				pSVar6 = pFVar3._Name_k__BackingField;
				iStack_54 = pFVar3._PlayerCount_k__BackingField;
				pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_54);
				pSVar6 = System_String.Format("'{0}' ({1} players)",pSVar6,pIVar4);
			}
			args[4] = pSVar6;
			func_0x026009b8(args.m_Items + 4,pSVar6);
			pSVar6 = System_String.Format(format,args);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar6);
			pSVar6 = 0x0;
			if (pFVar3 != null) {
				pSVar6 = pFVar3._Name_k__BackingField;
			}
		}
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.SetResult( &this.__t__builder,pSVar6,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_string__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<FindOpenMatchRetry>d__337 : IAsyncStateMachine // TypeDefIndex: 417
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<string> <>t__builder; // 0x8
	public Destination dest; // 0x20
	public int party; // 0x24
	private float <until>5__2; // 0x28
	private TaskAwaiter<string> <>u__1; // 0x30
	private YieldAwaitable.YieldAwaiter <>u__2; // 0x38

	// Methods

	private void MoveNext()
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		System_Threading_Tasks_Task_string__o *pSVar4;
		Il2CppObject *result;
		MethodInfo *extraout_x1;
		float fVar5;
		float fVar6;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_50 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_48 [8];
		System_Runtime_CompilerServices_TaskAwaiter_object__o SStack_38;

		SStack_38.m_task = 0x0;
		aSStack_48[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_50[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		iVar2 = this.__1__state;
		if (iVar2 == 0) {
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_02764f24:
			result = System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_GetResult__);
			if (result != null) goto LAB_027650f8;
			fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
			fVar6 = UnityEngine_Random.Range(0.4,1.6);
			this._until_5__2 = fVar5 + fVar6;
			while (fVar5 = UnityEngine_Time.get_realtimeSinceStartup(), fVar5 < this._until_5__2) {
				if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				aSStack_50[0] = System_Threading_Tasks_Task.Yield();
				aSStack_48[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_50);
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_48);
				if (!bVar3) {
					this.__1__state = 1;
					this.__u__2 = aSStack_48[0];
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<FindOpenMatchRetry>d__337>( &this.__t__builder,aSStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<FindOpenMatchRetry>d__337>__);
					return;
				}
		LAB_02765050:
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_48);
			}
			iVar2 = this.dest;
			iVar1 = this.party;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Network_FusionSession.FindOpenMatch(iVar2,iVar1,null);
			SStack_38.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(pSVar4, Method_System_Threading_Tasks_Task<string>_GetAwaiter__);
			bVar3 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_get_IsCompleted__);
			if (!bVar3) {
				this.__1__state = 2;
				(this.__u__1).m_task = SStack_38.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2). cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<FindOpenMatchRetry>d__337>( &this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_AwaitUnsafeOnCompleted<TaskAwaiter<string>,_FusionSession_<FindOpenMatchRetry>d__337>__);
				return;
			}
		}
		else {
			if (iVar2 == 1) {
				aSStack_48[0] = this.__u__2;
				this.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
				this.__1__state = -1;
				goto LAB_02765050;
			}
			if (iVar2 != 2) {
				iVar2 = this.dest;
				iVar1 = this.party;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				}
				pSVar4 = Wardraft_Network_FusionSession.FindOpenMatch(iVar2,iVar1,null);
				SStack_38.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(pSVar4, Method_System_Threading_Tasks_Task<string>_GetAwaiter__);
				bVar3 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_get_IsCompleted__);
				if (!bVar3) {
					this.__1__state = 0;
					(this.__u__1).m_task = SStack_38.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<FindOpenMatchRetry>d__337>( &this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_AwaitUnsafeOnCompleted<TaskAwaiter<string>,_FusionSession_<FindOpenMatchRetry>d__337>__);
					return;
				}
				goto LAB_02764f24;
			}
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		result = System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_GetResult__);
		LAB_027650f8:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.SetResult( &this.__t__builder,result,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_string__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<InTime>d__85 : IAsyncStateMachine // TypeDefIndex: 418
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<bool> <>t__builder; // 0x8
	public Task step; // 0x20
	public FusionSession <>4__this; // 0x28
	private TaskAwaiter<Task> <>u__1; // 0x30
	private TaskAwaiter <>u__2; // 0x38

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Func_Task__AggregateException__o **ppSVar2;
		System_Threading_Tasks_Task_array *tasks;
		long lVar3;
		System_Threading_Tasks_Task_Task__o *__this_00;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		Wardraft_Network_FusionSession_o *__this_01;
		System_Threading_Tasks_Task_o *pSVar5;
		System_Func_Task__AggregateException__o *__this_02;
		Wardraft_Network_FusionSession___c_o *object;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_48;
		System_Runtime_CompilerServices_TaskAwaiter_object__o SStack_38;

		SStack_38.m_task = 0x0;
		SStack_48.m_task = 0x0;
		__this_01 = this.__4__this;
		if (this.__1__state == 0) {
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_02765434:
			System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<Task>_GetResult__);
		LAB_02765470:
			bVar1 = System_Threading_Tasks_Task.get_IsCompleted(this.step);
			if (!bVar1) {
				if (0.0 <= __this_01.changeEnd) {
					pSVar5 = this.step;
					if ((Wardraft_Network_FusionSession_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Network_FusionSession_<>c_TypeInfo);
					}
					__this_02 = Wardraft_Network_FusionSession_<>c.__9__85_0;
					if (__this_02 == null) {
						if ((Wardraft_Network_FusionSession_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Network_FusionSession_<>c_TypeInfo);
						}
						object = Wardraft_Network_FusionSession_<>c.__9;
						__this_02 =  func_0x02600c80(System_Func<Task,_AggregateException>_TypeInfo);
						System_Func<object,_object>.ctor(__this_02,object, (longlong)Method_Wardraft_Network_FusionSession_<>c_<InTime>b__85_0__, 0x0);
						ppSVar2 = &Wardraft_Network_FusionSession_<>c.__9__85_0;
						*ppSVar2 = __this_02;
						func_0x026009b8(ppSVar2,__this_02);
					}
					System_Threading_Tasks_Task.ContinueWith<object>(pSVar5,__this_02,0x50000,  Method_System_Threading_Tasks_Task_ContinueWith<AggregateException>__);
					bVar1 = false;
					goto LAB_027655c8;
				}
			}
			SStack_48 = System_Threading_Tasks_Task.GetAwaiter(this.step);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_48);
			if (!bVar1) {
				this.__1__state = 1;
				(this.__u__2).m_task = SStack_48.m_task;
				func_0x026009b8(&this.__u__2,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<InTime>d__85>(&this.__t__builder,&SStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<InTime>d__85>__);
				return;
			}
		}
		else {
			if (this.__1__state != 1) {
				if (this.step == null) {
					ThrowNullReferenceException(0,method);
				}
				bVar1 = System_Threading_Tasks_Task.get_IsCompleted(this.step);
				if (!bVar1) {
					if (0.0 <= __this_01.changeEnd) {
						tasks =  func_0x02600adc(System_Threading_Tasks_Task___TypeInfo,2);
						pSVar5 = this.step;
						if ((pSVar5 != null) && (lVar3 = func_0x02600b70(pSVar5,*(undefined8 *)(*(long *)tasks + 0x40)), lVar3 == 0)) {
							uVar4 = func_0x02600cac();
							FUN_02600b5c(uVar4,0);
						}
						*(System_Threading_Tasks_Task_o **)(tasks + 0x20) = pSVar5;
						func_0x026009b8(tasks + 0x20,pSVar5);
						pSVar5 = Wardraft_Network_FusionSession.LimitWatch(__this_01,this.step);
						if ((pSVar5 != null) && (lVar3 = func_0x02600b70(pSVar5,*(undefined8 *)(*(long *)tasks + 0x40)), lVar3 == 0)) {
							uVar4 = func_0x02600cac();
							FUN_02600b5c(uVar4,0);
						}
						*(System_Threading_Tasks_Task_o **)(tasks + 0x28) = pSVar5;
						func_0x026009b8(tasks + 0x28,pSVar5);
						if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 = System_Threading_Tasks_Task.WhenAny(tasks);
						SStack_38.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(__this_00,  Method_System_Threading_Tasks_Task<Task>_GetAwaiter__);
						bVar1 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<Task>_get_IsCompleted__);
						if (!bVar1) {
							this.__1__state = 0;
							(this.__u__1).m_task = SStack_38.m_task;
							func_0x026009b8(&this.__u__1,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<InTime>d__85>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<Task>,_FusionSession_<InTime>d__85>__);
							return;
						}
						goto LAB_02765434;
					}
				}
				goto LAB_02765470;
			}
			SStack_48.m_task = (this.__u__2).m_task;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_48);
		bVar1 = true;
		LAB_027655c8:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.SetResult(&this.__t__builder,bVar1,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<LeaveRunner>d__88 : IAsyncStateMachine // TypeDefIndex: 419
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public FusionSession <>4__this; // 0x20
	private NetworkRunner <r>5__2; // 0x28
	private TaskAwaiter<bool> <>u__1; // 0x30

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Threading_Tasks_Task_o *step;
		System_Threading_Tasks_Task_bool__o *__this_00;
		Il2CppObject *arg0;
		System_String_o *message;
		Wardraft_Network_FusionSession_StaticFields *pWVar2;
		Wardraft_Network_FusionSession_o *__this_01;
		Fusion_NetworkRunner_o **ppFVar3;
		Fusion_NetworkRunner_o *pFVar4;
		Fusion_NetworkRunner_o *y;
		undefined1 auVar5 [16];
		float fStack_44;
		System_Runtime_CompilerServices_TaskAwaiter_bool__o SStack_38;

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		SStack_38.m_task = 0x0;
		__this_01 = this.__4__this;
		if (this.__1__state == 0) {
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			if (__this_01 == null) {
				ThrowNullReferenceException(auVar5._0_8_,auVar5._8_8_);
			}
			ppFVar3 = &this._r_5__2;
			*ppFVar3 = __this_01._Runner_k__BackingField;
			func_0x026009b8(ppFVar3);
			pFVar4 = *ppFVar3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pFVar4,null);
			if (bVar1) goto LAB_02765c04;
			bVar1 = Fusion_NetworkRunner.get_IsRunning(*ppFVar3);
			if (!bVar1) goto LAB_02765c04;
			__this_01.userLeaving = true;
			Wardraft_Network_FusionSession.HubSessionEnded(__this_01,*ppFVar3);
			pFVar4 = *ppFVar3;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_FusionSession.StopVoice(pFVar4);
			step = Fusion_NetworkRunner.Shutdown(*ppFVar3,true,0,false);
			__this_00 = Wardraft_Network_FusionSession.InTime(__this_01,step);
			SStack_38.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(__this_00, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_38.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<LeaveRunner>d__88>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<LeaveRunner>d__88>__);
				return;
			}
		}
		bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_38,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
		if (!bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
			fStack_44 = pWVar2.StartLimitSeconds;
			pWVar2.StartTimeouts = pWVar2.StartTimeouts + 1;
			arg0 = func_0x02600b74(float_TypeInfo,&fStack_44);
			message = System_String.Format("[Network] Leaving the session not done within the {0:F0} s limit (active time): taken as left.",arg0);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.LogWarning(message);
			pFVar4 = __this_01._Runner_k__BackingField;
			y = this._r_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pFVar4,y);
			if (bVar1) {
				Wardraft_Network_FusionSession.OnShutdown(__this_01,this._r_5__2,0);
			}
		}
		LAB_02765c04:
		this.__1__state = -2;
		this._r_5__2 = 0x0;
		func_0x026009b8(&this._r_5__2,0);
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<LimitWatch>d__86 : IAsyncStateMachine // TypeDefIndex: 420
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public Task step; // 0x20
	public FusionSession <>4__this; // 0x28
	private YieldAwaitable.YieldAwaiter <>u__1; // 0x30

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *__this_00;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_38 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_28 [8];

		aSStack_28[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_38[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		__this_00 = this.__4__this;
		if (this.__1__state != 0) goto LAB_02765e80;
		aSStack_28[0] = this.__u__1;
		this.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		this.__1__state = -1;
		while( true ) {
			if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_28);
		LAB_02765e80:
			bVar1 = System_Threading_Tasks_Task.get_IsCompleted(this.step);
			if (bVar1) break;
			bVar1 = Wardraft_Network_FusionSession.get_LimitPassed(__this_00);
			if (bVar1) break;
			if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aSStack_38[0] = System_Threading_Tasks_Task.Yield();
			aSStack_28[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_38);
			if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_28);
			if (!bVar1) {
				this.__1__state = 0;
				this.__u__1 = aSStack_28[0];
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<LimitWatch>d__86>(&this.__t__builder,aSStack_28,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<LimitWatch>d__86>__);
				return;
			}
		}
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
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

// Namespace: 
[CompilerGenerated]
private sealed class FusionSession.<MergeEvaluation>d__309 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 421
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string mine; // 0x20
	public string trigger; // 0x28
	public int run; // 0x30
	public FusionSession <>4__this; // 0x38
	private float <t0>5__2; // 0x40
	private float[] <>7__wrap2; // 0x48
	private int <>7__wrap3; // 0x50
	private float <at>5__5; // 0x54
	private Task<List<SessionInfo>> <task>5__6; // 0x58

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
		uint uVar1;
		float dest;
		bool bVar2;
		System_Object_array *pSVar3;
		long lVar4;
		Il2CppObject *pIVar5;
		System_Single_array **ppSVar6;
		System_Threading_Tasks_Task_List_SessionInfo___o *pSVar7;
		Fusion_SessionInfo_o *pFVar8;
		System_String_array *values;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		int iVar10;
		uint uVar11;
		System_Single_array *pSVar12;
		System_String_o **ppSVar13;
		Wardraft_Network_FusionSession_o *__this_00;
		System_String_o *arg0;
		System_Collections_Generic_List_SessionInfo__o *list;
		System_String_o *pSVar14;
		Wardraft_Match_MatchDirector_o *__this_01;
		float fVar15;
		int iStack_94;
		int iStack_90;
		int iStack_8c;
		float fStack_88;
		float fStack_84;
		float fStack_80;
		float fStack_7c;
		System_String_o *pSStack_78;
		float fStack_6c;
		float afStack_68 [2];

		afStack_68[0] = 0.0;
		afStack_68[1] = 0.0;
		fStack_6c = 0.0;
		pSStack_78 = 0x0;
		iVar10 = this.__1__state;
		__this_00 = this.__4__this;
		if (iVar10 == 2) {
			this.__1__state = -1;
			goto LAB_027666f4;
		}
		if (iVar10 == 1) {
			this.__1__state = -1;
			if (__this_00 != null) {
				if (this.run != __this_00.evalRun) {
					return false;
				}
				pSVar14 = Wardraft_Network_FusionSession.RoomGone(__this_00,this.mine);
				if (pSVar14 == null) goto LAB_027665dc;
				values = func_0x02600adc(string___TypeInfo,5);
				if (values != null) {
					if ((int)values.Length != 0) {
						values[0] = "[Network] Merge evaluator ends in '";
						func_0x026009b8(values.m_Items);
						if (1 < (uint)values.Length) {
							values[1] = this.mine;
							func_0x026009b8(values.m_Items + 1);
							if (2 < (uint)values.Length) {
								values[2] = "': ";
								func_0x026009b8(values.m_Items + 2);
								if (3 < (uint)values.Length) {
									values[3] = pSVar14;
									func_0x026009b8(values.m_Items + 3,pSVar14);
									if (4 < (uint)values.Length) {
										ppSVar13 = &".";
		LAB_02766b78:
										values[4] = *ppSVar13;
										func_0x026009b8();
										pSVar14 = System_String.Concat(values);
		LAB_02766c24:
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar14);
										return false;
									}
								}
							}
						}
					}
					goto LAB_027670a8;
				}
			}
		}
		else {
			if (iVar10 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			}
			fVar15 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
			this._t0_5__2 = fVar15;
			pSVar3 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar3 != null) {
				pSVar14 = this.mine;
				if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_027670ac:
					uVar9 = func_0x02600cac();
					FUN_02600b5c(uVar9,0);
				}
				if ((int)pSVar3.Length != 0) {
					pSVar3[0] = pSVar14;
					func_0x026009b8(pSVar3.m_Items,pSVar14);
					pSVar14 = this.trigger;
					if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_027670ac;
					if (1 < (uint)pSVar3.Length) {
						pSVar3[1] = pSVar14;
						func_0x026009b8(pSVar3.m_Items + 1,pSVar14);
						if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar12 = Wardraft_Match_PubMergeRules.EvaluateAt;
						if (pSVar12 == null) goto LAB_027670a4;
						if ((int)pSVar12.Length != 0) {
							fStack_7c = pSVar12[0];
							pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_7c);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_027670ac;
							if (2 < (uint)pSVar3.Length) {
								pSVar3[2] = pIVar5;
								func_0x026009b8(pSVar3.m_Items + 2,pIVar5);
								pSVar12 = Wardraft_Match_PubMergeRules.EvaluateAt;
								if (pSVar12 == null) goto LAB_027670a4;
								if ((int)pSVar12.Length != 0) {
									fStack_80 = *(float *)((long)pSVar12.m_Items + ((long)((pSVar12.Length << 0x20) + -0x100000000) >> 0x1e));
									pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_80);
									if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_027670ac;
									if (3 < (uint)pSVar3.Length) {
										pSVar3[3] = pIVar5;
										func_0x026009b8(pSVar3.m_Items + 3,pIVar5);
										pSVar14 = System_String.Format("[Network] Merge evaluator in '{0}' ({1}): checks at {2:F1}-{3:F0} s.",pSVar3);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar14);
										this.__7__wrap2 = Wardraft_Match_PubMergeRules.EvaluateAt;
										func_0x026009b8(&this.__7__wrap2);
										uVar11 = 0;
										this.__7__wrap3 = 0;
										while( true ) {
											ppSVar6 = &this.__7__wrap2;
											pSVar12 = *ppSVar6;
											if (pSVar12 == null) break;
											uVar1 = (uint)pSVar12.Length;
											if ((int)uVar1 <= (int)uVar11) {
												*ppSVar6 = 0x0;
												func_0x026009b8(ppSVar6,0);
												values = func_0x02600adc(string___TypeInfo,5);
												if (values != null) {
													if ((int)values.Length == 0) goto LAB_027670a8;
													values[0] = "[Network] Merge evaluator done in '";
													func_0x026009b8(values.m_Items);
													if ((uint)values.Length < 2) goto LAB_027670a8;
													values[1] = this.mine;
													func_0x026009b8(values.m_Items + 1);
													if ((uint)values.Length < 3) goto LAB_027670a8;
													values[2] = "' (";
													func_0x026009b8(values.m_Items + 2);
													if ((uint)values.Length < 4) goto LAB_027670a8;
													values[3] = this.trigger;
													func_0x026009b8(values.m_Items + 3);
													if ((uint)values.Length < 5) goto LAB_027670a8;
													ppSVar13 = &"): nothing to merge into.";
													goto LAB_02766b78;
												}
												break;
											}
											if (uVar1 <= uVar11) goto LAB_027670a8;
											this._at_5__5 = pSVar12[(int)uVar11];
		LAB_027665dc:
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar15 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
											if (fVar15 - this._t0_5__2 < this._at_5__5) {
		LAB_02766a94:
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												this.__1__state = 1;
												return true;
											}
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
											if (bVar2) goto LAB_02766a94;
											if (__this_00 == null) break;
											pSVar14 = Wardraft_Network_FusionSession.MayMoveNow(__this_00,this.mine,(int *)(afStack_68 + 1), (int *)afStack_68,(int *)&fStack_6c);
											bVar2 = System_String.op_Equality(pSVar14,"(transient)");
											if (!bVar2) {
												if (pSVar14 != null) {
													fStack_7c = this._at_5__5;
													arg0 = this.mine;
													pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_7c);
													ppSVar13 = &"[Network] Merge evaluator ends in '{0}' at the {1:F1} s check: {2}.";
		LAB_02766c14:
													pSVar14 = System_String.Format(*ppSVar13,arg0,pIVar5, pSVar14);
													goto LAB_02766c24;
												}
												bVar2 = Wardraft_Network_FusionSession.RoomMergedRecently(__this_00,&pSStack_78);
												if (bVar2) {
													fStack_7c = this._at_5__5;
													pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_7c);
													pSVar14 = System_String.Format("[Network] Merge check {0:F1} s in '{1}': {2} merged in the last 2 min, the room stays (next check).",pIVar5, this.mine,pSStack_78);
												}
												else {
													if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Network_FusionSession.MergeLobbyReads = Wardraft_Network_FusionSession.MergeLobbyReads + 1;
													pSVar7 = Wardraft_Network_FusionSession.ReadLobby("Merge check");
													this._task_5__6 = pSVar7;
													func_0x026009b8();
		LAB_027666f4:
													if (this._task_5__6 == null) break;
													bVar2 = System_Threading_Tasks_Task.get_IsCompleted(this._task_5__6);
													if (!bVar2) {
														this.__2__current = 0x0;
														func_0x026009b8(&this.__2__current,0);
														this.__1__state = 2;
														return true;
													}
													if (this._task_5__6 == null) break;
													bVar2 = System_Threading_Tasks_Task.get_IsFaulted(this._task_5__6);
													list = 0x0;
													if (!bVar2) {
														if (this._task_5__6 == null) break;
														list =  System_Threading_Tasks_Task<object>.get_Result( this._task_5__6,  Method_System_Threading_Tasks_Task<List<SessionInfo>>_get_Result__);
													}
													if (__this_00 == null) break;
													if (this.run != __this_00.evalRun) {
														return false;
													}
													pSVar14 = Wardraft_Network_FusionSession.MayMoveNow(__this_00,this.mine,(int *)(afStack_68 + 1), (int *)afStack_68,(int *)&fStack_6c);
													bVar2 = System_String.op_Equality(pSVar14,"(transient)");
													fVar15 = fStack_6c;
													if (bVar2) goto LAB_02766a84;
													if (pSVar14 != null) {
														fStack_7c = this._at_5__5;
														arg0 = this.mine;
														pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_7c);
														ppSVar13 = &"[Network] Merge evaluator ends in '{0}' after the {1:F1} s lobby read: {2}.";
														goto LAB_02766c14;
													}
													if (list == null) {
														fStack_7c = this._at_5__5;
														pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_7c);
														pSVar14 = System_String.Format("[Network] Merge check {0:F1} s in '{1}': lobby list unreadable, next check.",pIVar5, this.mine);
													}
													else {
														dest = afStack_68[0];
														pSVar14 = this.mine;
														if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pFVar8 = Wardraft_Network_FusionSession.BestMergeTarget(list,(int)dest,pSVar14,(int)fVar15, Wardraft_Network_FusionSession_TypeInfo.static_fields .EliminatedFrom);
														if (pFVar8 != null) {
															if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															__this_01 = Wardraft_Match_MatchDirector. _Instance_k__BackingField;
															pSVar3 = func_0x02600adc(object___TypeInfo,0xb);
															fStack_7c = afStack_68[1];
															pIVar5 =  func_0x02600b74(Wardraft_Match_PubMergeRules_Row_TypeInfo, &fStack_7c);
															if (pSVar3 == null) break;
															if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((int)pSVar3.Length == 0) goto LAB_027670a8;
															pSVar3[0] = pIVar5;
															func_0x026009b8(pSVar3.m_Items,pIVar5);
															fStack_80 = this._at_5__5;
															pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_80);
															if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 2) goto LAB_027670a8;
															pSVar3[1] = pIVar5;
															func_0x026009b8(pSVar3.m_Items + 1,pIVar5);
															pSVar14 = this.mine;
															if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 3) goto LAB_027670a8;
															pSVar3[2] = pSVar14;
															func_0x026009b8(pSVar3.m_Items + 2,pSVar14);
															fStack_84 = fStack_6c;
															pIVar5 = func_0x02600b74(int_TypeInfo,&fStack_84);
															if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 4) goto LAB_027670a8;
															pSVar3[3] = pIVar5;
															func_0x026009b8(pSVar3.m_Items + 3,pIVar5);
															fStack_88 = afStack_68[0];
															pIVar5 =  func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo, &fStack_88);
															if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 5) goto LAB_027670a8;
															pSVar3[4] = pIVar5;
															func_0x026009b8(pSVar3.m_Items + 4,pIVar5);
															pSVar14 = this.trigger;
															if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 6) goto LAB_027670a8;
															pSVar3[5] = pSVar14;
															func_0x026009b8(pSVar3.m_Items + 5,pSVar14);
															iStack_8c = list._size;
															pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_8c);
															if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 7) goto LAB_027670a8;
															pSVar3[6] = pIVar5;
															func_0x026009b8(pSVar3.m_Items + 6,pIVar5);
															if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pSVar14 = Wardraft_Network_FusionSession.Describe(list);
															if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 8) goto LAB_027670a8;
															pSVar3[7] = pSVar14;
															func_0x026009b8(pSVar3.m_Items + 7,pSVar14);
															pSVar14 = pFVar8._Name_k__BackingField;
															if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 9) goto LAB_027670a8;
															pSVar3[8] = pSVar14;
															func_0x026009b8(pSVar3.m_Items + 8,pSVar14);
															iStack_90 = pFVar8._PlayerCount_k__BackingField;
															pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_90);
															if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 10) goto LAB_027670a8;
															pSVar3[9] = pIVar5;
															func_0x026009b8(pSVar3.m_Items + 9,pIVar5);
															iStack_94 = pFVar8._MaxPlayers_k__BackingField;
															pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_94);
															if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
															if ((uint)pSVar3.Length < 0xb) goto LAB_027670a8;
															pSVar3[10] = pIVar5;
															func_0x026009b8(pSVar3.m_Items + 10,pIVar5);
															pSVar14 = System_String.Format("{0} check {1:F1} s in '{2}' ({3} players, {4}, {5}): {6} listed{7} -> MOVE to '{8}' ({9}/{10})",pSVar3);
															Wardraft_Network_FusionSession.MergeNote(__this_00,pSVar14);
															if (afStack_68[1] == 1.4013e-45) {
																if (__this_01 == null) break;
																iVar10 = -1;
															}
															else {
																if (__this_01 == null) break;
																iVar10 = __this_01._MatchId_k__BackingField;
															}
															Wardraft_Match_MatchDirector.SendMergeOrder(__this_01,pFVar8._Name_k__BackingField,iVar10);
															if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
															}
															Wardraft_Network_FusionSession.MergeOrdersSent = Wardraft_Network_FusionSession. MergeOrdersSent + 1;
															return false;
														}
														pSVar3 = func_0x02600adc(object___TypeInfo,7);
														fStack_7c = this._at_5__5;
														pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_7c);
														if (pSVar3 == null) break;
														if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
														if ((int)pSVar3.Length == 0) goto LAB_027670a8;
														pSVar3[0] = pIVar5;
														func_0x026009b8(pSVar3.m_Items,pIVar5);
														pSVar14 = this.mine;
														if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
														if ((uint)pSVar3.Length < 2) goto LAB_027670a8;
														pSVar3[1] = pSVar14;
														func_0x026009b8(pSVar3.m_Items + 1,pSVar14);
														fStack_80 = fStack_6c;
														pIVar5 = func_0x02600b74(int_TypeInfo,&fStack_80);
														if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
														if ((uint)pSVar3.Length < 3) goto LAB_027670a8;
														pSVar3[2] = pIVar5;
														func_0x026009b8(pSVar3.m_Items + 2,pIVar5);
														fStack_84 = afStack_68[0];
														pIVar5 =  func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo, &fStack_84);
														if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
														if ((uint)pSVar3.Length < 4) goto LAB_027670a8;
														pSVar3[3] = pIVar5;
														func_0x026009b8(pSVar3.m_Items + 3,pIVar5);
														fStack_88 = afStack_68[1];
														pIVar5 =  func_0x02600b74(Wardraft_Match_PubMergeRules_Row_TypeInfo, &fStack_88);
														if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
														if ((uint)pSVar3.Length < 5) goto LAB_027670a8;
														pSVar3[4] = pIVar5;
														func_0x026009b8(pSVar3.m_Items + 4,pIVar5);
														iStack_8c = list._size;
														pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_8c);
														if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
														if ((uint)pSVar3.Length < 6) goto LAB_027670a8;
														pSVar3[5] = pIVar5;
														func_0x026009b8(pSVar3.m_Items + 5,pIVar5);
														if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pSVar14 = Wardraft_Network_FusionSession.Describe(list);
														if ((pSVar14 != null) && (lVar4 = func_0x02600b70(pSVar14,(((pSVar3.obj).klass)._1). element_class), lVar4 == 0)) goto LAB_027670ac;
														if ((uint)pSVar3.Length < 7) goto LAB_027670a8;
														pSVar3[6] = pSVar14;
														func_0x026009b8(pSVar3.m_Items + 6,pSVar14);
														pSVar14 = System_String.Format("[Network] Merge check {0:F1} s in '{1}' ({2} players, {3}, {4}): {5} listed{6} -> nothing fits.",pSVar3);
													}
												}
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar14);
											}
		LAB_02766a84:
											uVar11 = this.__7__wrap3 + 1;
											this.__7__wrap3 = uVar11;
										}
										goto LAB_027670a4;
									}
								}
							}
						}
					}
				}
		LAB_027670a8:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_027670a4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Network_FusionSession_<MergeEvaluation>d__309_System_Collections_IEnumerator_Reset__);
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
private struct FusionSession.<PartyCodePlaneOffline>d__90 : IAsyncStateMachine // TypeDefIndex: 422
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<bool> <>t__builder; // 0x8
	public FusionSession <>4__this; // 0x20
	private TaskAwaiter <>u__1; // 0x28

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		Il2CppObject *arg1;
		System_Threading_Tasks_Task_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar3;
		Wardraft_Network_FusionSession_o *__this_00;
		System_String_o *pSVar4;
		Wardraft_Network_FusionSession_o *x;
		int iStack_4c;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_48;

		SStack_48.m_task = 0x0;
		__this_00 = this.__4__this;
		if (this.__1__state == 0) {
			SStack_48.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_027671e4:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_48);
			pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,1,0x0,0x0,true);
			SStack_48 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_48);
			if (!bVar1) {
				this.__1__state = 1;
				(this.__u__1).m_task = SStack_48.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<PartyCodePlaneOffline>d__90>(&this.__t__builder,&SStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<PartyCodePlaneOffline>d__90>__);
				return;
			}
		LAB_02767230:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_48);
			if (__this_00._State_k__BackingField == 4) {
				Wardraft_Network_FusionSession.NotePlane(__this_00,3);
				bVar1 = true;
				goto LAB_02767370;
			}
		}
		else {
			if (this.__1__state == 1) {
				SStack_48.m_task = (this.__u__1).m_task;
				(this.__u__1).m_task = 0x0;
				this.__1__state = -1;
				goto LAB_02767230;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
				method = extraout_x1_00;
			}
			pSVar4 = Wardraft_CargoPlane_Destinations.JoinCode;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_01;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			}
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,__this_00);
			if (!bVar1) {
				if (__this_00.lastStartFailure != 10) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Destinations.IsValidCode(pSVar4);
					if (bVar1) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = System_String.op_Inequality(pSVar4,Wardraft_CargoPlane_Destinations. PartyCode);
						if (!bVar1) {
							iStack_4c = __this_00.lastStartFailure;
							arg1 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&iStack_4c);
							pSVar4 = System_String.Format("[Network] The way back into code '{0}' did not start online ({1}): that code plane OFFLINE, back online into it by the normal retry.",pSVar4,arg1);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.LogWarning(pSVar4);
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_CargoPlane_Destinations.set_Current(3);
							pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
							if (pWVar3.ForceOffline == false) {
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
								}
								pWVar3.NetFallbackOffline = true;
							}
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar2 = Wardraft_Network_FusionSession.UnloadMapScenes();
							SStack_48 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
							bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_48);
							if (!bVar1) {
								this.__1__state = 0;
								(this.__u__1).m_task = SStack_48.m_task;
								func_0x026009b8(&this.__u__1,0);
								if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
									func_0x02600b6c();
								}
								System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<PartyCodePlaneOffline>d__90>(&this.__t__builder,&SStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<PartyCodePlaneOffline>d__90>__);
								return;
							}
							goto LAB_027671e4;
						}
					}
				}
			}
		}
		bVar1 = false;
		LAB_02767370:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.SetResult(&this.__t__builder,bVar1,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<ProbePub>d__350 : IAsyncStateMachine // TypeDefIndex: 423
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<PubInfo> <>t__builder; // 0x8
	public string session; // 0x20
	public string code; // 0x28
	private PubInfo <info>5__2; // 0x30
	private TaskAwaiter<List<SessionInfo>> <>u__1; // 0x60

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Threading_Tasks_Task_List_SessionInfo___o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_String_o *pSVar4;
		System_String_o *b;
		System_String_o *pSVar5;
		System_Object_array *args;
		long lVar6;
		System_String_o *pSVar7;
		undefined8 uVar8;
		byte bVar9;
		int iVar10;
		System_String_o **ppSVar11;
		System_Collections_ObjectModel_ReadOnlyDictionary_TKey__TValue__o *__this_02;
		Il2CppObject *pIVar12;
		Wardraft_CargoPlane_PubInfo_o *pWVar13;
		System_Collections_Generic_List_T__o *pSStack_190;
		System_String_o *pSStack_188;
		System_String_o *pSStack_180;
		byte bStack_178;
		undefined3 uStack_177;
		int iStack_174;
		int iStack_170;
		bool bStack_16c;
		undefined3 uStack_16b;
		int iStack_168;
		undefined4 uStack_164;
		byte abStack_158 [4];
		byte abStack_154 [4];
		Il2CppObject *pIStack_150;
		Il2CppObject *pIStack_148;
		Il2CppObject *pIStack_140;
		Il2CppObject *pIStack_138;
		undefined1 auStack_130 [8];
		System_String_o *pSStack_128;
		System_String_o *pSStack_120;
		System_Runtime_CompilerServices_TaskAwaiter_object__o SStack_118;
		undefined8 uStack_110;
		System_String_o *pSStack_108;
		System_String_o *pSStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		Il2CppObject *pIStack_e0;
		Il2CppObject *pIStack_d8;
		Il2CppObject *pIStack_d0;
		Il2CppObject *pIStack_c8;
		System_Collections_Generic_List_T__o *pSStack_c0;
		System_String_o *pSStack_b8;
		System_String_o *pSStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		Wardraft_CargoPlane_PubInfo_o WStack_90;

		pIStack_d0 = 0x0;
		pIStack_c8 = 0x0;
		pIStack_e0 = 0x0;
		pIStack_d8 = 0x0;
		pSStack_120 = 0x0;
		SStack_118.m_task = 0x0;
		auStack_130 = (undefined1  [8])0x0;
		pSStack_128 = 0x0;
		pIStack_140 = 0x0;
		pIStack_138 = 0x0;
		pIStack_150 = 0x0;
		pIStack_148 = 0x0;
		uStack_a8._0_1_ = 0;
		uStack_a8._1_3_ = 0;
		uStack_a8._4_4_ = 0;
		pSStack_b0 = 0x0;
		uStack_98._0_4_ = 0;
		uStack_98._4_4_ = 0;
		uStack_a0._0_4_ = 0;
		uStack_a0._4_1_ = false;
		uStack_a0._5_3_ = 0;
		pSStack_b8 = 0x0;
		pSStack_c0 = 0x0;
		uStack_f8 = 0;
		pSStack_100 = 0x0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		pSStack_108 = 0x0;
		uStack_110 = 0;
		iVar2 = this.__1__state;
		if (iVar2 == 0) {
			SStack_118.m_task = (this.__u__1).m_task;
			iVar2 = -1;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			uStack_f8 = 0;
			pSStack_100 = 0x0;
			uStack_e8 = 0;
			uStack_f0 = 0;
			uStack_110 = 0;
			pSStack_108 = this.session;
			func_0x026009b8((ulong)&uStack_110 | 8);
			pSStack_100 = "";
			if (this.code != null) {
				pSStack_100 = this.code;
			}
			func_0x026009b8(&pSStack_100);
			(this._info_5__2).mode = (undefined1)uStack_f8;
			*(undefined3 *)&(this._info_5__2).field_0x19 = uStack_f8._1_3_;
			(this._info_5__2).players = uStack_f8._4_4_;
			(this._info_5__2).code = pSStack_100;
			*(undefined8 *)&(this._info_5__2).phase = uStack_e8;
			(this._info_5__2).maxPlayers = (undefined4)uStack_f0;
			(this._info_5__2).open = (bool)uStack_f0._4_1_;
			*(undefined3 *)&(this._info_5__2).field_0x25 = uStack_f0._5_3_;
			(this._info_5__2).session = pSStack_108;
			*(undefined8 *)&this._info_5__2 = uStack_110;
			func_0x026009b8(&(this._info_5__2).session,0);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Network_FusionSession.ReadLobby("Pub lookup");
			SStack_118.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(__this_00,  Method_System_Threading_Tasks_Task<List<SessionInfo>>_GetAwaiter__);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_118,  Method_System_Runtime_CompilerServices_TaskAwaiter<List<SessionInfo>>_get_IsCompleted__);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_118.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_TypeInfo._2). cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<ProbePub>d__350>(&this.__t__builder,&SStack_118,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_AwaitUnsafeOnCompleted<TaskAwaiter<List<SessionInfo>>,_FusionSession_<ProbePub>d__350>__);
				return;
			}
		}
		__this_01 =  System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_118,  Method_System_Runtime_CompilerServices_TaskAwaiter<List<SessionInfo>>_GetResult__);
		if (__this_01 == null) {
			uStack_a8._0_1_ = (this._info_5__2).mode;
			uStack_a8._1_3_ = *(undefined3 *)&(this._info_5__2).field_0x19;
			uStack_a8._4_4_ = (this._info_5__2).players;
			pSStack_b0 = (this._info_5__2).code;
			uStack_98._0_4_ = (this._info_5__2).phase;
			uStack_98._4_4_ = *(undefined4 *)&(this._info_5__2).field_0x2c;
			uStack_a0._0_4_ = (this._info_5__2).maxPlayers;
			uStack_a0._4_1_ = (this._info_5__2).open;
			uStack_a0._5_3_ = *(undefined3 *)&(this._info_5__2).field_0x25;
			pSStack_b8 = (this._info_5__2).session;
			pSStack_c0 = *(System_Collections_Generic_List_T__o **)&this._info_5__2;
			goto LAB_02768244;
		}
		System_Collections_Generic_List<object>.GetEnumerator(&WStack_90,__this_01,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
		pSStack_128 = WStack_90.session;
		auStack_130 = (undefined1  [8])WStack_90._0_8_;
		pSStack_120 = WStack_90.code;
		pSVar7 = 0x0;
		LAB_02767a44:
		bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_130,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__);
		pSVar5 = pSStack_120;
		if (bVar1) {
			if ((((pSStack_120 != null) && (*(char *)&pSStack_120[2].klass != '\0')) && (*(char *)((long)&pSStack_120[2].klass + 2) != '\0')) && ((pSStack_120[1].monitor != 0x0 && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(pSStack_120[1].monitor,"version", &pIStack_138,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar1)))) {
				bVar1 = Fusion_SessionProperty.get_IsString(pIStack_138);
				if (bVar1) {
					pSVar4 = Fusion_SessionProperty.op_Implicit(pIStack_138);
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					b = UnityEngine_Application.get_version();
					bVar1 = System_String.op_Inequality(pSVar4,b);
					if (!bVar1) {
						if (this.session == null) {
							bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(pSVar5[1].monitor,"pc",&pIStack_140,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
							if (!bVar1) goto LAB_02767a44;
							bVar1 = Fusion_SessionProperty.get_IsString(pIStack_140);
							if (!bVar1) goto LAB_02767a44;
							pSVar4 = Fusion_SessionProperty.op_Implicit(pIStack_140);
							bVar1 = System_String.op_Equality(pSVar4,this.code);
						}
						else {
							bVar1 = System_String.op_Equality(*(System_String_o **)&pSVar5._stringLength,this.session);
						}
						if ((bVar1 != false) && ((pSVar7 == 0x0 || (pSVar7[1]._stringLength < pSVar5[1]._stringLength)))) {
							pSVar7 = pSVar5;
						}
					}
				}
			}
			goto LAB_02767a44;
		}
		if (iVar2 < 0) {
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_130,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
		}
		if (pSVar7 == null) {
			if (this.code != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&WStack_90,__this_01,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
				pSStack_128 = WStack_90.session;
				auStack_130 = (undefined1  [8])WStack_90._0_8_;
				pSStack_120 = WStack_90.code;
				do {
					do {
						do {
							do {
								do {
									do {
										bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_130,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__);
										pSVar7 = pSStack_120;
										if (!bVar1) {
											iVar10 = 0xf;
											iVar3 = 0xf;
											goto joined_r0x02767ef8;
										}
									} while ((((pSStack_120 == null) || (*(char *)&pSStack_120[2].klass == '\0')) || (pSStack_120[1].monitor == null)) || (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(pSStack_120[1].monitor, "pc",&pIStack_148,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), !bVar1));
									bVar1 = Fusion_SessionProperty.get_IsString(pIStack_148);
								} while (!bVar1);
								pSVar5 = Fusion_SessionProperty.op_Implicit(pIStack_148);
								bVar1 = System_String.op_Equality(pSVar5,this.code);
							} while (!bVar1);
							bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(pSVar7[1].monitor,"version",&pIStack_150,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
						} while (!bVar1);
						bVar1 = Fusion_SessionProperty.get_IsString(pIStack_150);
					} while (!bVar1);
					pSVar7 = Fusion_SessionProperty.op_Implicit(pIStack_150);
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = UnityEngine_Application.get_version();
					iVar3 = Wardraft_Loading_NetMessages.CompareVersions(pSVar7,pSVar5);
				} while (iVar3 < 1);
				(this._info_5__2).status = 2;
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_NetNotice.Show("UPDATE WARDRAFT TO PLAY ONLINE",10.0);
				pSVar7 = System_String.Concat("[Network] Pub lookup code ",this.code,": a NEWER version's match: update needed.");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar7);
				uStack_a8._0_1_ = (this._info_5__2).mode;
				uStack_a8._1_3_ = *(undefined3 *)&(this._info_5__2).field_0x19;
				uStack_a8._4_4_ = (this._info_5__2).players;
				pSStack_b0 = (this._info_5__2).code;
				uStack_98._0_4_ = (this._info_5__2).phase;
				uStack_98._4_4_ = *(undefined4 *)&(this._info_5__2).field_0x2c;
				uStack_a0._0_4_ = (this._info_5__2).maxPlayers;
				uStack_a0._4_1_ = (this._info_5__2).open;
				uStack_a0._5_3_ = *(undefined3 *)&(this._info_5__2).field_0x25;
				pSStack_b8 = (this._info_5__2).session;
				pSStack_c0 = *(System_Collections_Generic_List_T__o **)&this._info_5__2;
				iVar10 = 7;
				iVar3 = 7;
		joined_r0x02767ef8:
				if (iVar2 < 0) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_130,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
					iVar3 = iVar10;
				}
				if (iVar3 != 0) {
					if (iVar3 == 7) goto LAB_02768244;
					if (iVar3 != 0xf) {
						return;
					}
				}
			}
			(this._info_5__2).status = 2;
			pSVar7 = "[Network] Pub lookup ";
			pSVar5 = this.session;
			if (pSVar5 == null) {
				pSVar5 = System_String.Concat("code ",this.code);
			}
			pSVar7 = System_String.Concat(pSVar7,pSVar5,": none = GAME ENDED.");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar7);
			uStack_a8._0_1_ = (this._info_5__2).mode;
			uStack_a8._1_3_ = *(undefined3 *)&(this._info_5__2).field_0x19;
			uStack_a8._4_4_ = (this._info_5__2).players;
			pSStack_b0 = (this._info_5__2).code;
			uStack_98._0_4_ = (this._info_5__2).phase;
			uStack_98._4_4_ = *(undefined4 *)&(this._info_5__2).field_0x2c;
			uStack_a0._0_4_ = (this._info_5__2).maxPlayers;
			uStack_a0._4_1_ = (this._info_5__2).open;
			uStack_a0._5_3_ = *(undefined3 *)&(this._info_5__2).field_0x25;
			pSStack_b8 = (this._info_5__2).session;
			pSStack_c0 = *(System_Collections_Generic_List_T__o **)&this._info_5__2;
			goto LAB_02768244;
		}
		__this_02 = pSVar7[1].monitor;
		ppSVar11 = &(this._info_5__2).session;
		*ppSVar11 = *(System_String_o **)&pSVar7._stringLength;
		func_0x026009b8(ppSVar11);
		uVar8._0_4_ = pSVar7[1]._stringLength;
		uVar8._4_2_ = pSVar7[1]._firstChar;
		uVar8._6_2_ = *(undefined2 *)&pSVar7[1].field_0x16;
		(this._info_5__2).players = (undefined4)uVar8;
		(this._info_5__2).maxPlayers = (int)((ulong)uVar8 >> 0x20);
		(this._info_5__2).open = *(bool *)((long)&pSVar7[2].klass + 1);
		bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(__this_02,"phase",&pIStack_c8,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
		if (bVar1) {
			bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_c8);
			if (!bVar1) goto LAB_02767c10;
			iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_c8);
		}
		else {
		LAB_02767c10:
			iVar2 = -1;
		}
		(this._info_5__2).phase = iVar2;
		bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(__this_02,"pc",&pIStack_d0,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
		if (bVar1) {
			bVar1 = Fusion_SessionProperty.get_IsString(pIStack_d0);
			if (bVar1) {
				pSVar5 = Fusion_SessionProperty.op_Implicit(pIStack_d0);
				(this._info_5__2).code = pSVar5;
				func_0x026009b8();
			}
		}
		bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(__this_02,"mode",&pIStack_d8,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
		if (bVar1) {
			bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_d8);
			if (!bVar1) goto LAB_02767cb0;
			iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_d8);
			bVar9 = 1;
			if (iVar2 == 2) {
				bVar9 = 2;
			}
		}
		else {
		LAB_02767cb0:
			bVar9 = 1;
		}
		(this._info_5__2).mode = bVar9;
		bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(__this_02,"joinable",&pIStack_e0,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
		if (bVar1) {
			bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_e0);
			if (!bVar1) goto LAB_02767d0c;
			iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_e0);
			bVar1 = 0 < iVar2;
		}
		else {
		LAB_02767d0c:
			bVar1 = true;
		}
		pWVar13 = &this._info_5__2;
		if (pSVar7[1]._stringLength < *(int *)&pSVar7[1]._firstChar) {
			if ((*(char *)((long)&pSVar7[2].klass + 1) == '\0') || (!bVar1)) {
				bVar9 = 4;
			}
			else {
				bVar9 = 1;
			}
		}
		else {
			bVar9 = 3;
		}
		pWVar13.status = bVar9;
		args = func_0x02600adc(object___TypeInfo,7);
		pSVar5 = "[Network] Pub lookup {0}: '{1}' code {2} {3} {4}/{5} -> {6}.";
		pSVar4 = this.session;
		if (pSVar4 == null) {
			pSVar4 = System_String.Concat("code ",this.code);
		}
		args[0] = pSVar4;
		func_0x026009b8(args.m_Items,pSVar4);
		pIVar12 = *(Il2CppObject **)&pSVar7._stringLength;
		args[1] = pIVar12;
		func_0x026009b8(args.m_Items + 1,pIVar12);
		pSVar4 = (this._info_5__2).code;
		args[2] = pSVar4;
		func_0x026009b8(args.m_Items + 2,pSVar4);
		abStack_154[0] = (this._info_5__2).mode;
		pIVar12 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_154);
		args[3] = pIVar12;
		func_0x026009b8(args.m_Items + 3,pIVar12);
		WStack_90._0_4_ = pSVar7[1]._stringLength;
		pIVar12 = func_0x02600b74(int_TypeInfo,&WStack_90);
		args[4] = pIVar12;
		func_0x026009b8(args.m_Items + 4,pIVar12);
		pSStack_190 =  CONCAT44(pSStack_190._4_4_,*(undefined4 *)&pSVar7[1]._firstChar);
		pIVar12 = func_0x02600b74(int_TypeInfo,&pSStack_190);
		args[5] = pIVar12;
		func_0x026009b8(args.m_Items + 5,pIVar12);
		abStack_158[0] = pWVar13.status;
		pIVar12 = func_0x02600b74(Wardraft_CargoPlane_PubStatus_TypeInfo,abStack_158);
		args[6] = pIVar12;
		func_0x026009b8(args.m_Items + 6,pIVar12);
		pSVar7 = System_String.Format(pSVar5,args);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log(pSVar7);
		uStack_a8._0_1_ = (this._info_5__2).mode;
		uStack_a8._1_3_ = *(undefined3 *)&(this._info_5__2).field_0x19;
		uStack_a8._4_4_ = (this._info_5__2).players;
		pSStack_b0 = (this._info_5__2).code;
		uStack_98._0_4_ = (this._info_5__2).phase;
		uStack_98._4_4_ = *(undefined4 *)&(this._info_5__2).field_0x2c;
		uStack_a0._0_4_ = (this._info_5__2).maxPlayers;
		uStack_a0._4_1_ = (this._info_5__2).open;
		uStack_a0._5_3_ = *(undefined3 *)&(this._info_5__2).field_0x25;
		pSStack_b8 = *ppSVar11;
		pSStack_c0 = *(System_Collections_Generic_List_T__o **)pWVar13;
		LAB_02768244:
		this.__1__state = -2;
		(this._info_5__2).session = 0x0;
		*(undefined8 *)&this._info_5__2 = 0;
		(this._info_5__2).mode = 0;
		*(undefined3 *)&(this._info_5__2).field_0x19 = 0;
		(this._info_5__2).players = 0;
		(this._info_5__2).code = 0x0;
		*(undefined8 *)&(this._info_5__2).phase = 0;
		(this._info_5__2).maxPlayers = 0;
		(this._info_5__2).open = false;
		*(undefined3 *)&(this._info_5__2).field_0x25 = 0;
		pSStack_188 = pSStack_b8;
		pSStack_190 = pSStack_c0;
		bStack_178 = (byte)uStack_a8;
		uStack_177 = uStack_a8._1_3_;
		iStack_174 = uStack_a8._4_4_;
		pSStack_180 = pSStack_b0;
		iStack_168 = (int)uStack_98;
		uStack_164 = uStack_98._4_4_;
		iStack_170 = (int)uStack_a0;
		bStack_16c = uStack_a0._4_1_;
		uStack_16b = uStack_a0._5_3_;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_90.session = pSStack_188;
		WStack_90._0_8_ = pSStack_190;
		WStack_90.mode = bStack_178;
		WStack_90._25_3_ = uStack_177;
		WStack_90.players = iStack_174;
		WStack_90.code = pSStack_180;
		WStack_90.phase = iStack_168;
		WStack_90._44_4_ = uStack_164;
		WStack_90.maxPlayers = iStack_170;
		WStack_90.open = bStack_16c;
		WStack_90._37_3_ = uStack_16b;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>.SetResult(&this.__t__builder,&WStack_90,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_PubInfo__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<ReadLobby>d__349 : IAsyncStateMachine // TypeDefIndex: 424
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<List<SessionInfo>> <>t__builder; // 0x8
	public string why; // 0x20
	private FusionSession <m>5__2; // 0x28
	private GameObject <go>5__3; // 0x30
	private NetworkRunner <lobby>5__4; // 0x38
	private object <>7__wrap4; // 0x40
	private int <>7__wrap5; // 0x48
	private List<SessionInfo> <>7__wrap6; // 0x50
	private FusionSession.LobbyListener <listener>5__8; // 0x58
	private FusionAppSettings <settings>5__9; // 0x60
	private Task<StartGameResult> <joining>5__10; // 0x68
	private float <until>5__11; // 0x70
	private TaskAwaiter<bool> <>u__1; // 0x78
	private YieldAwaitable.YieldAwaiter <>u__2; // 0x80
	private bool <gone>5__12; // 0x81

	// Methods

	private void MoveNext()
	{
		byte bVar1;
		bool bVar2;
		int iVar3;
		Fusion_StartGameResult_o *__this_00;
		Photon_Realtime_AuthenticationValues_o *authentication;
		System_Threading_Tasks_Task_StartGameResult__o *pSVar4;
		UnityEngine_GameObject_o *__this_01;
		Fusion_INetworkRunnerCallbacks_array *callbacks;
		long lVar5;
		Fusion_Photon_Realtime_PhotonAppSettings_o *pFVar6;
		Fusion_Photon_Realtime_FusionAppSettings_o *pFVar7;
		Il2CppObject *pIVar8;
		System_Runtime_ExceptionServices_ExceptionDispatchInfo_o *__this_02;
		System_Threading_Tasks_Task_o *pSVar9;
		System_Threading_Tasks_Task_bool__o *pSVar10;
		undefined8 uVar11;
		System_Collections_Generic_HashSet_object__o *pSVar12;
		System_String_o *pSVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Network_FusionSession_LobbyListener_o *pWVar14;
		Wardraft_Network_FusionSession_o **ppWVar15;
		System_Collections_Generic_List_SessionInfo__o *pSVar16;
		System_Threading_Tasks_Task_StartGameResult__o **ppSVar17;
		UnityEngine_GameObject_o **ppUVar18;
		Fusion_NetworkRunner_o **ppFVar19;
		System_String_o **ppSVar20;
		UnityEngine_Object_o *pUVar21;
		Il2CppObject **ppIVar22;
		Wardraft_Network_FusionSession_o *pWVar23;
		Fusion_NetworkRunner_o *pFVar24;
		System_Exception_o *source;
		System_Collections_Generic_HashSet_string__o *obj;
		Wardraft_Network_FusionSession_LobbyListener_o **ppWVar25;
		uint uVar26;
		float fVar27;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		Il2CppObject *pIStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		bool abStack_7c [4];
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_78 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_70 [8];
		System_Runtime_CompilerServices_TaskAwaiter_bool__o SStack_68;

		SStack_68.m_task = 0x0;
		aSStack_70[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_78[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		abStack_7c[0] = false;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		pIStack_a8 = 0x0;
		uVar26 = this.__1__state;
		if (uVar26 < 3) {
		LAB_02768a60:
			if (uVar26 == 0) {
				SStack_68.m_task = (this.__u__1).m_task;
				uVar26 = 0xffffffff;
				(this.__u__1).m_task = 0x0;
				this.__1__state = -1;
		LAB_02768ba0:
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_68,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
				if (bVar2) {
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Backend_OnlineGate.get_Allowed();
					if (bVar2) {
						pFVar24 = this._lobby_5__4;
						pSVar13 = this._m_5__2.AppId;
						if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						authentication = Wardraft_Network_PhotonAuth.For(pSVar13,"FUSION_AUTH lobby");
						pSVar4 = Fusion_NetworkRunner.JoinSessionLobby(pFVar24,2,0x0,authentication,this._settings_5__9,(System_Threading_CancellationToken_o)0x0,true);
						ppSVar17 = &this._joining_5__10;
						*ppSVar17 = pSVar4;
						func_0x026009b8(ppSVar17);
						pSVar10 = Wardraft_Network_FusionSession.InTime(this._m_5__2,*ppSVar17);
						SStack_68.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(pSVar10, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
						bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_68,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
						if (!bVar2) {
							this.__1__state = 1;
							(this.__u__1).m_task = SStack_68.m_task;
							func_0x026009b8(&this.__u__1,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_TypeInfo ._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<ReadLobby>d__349>( &this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<ReadLobby>d__349>__);
							return;
						}
						goto LAB_02768aa8;
					}
					pSVar13 = System_String.Concat("[Network] ",this.why,": offline only (online gate).");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar13);
					this.__7__wrap6 = 0x0;
					func_0x026009b8(&this.__7__wrap6,0);
				}
				else {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_FusionSession.StartTimeouts = Wardraft_Network_FusionSession.StartTimeouts + 1;
					pSVar13 = System_String.Concat("[Network] ",this.why,": the connect check did not answer within the session change's limit.");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar13);
					this.__7__wrap6 = 0x0;
					func_0x026009b8(&this.__7__wrap6,0);
				}
			}
			else if (uVar26 == 1) {
				SStack_68.m_task = (this.__u__1).m_task;
				uVar26 = 0xffffffff;
				(this.__u__1).m_task = 0x0;
				this.__1__state = -1;
		LAB_02768aa8:
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_68,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
				if (bVar2) {
					__this_00 =  System_Threading_Tasks_Task<object>.get_Result(this._joining_5__10,  Method_System_Threading_Tasks_Task<StartGameResult>_get_Result__);
					bVar2 = Fusion_StartGameResult.get_Ok(__this_00);
					if (!bVar2) {
						SStack_c0._current._0_4_ = __this_00._ShutdownReason_k__BackingField;
						SStack_c0._list = Fusion_ShutdownReason_TypeInfo;
						SStack_c0._index = -1;
						SStack_c0._version = -1;
						pSVar13 = System_Enum.ToString(&SStack_c0);
						if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Network_PhotonAuth.IsAuthRefusal(pSVar13);
						if (bVar2) {
							if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Network_ConnectReady.Refused();
						}
					}
					bVar2 = Fusion_StartGameResult.get_Ok(__this_00);
					if (bVar2) {
						fVar27 = UnityEngine_Time.get_realtimeSinceStartup();
						this._until_5__11 = fVar27 + 3.0;
						while( true ) {
							pWVar14 = this._listener_5__8;
							if (pWVar14.List != null) break;
							fVar27 = UnityEngine_Time.get_realtimeSinceStartup();
							if (this._until_5__11 <= fVar27) {
								pWVar14 = this._listener_5__8;
								break;
							}
							if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							aSStack_78[0] = System_Threading_Tasks_Task.Yield();
							aSStack_70[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_78);
							if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2). cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_70);
							if (!bVar2) {
								this.__1__state = 2;
								this.__u__2 = aSStack_70[0];
								if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_TypeInfo ._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<ReadLobby>d__349>( &this.__t__builder,aSStack_70,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<ReadLobby>d__349>__);
								return;
							}
		LAB_027697cc:
							if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2). cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_70);
						}
						if (pWVar14.List == null) {
							pSVar13 = System_String.Concat("[Network] ",this.why,": no session list in time.");
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.LogWarning(pSVar13);
							this.__7__wrap6 = 0x0;
							func_0x026009b8(&this.__7__wrap6,0);
						}
						else {
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							obj = Wardraft_Network_FusionSession.listedPubCodes;
							abStack_7c[0] = false;
							System_Threading_Monitor.Enter(obj,abStack_7c);
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar12 =  Wardraft_Network_FusionSession.listedNames;
							System_Collections_Generic_HashSet<object>.Clear(pSVar12, Method_System_Collections_Generic_HashSet<string>_Clear__);
							pSVar16 = this._listener_5__8.List;
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_c0,pSVar16,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
							SStack_a0._current = CONCAT44(SStack_c0._current._4_4_,(int)SStack_c0._current);
							SStack_a0._index = SStack_c0._index;
							SStack_a0._version = SStack_c0._version;
							SStack_a0._list = SStack_c0._list;
							while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__), pIVar8 = SStack_a0._current, bVar2) {
								if ((SStack_a0._current != null) && (*(char *)&SStack_a0._current[3].klass != '\0')) {
									if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar12 =  Wardraft_Network_FusionSession.listedNames;
									System_Collections_Generic_HashSet<object>.Add(pSVar12,pIVar8[1].klass,  Method_System_Collections_Generic_HashSet<string>_Add__);
								}
							}
							if ((int)uVar26 < 0) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
							}
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar12 =  Wardraft_Network_FusionSession.listedPubCodes;
							System_Collections_Generic_HashSet<object>.Clear(pSVar12, Method_System_Collections_Generic_HashSet<string>_Clear__);
							pSVar16 = this._listener_5__8.List;
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_c0,pSVar16,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
							SStack_a0._current = CONCAT44(SStack_c0._current._4_4_,(int)SStack_c0._current);
							SStack_a0._index = SStack_c0._index;
							SStack_a0._version = SStack_c0._version;
							SStack_a0._list = SStack_c0._list;
							while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__), bVar2) {
								if ((((SStack_a0._current != null) && (*(char *)&SStack_a0._current[3].klass != '\0')) && (SStack_a0._current[2].klass != null)) && (bVar2 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(SStack_a0._current[2].klass, "pc",&pIStack_a8,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar2)) {
									bVar2 = Fusion_SessionProperty.get_IsString(pIStack_a8);
									if (bVar2) {
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar12 =  Wardraft_Network_FusionSession.listedPubCodes;
										pSVar13 = Fusion_SessionProperty.op_Implicit(pIStack_a8);
										System_Collections_Generic_HashSet<object>.Add(pSVar12,pSVar13,  Method_System_Collections_Generic_HashSet<string>_Add__);
									}
								}
							}
							if (((int)uVar26 < 0) && (System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__), abStack_7c[0] != false)) {
								System_Threading_Monitor.Exit(obj);
							}
							this.__7__wrap6 = this._listener_5__8.List;
							func_0x026009b8();
						}
					}
					else {
						pSVar13 = this.why;
						SStack_c0._list =  CONCAT44(SStack_c0._list._4_4_,__this_00._ShutdownReason_k__BackingField);
						pIVar8 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&SStack_c0);
						pSVar13 = System_String.Format("[Network] {0}: lobby not joined ({1}).",pSVar13,pIVar8);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.LogWarning(pSVar13);
						this.__7__wrap6 = 0x0;
						func_0x026009b8(&this.__7__wrap6,0);
					}
				}
				else {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_FusionSession.StartTimeouts = Wardraft_Network_FusionSession.StartTimeouts + 1;
					pSVar13 = System_String.Concat("[Network] ",this.why,": lobby not joined within the session change's limit.");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar13);
					this.__7__wrap6 = 0x0;
					func_0x026009b8(&this.__7__wrap6,0);
				}
			}
			else {
				if (uVar26 == 2) {
					aSStack_70[0] = this.__u__2;
					uVar26 = 0xffffffff;
					this.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
					this.__1__state = -1;
					goto LAB_027697cc;
				}
				__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_01,"[Fusion Lobby]");
				ppUVar18 = &this._go_5__3;
				*ppUVar18 = __this_01;
				func_0x026009b8(ppUVar18,__this_01);
				pUVar21 = *ppUVar18;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DontDestroyOnLoad(pUVar21);
				pFVar24 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar18,  Method_UnityEngine_GameObject_AddComponent<NetworkRunner>__);
				ppFVar19 = &this._lobby_5__4;
				*ppFVar19 = pFVar24;
				func_0x026009b8(ppFVar19);
				pWVar14 =  func_0x02600c80(Wardraft_Network_FusionSession_LobbyListener_TypeInfo);
				System_Object.ctor(pWVar14);
				ppWVar25 = &this._listener_5__8;
				*ppWVar25 = pWVar14;
				func_0x026009b8(ppWVar25,pWVar14);
				pFVar24 = *ppFVar19;
				callbacks =  func_0x02600adc(Fusion_INetworkRunnerCallbacks___TypeInfo,1);
				pWVar14 = *ppWVar25;
				callbacks[0] = pWVar14;
				func_0x026009b8(callbacks.m_Items,pWVar14);
				Fusion_NetworkRunner.AddCallbacks(pFVar24,callbacks);
				pFVar6 = Fusion_Photon_Realtime_PhotonAppSettings.get_Global();
				pFVar7 = Fusion_Photon_Realtime_FusionAppSettings.GetCopy(*(Fusion_Photon_Realtime_FusionAppSettings_o **)(pFVar6 + 0x20));
				this._settings_5__9 = pFVar7;
				func_0x026009b8();
				this._settings_5__9.AppIdFusion = this._m_5__2.AppId;
				func_0x026009b8();
				this._settings_5__9.AppIdVoice = this._m_5__2.VoiceAppId;
				func_0x026009b8();
				this._settings_5__9.FixedRegion = this._m_5__2.Region;
				func_0x026009b8();
				pFVar7 = this._settings_5__9;
				pSVar13 = Wardraft_Network_FusionSession.get_GameVersion(this._m_5__2);
				ppSVar20 = &pFVar7.AppVersion;
				*ppSVar20 = pSVar13;
				func_0x026009b8(ppSVar20);
				bVar2 = Wardraft_Network_FusionSession.get_LimitPassed(this._m_5__2);
				if (!bVar2) {
					pWVar23 = this._m_5__2;
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Network_ConnectReady.WaitAsync();
					pSVar10 = Wardraft_Network_FusionSession.InTime(pWVar23,pSVar9);
					SStack_68.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(pSVar10, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
					bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_68,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
					if (!bVar2) {
						this.__1__state = 0;
						(this.__u__1).m_task = SStack_68.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_TypeInfo. _2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<ReadLobby>d__349>( &this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<ReadLobby>d__349>__);
						return;
					}
					goto LAB_02768ba0;
				}
				pSVar13 = System_String.Concat("[Network] ",this.why,": skipped, the session change is past its time limit.");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning(pSVar13);
				this.__7__wrap6 = 0x0;
				func_0x026009b8(&this.__7__wrap6,0);
			}
			this.__7__wrap5 = 1;
			this._gone_5__12 = true;
			pFVar24 = this._lobby_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pFVar24,null);
			if (bVar2) {
				if (uVar26 == 3) goto LAB_02769410;
				pWVar23 = this._m_5__2;
				pSVar9 = Fusion_NetworkRunner.Shutdown(this._lobby_5__4,true,0,false);
				pSVar10 = Wardraft_Network_FusionSession.InTime(pWVar23,pSVar9);
				SStack_68.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(pSVar10, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_68,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
				if (!bVar2) {
					this.__1__state = 3;
					(this.__u__1).m_task = SStack_68.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_TypeInfo._2) .cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<ReadLobby>d__349>( &this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<ReadLobby>d__349>__);
					return;
				}
				goto LAB_02769424;
			}
		}
		else {
			if (uVar26 != 3) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
					method = extraout_x1_00;
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				}
				ppWVar15 = &this._m_5__2;
				*ppWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
				func_0x026009b8(ppWVar15);
				pWVar23 = *ppWVar15;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar23,null);
				if (!bVar2) {
					bVar2 = System_String.IsNullOrEmpty((*ppWVar15).AppId);
					if (!bVar2) {
						pFVar24 = (*ppWVar15)._Runner_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pFVar24,null);
						if (bVar2) {
							pFVar24 = (*ppWVar15)._Runner_k__BackingField;
							bVar2 = Fusion_NetworkRunner.get_IsRunning(pFVar24);
							if (bVar2) {
								pFVar24 = (*ppWVar15)._Runner_k__BackingField;
								bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(pFVar24);
								if (bVar2) {
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (Wardraft_CargoPlane_Destinations.ForceOffline == false)
									{
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = Wardraft_Network_FusionSession.FallbackMayGoOnline();
										if (bVar2) {
											if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar3 = UnityEngine_Application.get_internetReachability();
											if (iVar3 != 0) goto LAB_02768a2c;
										}
										goto LAB_02768994;
									}
								}
							}
						}
		LAB_02768a2c:
						this._go_5__3 = 0x0;
						func_0x026009b8(&this._go_5__3,0);
						this._lobby_5__4 = 0x0;
						func_0x026009b8(&this._lobby_5__4,0);
						this.__7__wrap4 = 0x0;
						func_0x026009b8(&this.__7__wrap4,0);
						this.__7__wrap5 = 0;
						goto LAB_02768a60;
					}
				}
		LAB_02768994:
				pSVar16 = 0x0;
				goto LAB_0276955c;
			}
		LAB_02769410:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_02769424:
			abStack_7c[0] = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_68,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
			this._gone_5__12 = abStack_7c[0];
		}
		if (this._gone_5__12 != false) {
			pUVar21 = this._go_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar21,null);
			if (bVar2) {
				pUVar21 = this._go_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar21);
			}
		}
		ppIVar22 = &this.__7__wrap4;
		source = *ppIVar22;
		if (source != null) {
			bVar1 = (System_Exception_TypeInfo._2).naturalAligment;
			if ((bVar1 <= (source.klass._2).naturalAligment) && ((source.klass._2).typeHierarchy[(ulong)bVar1 - 1] == System_Exception_TypeInfo)) {
				__this_02 = System_Runtime_ExceptionServices_ExceptionDispatchInfo.Capture(source);
				if (__this_02 != null) {
					System_Runtime_ExceptionServices_ExceptionDispatchInfo.Throw(__this_02);
				}
				ThrowNullReferenceException();
			}
			uVar11 = func_0x02600a20(&Method_Wardraft_Network_FusionSession_<ReadLobby>d__349_MoveNext__);
			FUN_02600b5c(source,uVar11);
		}
		if (this.__7__wrap5 == 1) {
			pSVar16 = this.__7__wrap6;
		}
		else {
			*ppIVar22 = 0x0;
			func_0x026009b8(ppIVar22,0);
			this.__7__wrap6 = 0x0;
			func_0x026009b8(&this.__7__wrap6,0);
			this._m_5__2 = 0x0;
			func_0x026009b8(&this._m_5__2,0);
			this._go_5__3 = 0x0;
			func_0x026009b8(&this._go_5__3,0);
			this._lobby_5__4 = 0x0;
			func_0x026009b8(&this._lobby_5__4,0);
			pSVar16 = 0x0;
		}
		LAB_0276955c:
		this.__1__state = -2;
		this._m_5__2 = 0x0;
		func_0x026009b8(&this._m_5__2,0);
		this._go_5__3 = 0x0;
		func_0x026009b8(&this._go_5__3,0);
		this._lobby_5__4 = 0x0;
		func_0x026009b8(&this._lobby_5__4,0);
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_TypeInfo._2). cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.SetResult( &this.__t__builder,pSVar16,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_List_SessionInfo___o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_TypeInfo._2). cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<Reconnect>d__184 : IAsyncStateMachine // TypeDefIndex: 425
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public FusionSession <>4__this; // 0x20
	private bool <inMatch>5__2; // 0x28
	private TaskAwaiter <>u__1; // 0x30
	private TaskAwaiter<PubInfo> <>u__2; // 0x38

	// Methods

	private void MoveNext()
	{
		System_String_o **ppSVar1;
		byte bVar2;
		undefined4 uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		System_String_o *pSVar7;
		System_Threading_Tasks_Task_o *pSVar8;
		System_Object_array *args;
		Il2CppObject *pIVar9;
		long lVar10;
		System_Threading_Tasks_Task_PubInfo__o *__this_00;
		System_Collections_IEnumerator_o *pSVar11;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		byte bVar13;
		uint uVar14;
		System_Single_array *pSVar15;
		Wardraft_Network_FusionSession_o *__this_01;
		Wardraft_Network_FusionSession_o *pWVar16;
		double dVar17;
		float fVar18;
		double dVar19;
		Wardraft_CargoPlane_PubInfo_o WStack_b8;
		undefined4 uStack_84;
		System_Runtime_CompilerServices_TaskAwaiter_PubInfo__o SStack_80;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_78;

		SStack_80.m_task = 0x0;
		SStack_78.m_task = 0x0;
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_0276a35c:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
			pSVar8 = Wardraft_Network_FusionSession.StartDestination(__this_01,0);
			SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
			bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
			if (!bVar4) {
				this.__1__state = 1;
				(this.__u__1).m_task = SStack_78.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>__);
				return;
			}
			break;
		case 1:
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			break;
		case 2:
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_0276a41c:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
			goto LAB_0276a4bc;
		case 3:
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			do {
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
				if (__this_01.reconnectSession == null) goto LAB_0276afa4;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar16,__this_01);
				if (bVar4) goto LAB_0276afa4;
				if (0.0 <= __this_01.pausedAt) {
					__this_01.reconnectAttempt = __this_01.reconnectAttempt + -1;
					if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = System_Threading_Tasks_Task.Delay(500);
					SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
					bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
					if (!bVar4) {
						this.__1__state = 4;
						(this.__u__1).m_task = SStack_78.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>__);
						return;
					}
		code_r0x0276aae4:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
				}
				else {
					args = func_0x02600adc(object___TypeInfo,4);
					WStack_b8._0_4_ = __this_01.reconnectAttempt;
					pIVar9 = func_0x02600b74(int_TypeInfo,&WStack_b8);
					if ((pIVar9 != null) && (lVar10 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar10 == 0))
					{
						uVar12 = func_0x02600cac();
						FUN_02600b5c(uVar12,0);
					}
					args[0] = pIVar9;
					func_0x026009b8(args.m_Items,pIVar9);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar15 = Wardraft_Network_FusionSession.ReconnectDelays;
					uStack_84 = (undefined4)pSVar15.Length;
					pIVar9 = func_0x02600b74(int_TypeInfo,&uStack_84);
					if ((pIVar9 != null) && (lVar10 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar10 == 0))
					{
						uVar12 = func_0x02600cac();
						FUN_02600b5c(uVar12,0);
					}
					args[1] = pIVar9;
					func_0x026009b8(args.m_Items + 1,pIVar9);
					pSVar7 = __this_01.reconnectSession;
					if ((pSVar7 != null) && (lVar10 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar10 == 0))
					{
						uVar12 = func_0x02600cac();
						FUN_02600b5c(uVar12,0);
					}
					args[2] = pSVar7;
					func_0x026009b8(args.m_Items + 2,pSVar7);
					pSVar7 = __this_01._LastDisconnectReason_k__BackingField;
					if ((pSVar7 != null) && (lVar10 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar10 == 0))
					{
						uVar12 = func_0x02600cac();
						FUN_02600b5c(uVar12,0);
					}
					args[3] = pSVar7;
					func_0x026009b8(args.m_Items + 3,pSVar7);
					pSVar7 = System_String.Format("[Network] Reconnect try {0}/{1}: rejoining session '{2}' (last disconnect: {3}).",args);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log(pSVar7);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
					bVar4 = Wardraft_CargoPlane_Destinations.IsMatch(iVar6);
					this._inMatch_5__2 = bVar4;
					if (bVar4) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
						if (iVar6 == 2) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = Wardraft_CargoPlane_Destinations.get_RejoinOfferValid();
						}
						else {
							bVar4 = false;
						}
						if (((this._inMatch_5__2 != false) && (bVar4 == false)) && (__this_01.reconnectPrivate == false)) {
							pSVar7 = __this_01.reconnectSession;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_00 = Wardraft_Network_FusionSession.ProbePub(pSVar7,null);
							SStack_80.m_task =  System_Threading_Tasks_Task<PubInfo>.GetAwaiter(__this_00,  Method_System_Threading_Tasks_Task<PubInfo>_GetAwaiter__);
							bVar4 = System_Runtime_CompilerServices_TaskAwaiter<PubInfo>.get_IsCompleted(&SStack_80,  Method_System_Runtime_CompilerServices_TaskAwaiter<PubInfo>_get_IsCompleted__);
							if (!bVar4) {
								this.__1__state = 5;
								(this.__u__2).m_task = SStack_80.m_task;
								func_0x026009b8(&this.__u__2,0);
								if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2). cctor_finished == 0) {
									func_0x02600b6c();
								}
								System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<PubInfo>,_FusionSession_<Reconnect>d__184>(&this.__t__builder,&SStack_80,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<PubInfo>,_FusionSession_<Reconnect>d__184>__);
								return;
							}
		code_r0x0276ab60:
							System_Runtime_CompilerServices_TaskAwaiter<PubInfo>.GetResult(&WStack_b8,&SStack_80,  Method_System_Runtime_CompilerServices_TaskAwaiter<PubInfo>_GetResult__);
							bVar4 = WStack_b8.open;
							uVar3 = WStack_b8._0_4_;
							if (__this_01.reconnectSession == null) goto LAB_0276afa4;
							bVar2 = WStack_b8.status;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar5 = UnityEngine_Object.op_Inequality(pWVar16,__this_01);
							if (bVar5) goto LAB_0276afa4;
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
							if (iVar6 == 2) {
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = Wardraft_CargoPlane_Destinations.get_RejoinOfferValid();
								if ((uVar3 & 0xff) != 4 || !bVar5) goto LAB_0276ac4c;
								bVar13 = bVar4 & 1;
							}
							else {
		LAB_0276ac4c:
								bVar13 = 0;
							}
							if (((uVar3 & 0xff) - 2 < 3) && (bVar13 == 0)) {
								__this_01.reconnectSession = 0x0;
								func_0x026009b8(&__this_01.reconnectSession,0);
								__this_01.reconnectAttempt = 0;
								WStack_b8._0_4_ = CONCAT31(WStack_b8._1_3_,bVar2);
								pIVar9 =  func_0x02600b74(Wardraft_CargoPlane_PubStatus_TypeInfo,&WStack_b8);
								pSVar7 = System_String.Format("the pub is {0}",pIVar9);
								Wardraft_Network_FusionSession.ReconnectToPlane(__this_01,pSVar7);
								goto LAB_0276afa4;
							}
						}
					}
					__this_01.lastStartFailure = 0;
					pSVar8 = Wardraft_Network_FusionSession.StartSession(__this_01,2,0x0,__this_01.reconnectSession, this._inMatch_5__2 == false);
					SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
					bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
					if (!bVar4) {
						this.__1__state = 6;
						(this.__u__1).m_task = SStack_78.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>__);
						return;
					}
		code_r0x0276aca8:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
					if (this._inMatch_5__2 == false) {
					}
					else {
						if ((__this_01._State_k__BackingField != 4) && ((__this_01.lastStartFailure == 10 || (__this_01.lastStartFailure == 6)))) {
							__this_01.reconnectSession = 0x0;
							func_0x026009b8(&__this_01.reconnectSession,0);
							__this_01.reconnectAttempt = 0;
							ppSVar1 = &"full";
							if (__this_01.lastStartFailure != 10) {
								ppSVar1 = &"gone";
							}
							pSVar7 = System_String.Concat("the match is ",*ppSVar1);
							Wardraft_Network_FusionSession.ReconnectToPlane(__this_01,pSVar7);
							goto LAB_0276afa4;
						}
					}
					if (__this_01._State_k__BackingField == 4) {
						pSVar7 = Wardraft_Network_FusionSession.get_SessionName(__this_01);
						WStack_b8._0_4_ = Wardraft_Network_FusionSession.get_LocalActor(__this_01);
						pIVar9 = func_0x02600b74(int_TypeInfo,&WStack_b8);
						pSVar7 = System_String.Format("[Network] Reconnect: back in session '{0}' as actor {1} (after: {2}).",pSVar7,pIVar9, __this_01._LastDisconnectReason_k__BackingField);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log(pSVar7);
						if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Loading_NetNotice.Hide();
						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Loading_LoadingScreen.Complete();
						__this_01.reconnectSession = 0x0;
						func_0x026009b8(&__this_01.reconnectSession,0);
						__this_01.reconnectAttempt = 0;
						if ((Wardraft_Player_ReconnectRestore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Player_ReconnectRestore.RestoreWhenReady();
						UnityEngine_MonoBehaviour.StartCoroutine(__this_01,pSVar11);
						goto LAB_0276afa4;
					}
				}
		LAB_0276a5e8:
				if (__this_01.reconnectSession == null) goto LAB_0276afa4;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar16,__this_01);
				if (!bVar4) goto LAB_0276afa4;
				iVar6 = __this_01.reconnectAttempt;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
				}
				pSVar15 = Wardraft_Network_FusionSession.ReconnectDelays;
				if ((int)pSVar15.Length <= iVar6) {
					pSVar7 = __this_01.reconnectSession;
					WStack_b8._0_4_ = __this_01.reconnectAttempt;
					pIVar9 = func_0x02600b74(int_TypeInfo,&WStack_b8);
					pSVar7 = System_String.Format("[Network] Reconnect: session '{0}' not reachable after {1} tries: joining any session.",pSVar7,pIVar9);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar7);
					__this_01.reconnectSession = 0x0;
					func_0x026009b8(&__this_01.reconnectSession,0);
					__this_01.reconnectAttempt = 0;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
					bVar4 = Wardraft_CargoPlane_Destinations.IsMatch(iVar6);
					if (bVar4) {
						Wardraft_Network_FusionSession.ReconnectToPlane(__this_01,"the match could not be rejoined");
						goto LAB_0276afa4;
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_CargoPlane_Destinations.get_InPlane();
					if (!bVar4) {
						pSVar8 = Wardraft_Network_FusionSession.StartSession(__this_01,2,0x0,0x0,true);
						SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
						bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
						if (!bVar4) {
							this.__1__state = 2;
							(this.__u__1).m_task = SStack_78.m_task;
							func_0x026009b8(&this.__u__1,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>__);
							return;
						}
						goto LAB_0276a41c;
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Destinations.set_Current(0);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_Network_FusionSession.UnloadMapScenes();
					SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
					bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
					if (!bVar4) {
						this.__1__state = 0;
						(this.__u__1).m_task = SStack_78.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>__);
						return;
					}
					goto LAB_0276a35c;
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
					uVar14 = __this_01.reconnectAttempt;
					pSVar15 = Wardraft_Network_FusionSession.ReconnectDelays;
					__this_01.reconnectAttempt = uVar14 + 1;
				}
				else {
					uVar14 = __this_01.reconnectAttempt;
					__this_01.reconnectAttempt = uVar14 + 1;
				}
				fVar18 = pSVar15[(int)uVar14];
				pSVar7 = Wardraft_Network_FusionSession.ReconnectLine();
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_LoadingScreen.Begin(pSVar7);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar18 = fVar18 * 1000.0;
				dVar19 = (double)fVar18;
				dVar17 = (double)func_0x05699b50(dVar19,&WStack_b8);
				if (0.0 <= fVar18) {
					if (dVar17 == 0.5) {
						dVar17 = 1.0;
						goto LAB_0276a7a0;
					}
					dVar19 = (double)(long)(dVar19 + 0.5);
				}
				else if (dVar17 == -0.5) {
					dVar17 = -1.0;
		LAB_0276a7a0:
					dVar19 = (double)CONCAT44(WStack_b8._4_4_,WStack_b8._0_4_);
					if (((long)dVar19 & 1U) != 0) {
						dVar19 = dVar19 + dVar17;
					}
				}
				else {
					dVar19 = (double)(long)(dVar19 + -0.5);
				}
				iVar6 = -0x80000000;
				if (dVar19 != INFINITY) {
					iVar6 = (int)dVar19;
				}
				if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = System_Threading_Tasks_Task.Delay(iVar6);
				SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
				bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
				if (!bVar4) {
					this.__1__state = 3;
					(this.__u__1).m_task = SStack_78.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<Reconnect>d__184>__);
					return;
				}
			} while( true );
		case 4:
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x0276aae4;
		case 5:
			SStack_80.m_task = (this.__u__2).m_task;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x0276ab60;
		case 6:
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x0276aca8;
		default:
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			}
			pSVar7 = Wardraft_Network_FusionSession.ReconnectLine();
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_LoadingScreen.Begin(pSVar7);
			Wardraft_Loading_LoadingScreen.AddHold(Wardraft_Network_FusionSession.ReconnectHold);
			goto LAB_0276a5e8;
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
		LAB_0276a4bc:
		if (__this_01._State_k__BackingField == 4) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar16,__this_01);
			if (bVar4) {
				if ((Wardraft_Player_ReconnectRestore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar11 = Wardraft_Player_ReconnectRestore.RestoreWhenReady();
				UnityEngine_MonoBehaviour.StartCoroutine(__this_01,pSVar11);
			}
		}
		LAB_0276afa4:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<StartDestination>d__91 : IAsyncStateMachine // TypeDefIndex: 426
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public Destination dest; // 0x20
	public FusionSession <>4__this; // 0x28
	private TaskAwaiter <>u__1; // 0x30

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_String_o *privateRoom;
		System_Threading_Tasks_Task_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Network_FusionSession_o *__this_00;
		int d;
		Wardraft_Network_FusionSession_o *x;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_38;

		SStack_38.m_task = 0x0;
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_0276b5f4:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
			goto LAB_0276b814;
		case 1:
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			break;
		case 2:
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276b618;
		case 3:
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276b6c4;
		default:
			d = this.dest;
			if (d == 0) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
					method = extraout_x1_00;
				}
				if (Wardraft_CargoPlane_Destinations.ForceOffline != false) {
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo,method);
					}
					UnityEngine_Debug.Log("[Network] Your plane: OFFLINE on purpose (AFK in the plane: no connection kept).");
					pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,1,0x0,0x0,true);
					SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
					bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
					if (!bVar1) {
						this.__1__state = 0;
						(this.__u__1).m_task = SStack_38.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>__);
						return;
					}
					goto LAB_0276b5f4;
				}
				d = this.dest;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			privateRoom = Wardraft_CargoPlane_Destinations.SessionNameOf(d);
			bVar1 = Wardraft_CargoPlane_Destinations.MayCreate(this.dest);
			pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,2,privateRoom,0x0,bVar1);
			SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
			if (!bVar1) {
				this.__1__state = 1;
				(this.__u__1).m_task = SStack_38.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
		if ((__this_00._State_k__BackingField != 4) && (this.dest == 0)) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,__this_00);
			if (!bVar1) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Network] Your plane: online not reachable, starting it OFFLINE (Fusion Single Player).");
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.NetFallbackOffline = true;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Network_FusionSession.UnloadMapScenes();
				SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
				if (!bVar1) {
					this.__1__state = 2;
					(this.__u__1).m_task = SStack_38.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>__);
					return;
				}
		LAB_0276b618:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
				pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,1,0x0,0x0,true);
				SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
				if (!bVar1) {
					this.__1__state = 3;
					(this.__u__1).m_task = SStack_38.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartDestination>d__91>__);
					return;
				}
		LAB_0276b6c4:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
			}
		}
		LAB_0276b814:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<StartMatchSession>d__299 : IAsyncStateMachine // TypeDefIndex: 427
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public FusionSession <>4__this; // 0x20
	public string name; // 0x28
	public bool mayCreate; // 0x30
	public bool isMerge; // 0x31
	private int <timeouts>5__2; // 0x34
	private TaskAwaiter <>u__1; // 0x38

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Threading_Tasks_Task_o *__this_00;
		Il2CppObject *arg1;
		MethodInfo *extraout_x1;
		Wardraft_Network_FusionSession_StaticFields *pWVar2;
		Wardraft_Network_FusionSession_o *__this_01;
		System_String_o *pSVar3;
		float fStack_34;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_28;

		SStack_28.m_task = 0x0;
		__this_01 = this.__4__this;
		if (this.__1__state == 0) {
			SStack_28.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			}
			this._timeouts_5__2 = Wardraft_Network_FusionSession.StartTimeouts;
			__this_00 = Wardraft_Network_FusionSession.StartSession(__this_01,2,this.name,0x0,this.mayCreate);
			SStack_28 = System_Threading_Tasks_Task.GetAwaiter(__this_00);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_28);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_28.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartMatchSession>d__299>(&this.__t__builder,&SStack_28,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartMatchSession>d__299>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_28);
		if (this.isMerge != false) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
			if (pWVar2.StartTimeouts != this._timeouts_5__2) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
				}
				fStack_34 = pWVar2.StartLimitSeconds;
				pWVar2.MergeTimeouts = pWVar2.MergeTimeouts + 1;
				pSVar3 = this.name;
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_34);
				pSVar3 = System_String.Format("join of '{0}' not done within the switch's {1:F0} s limit: given up",pSVar3,arg1);
				Wardraft_Network_FusionSession.MergeNote(__this_01,pSVar3);
			}
		}
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<StartSession>d__191 : IAsyncStateMachine // TypeDefIndex: 428
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public FusionSession <>4__this; // 0x20
	public GameMode mode; // 0x28
	public string privateRoom; // 0x30
	public string rejoinSession; // 0x38
	public bool mayCreate; // 0x40
	private int <change>5__2; // 0x44
	private TaskAwaiter <>u__1; // 0x48

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		int iVar2;
		System_Threading_Tasks_Task_o *__this_00;
		Wardraft_Network_FusionSession_o *__this_01;
		int iVar3;
		undefined1 auVar4 [16];
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_38;

		auVar4._8_8_ = method;
		auVar4._0_8_ = this;
		SStack_38.m_task = 0x0;
		iVar3 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar3 == 0) {
			SStack_38.m_task = (this.__u__1).m_task;
			iVar3 = -1;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			if (__this_01 == null) {
				ThrowNullReferenceException(auVar4._0_8_,auVar4._8_8_);
			}
			iVar2 = Wardraft_Network_FusionSession.OpenChange(__this_01,false);
			this._change_5__2 = iVar2;
			__this_00 = Wardraft_Network_FusionSession.StartSessionLimited(__this_01,this.mode,this.privateRoom,this.rejoinSession, this.mayCreate);
			SStack_38 = System_Threading_Tasks_Task.GetAwaiter(__this_00);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_38.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartSession>d__191>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartSession>d__191>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
		if (iVar3 < 0) {
			Wardraft_Network_FusionSession.CloseChange(__this_01,this._change_5__2);
		}
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<StartSessionInner>d__193 : IAsyncStateMachine // TypeDefIndex: 429
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public FusionSession <>4__this; // 0x20
	public string rejoinSession; // 0x28
	public GameMode mode; // 0x30
	public bool mayCreate; // 0x34
	public string privateRoom; // 0x38
	private NetworkRunner <runner>5__2; // 0x40
	private bool <inTime>5__3; // 0x48
	private TaskAwaiter <>u__1; // 0x50
	private Task<StartGameResult> <startTask>5__4; // 0x58
	private TaskAwaiter<bool> <>u__2; // 0x60
	private TaskAwaiter<StartGameResult> <>u__3; // 0x68

	// Methods

	private void MoveNext()
	{
		System_String_o **ppSVar1;
		long lVar2;
		MethodInfo *pMVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		bool bVar6;
		int iVar7;
		int index;
		Fusion_SceneRef_o sceneRef;
		System_Threading_Tasks_Task_o *__this_00;
		UnityEngine_Object_o *target;
		Fusion_NetworkRunner_o *pFVar8;
		Fusion_INetworkRunnerCallbacks_array *callbacks;
		long lVar9;
		Fusion_Photon_Realtime_PhotonAppSettings_o *pFVar10;
		Fusion_Photon_Realtime_FusionAppSettings_o *pFVar11;
		System_String_o *pSVar12;
		System_Collections_Generic_Dictionary_string__SessionProperty__o *pSVar13;
		Il2CppObject *pIVar14;
		System_Func_string__o **ppSVar15;
		Il2CppObject *arg2;
		Fusion_StartGameResult_o *__this_01;
		System_Threading_Tasks_Task_StartGameResult__o *pSVar16;
		System_Threading_Tasks_Task_bool__o *__this_02;
		undefined8 uVar17;
		MethodInfo_3756E88 *method_00;
		char cVar18;
		System_Action_o *pSVar19;
		System_Action_NetworkRunner__o *pSVar20;
		Wardraft_Network_FusionSession_o *__this_03;
		System_Func_string__o *__this_04;
		System_Threading_Tasks_Task_StartGameResult__o **ppSVar21;
		Fusion_NetworkRunner_o **ppFVar22;
		Wardraft_Network_FusionSession___c_o *object;
		Fusion_NetworkRunner_o *pFVar23;
		int iVar24;
		float fVar25;
		Fusion_NetworkSceneInfo_o value;
		undefined4 uStack_964;
		System_Runtime_CompilerServices_TaskAwaiter_object__o SStack_960;
		System_Runtime_CompilerServices_TaskAwaiter_bool__o SStack_958;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_950;
		Fusion_StartGameArgs_o FStack_948;
		undefined1 auStack_770 [16];
		int iStack_760;
		Fusion_NetworkSceneInfo_o aFStack_598 [16];
		int aiStack_4d8 [22];
		Il2CppObject *pIStack_480;
		Il2CppObject *apIStack_478 [4];
		System_Nullable_int__o SStack_458;
		Photon_Realtime_AuthenticationValues_o *pPStack_340;
		Fusion_Photon_Realtime_FusionAppSettings_o *apFStack_338 [7];
		undefined1 auStack_300 [8];
		System_String_o *pSStack_2f8;
		System_Func_string__o *apSStack_2f0 [15];
		undefined1 auStack_278 [240];
		System_Collections_Generic_Dictionary_string__SessionProperty__o *pSStack_188;
		System_Nullable_bool__o SStack_180;
		System_Nullable_bool__o SStack_17e;
		System_Nullable_bool__o SStack_17c;
		System_Nullable_bool__o SStack_150;
		undefined4 uStack_128;
		long lStack_68;

		lVar2 = tpidr_el0;
		lStack_68 = *(long *)(lVar2 + 0x28);
		func_0x05699bf0(auStack_300,0,0x1d8);
		SStack_950.m_task = 0x0;
		func_0x05699bf0(aiStack_4d8,0,0x1d8);
		func_0x05699bf0(aFStack_598,0,0xc0);
		SStack_960.m_task = 0x0;
		SStack_958.m_task = 0x0;
		iVar24 = this.__1__state;
		__this_03 = this.__4__this;
		if (iVar24 == 0) {
			SStack_950.m_task = (this.__u__1).m_task;
			iVar24 = -1;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_0276c6bc:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_950);
			__this_03.userLeaving = false;
			__this_03.starting = true;
			__this_03._State_k__BackingField = 1;
			__this_03.knownSession = "";
			func_0x026009b8(&__this_03.knownSession);
			__this_03.knownRunner = 0x0;
			func_0x026009b8(&__this_03.knownRunner,0);
			Wardraft_Network_FusionSession.ReportSessionName(__this_03);
			System_Collections_Generic_Dictionary<PlayerRef,_int>.Clear(__this_03.actors,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_Clear__);
			System_Collections_Generic_HashSet<int>.Clear(__this_03.leftActors, Method_System_Collections_Generic_HashSet<int>_Clear__);
			Wardraft_Network_FusionSession.InvalidateActivePlayers(__this_03);
			pSVar4 = "[Fusion Runner]";
			pSVar12 = "[Fusion Runner offline]";
			iVar7 = this.mode;
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			if (iVar7 != 1) {
				pSVar12 = pSVar4;
			}
			UnityEngine_GameObject.ctor(target,pSVar12);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			pFVar8 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<NetworkRunner>__);
			ppFVar22 = &this._runner_5__2;
			*ppFVar22 = pFVar8;
			func_0x026009b8(ppFVar22);
			Fusion_NetworkRunner.set_ProvideInput(*ppFVar22,false);
			pFVar8 = *ppFVar22;
			callbacks =  func_0x02600adc(Fusion_INetworkRunnerCallbacks___TypeInfo,1);
			lVar9 = func_0x02600b70(__this_03,(((callbacks.obj).klass)._1).element_class);
			if (lVar9 == 0) {
				uVar17 = func_0x02600cac();
				FUN_02600b5c(uVar17,0);
			}
			callbacks[0] = __this_03;
			func_0x026009b8(callbacks.m_Items,__this_03);
			Fusion_NetworkRunner.AddCallbacks(pFVar8,callbacks);
			__this_03._Runner_k__BackingField = *ppFVar22;
			func_0x026009b8();
			Wardraft_Network_FusionSession.AddVoice(__this_03,target);
			pFVar10 = Fusion_Photon_Realtime_PhotonAppSettings.get_Global();
			pFVar11 = Fusion_Photon_Realtime_FusionAppSettings.GetCopy(*(Fusion_Photon_Realtime_FusionAppSettings_o **)(pFVar10 + 0x20));
			pFVar11.AppIdFusion = __this_03.AppId;
			func_0x026009b8();
			pFVar11.AppIdVoice = __this_03.VoiceAppId;
			func_0x026009b8();
			pFVar11.FixedRegion = __this_03.Region;
			func_0x026009b8();
			pSVar12 = Wardraft_Network_FusionSession.get_GameVersion(__this_03);
			pFVar11.AppVersion = pSVar12;
			func_0x026009b8();
			func_0x05699bf0(aiStack_4d8,0,0x1d8);
			aiStack_4d8[0] = this.mode;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = Wardraft_CargoPlane_Destinations.get_Current();
			iVar7 = Wardraft_CargoPlane_Destinations.CapacityOf(iVar7,__this_03.DefaultRoomLimit);
			auStack_770[0] = false;
			auStack_770._1_3_ = 0;
			auStack_770._4_4_ = 0;
			System_Nullable<int>.ctor(auStack_770,iVar7, Method_System_Nullable<int>__ctor__);
			SStack_458.hasValue = (bool)auStack_770[0];
			SStack_458._1_3_ = auStack_770._1_3_;
			SStack_458.value = auStack_770._4_4_;
			apFStack_338[0] = pFVar11;
			func_0x026009b8(apFStack_338,pFVar11);
			apIStack_478[0] = UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<NetworkSceneManagerDefault>__);
			func_0x026009b8(apIStack_478);
			pIStack_480 = UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<NetworkObjectProviderDefault>__);
			func_0x026009b8(&pIStack_480);
			if (this.mode == 2) {
				pSVar12 = __this_03.AppId;
				if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pPStack_340 = Wardraft_Network_PhotonAuth.For(pSVar12,"FUSION_AUTH session");
			}
			else {
				pPStack_340 = 0x0;
			}
			func_0x026009b8(&pPStack_340);
			func_0x05699ae0(auStack_300,aiStack_4d8,0x1d8);
			if (this.mode == 2) {
				bVar6 = System_String.IsNullOrEmpty(this.rejoinSession);
				if (bVar6) {
					bVar6 = System_String.IsNullOrEmpty(this.privateRoom);
					if (bVar6) {
						pSVar13 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_SessionProperty>_TypeInfo);
						System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar13,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>__ctor__);
						pSVar12 = Wardraft_Network_FusionSession.get_CurrentQueue(__this_03);
						pIVar14 = Fusion_SessionProperty.op_Implicit(pSVar12);
						System_Collections_Generic_Dictionary<object,_object>.Add(pSVar13, "queue",pIVar14,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar12 = UnityEngine_Application.get_version();
						pIVar14 = Fusion_SessionProperty.op_Implicit(pSVar12);
						System_Collections_Generic_Dictionary<object,_object>.Add(pSVar13, "version",pIVar14,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
						pSStack_188 = pSVar13;
						func_0x026009b8(&pSStack_188,pSVar13);
						auStack_770._0_8_ = auStack_770._0_8_ & 0xffffffffffff0000;
						System_Nullable<ByteEnum>.ctor(auStack_770,2, Method_System_Nullable<MatchmakingMode>__ctor__);
						uVar17 = auStack_770._0_8_;
						SStack_17c.hasValue = (bool)auStack_770[0];
						SStack_17c.value = (bool)auStack_770[1];
						auStack_770._0_8_ = uVar17;
						if ((Wardraft_Network_FusionSession_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Network_FusionSession_<>c_TypeInfo);
						}
						__this_04 = Wardraft_Network_FusionSession_<>c.__9__193_0;
						if (__this_04 == null) {
							if ((Wardraft_Network_FusionSession_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Network_FusionSession_<>c_TypeInfo);
							}
							object = Wardraft_Network_FusionSession_<>c.__9;
							__this_04 = func_0x02600c80(System_Func<string>_TypeInfo);
							System_Func<object>.ctor(__this_04,object, (longlong) Method_Wardraft_Network_FusionSession_<>c_<StartSessionInner>b__193_0__, 0x0);
							ppSVar15 = &Wardraft_Network_FusionSession_<>c.__9__193_0;
							*ppSVar15 = __this_04;
							func_0x026009b8(ppSVar15,__this_04);
						}
						apSStack_2f0[0] = __this_04;
						func_0x026009b8(apSStack_2f0,__this_04);
						auStack_770._0_8_ = auStack_770._0_8_ & 0xffffffffffff0000;
						System_Nullable<bool>.ctor(auStack_770,true, Method_System_Nullable<bool>__ctor__);
						uVar17 = auStack_770._0_8_;
						uStack_128 = (uint)uStack_128._2_2_ << 0x10;
						SStack_17e.hasValue = (bool)auStack_770[0];
						SStack_17e.value = (bool)auStack_770[1];
						auStack_770._0_8_ = uVar17;
						System_Nullable<bool>.ctor(&uStack_128,true, Method_System_Nullable<bool>__ctor__);
						SStack_180 = uStack_128._0_2_;
						__this_03._State_k__BackingField = 3;
						pSVar12 = Wardraft_Network_FusionSession.get_CurrentQueue(__this_03);
						pSVar12 = System_String.Concat("Joining random with type ",pSVar12);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log(pSVar12);
					}
					else {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar7 = Wardraft_CargoPlane_Destinations.get_Current();
						bVar6 = Wardraft_CargoPlane_Destinations.IsMatch(iVar7);
						if (bVar6) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSStack_2f8 = this.privateRoom;
							bVar6 = Wardraft_CargoPlane_Destinations.MatchPrivate;
							func_0x026009b8(&pSStack_2f8);
							iVar7 = Wardraft_CargoPlane_Destinations.get_Current();
							pSStack_188 = Wardraft_Network_FusionSession.MatchProperties(__this_03,iVar7,true,0);
							func_0x026009b8(&pSStack_188);
							pSVar13 = pSStack_188;
							pIVar14 =  Fusion_SessionProperty.op_Implicit(bVar6 == false);
							if (pSVar13 == null)
							{
								ThrowNullReferenceException();
							}
							System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar13, "public",pIVar14,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_set_Item__);
							pSVar13 = pSStack_188;
							if (bVar6 == false) {
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar12 = Wardraft_Network_FusionSession.NewPubCode();
								pIVar14 =  Fusion_SessionProperty.op_Implicit(pSVar12);
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar13, "pc",pIVar14,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_set_Item__);
							}
							if (this.mayCreate == false) {
								auStack_770._0_8_ = auStack_770._0_8_ & 0xffffffffffff0000;
								System_Nullable<bool>.ctor(auStack_770,false, Method_System_Nullable<bool>__ctor__);
								uVar17 = auStack_770._0_8_;
								SStack_150.hasValue = (bool)auStack_770[0];
								SStack_150.value = (bool)auStack_770[1];
								auStack_770._0_8_ = uVar17;
							}
							uStack_128 = (uint)uStack_128._2_2_ << 0x10;
							System_Nullable<bool>.ctor(&uStack_128,bVar6 == false, Method_System_Nullable<bool>__ctor__);
							uStack_964 = (uint)uStack_964._2_2_ << 0x10;
							SStack_17e = uStack_128._0_2_;
							System_Nullable<bool>.ctor(&uStack_964,true, Method_System_Nullable<bool>__ctor__);
							SStack_180 = uStack_964._0_2_;
							__this_03._State_k__BackingField = 3;
							pSVar12 = this.privateRoom;
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar7 = Wardraft_CargoPlane_Destinations.get_Current();
							auStack_770._0_4_ = iVar7;
							pIVar14 =  func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,auStack_770);
							pSVar12 = System_String.Format("[Network] Joining public match '{0}' ({1}).",pSVar12,pIVar14);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log(pSVar12);
						}
						else {
							pSStack_2f8 = this.privateRoom;
							func_0x026009b8(&pSStack_2f8);
							auStack_770._0_8_ = auStack_770._0_8_ & 0xffffffffffff0000;
							System_Nullable<bool>.ctor(auStack_770,false, Method_System_Nullable<bool>__ctor__);
							uVar17 = auStack_770._0_8_;
							uStack_128 = (uint)uStack_128._2_2_ << 0x10;
							SStack_17e.hasValue = (bool)auStack_770[0];
							SStack_17e.value = (bool)auStack_770[1];
							auStack_770._0_8_ = uVar17;
							System_Nullable<bool>.ctor(&uStack_128,true, Method_System_Nullable<bool>__ctor__);
							SStack_180 = uStack_128._0_2_;
							if (this.mayCreate == false) {
								auStack_770._0_8_ = auStack_770._0_8_ & 0xffffffffffff0000;
								System_Nullable<bool>.ctor(auStack_770,false, Method_System_Nullable<bool>__ctor__);
								uVar17 = auStack_770._0_8_;
								SStack_150.hasValue = (bool)auStack_770[0];
								SStack_150.value = (bool)auStack_770[1];
								cVar18 = this.mayCreate;
								auStack_770._0_8_ = uVar17;
							}
							else {
								cVar18 = '\x01';
							}
							__this_03._State_k__BackingField = 3;
							ppSVar1 = &" (join only)";
							if (cVar18 != '\0') {
								ppSVar1 = &"";
							}
							pSVar12 = System_String.Concat("Joining a private room: ",this.privateRoom,*ppSVar1);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log(pSVar12);
						}
					}
				}
				else {
					pSVar13 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_SessionProperty>_TypeInfo);
					System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar13,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>__ctor__);
					pSVar12 = Wardraft_Network_FusionSession.get_CurrentQueue(__this_03);
					pIVar14 = Fusion_SessionProperty.op_Implicit(pSVar12);
					System_Collections_Generic_Dictionary<object,_object>.Add(pSVar13, "queue",pIVar14,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar12 = UnityEngine_Application.get_version();
					pIVar14 = Fusion_SessionProperty.op_Implicit(pSVar12);
					System_Collections_Generic_Dictionary<object,_object>.Add(pSVar13, "version",pIVar14,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
					pSStack_188 = pSVar13;
					func_0x026009b8(&pSStack_188,pSVar13);
					if (__this_03.reconnectPrivate != false) {
						pSStack_188 = 0x0;
						func_0x026009b8(&pSStack_188,0);
					}
					if (this.mayCreate == false) {
						auStack_770._0_8_ = auStack_770._0_8_ & 0xffffffffffff0000;
						System_Nullable<bool>.ctor(auStack_770,false, Method_System_Nullable<bool>__ctor__);
						uVar17 = auStack_770._0_8_;
						SStack_150.hasValue = (bool)auStack_770[0];
						SStack_150.value = (bool)auStack_770[1];
						auStack_770._0_8_ = uVar17;
					}
					pSStack_2f8 = this.rejoinSession;
					func_0x026009b8(&pSStack_2f8);
					auStack_770._0_8_ = auStack_770._0_8_ & 0xffffffffffff0000;
					System_Nullable<bool>.ctor(auStack_770,__this_03.reconnectPrivate == false, Method_System_Nullable<bool>__ctor__);
					uVar17 = auStack_770._0_8_;
					uStack_128 = (uint)uStack_128._2_2_ << 0x10;
					SStack_17e.hasValue = (bool)auStack_770[0];
					SStack_17e.value = (bool)auStack_770[1];
					auStack_770._0_8_ = uVar17;
					System_Nullable<bool>.ctor(&uStack_128,true, Method_System_Nullable<bool>__ctor__);
					SStack_180 = uStack_128._0_2_;
					__this_03._State_k__BackingField = 3;
					pSVar12 = System_String.Concat("[Network] Rejoining session '",this.rejoinSession,"'");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log(pSVar12);
				}
			}
			__this_03.requestedMap = false;
			Wardraft_Maps_MapState.Pending = false;
			iVar7 = Wardraft_Maps_StartMapSettings.Resolve();
			pSVar12 = Wardraft_Maps_StartMapSettings.ScenePathOf(iVar7);
			bVar6 = System_String.IsNullOrEmpty(pSVar12);
			if (bVar6) {
				auStack_770._0_4_ = iVar7;
				pIVar14 = func_0x02600b74(Wardraft_Maps_MapId_TypeInfo,auStack_770);
				pSVar12 = System_String.Format("[Network] Start map: {0} (core scene, nothing to load).",pIVar14);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar12);
			}
			else {
				index = UnityEngine_SceneManagement_SceneUtility.GetBuildIndexByScenePath(pSVar12);
				if (index < 0) {
					auStack_770._0_4_ = iVar7;
					pIVar14 = func_0x02600b74(Wardraft_Maps_MapId_TypeInfo,auStack_770);
					pSVar12 = System_String.Format("[Network] Start map {0}: '{1}' is not in the Build Settings. Staying on the arena.",pIVar14,pSVar12);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogError(pSVar12);
				}
				else {
					func_0x05699bf0(aFStack_598,0,0xc0);
					sceneRef = Fusion_SceneRef.FromIndex(index);
					method_00 = 0x0;
					Fusion_NetworkSceneInfo.AddSceneRef(aFStack_598,sceneRef,1,0,false);
					func_0x05699bf0(auStack_770,0,0xc4);
					pMVar3 = Method_System_Nullable<NetworkSceneInfo>__ctor__;
					func_0x05699ae0(&uStack_128,aFStack_598,0xc0);
					value._8_4_ = SUB84(pMVar3,0);
					value._0_8_ = &uStack_128;
					System_Nullable<NetworkSceneInfo>.ctor(auStack_770,value,method_00);
					func_0x05699ae0(auStack_278,auStack_770,0xc4);
					__this_03.requestedMap = true;
					fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
					__this_03.mapRequestedAt = fVar25;
					Wardraft_Maps_MapState.Pending = true;
					uStack_128 = iVar7;
					pIVar14 = func_0x02600b74(Wardraft_Maps_MapId_TypeInfo,&uStack_128);
					uStack_964 = index;
					arg2 = func_0x02600b74(int_TypeInfo,&uStack_964);
					pSVar12 = System_String.Format("[Network] Start map: {0} ({1}, build index {2}), loaded through Fusion.",pIVar14,pSVar12,arg2);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log(pSVar12);
				}
			}
			this._inTime_5__3 = true;
		LAB_0276d328:
			if (iVar24 == 1) {
				SStack_958.m_task = (this.__u__2).m_task;
				iVar24 = -1;
				(this.__u__2).m_task = 0x0;
				this.__1__state = -1;
		LAB_0276d364:
				bVar6 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_958,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
				this._inTime_5__3 = bVar6;
				if (bVar6) {
		LAB_0276d384:
					SStack_960.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(this._startTask_5__4,  Method_System_Threading_Tasks_Task<StartGameResult>_GetAwaiter__);
					bVar6 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_960,  Method_System_Runtime_CompilerServices_TaskAwaiter<StartGameResult>_get_IsCompleted__);
					if (!bVar6) {
						this.__1__state = 2;
						(this.__u__3).m_task = SStack_960.m_task;
						func_0x026009b8(&this.__u__3,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<StartSessionInner>d__193>(&this.__t__builder,&SStack_960,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<StartGameResult>,_FusionSession_<StartSessionInner>d__193>__);
						goto LAB_0276d8d0;
					}
					goto LAB_0276d3b8;
				}
		LAB_0276d434:
				__this_01 = 0x0;
			}
			else {
				if (iVar24 != 2) {
					pFVar8 = this._runner_5__2;
					func_0x05699ae0(auStack_770,auStack_300,0x1d8);
					func_0x05699ae0(&FStack_948,auStack_770,0x1d8);
					pSVar16 = Fusion_NetworkRunner.StartGame(pFVar8,&FStack_948);
					ppSVar21 = &this._startTask_5__4;
					*ppSVar21 = pSVar16;
					func_0x026009b8(ppSVar21);
					if (this.mode != 1) {
						__this_02 = Wardraft_Network_FusionSession.InTime(__this_03,*ppSVar21);
						SStack_958.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(__this_02,  Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
						bVar6 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_958,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
						if (!bVar6) {
							this.__1__state = 1;
							(this.__u__2).m_task = SStack_958.m_task;
							func_0x026009b8(&this.__u__2,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<StartSessionInner>d__193>(&this.__t__builder,&SStack_958,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<StartSessionInner>d__193>__);
							goto LAB_0276d8d0;
						}
						goto LAB_0276d364;
					}
					if (this._inTime_5__3 != false) goto LAB_0276d384;
					goto LAB_0276d434;
				}
				SStack_960.m_task = (this.__u__3).m_task;
				iVar24 = -1;
				(this.__u__3).m_task = 0x0;
				this.__1__state = -1;
		LAB_0276d3b8:
				__this_01 =  System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_960,  Method_System_Runtime_CompilerServices_TaskAwaiter<StartGameResult>_GetResult__);
			}
			this._startTask_5__4 = 0x0;
			func_0x026009b8(&this._startTask_5__4,0);
			if (iVar24 < 0) {
				__this_03.starting = false;
			}
			if (this._inTime_5__3 == false) {
				ppFVar22 = &__this_03._Runner_k__BackingField;
				pFVar8 = *ppFVar22;
				pFVar23 = this._runner_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pFVar8,pFVar23);
				if (bVar6) {
					*ppFVar22 = 0x0;
					func_0x026009b8(ppFVar22,0);
				}
				pFVar8 = this._runner_5__2;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_FusionSession.StopVoice(pFVar8);
				Fusion_NetworkRunner.Shutdown(this._runner_5__2,true,0,false);
				Wardraft_Network_FusionSession.StartTimedOut(__this_03,"The online session start");
			}
			else {
				bVar6 = Fusion_StartGameResult.get_Ok(__this_01);
				if (bVar6) {
					pFVar8 = this._runner_5__2;
					pFVar23 = __this_03._Runner_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pFVar8,pFVar23);
					if (!bVar6) {
						Wardraft_Network_FusionSession.HubSessionStarted(__this_03,this._runner_5__2);
						__this_03._State_k__BackingField = 4;
						Wardraft_Network_FusionSession.ResetMatchProperties(__this_03);
						Wardraft_Network_FusionSession.NoteMatchSession(__this_03,this._runner_5__2);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log("Joined a room");
						Wardraft_Network_FusionSession.LogJoined(__this_03);
						Wardraft_Network_FusionSession.NoteKnownSession(__this_03,this._runner_5__2);
						Wardraft_Network_FusionSession.ReportSessionName(__this_03);
						pSVar19 = __this_03.SessionStarted;
						if (pSVar19 != null) {
							(*(code *)pSVar19.invoke_impl)(pSVar19.method_code,pSVar19.method);
						}
						pSVar20 = __this_03.LocalJoined;
						if (pSVar20 != null) {
							(*(code *)pSVar20.invoke_impl) (pSVar20.method_code,this._runner_5__2,pSVar20.method);
						}
						Wardraft_Network_FusionSession.StartVoice(__this_03,this._runner_5__2);
					}
				}
				else {
					iStack_760 = __this_01._ShutdownReason_k__BackingField;
					__this_03._State_k__BackingField = 0;
					__this_03.lastStartFailure = iStack_760;
					auStack_770._0_8_ = Fusion_ShutdownReason_TypeInfo;
					auStack_770._8_8_ = 0xffffffffffffffff;
					pSVar12 = System_Enum.ToString(auStack_770);
					if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = Wardraft_Network_PhotonAuth.IsAuthRefusal(pSVar12);
					if (bVar6) {
						auStack_770._0_8_ = Fusion_ShutdownReason_TypeInfo;
						iStack_760 = __this_01._ShutdownReason_k__BackingField;
						auStack_770._8_8_ = 0xffffffffffffffff;
						pSVar12 = System_Enum.ToString(auStack_770);
						if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_PhotonAuth.NoteRefusal("FUSION_AUTH session",pSVar12);
					}
					pSVar5 = "online";
					pSVar12 = "offline";
					pSVar4 = "[Network] Could not start the {0} session: {1} {2}";
					iVar24 = this.mode;
					auStack_770._0_4_ = __this_01._ShutdownReason_k__BackingField;
					pIVar14 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,auStack_770);
					if (iVar24 != 1) {
						pSVar12 = pSVar5;
					}
					pSVar12 = System_String.Format(pSVar4,pSVar12,pIVar14, __this_01._ErrorMessage_k__BackingField);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar12);
					if (this.mode != 1) {
						auStack_770._0_8_ = Fusion_ShutdownReason_TypeInfo;
						iStack_760 = __this_01._ShutdownReason_k__BackingField;
						auStack_770._8_8_ = 0xffffffffffffffff;
						pSVar12 = System_Enum.ToString(auStack_770);
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_FusionSession.ShowStartFailure(pSVar12);
					}
				}
			}
		}
		else {
			if (iVar24 - 1U < 2) goto LAB_0276d328;
			if (__this_03.starting == false) {
				if (this.rejoinSession == null) {
					__this_03.reconnectSession = 0x0;
					func_0x026009b8(&__this_03.reconnectSession,0);
					__this_03.reconnectAttempt = 0;
					if (this.rejoinSession == null) {
						__this_03._SessionInstance_k__BackingField = __this_03._SessionInstance_k__BackingField + 1;
					}
				}
				__this_00 = Wardraft_Network_FusionSession.LeaveRunner(__this_03);
				SStack_950 = System_Threading_Tasks_Task.GetAwaiter(__this_00);
				bVar6 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_950);
				if (!bVar6) {
					this.__1__state = 0;
					(this.__u__1).m_task = SStack_950.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartSessionInner>d__193>(&this.__t__builder,&SStack_950,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartSessionInner>d__193>__);
					goto LAB_0276d8d0;
				}
				goto LAB_0276c6bc;
			}
		}
		this.__1__state = -2;
		this._runner_5__2 = 0x0;
		func_0x026009b8(&this._runner_5__2,0);
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		LAB_0276d8d0:
		if (*(long *)(lVar2 + 0x28) != lStack_68) {
			FUN_05699c00();
		}
		return;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<StartSessionLimited>d__192 : IAsyncStateMachine // TypeDefIndex: 430
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public GameMode mode; // 0x20
	public string privateRoom; // 0x28
	public string rejoinSession; // 0x30
	public FusionSession <>4__this; // 0x38
	public bool mayCreate; // 0x40
	private float <waitUntil>5__2; // 0x44
	private float <tokenWait>5__3; // 0x48
	private YieldAwaitable.YieldAwaiter <>u__1; // 0x4C
	private TaskAwaiter<bool> <>u__2; // 0x50
	private TaskAwaiter <>u__3; // 0x58

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_String_o *pSVar2;
		Il2CppObject *arg0;
		System_Threading_Tasks_Task_o *pSVar3;
		System_Threading_Tasks_Task_bool__o *__this_00;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar4;
		Wardraft_Network_FusionSession_o *__this_01;
		int iVar5;
		float fVar6;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_78;
		System_Runtime_CompilerServices_TaskAwaiter_bool__o SStack_70;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_68 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_58 [4];
		int iStack_54;

		aSStack_58[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_68[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		SStack_78.m_task = 0x0;
		SStack_70.m_task = 0x0;
		iVar5 = this.__1__state;
		__this_01 = this.__4__this;
		switch(iVar5) {
		case 0:
			aSStack_58[0] = this.__u__1;
			iVar5 = -1;
			this.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
			this.__1__state = -1;
			while( true ) {
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_58);
		LAB_0276e024:
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo);
				}
				if ((Wardraft_Backend_BackendBoot._Ready_k__BackingField != false) || (fVar6 = UnityEngine_Time.get_realtimeSinceStartup(), this._waitUntil_5__2 <= fVar6)) break;
				if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				aSStack_68[0] = System_Threading_Tasks_Task.Yield();
				aSStack_58[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_68);
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_58);
				if (!bVar1) {
					this.__1__state = 0;
					this.__u__1 = aSStack_58[0];
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<StartSessionLimited>d__192>(&this.__t__builder,aSStack_58,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<StartSessionLimited>d__192>__);
					return;
				}
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo);
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot._Banned_k__BackingField != false) && (this.mode != 1)) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Network] Account banned: offline only.");
				this.privateRoom = 0x0;
				this.mode = 1;
				func_0x026009b8(&this.privateRoom,0);
				this.rejoinSession = 0x0;
				func_0x026009b8(&this.rejoinSession,0);
			}
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Backend_OnlineGate.get_Allowed();
			if ((!bVar1) && (this.mode != 1)) {
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Backend_OnlineGate.get_LogText();
				pSVar2 = System_String.Concat("[Network] SESSION_JOIN refused by the online gate ('",pSVar2,"'): offline only.");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning(pSVar2);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.QuietSwitch == false) {
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Backend_OnlineGate.Has(1);
					if (!bVar1) {
						if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = Wardraft_Backend_OnlineGate.get_Waiting();
						if (!bVar1) {
							if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar2 = Wardraft_Backend_OnlineGate.get_Message();
							if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_NetNotice.Show(pSVar2,8.0);
						}
					}
				}
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Backend_OnlineGate.get_Waiting();
				if (bVar1) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iStack_54 = Wardraft_CargoPlane_Destinations.get_Current();
					arg0 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_54);
					pSVar2 = System_String.Format("[Network] SESSION_JOIN gate: still waiting for the entitlement check: {0} starts OFFLINE and goes online when the gate opens.",arg0);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log(pSVar2);
				}
				this.privateRoom = 0x0;
				this.mode = 1;
				func_0x026009b8(&this.privateRoom,0);
				this.rejoinSession = 0x0;
				func_0x026009b8(&this.rejoinSession,0);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				if (pWVar4.ForceOffline == false) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
						pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					pWVar4.NetFallbackOffline = true;
				}
			}
			fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
			this._tokenWait_5__3 = fVar6 + 6.0;
			while (this.mode != 1) {
				if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_PhotonTickets.Pending == false) || (fVar6 = UnityEngine_Time.get_realtimeSinceStartup(), this._tokenWait_5__3 <= fVar6)) {
					if (this.mode != 1) {
						if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = Wardraft_Hub_WardraftHubLink.get_IntegrityPending();
						if (bVar1) {
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log("[Network] SESSION_JOIN waits for the hub integrity check.");
						}
						if (this.mode != 1) {
							bVar1 = Wardraft_Network_FusionSession.get_LimitPassed(__this_01);
							if (bVar1) {
								__this_01._State_k__BackingField = 0;
								__this_01.lastStartFailure = 0xe;
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.LogWarning("[Network] Online start skipped: this session change is past its time limit (PhotonCloudTimeout).");
								goto LAB_0276e644;
							}
							if (this.mode != 1) {
								if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar3 = Wardraft_Network_ConnectReady.WaitAsync();
								__this_00 = Wardraft_Network_FusionSession.InTime(__this_01,pSVar3);
								SStack_70.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(__this_00,  Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
								bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
								if (!bVar1) {
									this.__1__state = 2;
									(this.__u__2).m_task = SStack_70.m_task;
									func_0x026009b8(&this.__u__2,0);
									if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2). cctor_finished == 0) {
										func_0x02600b6c();
									}
									System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<StartSessionLimited>d__192>(&this.__t__builder,&SStack_70,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<StartSessionLimited>d__192>__);
									return;
								}
								goto LAB_0276df58;
							}
						}
					}
					break;
				}
				if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				aSStack_68[0] = System_Threading_Tasks_Task.Yield();
				aSStack_58[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_68);
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_58);
				if (!bVar1) {
					this.__1__state = 1;
					this.__u__1 = aSStack_58[0];
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<StartSessionLimited>d__192>(&this.__t__builder,aSStack_58,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<StartSessionLimited>d__192>__);
					return;
				}
		code_r0x0276e510:
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_58);
			}
			break;
		case 1:
			aSStack_58[0] = this.__u__1;
			iVar5 = -1;
			this.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
			this.__1__state = -1;
			goto code_r0x0276e510;
		case 2:
			SStack_70.m_task = (this.__u__2).m_task;
			iVar5 = -1;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
		LAB_0276df58:
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
			if (!bVar1) {
				Wardraft_Network_FusionSession.StartTimedOut(__this_01,"The connect check (ConnectReady)");
				goto LAB_0276e644;
			}
			break;
		case 3:
			goto code_r0x0276e5e4;
		default:
			fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
			this._waitUntil_5__2 = fVar6 + 8.0;
			goto LAB_0276e024;
		}
		if (iVar5 == 3) {
		code_r0x0276e5e4:
			SStack_78.m_task = (this.__u__3).m_task;
			(this.__u__3).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			pSVar3 = Wardraft_Network_FusionSession.StartSessionInner(__this_01,this.mode,this.privateRoom,this.rejoinSession, this.mayCreate);
			SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar3);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
			if (!bVar1) {
				this.__1__state = 3;
				(this.__u__3).m_task = SStack_78.m_task;
				func_0x026009b8(&this.__u__3,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartSessionLimited>d__192>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<StartSessionLimited>d__192>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
		LAB_0276e644:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<SwitchPlaneSeamless>d__323 : IAsyncStateMachine // TypeDefIndex: 431
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<bool> <>t__builder; // 0x8
	public Destination from; // 0x20
	public FusionSession <>4__this; // 0x28
	public Destination dest; // 0x30
	private string <prevCode>5__2; // 0x38
	private bool <wasOffline>5__3; // 0x40
	private TaskAwaiter <>u__1; // 0x48

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Threading_Tasks_Task_o *pSVar2;
		System_String_o *pSVar3;
		System_String_array *values;
		Il2CppObject *pIVar4;
		Il2CppObject *arg2;
		int iVar5;
		System_String_o **ppSVar6;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar7;
		Wardraft_Network_FusionSession_o *__this_00;
		Fusion_NetworkRunner_o *pFVar8;
		uint uVar9;
		float fVar10;
		undefined1 auVar11 [16];
		int iStack_58;
		int aiStack_54 [3];
		undefined4 uStack_48;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_38;

		auVar11._8_8_ = method;
		auVar11._0_8_ = this;
		SStack_38.m_task = 0x0;
		uStack_48 = 0;
		uVar9 = this.__1__state;
		__this_00 = this.__4__this;
		if (6 < uVar9) {
			if (this.from == 3) {
				if (__this_00 == null) {
					ThrowNullReferenceException(auVar11._0_8_,auVar11._8_8_);
				}
				ppSVar6 = &__this_00.inPlaneCode;
			}
			else {
				ppSVar6 = &"";
			}
			this._prevCode_5__2 = *ppSVar6;
			func_0x026009b8();
			pFVar8 = __this_00._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar8,null);
			if (bVar1) {
				bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00._Runner_k__BackingField);
				if (!bVar1) goto LAB_0276ec28;
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00._Runner_k__BackingField);
			}
			else {
		LAB_0276ec28:
				bVar1 = false;
			}
			this._wasOffline_5__3 = bVar1;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.Connecting = true;
		}
		switch(uVar9) {
		case 0:
			SStack_38.m_task = (this.__u__1).m_task;
			uVar9 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			break;
		case 1:
			SStack_38.m_task = (this.__u__1).m_task;
			uVar9 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276efc0;
		case 2:
			SStack_38.m_task = (this.__u__1).m_task;
			uVar9 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x0276edf4;
		case 3:
			SStack_38.m_task = (this.__u__1).m_task;
			uVar9 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276ed04;
		case 4:
			SStack_38.m_task = (this.__u__1).m_task;
			uVar9 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276eca8;
		case 5:
			SStack_38.m_task = (this.__u__1).m_task;
			uVar9 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276f010;
		case 6:
			SStack_38.m_task = (this.__u__1).m_task;
			uVar9 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276f4d4;
		default:
			pSVar2 = Wardraft_Network_FusionSession.LeaveRunner(__this_00);
			SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_38.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
		iVar5 = this.dest;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.set_Current(iVar5);
		__this_00.lastStartFailure = 0;
		iVar5 = this.dest;
		if (iVar5 == 0) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.ForceOffline != false) {
				pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,1,0x0,0x0,true);
				SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
				if (!bVar1) {
					this.__1__state = 1;
					(this.__u__1).m_task = SStack_38.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>__);
					return;
				}
		LAB_0276efc0:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
				Wardraft_Network_FusionSession.NotePlane(__this_00,this.dest);
				bVar1 = __this_00._State_k__BackingField == 4;
				goto joined_r0x0276eff4;
			}
			iVar5 = this.dest;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_Destinations.SessionNameOf(iVar5);
		pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,2,pSVar3,0x0,true);
		SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
		bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
		if (!bVar1) {
			this.__1__state = 2;
			(this.__u__1).m_task = SStack_38.m_task;
			func_0x026009b8(&this.__u__1,0);
			if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>__);
			return;
		}
		code_r0x0276edf4:
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
		if (__this_00._State_k__BackingField == 4) {
			Wardraft_Network_FusionSession.NotePlane(__this_00,this.dest);
			pFVar8 = __this_00._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar8,null);
			if (bVar1) {
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00._Runner_k__BackingField);
				if ((bVar1) && (this.dest == 3)) {
					values = func_0x02600adc(string___TypeInfo,5);
					values[0] = "[Network] Code '";
					func_0x026009b8();
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					values[1] = Wardraft_CargoPlane_Destinations.JoinCode;
					func_0x026009b8();
					values[2] = "' joined OFFLINE (online gate: '";
					func_0x026009b8();
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Backend_OnlineGate.get_LogText();
					values[3] = pSVar3;
					func_0x026009b8();
					values[4] = "'): back online into it when the gate opens.";
					func_0x026009b8();
					pSVar3 = System_String.Concat(values);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar3);
				}
			}
			bVar1 = true;
			goto joined_r0x0276eff4;
		}
		if (((this._wasOffline_5__3 == false) || (this.dest != 3)) || (bVar1 = System_String.IsNullOrEmpty(this._prevCode_5__2), bVar1)) {
		LAB_0276f1f4:
			if (this.dest == 3) {
				iVar5 = 2;
				if (__this_00.lastStartFailure != 10) {
					iVar5 = 3;
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.LastJoinError = iVar5;
				fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
				pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				pWVar7.LastJoinErrorTime = fVar10;
				pSVar3 = pWVar7.JoinCode;
				aiStack_54[0] = __this_00.lastStartFailure;
				pIVar4 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_54);
				iStack_58 = Wardraft_CargoPlane_Destinations.LastJoinError;
				arg2 = func_0x02600b74(Wardraft_CargoPlane_JoinError_TypeInfo,&iStack_58);
				pSVar3 = System_String.Format("[Network] Code '{0}' not joined: {1} -> {2}. Back to the plane you were in.",pSVar3,pIVar4,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning(pSVar3);
			}
			bVar1 = System_String.IsNullOrEmpty(this._prevCode_5__2);
			if (!bVar1) {
				pSVar3 = this._prevCode_5__2;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_String.op_Inequality(pSVar3,Wardraft_CargoPlane_Destinations.JoinCode);
				if (bVar1) {
					pSVar3 = this._prevCode_5__2;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar6 = &Wardraft_CargoPlane_Destinations.JoinCode;
					*ppSVar6 = pSVar3;
					func_0x026009b8(ppSVar6,pSVar3);
					Wardraft_CargoPlane_Destinations.set_Current(3);
					pSVar3 = Wardraft_CargoPlane_Destinations.SessionNameOf(3);
					pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,2,pSVar3,0x0,true);
					SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
					bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
					if (!bVar1) {
						this.__1__state = 4;
						(this.__u__1).m_task = SStack_38.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>__);
						return;
					}
		LAB_0276eca8:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
					if (__this_00._State_k__BackingField == 4) {
						Wardraft_Network_FusionSession.NotePlane(__this_00,3);
						goto LAB_0276f4f4;
					}
				}
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.set_Current(0);
			if (this._wasOffline_5__3 == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_CargoPlane_Destinations.SessionNameOf(0);
				pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,2,pSVar3,0x0,true);
				SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
				if (!bVar1) {
					this.__1__state = 5;
					(this.__u__1).m_task = SStack_38.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>__);
					return;
				}
		LAB_0276f010:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
			}
			if (__this_00._State_k__BackingField != 4) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Network] Your plane: online not reachable, starting it OFFLINE (Fusion Single Player).");
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				if (pWVar7.ForceOffline == false) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					pWVar7.NetFallbackOffline = true;
				}
				pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,1,0x0,0x0,true);
				SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
				if (!bVar1) {
					this.__1__state = 6;
					(this.__u__1).m_task = SStack_38.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>__);
					return;
				}
		LAB_0276f4d4:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
			}
			Wardraft_Network_FusionSession.NotePlane(__this_00,0);
		}
		else {
			pSVar3 = this._prevCode_5__2;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(pSVar3,Wardraft_CargoPlane_Destinations.JoinCode);
			if (!bVar1) goto LAB_0276f1f4;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.QuietSwitch == false) goto LAB_0276f1f4;
			pSVar3 = this._prevCode_5__2;
			aiStack_54[0] = __this_00.lastStartFailure;
			pIVar4 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_54);
			pSVar3 = System_String.Format("[Network] Code '{0}' still not reachable online ({1}): staying in it OFFLINE until the next try.",pSVar3,pIVar4);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.LogWarning(pSVar3);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.set_Current(3);
			pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			if (pWVar7.ForceOffline == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				pWVar7.NetFallbackOffline = true;
			}
			pSVar2 = Wardraft_Network_FusionSession.StartSession(__this_00,1,0x0,0x0,true);
			SStack_38 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
			if (!bVar1) {
				this.__1__state = 3;
				(this.__u__1).m_task = SStack_38.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchPlaneSeamless>d__323>__);
				return;
			}
		LAB_0276ed04:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
			Wardraft_Network_FusionSession.NotePlane(__this_00,3);
		}
		LAB_0276f4f4:
		bVar1 = false;
		joined_r0x0276eff4:
		if ((int)uVar9 < 0) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.Connecting = false;
		}
		this.__1__state = -2;
		this._prevCode_5__2 = 0x0;
		func_0x026009b8(&this._prevCode_5__2,0);
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.SetResult(&this.__t__builder,bVar1,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<SwitchTo>d__89 : IAsyncStateMachine // TypeDefIndex: 432
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<bool> <>t__builder; // 0x8
	public FusionSession <>4__this; // 0x20
	public Destination dest; // 0x28
	private int <change>5__2; // 0x2C
	private bool <wasOffline>5__3; // 0x30
	private bool <localIfUnreachable>5__4; // 0x31
	private TaskAwaiter<bool> <>u__1; // 0x38
	private TaskAwaiter <>u__2; // 0x40

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		Il2CppObject *pIVar6;
		System_Threading_Tasks_Task_bool__o *pSVar7;
		System_Threading_Tasks_Task_o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar9;
		System_String_o **ppSVar10;
		Wardraft_Network_FusionSession_o *__this_00;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *pFVar11;
		Wardraft_Match_MatchDirector_o *__this_01;
		uint uVar12;
		float fVar13;
		int iStack_88;
		int aiStack_84 [5];
		undefined4 uStack_70;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_68;
		System_Runtime_CompilerServices_TaskAwaiter_bool__o SStack_58;

		SStack_58.m_task = 0x0;
		SStack_68.m_task = 0x0;
		uStack_70 = 0;
		uVar12 = this.__1__state;
		__this_00 = this.__4__this;
		if (7 < uVar12) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_02;
			}
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,__this_00);
			if (!bVar1) {
				if (__this_00.switching == false) {
					__this_00.switching = true;
					iVar2 = Wardraft_Network_FusionSession.OpenChange(__this_00,true);
					this._change_5__2 = iVar2;
					goto LAB_0276fe74;
				}
				aiStack_84[0] = this.dest;
				pIVar4 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_84);
				pSVar5 = System_String.Format("[Network] Switch to {0} ignored: already switching.",pIVar4);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning(pSVar5);
			}
			bVar1 = false;
			goto LAB_027708d4;
		}
		LAB_0276fe74:
		switch(uVar12) {
		case 0:
			SStack_58.m_task = (this.__u__1).m_task;
			uVar12 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_0276feac:
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_58,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
			goto LAB_02770840;
		case 1:
			SStack_68.m_task = (this.__u__2).m_task;
			uVar12 = 0xffffffff;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			break;
		case 2:
			SStack_58.m_task = (this.__u__1).m_task;
			uVar12 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x0277059c;
		case 3:
			SStack_68.m_task = (this.__u__2).m_task;
			uVar12 = 0xffffffff;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02770618;
		case 4:
			SStack_68.m_task = (this.__u__2).m_task;
			uVar12 = 0xffffffff;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x0277065c;
		case 5:
			SStack_58.m_task = (this.__u__1).m_task;
			uVar12 = 0xffffffff;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0276ff50;
		case 6:
			SStack_68.m_task = (this.__u__2).m_task;
			uVar12 = 0xffffffff;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x027707e4;
		case 7:
			SStack_68.m_task = (this.__u__2).m_task;
			uVar12 = 0xffffffff;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02770824;
		default:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			aiStack_84[0] = iVar2;
			pIVar4 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_84);
			iStack_88 = this.dest;
			pIVar6 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_88);
			pSVar5 = System_String.Format("[Network] Switching destination {0} -> {1}.",pIVar4,pIVar6);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar5);
			__this_00.reconnectSession = 0x0;
			func_0x026009b8(&__this_00.reconnectSession,0);
			__this_00.reconnectAttempt = 0;
			bVar1 = Wardraft_CargoPlane_Destinations.IsPlane(iVar2);
			if (bVar1) {
				iVar3 = this.dest;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Destinations.IsPlane(iVar3);
				if ((bVar1) && (bVar1 = Wardraft_Network_FusionSession.PlaneSceneLoaded(__this_00), bVar1)) {
					pSVar7 = Wardraft_Network_FusionSession.SwitchPlaneSeamless(__this_00,iVar2,this.dest);
					SStack_58.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(pSVar7, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
					bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_58,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
					if (!bVar1) {
						this.__1__state = 0;
						(this.__u__1).m_task = SStack_58.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_58,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchTo>d__89>__);
						return;
					}
					goto LAB_0276feac;
				}
			}
			pFVar11 = __this_00._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar11,null);
			if (bVar1) {
				bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00._Runner_k__BackingField);
				if (!bVar1) goto LAB_0277024c;
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00._Runner_k__BackingField);
			}
			else {
		LAB_0277024c:
				bVar1 = false;
			}
			this._wasOffline_5__3 = bVar1;
			this._localIfUnreachable_5__4 = false;
			if (bVar1 != false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Destinations.IsPlane(iVar2);
				if (bVar1) {
					iVar3 = this.dest;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar3);
					if (bVar1) {
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = Wardraft_Network_FusionSession.FallbackMayGoOnline();
						if (bVar1) {
							if (iVar2 == 3) {
								ppSVar10 = &"code plane";
							}
							else {
								if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar3 = UnityEngine_Application.get_internetReachability();
								if (iVar3 == 0) goto LAB_02770350;
								ppSVar10 = &"plane";
							}
							pSVar5 = System_String.Concat("[Network] Jump from an OFFLINE-fallback ",*ppSVar10,": trying the ONLINE match.");
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log(pSVar5);
							this._wasOffline_5__3 = false;
							this._localIfUnreachable_5__4 = iVar2 == 0;
						}
					}
				}
			}
		LAB_02770350:
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
			}
			if (iVar2 == 2) {
				__this_01 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
					if (bVar1) {
						bVar1 = Wardraft_Match_MatchDirector.get_Running(__this_01);
						if (((bVar1) && (__this_01._Phase_k__BackingField == 2)) && (bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(__this_01), bVar1)) {
							pFVar11 = __this_00._Runner_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pFVar11,null);
							if (bVar1) {
								bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00._Runner_k__BackingField);
								if (bVar1) {
									bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00._Runner_k__BackingField);
									if (!bVar1) {
										pSVar5 = Wardraft_Network_FusionSession.get_SessionName(__this_00);
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										ppSVar10 = &Wardraft_Network_FusionSession.EliminatedFrom;
										*ppSVar10 = pSVar5;
										func_0x026009b8(ppSVar10,pSVar5);
									}
								}
							}
						}
					}
				}
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
			if (bVar1) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchDirector.SessionSwitching = true;
			}
			pSVar8 = Wardraft_Network_FusionSession.LeaveRunner(__this_00);
			SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
			if (!bVar1) {
				this.__1__state = 1;
				(this.__u__2).m_task = SStack_68.m_task;
				func_0x026009b8(&this.__u__2,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
		iVar2 = this.dest;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
		iVar2 = this.dest;
		if (bVar1) {
			pSVar7 = Wardraft_Network_FusionSession.SwitchToMatch(__this_00,iVar2,this._wasOffline_5__3,this._localIfUnreachable_5__4);
			SStack_58.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(pSVar7, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_58,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
			if (!bVar1) {
				this.__1__state = 2;
				(this.__u__1).m_task = SStack_58.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_58,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchTo>d__89>__);
				return;
			}
		code_r0x0277059c:
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_58,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.set_Current(iVar2);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = Wardraft_Network_FusionSession.UnloadMapScenes();
			SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
			if (!bVar1) {
				this.__1__state = 3;
				(this.__u__2).m_task = SStack_68.m_task;
				func_0x026009b8(&this.__u__2,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>__);
				return;
			}
		code_r0x02770618:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
			__this_00.lastStartFailure = 0;
			pSVar8 = Wardraft_Network_FusionSession.StartDestination(__this_00,this.dest);
			SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
			if (!bVar1) {
				this.__1__state = 4;
				(this.__u__2).m_task = SStack_68.m_task;
				func_0x026009b8(&this.__u__2,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>__);
				return;
			}
		code_r0x0277065c:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
			iVar2 = this.dest;
			if (__this_00._State_k__BackingField == 4) {
				Wardraft_Network_FusionSession.NotePlane(__this_00,iVar2);
				bVar1 = true;
			}
			else {
				if (iVar2 == 3) {
					pSVar7 = Wardraft_Network_FusionSession.PartyCodePlaneOffline(__this_00);
					SStack_58.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(pSVar7, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
					bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_58,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
					if (!bVar1) {
						this.__1__state = 5;
						(this.__u__1).m_task = SStack_58.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_58,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchTo>d__89>__);
						return;
					}
		LAB_0276ff50:
					bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_58,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
					if (!bVar1) {
						iVar2 = this.dest;
						if (iVar2 == 3) {
							iVar2 = 2;
							if (__this_00.lastStartFailure != 10) {
								iVar2 = 3;
							}
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_CargoPlane_Destinations.LastJoinError = iVar2;
							fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
							pWVar9 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
							pWVar9.LastJoinErrorTime = fVar13;
							pSVar5 = pWVar9.JoinCode;
							aiStack_84[0] = __this_00.lastStartFailure;
							pIVar4 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_84);
							iStack_88 = Wardraft_CargoPlane_Destinations.LastJoinError;
							pIVar6 =  func_0x02600b74(Wardraft_CargoPlane_JoinError_TypeInfo,&iStack_88);
							pSVar5 = System_String.Format("[Network] Code '{0}' not joined: {1} -> {2}.",pSVar5,pIVar4,pIVar6);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.LogWarning(pSVar5);
							iVar2 = this.dest;
						}
						goto LAB_0277072c;
					}
				}
				else {
		LAB_0277072c:
					if (iVar2 != 0) {
						aiStack_84[0] = iVar2;
						pIVar4 =  func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_84);
						pSVar5 = System_String.Format("[Network] {0} not reachable: back to your own plane.",pIVar4);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.LogWarning(pSVar5);
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_Destinations.set_Current(0);
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = Wardraft_Network_FusionSession.UnloadMapScenes();
						SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
						bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
						if (!bVar1) {
							this.__1__state = 6;
							(this.__u__2).m_task = SStack_68.m_task;
							func_0x026009b8(&this.__u__2,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>__);
							return;
						}
		code_r0x027707e4:
						System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
						pSVar8 = Wardraft_Network_FusionSession.StartDestination(__this_00,0);
						SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar8);
						bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
						if (!bVar1) {
							this.__1__state = 7;
							(this.__u__2).m_task = SStack_68.m_task;
							func_0x026009b8(&this.__u__2,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchTo>d__89>__);
							return;
						}
		code_r0x02770824:
						System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
					}
				}
				bVar1 = false;
			}
		}
		LAB_02770840:
		if ((int)uVar12 < 0) {
			Wardraft_Network_FusionSession.CloseChange(__this_00,this._change_5__2);
			__this_00.switching = false;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchDirector.SessionSwitching = false;
		}
		LAB_027708d4:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.SetResult(&this.__t__builder,bVar1,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<SwitchToMatch>d__325 : IAsyncStateMachine // TypeDefIndex: 433
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<bool> <>t__builder; // 0x8
	public Destination dest; // 0x20
	public FusionSession <>4__this; // 0x28
	public bool offline; // 0x30
	public bool localIfUnreachable; // 0x31
	private Destination <back>5__2; // 0x34
	private TaskAwaiter <>u__1; // 0x38
	private bool <isMerge>5__3; // 0x40
	private string <found>5__4; // 0x48
	private TaskAwaiter<string> <>u__2; // 0x50
	private string <prev>5__5; // 0x58
	private int <retry>5__6; // 0x60
	private HashSet<string> <refused>5__7; // 0x68
	private TaskAwaiter<bool> <>u__3; // 0x70

	// Methods

	private void MoveNext()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_String_o **ppSVar5;
		System_String_o **ppSVar6;
		System_Threading_Tasks_Task_o *pSVar7;
		System_Collections_Generic_HashSet_object__o *pSVar8;
		Il2CppObject *arg1;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		System_Threading_Tasks_Task_bool__o *__this_00;
		System_Threading_Tasks_Task_string__o *pSVar11;
		System_Object_array *args;
		long lVar12;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar14;
		byte mode;
		Wardraft_Network_FusionSession_o *__this_01;
		Wardraft_Network_FusionSession_o *pWVar15;
		System_Collections_Generic_HashSet_string__o **ppSVar16;
		System_String_o *pSVar17;
		System_Collections_Generic_HashSet_string__o *pSVar18;
		System_String_o *pSVar19;
		undefined4 uStack_94;
		int iStack_90;
		int aiStack_8c [3];
		undefined4 uStack_80;
		System_Runtime_CompilerServices_TaskAwaiter_bool__o SStack_78;
		System_Runtime_CompilerServices_TaskAwaiter_object__o SStack_70;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_68;

		SStack_70.m_task = 0x0;
		SStack_68.m_task = 0x0;
		SStack_78.m_task = 0x0;
		uStack_80 = 0;
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			break;
		case 1:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02771cac;
		case 2:
			SStack_70.m_task = (this.__u__2).m_task;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_027716d8;
		case 3:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_027718fc;
		case 4:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02771d18;
		case 5:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02771f9c;
		case 6:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02772518;
		case 7:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x0277257c;
		case 8:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x027725e0;
		case 9:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_027714cc;
		case 10:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_02771b6c;
		case 0xb:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_027712c0;
		case 0xc:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_0277141c;
		case 0xd:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02773444;
		case 0xe:
			SStack_70.m_task = (this.__u__2).m_task;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x027734d0;
		case 0xf:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02773788;
		case 0x10:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x027738f4;
		case 0x11:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x027739e0;
		case 0x12:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_02771a7c;
		case 0x13:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_02771bd0;
		case 0x14:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02772f78;
		case 0x15:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02772fbc;
		case 0x16:
			SStack_78.m_task = (this.__u__3).m_task;
			(this.__u__3).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x02773020;
		case 0x17:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_027730a4;
		case 0x18:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto code_r0x027730e4;
		default:
			iVar4 = this.dest;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			Wardraft_CargoPlane_Destinations.set_Current(iVar4);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
			SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
			bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
			if (!bVar2) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_68.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
		__this_01.lastStartFailure = 0;
		if (this.offline == false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.MatchSession);
			if (bVar2) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				iVar4 = this.dest;
				if (pWVar14.MatchPrivate != false) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_Network_FusionSession.NewMatchName(iVar4);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar5 = &Wardraft_CargoPlane_Destinations.MatchSession;
					*ppSVar5 = pSVar10;
					func_0x026009b8(ppSVar5,pSVar10);
					goto LAB_02771da4;
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				iVar1 = pWVar14.MatchPartySize;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar11 = Wardraft_Network_FusionSession.FindOpenMatchRetry(iVar4,iVar1);
				SStack_70.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(pSVar11, Method_System_Threading_Tasks_Task<string>_GetAwaiter__);
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_get_IsCompleted__);
				if (!bVar2) {
					this.__1__state = 2;
					(this.__u__2).m_task = SStack_70.m_task;
					func_0x026009b8(&this.__u__2,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_70,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<string>,_FusionSession_<SwitchToMatch>d__325>__);
					return;
				}
		LAB_027716d8:
				pSVar10 =  System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_GetResult__);
				ppSVar5 = &this._found_5__4;
				*ppSVar5 = pSVar10;
				func_0x026009b8(ppSVar5);
				if (*ppSVar5 != null) {
		LAB_02771d3c:
					ppSVar5 = &this._found_5__4;
					pSVar10 = *ppSVar5;
					if (pSVar10 == null) {
						iVar4 = this.dest;
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_Network_FusionSession.PubNameFor(iVar4,null);
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar6 = &Wardraft_CargoPlane_Destinations.MatchSession;
					*ppSVar6 = pSVar10;
					func_0x026009b8(ppSVar6,pSVar10);
					*ppSVar5 = 0x0;
					func_0x026009b8(ppSVar5,0);
					goto LAB_02771da4;
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Network_FusionSession.LegacyNoBucketProbe != false) goto LAB_02771d3c;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar15,__this_01);
				if (!bVar2) goto LAB_02771d3c;
				iVar4 = this.dest;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Network_FusionSession.PrevBucketPubName(iVar4);
				ppSVar5 = &this._prev_5__5;
				*ppSVar5 = pSVar10;
				func_0x026009b8(ppSVar5);
				if (*ppSVar5 == null) {
		LAB_02771d2c:
					this._prev_5__5 = 0x0;
					func_0x026009b8(&this._prev_5__5,0);
					goto LAB_02771d3c;
				}
				pSVar10 = System_String.Concat("[Network] New pub: early in a name bucket, trying the previous bucket's pub '",*ppSVar5,"' first (join only).");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar10);
				pSVar10 = *ppSVar5;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar6 = &Wardraft_CargoPlane_Destinations.MatchSession;
				*ppSVar6 = pSVar10;
				func_0x026009b8(ppSVar6,pSVar10);
				pSVar7 = Wardraft_Network_FusionSession.StartMatchSession(__this_01,*ppSVar5,false,false);
				SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
				if (!bVar2) {
					this.__1__state = 3;
					(this.__u__1).m_task = SStack_68.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
					return;
				}
		LAB_027718fc:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
				if (__this_01._State_k__BackingField != 4) {
		LAB_02771ccc:
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_FusionSession.BucketProbeMisses = Wardraft_Network_FusionSession.BucketProbeMisses + 1;
					pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
					SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
					bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
					if (!bVar2) {
						this.__1__state = 4;
						(this.__u__1).m_task = SStack_68.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
						return;
					}
		code_r0x02771d18:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
					__this_01.lastStartFailure = 0;
					goto LAB_02771d2c;
				}
				pSVar10 = Wardraft_Network_FusionSession.get_SessionName(__this_01);
				bVar2 = System_String.op_Equality(pSVar10,this._prev_5__5);
				if (!bVar2) goto LAB_02771ccc;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_FusionSession.BucketProbeJoins = Wardraft_Network_FusionSession.BucketProbeJoins + 1;
				pSVar10 = System_String.Concat("[Network] Joined '",this._prev_5__5,"' (previous name bucket).");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar10);
			}
			else {
		LAB_02771da4:
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				if (pWVar14.MatchPrivate == false) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					bVar2 = System_String.op_Equality(pWVar14.MatchSession,pWVar14.PubTarget);
					if (bVar2) {
						bVar2 = true;
					}
					else {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = System_String.op_Equality(Wardraft_CargoPlane_Destinations.MatchSession, __this_01.mergeTarget);
					}
				}
				else {
					bVar2 = false;
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = System_String.op_Equality(Wardraft_CargoPlane_Destinations.MatchSession, __this_01.mergeTarget);
					if (bVar3) {
						bVar3 = __this_01.mergeTarget != 0x0;
					}
					else {
						bVar3 = false;
					}
					this._isMerge_5__3 = bVar3;
				}
				else {
					this._isMerge_5__3 = false;
				}
				__this_01.mergeTarget = 0x0;
				func_0x026009b8(&__this_01.mergeTarget,0);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Network_FusionSession.StartMatchSession(__this_01, Wardraft_CargoPlane_Destinations.MatchSession, bVar2 == false,this._isMerge_5__3);
				SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
				if (!bVar2) {
					this.__1__state = 5;
					(this.__u__1).m_task = SStack_68.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
					return;
				}
		code_r0x02771f9c:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
				if (this._isMerge_5__3 != false) {
					if (__this_01._State_k__BackingField == 4) {
						pSVar10 = Wardraft_Network_FusionSession.get_SessionName(__this_01);
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = System_String.op_Equality(pSVar10,Wardraft_CargoPlane_Destinations. MatchSession);
					}
					else {
						bVar2 = false;
					}
					Wardraft_Network_FusionSession.NoteMergeResult(__this_01,bVar2);
				}
				iVar4 = 0;
				this._retry_5__6 = 0;
				while (iVar4 < 2) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					if (pWVar14.MatchPrivate == false) break;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					bVar2 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pWVar14.MatchSession);
					if (!bVar2) break;
					if (__this_01._State_k__BackingField == 4) goto LAB_027726d8;
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar15,__this_01);
					if ((!bVar2) || (__this_01.lastStartFailure == 10)) goto LAB_027726d8;
					iVar4 = __this_01.lastStartFailure;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						iVar4 = __this_01.lastStartFailure;
					}
					aiStack_8c[0] = iVar4;
					pSVar10 = Wardraft_CargoPlane_Destinations.MatchSession;
					pIVar9 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_8c);
					pSVar10 = System_String.Format("[Network] Code match '{0}' not joined ({1}): trying the same session again.",pSVar10,pIVar9);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar10);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
					SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
					bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
					if (!bVar2) {
						this.__1__state = 6;
						(this.__u__1).m_task = SStack_68.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
						return;
					}
		code_r0x02772518:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
					iVar4 = UnityEngine_Random.Range(0,900);
					if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = System_Threading_Tasks_Task.Delay(iVar4 + 600);
					SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
					bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
					if (!bVar2) {
						this.__1__state = 7;
						(this.__u__1).m_task = SStack_68.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
						return;
					}
		code_r0x0277257c:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Network_FusionSession.StartSession(__this_01,2, Wardraft_CargoPlane_Destinations.MatchSession, 0x0,true);
					SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
					bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
					if (!bVar2) {
						this.__1__state = 8;
						(this.__u__1).m_task = SStack_68.m_task;
						func_0x026009b8(&this.__u__1,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
						return;
					}
		code_r0x027725e0:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
					iVar4 = this._retry_5__6 + 1;
					this._retry_5__6 = iVar4;
				}
		LAB_027726d8:
				if (__this_01._State_k__BackingField != 4) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar15,__this_01);
					if (bVar2) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
						if (pWVar14.MatchPrivate != false) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
							}
							bVar2 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pWVar14.MatchSession);
							if (bVar2) {
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								aiStack_8c[0] = __this_01.lastStartFailure;
								pSVar10 = Wardraft_CargoPlane_Destinations.MatchSession;
								pIVar9 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_8c);
								pSVar10 = System_String.Format("[Network] Code match '{0}' not reachable ({1}): back to the code's plane (no second match).",pSVar10,pIVar9);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.LogWarning(pSVar10);
								goto LAB_02772cf0;
							}
						}
					}
					if (__this_01._State_k__BackingField != 4) {
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar15,__this_01);
						if (bVar2) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
							if (pWVar14.MatchPrivate == false) goto LAB_02772a60;
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
							}
							this._found_5__4 = pWVar14.MatchSession;
							func_0x026009b8();
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
							SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
							bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
							if (!bVar2) {
								this.__1__state = 9;
								(this.__u__1).m_task = SStack_68.m_task;
								func_0x026009b8(&this.__u__1,0);
								if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
									func_0x02600b6c();
								}
								System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
								return;
							}
		LAB_027714cc:
							System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
							pSVar10 = this._found_5__4;
							aiStack_8c[0] = __this_01.lastStartFailure;
							pIVar9 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_8c);
							pSVar10 = System_String.Format("[Network] Match '{0}' not joined ({1}): a new match.",pSVar10,pIVar9);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.LogWarning(pSVar10);
							iVar4 = this.dest;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar10 = Wardraft_Network_FusionSession.NewMatchName(iVar4);
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppSVar5 = &Wardraft_CargoPlane_Destinations.MatchSession;
							*ppSVar5 = pSVar10;
							func_0x026009b8(ppSVar5,pSVar10);
							if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_CargoPlane_Party.get_Synced();
							if (bVar2) {
								pSVar10 = this._found_5__4;
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar17 = Wardraft_CargoPlane_Destinations.MatchSession;
								mode = 1;
								if (this.dest == 2) {
									mode = 2;
								}
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
								}
								Wardraft_CargoPlane_Party.ClaimMatch(pSVar10,pSVar17,mode);
							}
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar7 = Wardraft_Network_FusionSession.StartSession(__this_01,2, Wardraft_CargoPlane_Destinations. MatchSession,0x0,true);
							SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
							bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
							if (!bVar2) {
								this.__1__state = 10;
								(this.__u__1).m_task = SStack_68.m_task;
								func_0x026009b8(&this.__u__1,0);
								if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
									func_0x02600b6c();
								}
								System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
								return;
							}
		LAB_02771b6c:
							System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
							this._found_5__4 = 0x0;
							func_0x026009b8(&this._found_5__4,0);
		LAB_02773a0c:
						}
						else {
		LAB_02772a60:
							if (__this_01._State_k__BackingField != 4) {
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar15 = Wardraft_Network_FusionSession. _Main_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Equality(pWVar15,__this_01);
								if (bVar2) {
									pSVar8 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
									System_Collections_Generic_HashSet<object>.ctor(pSVar8, Method_System_Collections_Generic_HashSet<string>__ctor__);
									ppSVar16 = &this._refused_5__7;
									*ppSVar16 = pSVar8;
									func_0x026009b8(ppSVar16,pSVar8);
									if ((this._isMerge_5__3 != false) && (bVar2 = Wardraft_Network_FusionSession.TakeMergeOrigin(__this_01,&this._found_5__4), bVar2)) {
										pSVar8 = *ppSVar16;
										if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										System_Collections_Generic_HashSet<object>.Add(pSVar8, Wardraft_CargoPlane_Destinations. MatchSession,  Method_System_Collections_Generic_HashSet<string>_Add__);
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
										SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
										bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
										if (!bVar2) {
											this.__1__state = 0xb;
											(this.__u__1).m_task = SStack_68.m_task;
											func_0x026009b8(&this.__u__1,0);
											if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
												func_0x02600b6c();
											}
											System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
											return;
										}
		LAB_027712c0:
										System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
										if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										aiStack_8c[0] = __this_01.lastStartFailure;
										pSVar10 = Wardraft_CargoPlane_Destinations.MatchSession;
										pIVar9 =  func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_8c);
										pSVar10 = System_String.Format("[Network] Merge target '{0}' refused us ({1}): back to the room we came from, '{2}' (join only).",pSVar10,pIVar9, this._found_5__4);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Debug.LogWarning(pSVar10);
										Wardraft_CargoPlane_Destinations.MatchSession = this._found_5__4;
										func_0x026009b8();
										pSVar7 = Wardraft_Network_FusionSession.StartMatchSession(__this_01,this._found_5__4,false,false);
										SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
										bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
										if (!bVar2) {
											this.__1__state = 0xc;
											(this.__u__1).m_task = SStack_68.m_task;
											func_0x026009b8(&this.__u__1,0);
											if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
												func_0x02600b6c();
											}
											System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
											return;
										}
		LAB_0277141c:
										System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
										if (__this_01._State_k__BackingField == 4) {
											pSVar10 = Wardraft_Network_FusionSession.get_SessionName(__this_01);
											bVar2 = System_String.op_Equality(pSVar10,this._found_5__4);
											if (bVar2) {
												if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Network_FusionSession.MergeOriginReturns = Wardraft_Network_FusionSession. MergeOriginReturns + 1;
												pSVar10 = System_String.Concat("back in '",this._found_5__4, "' after the target refused us");
												Wardraft_Network_FusionSession.MergeNote(__this_01,pSVar10);
											}
										}
									}
									iVar4 = 0;
									this._retry_5__6 = 0;
									while (iVar4 < 4) {
										if (__this_01._State_k__BackingField == 4) goto LAB_02773840;
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar15 = Wardraft_Network_FusionSession. _Main_k__BackingField;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar2 = UnityEngine_Object.op_Equality(pWVar15, __this_01);
										if (!bVar2) goto LAB_02773840;
										if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										ppSVar5 = &this._prev_5__5;
										*ppSVar5 = Wardraft_CargoPlane_Destinations.MatchSession;
										func_0x026009b8(ppSVar5);
										bVar2 = System_String.IsNullOrEmpty(*ppSVar5);
										if (!bVar2) {
											System_Collections_Generic_HashSet<object>.Add(this._refused_5__7,*ppSVar5,  Method_System_Collections_Generic_HashSet<string>_Add__);
										}
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
										SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
										bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
										if (!bVar2) {
											this.__1__state = 0xd;
											(this.__u__1).m_task = SStack_68.m_task;
											func_0x026009b8(&this.__u__1,0);
											if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
												func_0x02600b6c();
											}
											System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
											return;
										}
		code_r0x02773444:
										System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
										iVar4 = this.dest;
										if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar10 = this._prev_5__5;
										pSVar18 = this._refused_5__7;
										iVar1 = Wardraft_CargoPlane_Destinations.MatchPartySize;
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar11 = Wardraft_Network_FusionSession.FindOpenMatch(iVar4,iVar1,pSVar10, pSVar18);
										SStack_70.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(pSVar11,  Method_System_Threading_Tasks_Task<string>_GetAwaiter__);
										bVar2 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_get_IsCompleted__);
										if (!bVar2) {
											this.__1__state = 0xe;
											(this.__u__2).m_task = SStack_70.m_task;
											func_0x026009b8(&this.__u__2,0);
											if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
												func_0x02600b6c();
											}
											System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_70,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<string>,_FusionSession_<SwitchToMatch>d__325>__);
											return;
										}
		code_r0x027734d0:
										pSVar17 =  System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<string>_GetResult__);
										pSVar10 = pSVar17;
										if (pSVar17 == null) {
											iVar4 = this.dest;
											pSVar18 = this._refused_5__7;
											if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar10 = Wardraft_Network_FusionSession.PubNameFor(iVar4, pSVar18);
										}
										args = func_0x02600adc(object___TypeInfo,5);
										pSVar19 = this._prev_5__5;
										args[0] = pSVar19;
										func_0x026009b8(args.m_Items,pSVar19);
										aiStack_8c[0] = __this_01.lastStartFailure;
										pIVar9 =  func_0x02600b74(Fusion_ShutdownReason_TypeInfo,aiStack_8c);
										args[1] = pIVar9;
										func_0x026009b8(args.m_Items + 1,pIVar9);
										iStack_90 = this._retry_5__6 + 1;
										pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_90);
										args[2] = pIVar9;
										func_0x026009b8(args.m_Items + 2,pIVar9);
										uStack_94 = 4;
										pIVar9 = func_0x02600b74(int_TypeInfo,&uStack_94);
										args[3] = pIVar9;
										func_0x026009b8(args.m_Items + 3,pIVar9);
										pSVar19 = "[Network] Match '{0}' not joined ({1}), try {2}/{3}: {4}.";
										if (pSVar17 == null) {
											pSVar17 = System_String.Concat("the new pub '",pSVar10,"'");
										}
										else {
											pSVar17 = System_String.Concat("another open match '",pSVar17,"'");
										}
										args[4] = pSVar17;
										func_0x026009b8(args.m_Items + 4,pSVar17);
										pSVar17 = System_String.Format(pSVar19,args);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Debug.LogWarning(pSVar17);
										if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										ppSVar5 = &Wardraft_CargoPlane_Destinations.MatchSession;
										*ppSVar5 = pSVar10;
										func_0x026009b8(ppSVar5,pSVar10);
										pSVar7 = Wardraft_Network_FusionSession.StartMatchSession(__this_01,pSVar10,true,false);
										SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
										bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
										if (!bVar2) {
											this.__1__state = 0xf;
											(this.__u__1).m_task = SStack_68.m_task;
											func_0x026009b8(&this.__u__1,0);
											if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
												func_0x02600b6c();
											}
											System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
											return;
										}
		code_r0x02773788:
										System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
										this._prev_5__5 = 0x0;
										func_0x026009b8(&this._prev_5__5,0);
										iVar4 = this._retry_5__6 + 1;
										this._retry_5__6 = iVar4;
									}
		LAB_02773840:
									if (__this_01._State_k__BackingField != 4) {
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar15 = Wardraft_Network_FusionSession. _Main_k__BackingField;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar2 = UnityEngine_Object.op_Equality(pWVar15, __this_01);
										if (bVar2) {
											if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
											SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
											bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
											if (!bVar2) {
												this.__1__state = 0x10;
												(this.__u__1).m_task = SStack_68.m_task;
												func_0x026009b8(&this.__u__1,0);
												if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
												return;
											}
		code_r0x027738f4:
											System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
											iVar4 = this.dest;
											if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar10 = Wardraft_Network_FusionSession.NewMatchName(iVar4);
											if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											ppSVar5 = &Wardraft_CargoPlane_Destinations. MatchSession;
											*ppSVar5 = pSVar10;
											func_0x026009b8(ppSVar5,pSVar10);
											pSVar10 = System_String.Concat("[Network] Every shared pub slot refused us: a new match '", Wardraft_CargoPlane_Destinations. MatchSession,"'.");
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Debug.LogWarning(pSVar10);
											pSVar7 = Wardraft_Network_FusionSession.StartMatchSession(__this_01, Wardraft_CargoPlane_Destinations. MatchSession,true,false);
											SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
											bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
											if (!bVar2) {
												this.__1__state = 0x11;
												(this.__u__1).m_task = SStack_68.m_task;
												func_0x026009b8(&this.__u__1,0);
												if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
												return;
											}
		code_r0x027739e0:
											System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
										}
									}
									this._refused_5__7 = 0x0;
									func_0x026009b8(&this._refused_5__7,0);
									this._found_5__4 = 0x0;
									func_0x026009b8(&this._found_5__4,0);
									goto LAB_02773a0c;
								}
							}
						}
					}
				}
		LAB_02772cf0:
				if (__this_01._State_k__BackingField != 4) {
					if (this.localIfUnreachable != false) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(pWVar15,__this_01);
							if (bVar2) {
								aiStack_8c[0] = this.dest;
								pIVar9 =  func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_8c);
								iStack_90 = __this_01.lastStartFailure;
								arg1 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&iStack_90);
								pSVar10 = System_String.Format("[Network] {0} not reachable online ({1}): the LOCAL match (offline, as before).",pIVar9,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.LogWarning(pSVar10);
								iVar4 = this.dest;
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_CargoPlane_Destinations.set_Current(iVar4);
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
								SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
								bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
								if (!bVar2) {
									this.__1__state = 0x12;
									(this.__u__1).m_task = SStack_68.m_task;
									func_0x026009b8(&this.__u__1,0);
									if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
										func_0x02600b6c();
									}
									System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
									return;
								}
		LAB_02771a7c:
								System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
								if (pWVar14.ForceOffline == false) {
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar14 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
									}
									pWVar14.NetFallbackOffline = true;
								}
								pSVar7 = Wardraft_Network_FusionSession.StartSession(__this_01,1,0x0,0x0,true);
								SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
								bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
								if (!bVar2) {
									this.__1__state = 0x13;
									(this.__u__1).m_task = SStack_68.m_task;
									func_0x026009b8(&this.__u__1,0);
									if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
										func_0x02600b6c();
									}
									System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
									return;
								}
		LAB_02771bd0:
								System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
								goto LAB_02771cbc;
							}
						}
					}
					goto LAB_02772ec0;
				}
			}
		}
		else {
			pSVar7 = Wardraft_Network_FusionSession.StartSession(__this_01,1,0x0,0x0,true);
			SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
			bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
			if (!bVar2) {
				this.__1__state = 1;
				(this.__u__1).m_task = SStack_68.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
				return;
			}
		code_r0x02771cac:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
		LAB_02771cbc:
			if (__this_01._State_k__BackingField != 4) {
		LAB_02772ec0:
				aiStack_8c[0] = this.dest;
				pIVar9 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_8c);
				pSVar10 = System_String.Format("[Network] {0} not reachable: back to the plane.",pIVar9);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning(pSVar10);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_CargoPlane_Destinations.ReturnDestination();
				this._back_5__2 = iVar4;
				Wardraft_CargoPlane_Destinations.set_Current(iVar4);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
				SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
				if (!bVar2) {
					this.__1__state = 0x14;
					(this.__u__1).m_task = SStack_68.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
					return;
				}
		code_r0x02772f78:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
				__this_01.lastStartFailure = 0;
				pSVar7 = Wardraft_Network_FusionSession.StartDestination(__this_01,this._back_5__2);
				SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
				bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
				if (!bVar2) {
					this.__1__state = 0x15;
					(this.__u__1).m_task = SStack_68.m_task;
					func_0x026009b8(&this.__u__1,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
					return;
				}
		code_r0x02772fbc:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
				if ((__this_01._State_k__BackingField == 4) || (this._back_5__2 != 3)) {
		LAB_0277303c:
					if ((__this_01._State_k__BackingField != 4) && (this._back_5__2 != 0)) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_Destinations.set_Current(0);
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar7 = Wardraft_Network_FusionSession.UnloadMapScenes();
						SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
						bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
						if (!bVar2) {
							this.__1__state = 0x17;
							(this.__u__1).m_task = SStack_68.m_task;
							func_0x026009b8(&this.__u__1,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
							return;
						}
		LAB_027730a4:
						System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
						pSVar7 = Wardraft_Network_FusionSession.StartDestination(__this_01,0);
						SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar7);
						bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
						if (!bVar2) {
							this.__1__state = 0x18;
							(this.__u__1).m_task = SStack_68.m_task;
							func_0x026009b8(&this.__u__1,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionSession_<SwitchToMatch>d__325>__);
							return;
						}
		code_r0x027730e4:
						System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
					Wardraft_Network_FusionSession.NotePlane(__this_01,iVar4);
				}
				else {
					__this_00 = Wardraft_Network_FusionSession.PartyCodePlaneOffline(__this_01);
					SStack_78.m_task =  System_Threading_Tasks_Task<bool>.GetAwaiter(__this_00, Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
					bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.get_IsCompleted(&SStack_78,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
					if (!bVar2) {
						this.__1__state = 0x16;
						(this.__u__3).m_task = SStack_78.m_task;
						func_0x026009b8(&this.__u__3,0);
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchToMatch>d__325>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_FusionSession_<SwitchToMatch>d__325>__);
						return;
					}
		code_r0x02773020:
					bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_78,  Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
					if (!bVar2) {
						goto LAB_0277303c;
					}
				}
				bVar2 = false;
				goto LAB_02772404;
			}
		}
		bVar2 = true;
		LAB_02772404:
		this.__1__state = -2;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.SetResult(&this.__t__builder,bVar2,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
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

// Namespace: 
[CompilerGenerated]
private struct FusionSession.<UnloadMapScenes>d__93 : IAsyncStateMachine // TypeDefIndex: 434
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	private string[] <paths>5__2; // 0x20
	private AsyncOperation <free>5__3; // 0x28
	private int <i>5__4; // 0x30
	private AsyncOperation <op>5__5; // 0x38
	private YieldAwaitable.YieldAwaiter <>u__1; // 0x40

	// Methods

	private void MoveNext()
	{
		UnityEngine_SceneManagement_Scene_o scene;
		bool bVar1;
		int iVar2;
		System_String_array *pSVar3;
		System_String_o *value;
		UnityEngine_AsyncOperation_o *pUVar4;
		UnityEngine_AsyncOperation_o **ppUVar5;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_50 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_48 [8];
		UnityEngine_SceneManagement_Scene_o aUStack_38 [2];

		aUStack_38[0].m_Handle = 0;
		aSStack_48[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_50[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		if (this.__1__state == 0) {
			aSStack_48[0] = this.__u__1;
			this.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
			this.__1__state = -1;
			goto LAB_02774068;
		}
		if (this.__1__state == 1) {
			aSStack_48[0] = this.__u__1;
			this.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
			this.__1__state = -1;
			while( true ) {
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_48);
		LAB_02774264:
				pUVar4 = this._free_5__3;
				if ((pUVar4 == null) || (bVar1 = UnityEngine_AsyncOperation.get_isDone(pUVar4), bVar1)) break;
				if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				aSStack_50[0] = System_Threading_Tasks_Task.Yield();
				aSStack_48[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_50);
				if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_48);
				if (!bVar1) {
					this.__1__state = 1;
					this.__u__1 = aSStack_48[0];
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<UnloadMapScenes>d__93>(&this.__t__builder,aSStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<UnloadMapScenes>d__93>__);
					return;
				}
			}
			this.__1__state = -2;
			this._paths_5__2 = 0x0;
			func_0x026009b8(&this._paths_5__2,0);
			this._free_5__3 = 0x0;
			func_0x026009b8(&this._free_5__3,0);
			if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
			return;
		}
		pSVar3 = Wardraft_Maps_StartMapSettings.AllMapScenePaths();
		this._paths_5__2 = pSVar3;
		func_0x026009b8();
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_SceneManagement_SceneManager.get_sceneCount();
		do {
			iVar2 = iVar2 + -1;
			this._i_5__4 = iVar2;
			if (iVar2 < 0) {
				pUVar4 = UnityEngine_Resources.UnloadUnusedAssets();
				this._free_5__3 = pUVar4;
				func_0x026009b8();
				goto LAB_02774264;
			}
			if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aUStack_38[0] = UnityEngine_SceneManagement_SceneManager.GetSceneAt(iVar2);
			bVar1 = UnityEngine_SceneManagement_Scene.get_isLoaded(aUStack_38);
			if (bVar1) {
				pSVar3 = this._paths_5__2;
				value = UnityEngine_SceneManagement_Scene.get_path(aUStack_38);
				iVar2 = System_Array.IndexOf<object>(pSVar3,value, Method_System_Array_IndexOf<string>__);
				scene.m_Handle = aUStack_38[0].m_Handle;
				if (-1 < iVar2) {
					if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = UnityEngine_SceneManagement_SceneManager.UnloadSceneAsync(scene);
					this._op_5__5 = pUVar4;
					func_0x026009b8();
					while( true ) {
						ppUVar5 = &this._op_5__5;
						if ((*ppUVar5 == null) || (bVar1 = UnityEngine_AsyncOperation.get_isDone(*ppUVar5), bVar1)) break;
						if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						aSStack_50[0] = System_Threading_Tasks_Task.Yield();
						aSStack_48[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_50);
						if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_48);
						if (!bVar1) {
							this.__1__state = 0;
							this.__u__1 = aSStack_48[0];
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<UnloadMapScenes>d__93>(&this.__t__builder,aSStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionSession_<UnloadMapScenes>d__93>__);
							return;
						}
		LAB_02774068:
						if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2). cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_48);
					}
					*ppUVar5 = 0x0;
					func_0x026009b8(ppUVar5,0);
				}
			}
			iVar2 = this._i_5__4;
		} while( true );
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
[DefaultExecutionOrder(-900)]
public class FusionSession : MonoBehaviour, INetworkRunnerCallbacks, IPublicFacingInterface // TypeDefIndex: 435
{
	// Fields
	[CompilerGenerated]
	private static FusionSession <Main>k__BackingField; // 0x0
	[Header("Photon")]
	[Tooltip("Photon Fusion App ID (Shared Mode).")]
	public string AppId; // 0x20
	[Tooltip("Photon Voice App ID (its own app, not the Fusion one).")]
	public string VoiceAppId; // 0x28
	[Tooltip("Fixed region for every client (editor + Quest builds must match).")]
	public string Region; // 0x30
	public const string NetworkVersion = "63";
	public const string TestNetworkVersion;
	[Header("Player")]
	public Transform Head; // 0x38
	public Transform LeftHand; // 0x40
	public Transform RightHand; // 0x48
	public Color Colour; // 0x50
	[CompilerGenerated]
	private Dictionary<string, string> <Cosmetics>k__BackingField; // 0x60
	[Header("Networking")]
	public string DefaultQueue; // 0x68
	public int DefaultRoomLimit; // 0x70
	[Tooltip("Connect when this object starts.")]
	[Header("Other")]
	public bool ConnectOnAwake; // 0x74
	[Tooltip("Quick-join a session after connecting.")]
	public bool JoinRoomOnConnect; // 0x75
	public NetworkedPlayer LocalPlayer; // 0x78
	[CompilerGenerated]
	private NetworkRunner <Runner>k__BackingField; // 0x80
	[CompilerGenerated]
	private ConnectionState <State>k__BackingField; // 0x88
	[CompilerGenerated]
	private Action<NetworkRunner> LocalJoined; // 0x90
	[CompilerGenerated]
	private Action<int> PlayerJoined; // 0x98
	[CompilerGenerated]
	private Action<int> PlayerLeft; // 0xA0
	[CompilerGenerated]
	private Action SessionStarted; // 0xA8
	[CompilerGenerated]
	private Action SessionEnded; // 0xB0
	[CompilerGenerated]
	private static Action<string> SessionNameChanged; // 0x8
	public const string OfflineSessionName = "OFFLINE";
	private static string reportedSessionName; // 0x10
	private readonly Dictionary<PlayerRef, int> actors; // 0xB8
	private readonly HashSet<int> leftActors; // 0xC0
	private bool starting; // 0xC8
	private readonly HashSet<int> excluded; // 0xD0
	[CompilerGenerated]
	private static int <ExcludedCount>k__BackingField; // 0x18
	private bool switching; // 0xD8
	public static float StartLimitSeconds; // 0x1C
	public static int StartTimeouts; // 0x20
	private float changeEnd; // 0xDC
	private int changeId; // 0xE0
	private bool requestedMap; // 0xE4
	private float mapRequestedAt; // 0xE8
	[CompilerGenerated]
	private int <SessionInstance>k__BackingField; // 0xEC
	private float nextVoiceCheck; // 0xF0
	private float voiceDownSince; // 0xF4
	public static int VoiceReconnects; // 0x24
	private NetworkRunner hubRunner; // 0xF8
	private bool userLeaving; // 0x100
	private bool reconnectPrivate; // 0x101
	private string reconnectSession; // 0x108
	private int reconnectAttempt; // 0x110
	private float pausedAt; // 0x114
	private static readonly float[] ReconnectDelays; // 0x28
	private static readonly Func<bool> ReconnectHold; // 0x30
	private static readonly Func<bool> BetweenSessionsHook; // 0x38
	[CompilerGenerated]
	private string <LastDisconnectReason>k__BackingField; // 0x118
	public static int MasterHandoffs; // 0x40
	public static int MasterRequests; // 0x44
	public static int DeadSessionDrops; // 0x48
	public static int CloudLostEvents; // 0x4C
	public static float ActiveSeconds; // 0x50
	private readonly Dictionary<int, Vector3> headSeenAt; // 0x120
	private readonly Dictionary<int, float> headMovedAt; // 0x128
	private float nextActivitySample; // 0x130
	private NetworkRunner activityRunner; // 0x138
	public static float CloudRejoinSeconds; // 0x54
	public static float StallSeconds; // 0x58
	private bool cloudGaveUp; // 0x140
	private bool cloudLostPending; // 0x141
	private NetworkRunner cloudLostRunner; // 0x148
	private float cloudLostAt; // 0x150
	private int cloudLostTick; // 0x154
	private float lastWatchFrame; // 0x158
	private float lastProgressAt; // 0x15C
	private int lastServerTick; // 0x160
	private int tickMoves; // 0x164
	private bool tickSeen; // 0x168
	private bool unarmedLogged; // 0x169
	private NetworkRunner watchedRunner; // 0x170
	public static float NetHealthStallSeconds; // 0x5C
	public static int NetHealthStalls; // 0x60
	public static int NetHealthFreezes; // 0x64
	public static int NetHealthHighRtt; // 0x68
	private bool stallLogged; // 0x178
	private bool rttHigh; // 0x179
	private float nextRttCheck; // 0x17C
	private int lastRttMs; // 0x180
	private NetworkRunner droppedRunner; // 0x188
	private float droppedAt; // 0x190
	private bool sawOutOfSession; // 0x194
	private string knownSession; // 0x198
	private bool knownPrivate; // 0x1A0
	private NetworkRunner knownRunner; // 0x1A8
	private ShutdownReason lastStartFailure; // 0x1B0
	public static bool TestVoiceRefuse; // 0x6C
	private readonly HashSet<PlayerRef> departedRefs; // 0x1B8
	private readonly Dictionary<int, PlayerRef> activeByActor; // 0x1C0
	private int activeFrame; // 0x1C8
	private NetworkRunner activeRunner; // 0x1D0
	private int lastServerMs; // 0x1D8
	private NetworkRunner clockReadyRunner; // 0x1E0
	private string pendingNetReason; // 0x1E8
	public static bool FreshMergeEnabled; // 0x6D
	public static bool RoundEndMergeEnabled; // 0x6E
	public const int PubFallbackTries = 4;
	public const int PubBucketSeconds = 30;
	private static readonly HashSet<string> listedNames; // 0x70
	public static float BucketProbeSeconds; // 0x78
	public static bool LegacyNoBucketProbe; // 0x7C
	public static int BucketProbeJoins; // 0x80
	public static int BucketProbeMisses; // 0x84
	[CompilerGenerated]
	private static float <LastMergedAt>k__BackingField; // 0x88
	public static string LastMergeFrom; // 0x90
	public static string LastMergeTo; // 0x98
	public static string LastMergeKind; // 0xA0
	public static int MergesStarted; // 0xA8
	public static int MergesJoined; // 0xAC
	public static int MergesFellBack; // 0xB0
	public static int MergeOrdersSent; // 0xB4
	public static int MergeOrdersIgnored; // 0xB8
	public static int MergeTimeouts; // 0xBC
	public static int MergeEvaluations; // 0xC0
	public static int MergeLobbyReads; // 0xC4
	public static int MergeOriginReturns; // 0xC8
	[CompilerGenerated]
	private static int <LoneMerges>k__BackingField; // 0xCC
	public static readonly List<string> MergeLog; // 0xD0
	private float prevMergedAt; // 0x1F0
	private string announceMergedIn; // 0x1F8
	private readonly Dictionary<int, float> mergedInAt; // 0x200
	private string mergedInSession; // 0x208
	private const string MergeTransient = "(transient)";
	private int evalRun; // 0x210
	private float roomJoinedAt; // 0x214
	private string resultsTriggerKey; // 0x218
	private bool wasRoomAuthority; // 0x220
	private bool mergeHooked; // 0x221
	private string followedMove; // 0x228
	private string refusedMove; // 0x230
	private string notedMove; // 0x238
	private string mergeOrigin; // 0x240
	private string mergeMoveKey; // 0x248
	private string inPlaneCode; // 0x250
	public static bool LegacyPubPick; // 0xD8
	private string mergeTarget; // 0x258
	public static string EliminatedFrom; // 0xE0
	private static readonly HashSet<string> hostRemoved; // 0xE8
	[CompilerGenerated]
	private static int <HostRemovedTrips>k__BackingField; // 0xF0
	private static readonly HashSet<string> listedPubCodes; // 0xF8
	private int shownJoinable; // 0x260
	private int shownOpen; // 0x264
	private int shownPhase; // 0x268
	private float nextPropCheck; // 0x26C

	// Properties
	public static FusionSession Main { get; set; }
	public string GameVersion { get; }
	public Dictionary<string, string> Cosmetics { get; set; }
	public NetworkRunner Runner { get; set; }
	public ConnectionState State { get; set; }
	public bool IsOffline { get; }
	public bool InOnlineSession { get; }
	public bool InAnySession { get; }
	public string SessionName { get; }
	public string ReportedSessionName { get; }
	public static int ExcludedCount { get; set; }
	private string CurrentQueue { get; }
	private bool LimitPassed { get; }
	public int SessionInstance { get; set; }
	public bool LeavingSession { get; }
	public bool Reconnecting { get; }
	public bool BetweenSessions { get; }
	public string LastDisconnectReason { get; set; }
	public int LocalActor { get; }
	public int MasterActor { get; }
	public int ServerTimeMs { get; }
	public static float LastMergedAt { get; set; }
	public static bool MergedRecently { get; }
	public static int LoneMerges { get; set; }
	public static int HostRemovedTrips { get; set; }

	// Methods

	[CompilerGenerated]
	public static FusionSession get_Main()
	{
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionSession._Main_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Main(FusionSession value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_FusionSession_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		Wardraft_Network_FusionSession._Main_k__BackingField = value;
		pWVar4 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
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

	public string get_GameVersion()
	{
		return "63";
	}

	[CompilerGenerated]
	public Dictionary<string, string> get_Cosmetics()
	{
		return this._Cosmetics_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Cosmetics(Dictionary<string, string> value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_string__string__o **ppSVar4;

		ppSVar4 = &this._Cosmetics_k__BackingField;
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
	public NetworkRunner get_Runner()
	{
		return this._Runner_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Runner(NetworkRunner value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Fusion_NetworkRunner_o **ppFVar4;

		ppFVar4 = &this._Runner_k__BackingField;
		*ppFVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppFVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppFVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public ConnectionState get_State()
	{
		return this._State_k__BackingField;
	}

	[CompilerGenerated]
	private void set_State(ConnectionState value)
	{
		this._State_k__BackingField = value;
		return;
	}

	public bool get_IsOffline()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Fusion_Simulation_o *pFVar2;
		Fusion_NetworkRunner_o *pFVar3;

		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (bVar1) {
			pFVar3 = this._Runner_k__BackingField;
			pFVar2 = pFVar3._simulation;
			if ((pFVar2 == null) || (pFVar2._mode != 2)) {
				bVar1 = false;
			}
			else {
				if (pFVar2._config == null) {
					ThrowNullReferenceException(pFVar3,0);
				}
				bVar1 = pFVar2._config.PlayerCount == 1;
			}
			return bVar1;
		}
		return false;
	}

	public bool get_InOnlineSession()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Fusion_NetworkRunner_o *x;

		x = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this._Runner_k__BackingField == null) {
		LAB_02742fd8:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
			if (bVar1) {
				if (this._Runner_k__BackingField == null) goto LAB_02742fd8;
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(this._Runner_k__BackingField);
				if (!bVar1) {
					return this._State_k__BackingField == 4;
				}
			}
		}
		return false;
	}

	public bool get_InAnySession()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Fusion_NetworkRunner_o *x;

		x = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
			if (bVar1) {
				return this._State_k__BackingField == 4;
			}
		}
		return false;
	}

	public string get_SessionName()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		longlong *plVar2;
		System_Action_NetworkRunner__o *pSVar3;
		Fusion_NetworkRunner_o *x;

		x = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pSVar3 = this._Runner_k__BackingField[1]._onGameStartAction;
			plVar2 = (longlong *)&"";
			if ((pSVar3 != null) && ((char)pSVar3.delegate_trampoline != '\0')) {
				plVar2 = &pSVar3.method_ptr;
			}
		}
		else {
			plVar2 = (longlong *)&"";
		}
		return *plVar2;
	}

	[CompilerGenerated]
	public void add_LocalJoined(Action<NetworkRunner> value)
	{
		System_Action_NetworkRunner__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__o *pSVar5;
		System_Action_NetworkRunner__o *a;

		a = this.LocalJoined;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<NetworkRunner>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<NetworkRunner>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.LocalJoined,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_LocalJoined(Action<NetworkRunner> value)
	{
		System_Action_NetworkRunner__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__o *pSVar5;
		System_Action_NetworkRunner__o *source;

		source = this.LocalJoined;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<NetworkRunner>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<NetworkRunner>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.LocalJoined,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_PlayerJoined(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.PlayerJoined;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerJoined,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_PlayerJoined(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.PlayerJoined;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerJoined,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_PlayerLeft(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.PlayerLeft;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerLeft,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_PlayerLeft(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.PlayerLeft;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerLeft,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_SessionStarted(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.SessionStarted;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SessionStarted,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_SessionStarted(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.SessionStarted;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SessionStarted,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_SessionEnded(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.SessionEnded;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SessionEnded,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_SessionEnded(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.SessionEnded;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SessionEnded,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public static void add_SessionNameChanged(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *a;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		a = Wardraft_Network_FusionSession.SessionNameChanged;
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
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Network_FusionSession. SessionNameChanged,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_SessionNameChanged(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *source;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		source = Wardraft_Network_FusionSession.SessionNameChanged;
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
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Network_FusionSession. SessionNameChanged,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public string get_ReportedSessionName()
	{
		bool bVar1;
		System_String_o *value;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_String_o **ppSVar2;
		Fusion_NetworkRunner_o *__this_00;

		__this_00 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if ((bVar1) && (this._State_k__BackingField == 4)) {
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00);
				if (!bVar1) {
					value = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
					bVar1 = System_String.IsNullOrEmpty(value);
					if (bVar1) {
						return 0x0;
					}
					return value;
				}
				ppSVar2 = &"OFFLINE";
				goto LAB_02753adc;
			}
		}
		ppSVar2 = &"";
		LAB_02753adc:
		return *ppSVar2;
	}

	private void ReportSessionName()
	{
		bool bVar1;
		System_String_o *a;
		System_String_o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		Wardraft_Network_FusionSession_o *x;
		System_Action_string__o *pSVar3;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar3 = Wardraft_Network_FusionSession.SessionNameChanged;
		if (pSVar3 != null) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_01;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			}
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,this);
			if ((!bVar1) && (a = Wardraft_Network_FusionSession.get_ReportedSessionName(this,method_00), a != null)) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_String.op_Equality(a,Wardraft_Network_FusionSession. reportedSessionName);
				if (!bVar1) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar2 = &Wardraft_Network_FusionSession.reportedSessionName;
					*ppSVar2 = a;
					func_0x026009b8(ppSVar2,a);
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,a,pSVar3.method);
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public static int get_ExcludedCount()
	{
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionSession._ExcludedCount_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ExcludedCount(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		Wardraft_Network_FusionSession._ExcludedCount_k__BackingField = value;
		return;
	}

	public static bool IsExcludedActor(int actor)
	{
		undefined4 uVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		System_Collections_Generic_HashSet_int__o *pSVar7;
		VirtualInvokeData *pVVar8;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Il2CppClass *pIVar9;
		System_Int32_array *pSVar10;
		ulonglong uVar11;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar12;
		ulong uVar13;
		int *piVar14;
		Wardraft_Network_FusionSession_o *pWVar15;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar16;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar17;
		int iVar18;
		uint uVar19;

		if (0 < actor) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_02;
			}
			pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar15,null);
			if (bVar5) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar4 = Method_System_Collections_Generic_HashSet<int>_Contains__;
				pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if (pSVar7._buckets != null) {
					iVar6 = FUN_04683804(pSVar7,actor, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<int>_Contains__ + 0x20) + 0xc0) + 0xb0));
					pSVar10 = pSVar7._buckets;
					if (pSVar10 == null) {
		LAB_0467f0dc:
						ThrowNullReferenceException();
					}
					uVar19 = (uint)pSVar10.Length;
					iVar18 = 0;
					if (uVar19 != 0) {
						iVar18 = iVar6 / (int)uVar19;
					}
					uVar3 = iVar6 - iVar18 * uVar19;
					if (uVar19 <= uVar3) {
		LAB_0467f09c:
						ThrowIndexOutOfRangeException();
					}
					uVar19 = pSVar10[(int)uVar3] - 1;
					if (-1 < (int)uVar19) {
						pSVar17 = pSVar7._slots;
						if (pSVar17 == null) goto LAB_0467f0dc;
						uVar11 = pSVar17.Length;
						iVar18 = 0;
						do {
							if ((uint)uVar11 <= uVar19) goto LAB_0467f09c;
							if ((&pSVar17[0].hashCode)[(ulong)uVar19 * 3] == iVar6) {
								pSVar16 = pSVar7._comparer;
								if (pSVar16 == null) goto LAB_0467f0dc;
								pIVar9 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x20);
								uVar1 = *(undefined4 *)((long)&pSVar17[0].value + (ulong)uVar19 * 0xc);
								if (((pIVar9._2).field_0x6d & 1) == 0) {
									pIVar9 = func_0x025e34b4(pIVar9);
								}
								pSVar12 = pSVar16.klass;
								uVar2._0_1_ = (pSVar12._2).rank;
								uVar2._1_1_ = (pSVar12._2).minimumAlignment;
								uVar13 = (ulong)uVar2;
								if (uVar13 != 0) {
									piVar14 = &((pSVar12._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == pIVar9)
										{
											pVVar8 = pSVar12.vtable + *piVar14;
											goto LAB_0467f038;
										}
										uVar13 = uVar13 - 1;
										piVar14 = piVar14 + 4;
									} while (uVar13 != 0);
								}
								pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar16,pIVar9,0);
		LAB_0467f038:
								uVar13 = (*pVVar8.methodPtr)(pSVar16,uVar1,actor,pVVar8.method);
								if ((uVar13 & 1) != 0) {
									return true;
								}
								uVar11 = pSVar17.Length;
							}
							if ((int)(uint)uVar11 <= iVar18) {
								func_0x02600a20(&System_InvalidOperationException_TypeInfo);
								this = func_0x02600c80();
								message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(this,message);
								FUN_02600b5c(this,pMVar4);
							}
							if ((uint)uVar11 <= uVar19) goto LAB_0467f09c;
							uVar19 = (&pSVar17[0].next)[(ulong)uVar19 * 3];
							iVar18 = iVar18 + 1;
						} while (-1 < (int)uVar19);
					}
				}
				return false;
			}
		}
		return false;
	}

	public bool Exclude(int actor, string why)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Action_int__o *pSVar4;
		Fusion_NetworkRunner_o *__this_00;
		undefined1 auVar5 [16];
		int iStack_44;

		__this_00 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if (__this_00 == null) {
		LAB_02754088:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if (bVar1) {
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00);
				if (actor < 1) {
					return false;
				}
				if (bVar1) {
					return false;
				}
				iVar2 = Wardraft_Network_FusionSession.get_LocalActor(this,method_00);
				if (iVar2 != actor) {
					if (this.excluded != null) {
						bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.excluded,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
						if (bVar1) {
							return false;
						}
						if (this.excluded != null) {
							System_Collections_Generic_HashSet<int>.Add(this.excluded,actor, Method_System_Collections_Generic_HashSet<int>_Add__);
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = Wardraft_Network_FusionSession. _ExcludedCount_k__BackingField;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Network_FusionSession._ExcludedCount_k__BackingField = iVar2 + 1;
							this.activeFrame = -1;
							iStack_44 = actor;
							auVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
							pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this,auVar5._8_8_);
							pSVar3 = System_String.Format("[Network] actor {0} excluded on this machine for the rest of '{1}' ({2}).",auVar5._0_8_,pSVar3, why);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.LogWarning(pSVar3);
							if (this.leftActors != null) {
								method_02 = Method_System_Collections_Generic_HashSet<int>_Contains__;
								bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.leftActors,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
								if (!bVar1) {
									pSVar4 = this.PlayerLeft;
									method_01 = extraout_x1;
									if (pSVar4 != null) {
										method_02 = pSVar4.method;
										(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,actor);
										method_01 = extraout_x1_00;
									}
									Wardraft_Network_FusionSession.MergeOnPlayerLeft(this,method_01);
								}
								Wardraft_Network_FusionSession.CheckExcludedMaster(this,"exclusion",method_02);
								return true;
							}
						}
					}
					goto LAB_02754088;
				}
			}
		}
		return false;
	}

	private void Start()
	{
		bool bVar1;
		int dest;
		System_Func_bool__o **ppSVar2;
		UnityEngine_Object_o *target;
		Fusion_NetworkRunner_CloudConnectionLostHandler_o *pFVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_Dictionary_string__string__o *pSVar5;
		System_Func_Destination__Task_bool___o *__this_00;
		System_Func_Destination__Task_bool___o **ppSVar6;
		System_Func_T1__T2__TResult__o *pSVar7;
		System_Func_Destination__int__Task_string___o **ppSVar8;
		System_Func_string__string__Task_PubInfo___o **ppSVar9;
		System_String_o *pSVar10;
		undefined8 *puVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 uVar12;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		long lVar13;
		ulong uVar14;
		int *piVar15;
		System_Func_bool__o *pSVar16;
		Wardraft_Network_FusionSession_o *pWVar17;
		Fusion_NetworkRunner_CloudConnectionLostHandler_o *a;
		UnityEngine_ILogger_o *pUVar18;
		Wardraft_Network_FusionSession___c_o *object;
		UnityEngine_Color_o UVar19;

		if ((Wardraft_Network_FusionSession_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_<>c_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar16 = Wardraft_Network_FusionSession_<>c.__9__73_0;
		if (pSVar16 == null) {
			if ((Wardraft_Network_FusionSession_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_<>c_TypeInfo,method);
			}
			object = Wardraft_Network_FusionSession_<>c.__9;
			pSVar16 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar16,object, (longlong)Method_Wardraft_Network_FusionSession_<>c_<Start>b__73_0__, 0x0);
			ppSVar2 = &Wardraft_Network_FusionSession_<>c.__9__73_0;
			*ppSVar2 = pSVar16;
			func_0x026009b8(ppSVar2,pSVar16);
			method = extraout_x1_01;
		}
		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo,method);
		}
		ppSVar2 = &Wardraft_Loading_NetNotice.OnlineNow;
		*ppSVar2 = pSVar16;
		func_0x026009b8(ppSVar2,pSVar16);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar16 = Wardraft_Network_FusionSession.BetweenSessionsHook;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo);
		}
		ppSVar2 = &Wardraft_Combat_LocalPlayerLife.SessionDown;
		*ppSVar2 = pSVar16;
		func_0x026009b8(ppSVar2,pSVar16);
		pSVar16 = Wardraft_Network_FusionSession.BetweenSessionsHook;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar2 = &Wardraft_Match_MatchDirector.SessionRejoining;
		*ppSVar2 = pSVar16;
		func_0x026009b8(ppSVar2,pSVar16);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar17 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar17,null);
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_FusionSession._Main_k__BackingField = this;
			func_0x026009b8(Wardraft_Network_FusionSession_TypeInfo.static_fields,this);
			target =  UnityEngine_Component.get_gameObject(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			a = Fusion_NetworkRunner.CloudConnectionLost;
			pFVar3 =  func_0x02600c80(Fusion_NetworkRunner_CloudConnectionLostHandler_TypeInfo);
			Fusion_NetworkRunner_CloudConnectionLostHandler.ctor(pFVar3,this, (longlong)Method_Wardraft_Network_FusionSession_OnCloudConnectionLost__);
			pFVar3 =  System_Delegate.Combine(a,pFVar3);
			if ((pFVar3 == null) || (pFVar3.klass == Fusion_NetworkRunner_CloudConnectionLostHandler_TypeInfo)) {
				Fusion_NetworkRunner.CloudConnectionLost = pFVar3;
				if ((pFVar3 == null) || (pFVar3.klass == Fusion_NetworkRunner_CloudConnectionLostHandler_TypeInfo)) {
					func_0x026009b8(Fusion_NetworkRunner_TypeInfo.static_fields,pFVar3);
					pSVar4 = UnityEngine_PlayerPrefs.GetString("Colour");
					bVar1 = System_String.IsNullOrEmpty(pSVar4);
					if (!bVar1) {
						pSVar4 = UnityEngine_PlayerPrefs.GetString("Colour");
						UVar19 = UnityEngine_JsonUtility.FromJson<Color>(pSVar4, Method_UnityEngine_JsonUtility_FromJson<Color>__);
						(this.Colour).r = UVar19.r;
						(this.Colour).g = UVar19.g;
						(this.Colour).b = UVar19.b;
						(this.Colour).a = UVar19.a;
					}
					pSVar4 = UnityEngine_PlayerPrefs.GetString("Cosmetics");
					bVar1 = System_String.IsNullOrEmpty(pSVar4);
					if (!bVar1) {
						pSVar5 = Photon_VR_Saving_PhotonVRValueSaver.GetDictionary("Cosmetics");
						this._Cosmetics_k__BackingField = pSVar5;
						func_0x026009b8();
					}
					pSVar4 = this.AppId;
					pSVar10 = this.VoiceAppId;
					if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_PhotonAuth.RegisterApps(pSVar4,pSVar10);
					__this_00 =  func_0x02600c80(System_Func<Destination,_Task<bool>>_TypeInfo);
					System_Func<Int32Enum,_object>.ctor(__this_00,this, (longlong)Method_Wardraft_Network_FusionSession_SwitchTo__, 0x0);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar6 = &Wardraft_CargoPlane_Destinations.Switcher;
					*ppSVar6 = __this_00;
					func_0x026009b8(ppSVar6,__this_00);
					pSVar7 =  func_0x02600c80(System_Func<Destination,_int,_Task<string>>_TypeInfo);
					System_Func<Int32Enum,_int,_object>.ctor(pSVar7,0x0, (longlong)Method_Wardraft_Network_FusionSession_FindOpenMatch__, 0x0);
					ppSVar8 = &Wardraft_CargoPlane_Destinations.MatchFinder;
					*ppSVar8 = pSVar7;
					func_0x026009b8(ppSVar8,pSVar7);
					pSVar7 =  func_0x02600c80(System_Func<string,_string,_Task<PubInfo>>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar7,0x0, (longlong)Method_Wardraft_Network_FusionSession_ProbePub__, 0x0);
					ppSVar9 = &Wardraft_CargoPlane_Destinations.PubProbe;
					*ppSVar9 = pSVar7;
					func_0x026009b8(ppSVar9,pSVar7);
					if (this.ConnectOnAwake != false) {
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar17 = Wardraft_Network_FusionSession._Main_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(pWVar17,null);
						if (!bVar1) {
							bVar1 = System_String.IsNullOrEmpty(pWVar17.AppId);
							if ((bVar1) || (bVar1 = System_String.IsNullOrEmpty(pWVar17.VoiceAppId), bVar1))
							{
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.LogError("Please input an app id");
							}
							else {
								pSVar4 = " VoiceAppId: ";
								pSVar10 = System_String.Concat("Connecting - AppId: ",pWVar17.AppId," VoiceAppId: ", pWVar17.VoiceAppId);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar10);
								if (pWVar17.JoinRoomOnConnect != false) {
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									dest = Wardraft_CargoPlane_Destinations.get_Current();
									Wardraft_Network_FusionSession.StartDestination(pWVar17,dest,pSVar4);
								}
							}
						}
						return;
					}
					return;
				}
			}
			ThrowInvalidCastException(pFVar3);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = "There can't be multiple FusionSessions in a scene";
		uVar12 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar12 = extraout_x1_03;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar18 = UnityEngine_Debug.s_Logger;
		lVar13 = *(long *)pUVar18;
		uVar14 = (ulong)*(ushort *)(lVar13 + 0x12e);
		if (uVar14 != 0) {
			piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar15 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar11 = (undefined8 *)(lVar13 + (long)(*piVar15 + 3) * 0x10 + 0x138);
					goto LAB_054392a0;
				}
				uVar14 = uVar14 - 1;
				piVar15 = piVar15 + 4;
			} while (uVar14 != 0);
		}
		puVar11 = (undefined8 *)func_0x025e35b8(pUVar18,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar11)(pUVar18,0,pSVar4,puVar11[1]);
		return;
	}

	private string get_CurrentQueue()
	{
		int iVar1;
		MethodInfo *extraout_x1;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		iVar1 = Wardraft_CargoPlane_Destinations.get_Current();
		pSVar2 = this.DefaultQueue;
		if (iVar1 != 2) {
			if (iVar1 == 4) {
				ppSVar3 = &"Deathmatch";
			}
			else {
				ppSVar3 = &"Plane";
			}
			pSVar2 = *ppSVar3;
		}
		return pSVar2;
	}

	private int OpenChange(bool own)
	{
		int iVar1;
		float fVar2;
		float fVar3;

		if ((own) || (this.changeEnd < 0.0)) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar2 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar3 = Wardraft_Network_FusionSession.StartLimitSeconds;
			iVar1 = this.changeId + 1;
			this.changeId = iVar1;
			this.changeEnd = fVar2 + fVar3;
		}
		else {
			iVar1 = 0;
		}
		return iVar1;
	}

	private void CloseChange(int id)
	{
		if ((id != 0) && (this.changeId == id)) {
			this.changeEnd = -1.0;
		}
		return;
	}

	private bool get_LimitPassed()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		float fVar2;

		if (0.0 <= this.changeEnd) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			}
			fVar2 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
			bVar1 = this.changeEnd <= fVar2;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<InTime>d__85))]
	private Task<bool> InTime(Task step)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_98;
		Wardraft_Network_FusionSession__InTime_d__85_o WStack_80;

		WStack_80.__4__this = 0x0;
		WStack_80.step = 0x0;
		WStack_80.__u__2.m_task = 0x0;
		WStack_80.__u__1.m_task = 0x0;
		WStack_80.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_80.__1__state = 0;
		WStack_80._4_4_ = 0;
		WStack_80.__t__builder.m_task = 0x0;
		WStack_80.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Create(&SStack_98,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
		__this_00 =  ((ulong)&WStack_80 | 8);
		WStack_80.__t__builder.m_coreState.m_defaultContextAction = SStack_98.m_coreState.m_defaultContextAction;
		WStack_80.__t__builder.m_coreState.m_stateMachine = SStack_98.m_coreState.m_stateMachine;
		WStack_80.__t__builder.m_task = SStack_98.m_task;
		func_0x026009b8(__this_00,0);
		WStack_80.__4__this = this;
		func_0x026009b8(&WStack_80.__4__this,this);
		WStack_80.step = step;
		func_0x026009b8(&WStack_80.step,step);
		WStack_80.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Start<FusionSession_<InTime>d__85>(__this_00,&WStack_80,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<FusionSession_<InTime>d__85>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.get_Task(__this_00,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<LimitWatch>d__86))]
	private Task LimitWatch(Task step)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
		Wardraft_Network_FusionSession__LimitWatch_d__86_o WStack_70;

		WStack_70.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		WStack_70._49_7_ = 0;
		WStack_70.__t__builder.m_builder.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_70.__4__this = 0x0;
		WStack_70.step = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_70.__1__state = 0;
		WStack_70._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_88);
		__this_00 = ((ulong)&WStack_70 | 8);
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_88.m_builder.m_coreState.m_defaultContextAction;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_88.m_builder.m_coreState.m_stateMachine;
		WStack_70.__t__builder.m_builder.m_task = SStack_88.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_70.__4__this = this;
		func_0x026009b8(&WStack_70.__4__this,this);
		WStack_70.step = step;
		func_0x026009b8(&WStack_70.step,step);
		WStack_70.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<LimitWatch>d__86>(__this_00,&WStack_70,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<LimitWatch>d__86>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	private void StartTimedOut(string what)
	{
		Il2CppObject *arg1;
		System_String_o *pSVar1;
		MethodInfo *method_00;
		Wardraft_Network_FusionSession_StaticFields *pWVar2;
		Fusion_ShutdownReason_c *pFStack_58;
		undefined8 uStack_50;
		undefined4 uStack_48;
		float fStack_34;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
		pWVar2.StartTimeouts = pWVar2.StartTimeouts + 1;
		this.lastStartFailure = 0xe;
		this._State_k__BackingField = 0;
		fStack_34 = pWVar2.StartLimitSeconds;
		arg1 = func_0x02600b74(float_TypeInfo,&fStack_34);
		pSVar1 = System_String.Format("[Network] {0} not done within the {1:F0} s limit (active time): given up (PhotonCloudTimeout).",what,arg1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(pSVar1);
		pFStack_58 = Fusion_ShutdownReason_TypeInfo;
		uStack_50 = 0xffffffffffffffff;
		uStack_48 = 0xe;
		pSVar1 = System_Enum.ToString(&pFStack_58);
		Wardraft_Network_FusionSession.ShowStartFailure(pSVar1,method_00);
		return;
	}

	[AsyncStateMachine(typeof(FusionSession.<LeaveRunner>d__88))]
	private Task LeaveRunner()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
		Wardraft_Network_FusionSession__LeaveRunner_d__88_o WStack_70;

		WStack_70.__u__1.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_70._r_5__2 = 0x0;
		WStack_70.__4__this = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_70.__1__state = 0;
		WStack_70._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_88);
		__this_00 = ((ulong)&WStack_70 | 8);
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_88.m_builder.m_coreState.m_defaultContextAction;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_88.m_builder.m_coreState.m_stateMachine;
		WStack_70.__t__builder.m_builder.m_task = SStack_88.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_70.__4__this = this;
		func_0x026009b8(&WStack_70.__4__this,this);
		WStack_70.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<LeaveRunner>d__88>(__this_00,&WStack_70,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<LeaveRunner>d__88>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<SwitchTo>d__89))]
	private Task<bool> SwitchTo(Destination dest)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_a8;
		Wardraft_Network_FusionSession__SwitchTo_d__89_o WStack_90;

		WStack_90.__u__2.m_task = 0x0;
		WStack_90.dest = 0;
		WStack_90._change_5__2 = 0;
		WStack_90.__4__this = 0x0;
		WStack_90.__u__1.m_task = 0x0;
		WStack_90._wasOffline_5__3 = false;
		WStack_90._localIfUnreachable_5__4 = false;
		WStack_90._50_6_ = 0;
		WStack_90.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_90.__1__state = 0;
		WStack_90._4_4_ = 0;
		WStack_90.__t__builder.m_task = 0x0;
		WStack_90.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Create(&SStack_a8,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
		__this_00 =  ((ulong)&WStack_90 | 8);
		WStack_90.__t__builder.m_coreState.m_defaultContextAction = SStack_a8.m_coreState.m_defaultContextAction;
		WStack_90.__t__builder.m_coreState.m_stateMachine = SStack_a8.m_coreState.m_stateMachine;
		WStack_90.__t__builder.m_task = SStack_a8.m_task;
		func_0x026009b8(__this_00,0);
		WStack_90.__4__this = this;
		func_0x026009b8(&WStack_90.__4__this,this);
		WStack_90.dest = dest;
		WStack_90.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Start<FusionSession_<SwitchTo>d__89>(__this_00,&WStack_90,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<FusionSession_<SwitchTo>d__89>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.get_Task(__this_00,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<PartyCodePlaneOffline>d__90))]
	private Task<bool> PartyCodePlaneOffline()
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_78;
		Wardraft_Network_FusionSession__PartyCodePlaneOffline_d__90_o WStack_60;

		WStack_60.__t__builder.m_task = 0x0;
		WStack_60.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_60.__u__1.m_task = 0x0;
		WStack_60.__4__this = 0x0;
		WStack_60.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_60.__1__state = 0;
		WStack_60._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Create(&SStack_78,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
		__this_00 =  ((ulong)&WStack_60 | 8);
		WStack_60.__t__builder.m_coreState.m_defaultContextAction = SStack_78.m_coreState.m_defaultContextAction;
		WStack_60.__t__builder.m_coreState.m_stateMachine = SStack_78.m_coreState.m_stateMachine;
		WStack_60.__t__builder.m_task = SStack_78.m_task;
		func_0x026009b8(__this_00,0);
		WStack_60.__4__this = this;
		func_0x026009b8(&WStack_60.__4__this,this);
		WStack_60.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Start<FusionSession_<PartyCodePlaneOffline>d__90>(__this_00,&WStack_60,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<FusionSession_<PartyCodePlaneOffline>d__90>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.get_Task(__this_00,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<StartDestination>d__91))]
	private Task StartDestination(Destination dest)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
		Wardraft_Network_FusionSession__StartDestination_d__91_o WStack_70;

		WStack_70.__u__1.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_70.__4__this = 0x0;
		WStack_70.dest = 0;
		WStack_70._36_4_ = 0;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_70.__1__state = 0;
		WStack_70._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_88);
		__this_00 = ((ulong)&WStack_70 | 8);
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_88.m_builder.m_coreState.m_defaultContextAction;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_88.m_builder.m_coreState.m_stateMachine;
		WStack_70.__t__builder.m_builder.m_task = SStack_88.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_70.__4__this = this;
		func_0x026009b8(&WStack_70.__4__this,this);
		WStack_70.dest = dest;
		WStack_70.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartDestination>d__91>(__this_00,&WStack_70,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartDestination>d__91>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	private int SessionPlayerCount()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		System_Action_NetworkRunner__o *pSVar2;
		Fusion_NetworkRunner_o *x;

		x = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this._Runner_k__BackingField == null) {
		LAB_027559a8:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
			if (bVar1) {
				if (this._Runner_k__BackingField == null) goto LAB_027559a8;
				pSVar2 = this._Runner_k__BackingField[1]._onGameStartAction;
				if ((pSVar2 != null) && ((char)pSVar2.delegate_trampoline != '\0')) {
					return (int)pSVar2.method;
				}
			}
		}
		return 0;
	}

	[AsyncStateMachine(typeof(FusionSession.<UnloadMapScenes>d__93))]
	private static Task UnloadMapScenes()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *this;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
		Wardraft_Network_FusionSession__UnloadMapScenes_d__93_o WStack_70;

		WStack_70.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		WStack_70._65_7_ = 0;
		WStack_70._free_5__3 = 0x0;
		WStack_70._paths_5__2 = 0x0;
		WStack_70._op_5__5 = 0x0;
		WStack_70._i_5__4 = 0;
		WStack_70._52_4_ = 0;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_70.__1__state = 0;
		WStack_70._4_4_ = 0;
		WStack_70.__t__builder.m_builder.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_88);
		this = ((ulong)&WStack_70 | 8);
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_88.m_builder.m_coreState.m_defaultContextAction;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_88.m_builder.m_coreState.m_stateMachine;
		WStack_70.__t__builder.m_builder.m_task = SStack_88.m_builder.m_task;
		func_0x026009b8(this,0);
		WStack_70.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<UnloadMapScenes>d__93>(this,&WStack_70,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<UnloadMapScenes>d__93>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(this);
		return pSVar1;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this.userLeaving = true;
		this.reconnectSession = 0x0;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this.reconnectSession >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this.reconnectSession >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void OnApplicationQuit()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this.userLeaving = true;
		this.reconnectSession = 0x0;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this.reconnectSession >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this.reconnectSession >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Update()
	{
		long lVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_ByReference_T__o SVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar6;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *__this_00;
		ulong uVar7;
		float fVar8;
		System_ReadOnlySpan_SceneRef__o SVar9;
		UnityEngine_SceneManagement_Scene_o aUStack_128 [2];
		Fusion_SceneRef_o aFStack_120 [2];
		Fusion_NetworkSceneInfo_o aFStack_118 [16];
		long lStack_58;

		lVar1 = tpidr_el0;
		lStack_58 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(aFStack_118,0,0xc0);
		aFStack_120[0].RawValue = 0;
		aUStack_128[0].m_Handle = 0;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,this);
		if (!bVar2) {
			Wardraft_Network_FusionSession.ReportSessionName(this,method_00);
			Wardraft_Network_FusionSession.MergeTick(this,method_01);
			__this_00 = this._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar6 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar2) {
				bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00);
				if (bVar2) {
					Wardraft_Network_FusionSession.NoteKnownSession(this,__this_00,pMVar6);
					Wardraft_Network_FusionSession.SampleRemoteActivity(this,__this_00,pMVar6);
					bVar2 = Wardraft_Network_FusionSession.ConnectionWatchdog(this,__this_00,pMVar6);
					if (!bVar2) {
						pMVar6 = 0x0;
						bVar2 = Fusion_NetworkRunner.TryGetSceneInfo(__this_00,aFStack_118);
						if ((bVar2) && (iVar4 = Fusion_NetworkSceneInfo.get_SceneCount(aFStack_118), 0 < iVar4)) {
							SVar9 = Fusion_NetworkSceneInfo.get_Scenes(aFStack_118);
							SVar5 = SVar9._pointer._value;
							if (SVar9._length < 1) {
								bVar2 = false;
							}
							else {
								bVar2 = false;
								uVar7 = SVar9._8_8_ & 0xffffffff;
								do {
									aFStack_120[0].RawValue = *(uint *)SVar5._value;
									bVar3 = Fusion_SceneRef.get_IsIndex(aFStack_120);
									if (bVar3) {
										iVar4 = Fusion_SceneRef.get_AsIndex(aFStack_120);
										if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_SceneManagement_SceneManager_TypeInfo);
										}
										aUStack_128[0] = UnityEngine_SceneManagement_SceneManager.GetSceneByBuildIndex(iVar4);
										bVar3 = UnityEngine_SceneManagement_Scene.IsValid(aUStack_128);
										if ((!bVar3) || (bVar3 = UnityEngine_SceneManagement_Scene.get_isLoaded(aUStack_128), !bVar3)) {
											bVar2 = true;
										}
									}
									uVar7 = uVar7 - 1;
									SVar5._value = SVar5._value + 4;
								} while (uVar7 != 0);
							}
						}
						else {
							bVar2 = false;
							if (this.requestedMap != false) {
								fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
								bVar2 = fVar8 - this.mapRequestedAt < 10.0;
							}
						}
						Wardraft_Maps_MapState.Pending = bVar2;
						Wardraft_Network_FusionSession.VoiceWatchdog(this,__this_00,pMVar6);
					}
					goto LAB_02755f44;
				}
			}
			if (this.starting == false) {
				Wardraft_Maps_MapState.Pending = false;
			}
			this.lastWatchFrame = -1.0;
		}
		LAB_02755f44:
		if (*(long *)(lVar1 + 0x28) == lStack_58) {
			return;
		}
		FUN_05699c00();
	}

	[CompilerGenerated]
	public int get_SessionInstance()
	{
		return this._SessionInstance_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SessionInstance(int value)
	{
		this._SessionInstance_k__BackingField = value;
		return;
	}

	private void VoiceWatchdog(NetworkRunner r)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Network_FusionSession_c *method_00;
		Photon_Voice_Unity_VoiceConnection_o *__this_00;
		System_String_o *pSVar4;
		float fVar5;
		float fVar6;
		undefined1 auVar7 [16];
		int iStack_34;

		fVar5 = UnityEngine_Time.get_unscaledTime();
		if (fVar5 < this.nextVoiceCheck) {
			return;
		}
		fVar5 = UnityEngine_Time.get_unscaledTime();
		this.nextVoiceCheck = fVar5 + 3.0;
		if (r != null) {
			bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(r);
			if ((((!bVar2) && (this._State_k__BackingField == 4)) && (this.userLeaving == false)) && (this.starting == false)) {
				method_00 = Wardraft_Network_FusionSession_TypeInfo;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar2 = Wardraft_Network_FusionSession.InCodeVoice(method_00);
				if (!bVar2) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Network_FusionSession.TestVoiceRefuse == false) {
						__this_00 =  UnityEngine_Component.GetComponent<object>(r,  Method_UnityEngine_Component_GetComponent<FusionVoiceClient>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
						if (bVar2) {
							return;
						}
						if (__this_00 == null) goto LAB_02757948;
						if (__this_00.client == null) {
							return;
						}
						iVar3 = Photon_Voice_Unity_VoiceConnection.get_ClientState(__this_00);
						if ((iVar3 == 0) || (iVar3 == 0xe)) {
							fVar6 = this.voiceDownSince;
							fVar5 = UnityEngine_Time.get_unscaledTime();
							if (fVar6 < 0.0) {
								this.voiceDownSince = fVar5;
								return;
							}
							if (fVar5 - this.voiceDownSince < 3.0) {
								return;
							}
							this.voiceDownSince = -1.0;
							__this_00.field_0xdd = 1;
							bVar2 = Photon_Voice_VoiceFollowClient.ConnectAndJoinRoom(__this_00);
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
							}
							Wardraft_Network_FusionSession.VoiceReconnects = Wardraft_Network_FusionSession.VoiceReconnects + 1;
							iStack_34 = iVar3;
							auVar7 = func_0x02600b74(Photon_Realtime_ClientState_TypeInfo,&iStack_34);
							pSVar4 = Wardraft_Network_FusionSession.get_SessionName(this,auVar7._8_8_);
							ppSVar1 = &"ok";
							if (!bVar2) {
								ppSVar1 = &"FAILED";
							}
							pSVar4 = System_String.Format("[Network] Voice: the voice connection was down ({0}): reconnecting to '{1}_voice': {2}",auVar7._0_8_,pSVar4, *ppSVar1);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar4);
							if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Voice_VoiceRecovery.RequestRestart("voice reconnected");
							return;
						}
					}
				}
			}
			this.voiceDownSince = -1.0;
			return;
		}
		LAB_02757948:
		ThrowNullReferenceException();
	}

	public static bool Connect()
	{
		bool bVar1;
		int dest;
		System_String_o *message;
		System_String_o *method_00;
		Wardraft_Network_FusionSession_o *this;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar1) {
			bVar1 = System_String.IsNullOrEmpty(this.AppId);
			if ((!bVar1) && (bVar1 = System_String.IsNullOrEmpty(this.VoiceAppId), !bVar1)) {
				method_00 = " VoiceAppId: ";
				message = System_String.Concat("Connecting - AppId: ",this.AppId," VoiceAppId: ", this.VoiceAppId);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
				if (this.JoinRoomOnConnect != false) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dest = Wardraft_CargoPlane_Destinations.get_Current();
					Wardraft_Network_FusionSession.StartDestination(this,dest,method_00);
				}
				return true;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.LogError("Please input an app id");
		}
		return false;
	}

	public static void JoinPrivateRoom(string roomId)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *this;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_b8;
		Wardraft_Network_FusionSession__StartSession_d__191_o WStack_a0;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if (pWVar2 != null) {
			WStack_a0.rejoinSession = 0x0;
			WStack_a0.privateRoom = 0x0;
			WStack_a0.__u__1.m_task = 0x0;
			WStack_a0.mayCreate = false;
			WStack_a0._65_3_ = 0;
			WStack_a0._change_5__2 = 0;
			WStack_a0.__t__builder.m_builder.m_task = 0x0;
			WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
			WStack_a0.mode = 0;
			WStack_a0._44_4_ = 0;
			WStack_a0.__4__this = 0x0;
			WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
			WStack_a0.__1__state = 0;
			WStack_a0._4_4_ = 0;
			if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_b8);
			this = ((ulong)&WStack_a0 | 8);
			WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_b8.m_builder.m_coreState.m_defaultContextAction;
			WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_b8.m_builder.m_coreState.m_stateMachine;
			WStack_a0.__t__builder.m_builder.m_task = SStack_b8.m_builder.m_task;
			func_0x026009b8(this,0);
			WStack_a0.__4__this = pWVar2;
			func_0x026009b8(&WStack_a0.__4__this,pWVar2);
			WStack_a0.mode = 2;
			WStack_a0.privateRoom = roomId;
			func_0x026009b8(&WStack_a0.privateRoom,roomId);
			WStack_a0.rejoinSession = 0x0;
			func_0x026009b8(&WStack_a0.rejoinSession,0);
			WStack_a0.mayCreate = true;
			WStack_a0.__1__state = -1;
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartSession>d__191>(this,&WStack_a0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartSession>d__191>__);
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(this);
			return;
		}
		ThrowNullReferenceException();
	}

	public void StartOffline()
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_b8;
		Wardraft_Network_FusionSession__StartSession_d__191_o WStack_a0;

		WStack_a0.rejoinSession = 0x0;
		WStack_a0.privateRoom = 0x0;
		WStack_a0.__u__1.m_task = 0x0;
		WStack_a0.mayCreate = false;
		WStack_a0._65_3_ = 0;
		WStack_a0._change_5__2 = 0;
		WStack_a0.__t__builder.m_builder.m_task = 0x0;
		WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_a0.mode = 0;
		WStack_a0._44_4_ = 0;
		WStack_a0.__4__this = 0x0;
		WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_a0.__1__state = 0;
		WStack_a0._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_b8);
		__this_00 = ((ulong)&WStack_a0 | 8);
		WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_b8.m_builder.m_coreState.m_defaultContextAction;
		WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_b8.m_builder.m_coreState.m_stateMachine;
		WStack_a0.__t__builder.m_builder.m_task = SStack_b8.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_a0.__4__this = this;
		func_0x026009b8(&WStack_a0.__4__this,this);
		WStack_a0.mode = 1;
		WStack_a0.privateRoom = 0x0;
		func_0x026009b8(&WStack_a0.privateRoom,0);
		WStack_a0.rejoinSession = 0x0;
		func_0x026009b8(&WStack_a0.rejoinSession,0);
		WStack_a0.mayCreate = true;
		WStack_a0.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartSession>d__191>(__this_00,&WStack_a0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartSession>d__191>__);
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return;
	}

	public void Disconnect()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		long lVar5;
		Fusion_Simulation_o *pFVar6;
		VirtualInvokeData *pVVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		Il2CppObject *arg1;
		System_String_o *str2;
		System_String_o *str3;
		System_Collections_Generic_Dictionary_NetworkId__NetworkObjectMeta__o *pSVar10;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Collections_Generic_List_object__o *pSVar11;
		undefined8 *puVar12;
		System_Action_NetworkRunner__o *pSVar13;
		long *plVar14;
		long lVar15;
		long lVar16;
		undefined8 uVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Il2CppClass *pIVar18;
		MethodInfo *pMVar19;
		Fusion_INetworkRunnerUpdater_c *pFVar20;
		Fusion_INetworkObjectProvider_c *pFVar21;
		Fusion_INetworkSceneManager_c *pFVar22;
		ulong uVar23;
		int *piVar24;
		Fusion_NetworkRunner_o *pFVar25;
		Fusion_Simulation_o **ppFVar26;
		Fusion_INetworkRunnerUpdater_o *pFVar27;
		Fusion_LogStream_o *pFVar28;
		Fusion_INetworkObjectProvider_o *pFVar29;
		Fusion_INetworkSceneManager_o *pFVar30;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		undefined1 auStack_58 [4];
		undefined4 uStack_54;

		this.userLeaving = true;
		this.reconnectSession = 0x0;
		func_0x026009b8(&this.reconnectSession,0);
		pFVar25 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar19 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(pFVar25,null);
		if (!bVar4) {
			return;
		}
		Wardraft_Network_FusionSession.HubSessionEnded(this,this._Runner_k__BackingField,pMVar19);
		pFVar25 = this._Runner_k__BackingField;
		pMVar19 = extraout_x1;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar19 = extraout_x1_00;
		}
		Wardraft_Network_FusionSession.StopVoice(pFVar25,pMVar19);
		pFVar25 = this._Runner_k__BackingField;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		lVar5 = func_0x02600c80(Fusion_NetworkRunner_<>c__DisplayClass380_0_TypeInfo);
		FUN_02da5968(lVar5,0);
		if (lVar5 == 0) goto LAB_02d8b8d8;
		*(undefined8 *)(lVar5 + 0x18) = pFVar25;
		*(undefined1 *)(lVar5 + 0x10) = 1;
		func_0x026009b8((undefined8 *)(lVar5 + 0x18),pFVar25);
		*(undefined4 *)(lVar5 + 0x20) = 0;
		if (pFVar25._simulationPhase == 0) {
			*(undefined4 *)&(pFVar25._deferredShutdownParams).DestroyGO = 0;
			(pFVar25._deferredShutdownParams).ShutdownRequested = false;
			*(undefined3 *)&(pFVar25._deferredShutdownParams).field_0x1 = 0;
			(pFVar25._deferredShutdownParams).ShutdownReason = 0;
			FUN_02d8be70(pFVar25);
			if (pFVar25._simulationShutdown == 0) {
				pFVar25._simulationShutdown = 1;
				lVar15 = FUN_02d95d58(pFVar25);
				if (lVar15 != 0) {
					FUN_02d6d748(lVar15,*(undefined4 *)(lVar5 + 0x20),0);
					ppFVar26 = &pFVar25._simulation;
					if (*ppFVar26 != null) {
						FUN_02dbaa24(*ppFVar26,0);
					}
					pFVar27 = pFVar25._updater;
					if (pFVar27 != null) {
						pFVar20 = pFVar27.klass;
						uVar1._0_1_ = (pFVar20._2).rank;
						uVar1._1_1_ = (pFVar20._2).minimumAlignment;
						uVar23 = (ulong)uVar1;
						if (uVar23 != 0) {
							piVar24 = &((pFVar20._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == Fusion_INetworkRunnerUpdater_TypeInfo) {
									pVVar7 = pFVar20.vtable + (*piVar24 + 1);
									goto LAB_02d8b200;
								}
								uVar23 = uVar23 - 1;
								piVar24 = piVar24 + 4;
							} while (uVar23 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pFVar27,Fusion_INetworkRunnerUpdater_TypeInfo,1);
		LAB_02d8b200:
						(*pVVar7.methodPtr)(pFVar27,pFVar25,pVVar7.method);
					}
					if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FUN_02d92f98(pFVar25);
					pFVar28 = Fusion_InternalLogStreams.LogInfo;
					if (pFVar28 != null) {
						pSVar9 = "[NotSetGameMode]";
						if (*(int *)&pFVar25[1]._remoteDestroyQueue != 0) {
							SStack_b8._list =  CONCAT44(SStack_b8._list._4_4_,*(int *)&pFVar25[1]._remoteDestroyQueue);
							pIVar8 = func_0x02600b74(Fusion_GameMode_TypeInfo,&SStack_b8);
							pSVar9 = System_String.Format("[{0}]",pIVar8);
						}
						if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						SStack_b8._list =  System_DateTime.get_UtcNow();
						pIVar8 = func_0x02600b74(System_DateTime_TypeInfo,&SStack_b8);
						uStack_54 = *(undefined4 *)(lVar5 + 0x20);
						arg1 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&uStack_54);
						str2 = System_String.Format("at {0:O}: OnShutdown ShutdownReason={1}, ",pIVar8,arg1);
						auStack_58[0] = Fusion_NetworkRunner.get_HasGivenUpReconnecting(pFVar25,method_00);
						pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_58);
						str3 = System_String.Format("CloudGivenUp={0}, {1}",pIVar8, pFVar25[1]._remoteCreateQueue);
						pSVar9 = System_String.Concat(pSVar9," [Shutdown] Runner shut down ",str2,str3);
						(**(code **)(*(long *)pFVar28 + 0x188)) (pFVar28,pFVar25,pSVar9,*(undefined8 *)(*(long *)pFVar28 + 400));
					}
					FUN_02da5bc4(lVar5,0);
					if ((*ppFVar26 != null) && (pSVar10 = (*ppFVar26)._metaLookup, pSVar10 != null))
					{
						source =  FUN_042b1e0c(pSVar10, Method_System_Collections_Generic_Dictionary<NetworkId,_NetworkObjectMeta>_get_Values__);
						pSVar11 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<NetworkObjectMeta>__);
						if (pSVar11 == null) goto LAB_02d8b8d8;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar11,  Method_System_Collections_Generic_List<NetworkObjectMeta>_GetEnumerator__);
						SStack_80._index = SStack_b8._index;
						SStack_80._version = SStack_b8._version;
						SStack_80._list = SStack_b8._list;
						SStack_80._current = SStack_b8._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkObjectMeta>_MoveNext__), bVar4) {
							pIVar18 = SStack_80._current[0xf].klass;
							if ((pIVar18 != null) && ((*(byte *)&(pIVar18._1).parent >> 1 & 1) == 0))
							{
								FUN_02d8e3ec(pFVar25,pIVar18,8);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkObjectMeta>_Dispose__);
					}
					pSVar11 =  func_0x02600c80(System_Collections_Generic_List<SimulationBehaviour>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar11, Method_System_Collections_Generic_List<SimulationBehaviour>__ctor__);
					if (pFVar25._behaviourUpdater != null) {
						FUN_02d585d4(pFVar25._behaviourUpdater,pSVar11,0);
					}
					if (pSVar11 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar11,  Method_System_Collections_Generic_List<SimulationBehaviour>_GetEnumerator__);
						SStack_a0._index = SStack_b8._index;
						SStack_a0._version = SStack_b8._version;
						SStack_a0._list = SStack_b8._list;
						SStack_a0._current = SStack_b8._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SimulationBehaviour>_MoveNext__), bVar4) {
							plVar14 = (long *)func_0x02600b70(SStack_a0._current,Fusion_IDespawned_TypeInfo);
							if (plVar14 != (long *)0x0) {
								lVar15 = *plVar14;
								uVar23 = (ulong)*(ushort *)(lVar15 + 0x12e);
								if (uVar23 != 0) {
									piVar24 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
									do {
										if (*(Fusion_IDespawned_c **)(piVar24 + -2) == Fusion_IDespawned_TypeInfo) {
											puVar12 = (undefined8 *)(lVar15 + (long)*piVar24 * 0x10 + 0x138);
											goto LAB_02d8b540;
										}
										uVar23 = uVar23 - 1;
										piVar24 = piVar24 + 4;
									} while (uVar23 != 0);
								}
								puVar12 = (undefined8 *)func_0x025e35b8(plVar14,Fusion_IDespawned_TypeInfo,0);
		LAB_02d8b540:
								(*(code *)*puVar12)(plVar14,pFVar25,0,puVar12[1]);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SimulationBehaviour>_Dispose__);
						pFVar29 = pFVar25._objectProvider;
						if (pFVar29 != null) {
							pFVar21 = pFVar29.klass;
							uVar2._0_1_ = (pFVar21._2).rank;
							uVar2._1_1_ = (pFVar21._2).minimumAlignment;
							uVar23 = (ulong)uVar2;
							if (uVar23 != 0) {
								piVar24 = &((pFVar21._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == Fusion_INetworkObjectProvider_TypeInfo) {
										pVVar7 = pFVar21.vtable + (*piVar24 + 5);
										goto LAB_02d8b640;
									}
									uVar23 = uVar23 - 1;
									piVar24 = piVar24 + 4;
								} while (uVar23 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pFVar29,Fusion_INetworkObjectProvider_TypeInfo,5);
		LAB_02d8b640:
							(*pVVar7.methodPtr)(pFVar29,pFVar25,pVVar7.method);
						}
						if (*ppFVar26 != null) {
							FUN_02dbabe0(*ppFVar26,0);
						}
						pFVar25._simulation = 0x0;
						func_0x026009b8(ppFVar26,0);
						if (pFVar25[1]._remoteCreateNestedQueue != null) {
							FUN_04376980(pFVar25[1]._remoteCreateNestedQueue, Method_System_Collections_Generic_Dictionary<PlayerRef,_DisconnectInfo>_Clear__);
							pFVar30 = pFVar25._sceneManager;
							if (pFVar30 != null) {
								pFVar22 = pFVar30.klass;
								uVar3._0_1_ = (pFVar22._2).rank;
								uVar3._1_1_ = (pFVar22._2).minimumAlignment;
								uVar23 = (ulong)uVar3;
								if (uVar23 != 0) {
									piVar24 = &((pFVar22._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == Fusion_INetworkSceneManager_TypeInfo) {
											pVVar7 = pFVar22.vtable + (*piVar24 + 1);
											goto LAB_02d8b6ec;
										}
										uVar23 = uVar23 - 1;
										piVar24 = piVar24 + 4;
									} while (uVar23 != 0);
								}
								pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pFVar30,Fusion_INetworkSceneManager_TypeInfo,1);
		LAB_02d8b6ec:
								(*pVVar7.methodPtr)(pFVar30,pVVar7.method);
							}
							pFVar25._sceneManager = 0x0;
							func_0x026009b8(&pFVar25._sceneManager,0);
							*(undefined4 *)&pFVar25[1]._remoteDestroyQueue = 0;
							pSVar13 = func_0x02600c80(Fusion_SessionInfo_TypeInfo);
							FUN_02d3e2d8(pSVar13,0,0);
							pFVar25[1]._onGameStartAction = pSVar13;
							func_0x026009b8(&pFVar25[1]._onGameStartAction,pSVar13);
							plVar14 = (long *)func_0x02600adc(System_Threading_Tasks_Task___TypeInfo,1);
							lVar15 = FUN_02d95eb8(pFVar25);
							if (plVar14 != (long *)0x0) {
								if ((lVar15 != 0) && (lVar16 = func_0x02600b70(lVar15,*(undefined8 *)(*plVar14 + 0x40)), lVar16 == 0)) {
									uVar17 = func_0x02600cac();
									FUN_02600b5c(uVar17,0);
								}
								if ((int)plVar14[3] != 0) {
									plVar14[4] = lVar15;
									func_0x026009b8(plVar14 + 4,lVar15);
									FUN_02da5970(lVar5,plVar14,0);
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
			FUN_02d92f98(pFVar25);
		}
		else {
			bVar4 = *(bool *)(lVar5 + 0x10);
			pFVar6 = pFVar25._simulation;
			*(undefined2 *)&(pFVar25._deferredShutdownParams).field_0x1 = 0;
			(pFVar25._deferredShutdownParams).field_0x3 = 0;
			(pFVar25._deferredShutdownParams).ShutdownReason = 0;
			*(undefined2 *)&(pFVar25._deferredShutdownParams).field_0x9 = 0;
			(pFVar25._deferredShutdownParams).ShutdownRequested = true;
			(pFVar25._deferredShutdownParams).DestroyGO = bVar4;
			(pFVar25._deferredShutdownParams).field_0xb = 0;
			if (pFVar6 != null) {
				FUN_02dc268c(pFVar6,0);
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

	private void HubSessionStarted(NetworkRunner r)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;
		Wardraft_Network_FusionSession_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(r,null);
		if (!bVar2) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,this);
			if (!bVar2) {
				bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(r);
				if (bVar2) {
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar1 = "[Hub] offline session: not reported to the hub.";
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
					(*(code *)*puVar3)(pUVar8,3,pSVar1,puVar3[1]);
					return;
				}
				this.hubRunner = r;
				func_0x026009b8(&this.hubRunner,r);
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WardraftHub.SessionStarted(r);
			}
		}
		return;
	}

	private void HubSessionEnded(NetworkRunner r)
	{
		bool bVar1;
		int iVar2;
		System_Action_o *pSVar3;
		long lVar4;
		undefined8 *puVar5;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar6;
		System_Collections_Generic_HashSet_object__o *__this_00;
		Wardraft_Player_HubVerdicts_c *pWVar7;
		ulong uVar8;
		Wardraft_Player_HubVerdicts_StaticFields *pWVar9;
		Fusion_NetworkRunner_o **ppFVar10;
		ulong uVar11;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(r,null);
		if ((bVar1) || (ppFVar10 = &this.hubRunner, r != *ppFVar10)) {
			return;
		}
		*ppFVar10 = 0x0;
		func_0x026009b8(ppFVar10,0);
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WardraftHub.SessionEnded();
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 =  Wardraft_Player_HubVerdicts.hub;
		if (pSVar6 == null) goto LAB_02ab35b4;
		iVar2 = System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.get_Count(pSVar6, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_get_Count__);
		if (0 < iVar2) goto LAB_02ab3490;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
		}
		pWVar9 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
		if (pWVar9.relayed == null) goto LAB_02ab35b4;
		if (pWVar9.relayed._count < 1) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
				pWVar9 = Wardraft_Player_HubVerdicts_TypeInfo.static_fields;
			}
			if (pWVar9.relayFrom != 0) goto LAB_02ab3490;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
			}
			bVar1 = Wardraft_Player_HubVerdicts._HubState_k__BackingField == -1;
		}
		else {
		LAB_02ab3490:
			bVar1 = false;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HubVerdicts_TypeInfo);
		}
		pSVar6 =  Wardraft_Player_HubVerdicts.hub;
		if (pSVar6 != null) {
			System_Collections_Generic_Dictionary<object,_HubVerdicts_Entry>.Clear(pSVar6, Method_System_Collections_Generic_Dictionary<string,_HubVerdicts_Entry>_Clear__);
			__this_00 =  Wardraft_Player_HubVerdicts.relayed;
			if (__this_00 != null) {
				System_Collections_Generic_HashSet<object>.Clear(__this_00, Method_System_Collections_Generic_HashSet<string>_Clear__);
				pWVar7 = Wardraft_Player_HubVerdicts_TypeInfo;
				Wardraft_Player_HubVerdicts.relayFrom = 0;
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Player_HubVerdicts_TypeInfo;
				}
				pWVar7.static_fields._HubState_k__BackingField = -1;
				if (bVar1) {
					return;
				}
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Player_HubVerdicts._Version_k__BackingField;
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Player_HubVerdicts.Changed;
				Wardraft_Player_HubVerdicts._Version_k__BackingField = iVar2 + 1;
				if (pSVar3 != null) {
					lVar4 = (*(pSVar3.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar3,(pSVar3.klass.vtable)._9_GetInvocationList.method);
					if (0 < (int)*(ulong *)(lVar4 + 0x18)) {
						uVar11 = 0;
						uVar8 = *(ulong *)(lVar4 + 0x18) & 0xffffffff;
						do {
							puVar5 = *(undefined8 **)(lVar4 + 0x20 + uVar11 * 8);
							if (*puVar5 != System_Action_TypeInfo) {
								ThrowInvalidCastException();
							}
							(*(code *)puVar5[3])(puVar5[8],puVar5[5]);
							uVar8 = (ulong)*(uint *)(lVar4 + 0x18);
							uVar11 = uVar11 + 1;
						} while ((long)uVar11 < (long)(int)*(uint *)(lVar4 + 0x18));
					}
				}
				return;
			}
		}
		LAB_02ab35b4:
		ThrowNullReferenceException();
	}

	public bool get_LeavingSession()
	{
		if ((this.userLeaving == false) && (this.starting == false)) {
			return this.switching != false;
		}
		return true;
	}

	public bool get_Reconnecting()
	{
		return this.reconnectSession != 0x0;
	}

	public bool get_BetweenSessions()
	{
		bool bVar1;
		int d;
		MethodInfo *extraout_x1;
		Fusion_NetworkRunner_o *x;

		if (this.reconnectSession == null) {
			if ((this.switching == false) && (this.starting == false)) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
				}
				d = Wardraft_CargoPlane_Destinations.get_Current();
				bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(d);
				if (bVar1) {
					x = this._Runner_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar1) {
						if (this._Runner_k__BackingField != null) {
							bVar1 = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
							return !bVar1;
						}
						ThrowNullReferenceException();
					}
					goto LAB_02758434;
				}
			}
			bVar1 = false;
		}
		else {
		LAB_02758434:
			bVar1 = true;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public string get_LastDisconnectReason()
	{
		return this._LastDisconnectReason_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastDisconnectReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this._LastDisconnectReason_k__BackingField = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._LastDisconnectReason_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._LastDisconnectReason_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void OnApplicationPause(bool paused)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		System_Object_array *args;
		long lVar4;
		undefined8 uVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *x_00;
		float fVar6;
		float fVar7;
		int iStack_48;
		int iStack_44;
		undefined1 auStack_38 [4];
		float fStack_34;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,this);
		if (!bVar1) {
			if (!paused) {
				fVar6 = 0.0;
				if (0.0 <= this.pausedAt) {
					fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
					fVar6 = fVar6 - this.pausedAt;
				}
				this.pausedAt = -1.0;
				fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
				this.stallLogged = false;
				this.lastProgressAt = fVar7;
				this.lastWatchFrame = fVar7;
				if (0.0 <= this.cloudLostAt) {
					this.cloudLostAt = fVar7;
				}
				args = func_0x02600adc(object___TypeInfo,5);
				fStack_34 = fVar6;
				pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_34);
				if (args == null) {
		LAB_02758970:
					ThrowNullReferenceException();
				}
				if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02758964:
					uVar5 = func_0x02600cac();
					FUN_02600b5c(uVar5,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar2;
					func_0x026009b8(args.m_Items,pIVar2);
					x_00 = this._Runner_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					pSVar3 = "[Network] App resumed after {0:F1} s. Runner running: {1}, state {2}, master {3}, me {4}.";
					if (bVar1) {
						if (this._Runner_k__BackingField == null) goto LAB_02758970;
						auStack_38[0] = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
					}
					else {
						auStack_38[0] = false;
					}
					pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_38);
					if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
					if (1 < (uint)args.Length) {
						args[1] = pIVar2;
						func_0x026009b8(args.m_Items + 1,pIVar2);
						fStack_34 = (float)this._State_k__BackingField;
						pIVar2 =  func_0x02600b74(Wardraft_Network_ConnectionState_TypeInfo,&fStack_34);
						if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
						if (2 < (uint)args.Length) {
							args[2] = pIVar2;
							func_0x026009b8(args.m_Items + 2,pIVar2);
							iStack_44 = Wardraft_Network_FusionSession.get_MasterActor(this,method_02);
							pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_44);
							if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
							if (3 < (uint)args.Length) {
								args[3] = pIVar2;
								func_0x026009b8(args.m_Items + 3,pIVar2);
								iStack_48 = Wardraft_Network_FusionSession.get_LocalActor(this,method_03);
								pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_48);
								if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
								if (4 < (uint)args.Length) {
									args[4] = pIVar2;
									func_0x026009b8(args.m_Items + 4,pIVar2);
									pSVar3 = System_String.Format(pSVar3,args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar3);
									return;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
			fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
			this.pausedAt = fVar6;
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(this,method_00);
			fStack_34 = (float)CONCAT31(fStack_34._1_3_,bVar1);
			pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_34);
			pSVar3 = System_String.Format("[Network] App paused (headset off / system menu / sleep). In session: {0}.",pIVar2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
			Wardraft_Network_FusionSession.HandOffMasterBeforePause(this,method_01);
		}
		return;
	}

	private void OnPause(bool paused)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		System_Object_array *args;
		long lVar4;
		undefined8 uVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *x_00;
		float fVar6;
		float fVar7;
		int iStack_48;
		int iStack_44;
		undefined1 auStack_38 [4];
		float fStack_34;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,this);
		if (!bVar1) {
			if (!paused) {
				fVar6 = 0.0;
				if (0.0 <= this.pausedAt) {
					fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
					fVar6 = fVar6 - this.pausedAt;
				}
				this.pausedAt = -1.0;
				fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
				this.stallLogged = false;
				this.lastProgressAt = fVar7;
				this.lastWatchFrame = fVar7;
				if (0.0 <= this.cloudLostAt) {
					this.cloudLostAt = fVar7;
				}
				args = func_0x02600adc(object___TypeInfo,5);
				fStack_34 = fVar6;
				pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_34);
				if (args == null) {
		LAB_02758970:
					ThrowNullReferenceException();
				}
				if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02758964:
					uVar5 = func_0x02600cac();
					FUN_02600b5c(uVar5,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar2;
					func_0x026009b8(args.m_Items,pIVar2);
					x_00 = this._Runner_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					pSVar3 = "[Network] App resumed after {0:F1} s. Runner running: {1}, state {2}, master {3}, me {4}.";
					if (bVar1) {
						if (this._Runner_k__BackingField == null) goto LAB_02758970;
						auStack_38[0] = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
					}
					else {
						auStack_38[0] = false;
					}
					pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_38);
					if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
					if (1 < (uint)args.Length) {
						args[1] = pIVar2;
						func_0x026009b8(args.m_Items + 1,pIVar2);
						fStack_34 = (float)this._State_k__BackingField;
						pIVar2 =  func_0x02600b74(Wardraft_Network_ConnectionState_TypeInfo,&fStack_34);
						if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
						if (2 < (uint)args.Length) {
							args[2] = pIVar2;
							func_0x026009b8(args.m_Items + 2,pIVar2);
							iStack_44 = Wardraft_Network_FusionSession.get_MasterActor(this,method_02);
							pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_44);
							if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
							if (3 < (uint)args.Length) {
								args[3] = pIVar2;
								func_0x026009b8(args.m_Items + 3,pIVar2);
								iStack_48 = Wardraft_Network_FusionSession.get_LocalActor(this,method_03);
								pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_48);
								if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
								if (4 < (uint)args.Length) {
									args[4] = pIVar2;
									func_0x026009b8(args.m_Items + 4,pIVar2);
									pSVar3 = System_String.Format(pSVar3,args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar3);
									return;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
			fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
			this.pausedAt = fVar6;
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(this,method_00);
			fStack_34 = (float)CONCAT31(fStack_34._1_3_,bVar1);
			pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_34);
			pSVar3 = System_String.Format("[Network] App paused (headset off / system menu / sleep). In session: {0}.",pIVar2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
			Wardraft_Network_FusionSession.HandOffMasterBeforePause(this,method_01);
		}
		return;
	}

	public static void TestPauseHooks(bool paused)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		System_Object_array *args;
		long lVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Network_FusionSession_o *pWVar6;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *x_00;
		float fVar7;
		float fVar8;
		int iStack_48;
		int iStack_44;
		undefined1 auStack_38 [4];
		float fStack_34;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar6 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,pWVar6);
		if (!bVar1) {
			if (!paused) {
				fVar7 = 0.0;
				if (0.0 <= pWVar6.pausedAt) {
					fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
					fVar7 = fVar7 - pWVar6.pausedAt;
				}
				pWVar6.pausedAt = -1.0;
				fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
				pWVar6.stallLogged = false;
				pWVar6.lastProgressAt = fVar8;
				pWVar6.lastWatchFrame = fVar8;
				if (0.0 <= pWVar6.cloudLostAt) {
					pWVar6.cloudLostAt = fVar8;
				}
				args = func_0x02600adc(object___TypeInfo,5);
				fStack_34 = fVar7;
				pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_34);
				if (args == null) {
		LAB_02758970:
					ThrowNullReferenceException();
				}
				if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02758964:
					uVar5 = func_0x02600cac();
					FUN_02600b5c(uVar5,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar2;
					func_0x026009b8(args.m_Items,pIVar2);
					x_00 = pWVar6._Runner_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					pSVar3 = "[Network] App resumed after {0:F1} s. Runner running: {1}, state {2}, master {3}, me {4}.";
					if (bVar1) {
						if (pWVar6._Runner_k__BackingField == null) goto LAB_02758970;
						auStack_38[0] = Fusion_NetworkRunner.get_IsRunning(pWVar6._Runner_k__BackingField);
					}
					else {
						auStack_38[0] = false;
					}
					pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_38);
					if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
					if (1 < (uint)args.Length) {
						args[1] = pIVar2;
						func_0x026009b8(args.m_Items + 1,pIVar2);
						fStack_34 = (float)pWVar6._State_k__BackingField;
						pIVar2 =  func_0x02600b74(Wardraft_Network_ConnectionState_TypeInfo,&fStack_34);
						if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
						if (2 < (uint)args.Length) {
							args[2] = pIVar2;
							func_0x026009b8(args.m_Items + 2,pIVar2);
							iStack_44 = Wardraft_Network_FusionSession.get_MasterActor(pWVar6,method_02);
							pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_44);
							if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
							if (3 < (uint)args.Length) {
								args[3] = pIVar2;
								func_0x026009b8(args.m_Items + 3,pIVar2);
								iStack_48 = Wardraft_Network_FusionSession.get_LocalActor(pWVar6,method_03);
								pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_48);
								if ((pIVar2 != null) && (lVar4 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02758964;
								if (4 < (uint)args.Length) {
									args[4] = pIVar2;
									func_0x026009b8(args.m_Items + 4,pIVar2);
									pSVar3 = System_String.Format(pSVar3,args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar3);
									return;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
			fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar6.pausedAt = fVar7;
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar6,method_00);
			fStack_34 = (float)CONCAT31(fStack_34._1_3_,bVar1);
			pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_34);
			pSVar3 = System_String.Format("[Network] App paused (headset off / system menu / sleep). In session: {0}.",pIVar2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
			Wardraft_Network_FusionSession.HandOffMasterBeforePause(pWVar6,method_01);
		}
		return;
	}

	private void OnApplicationFocus(bool focus)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;
		Wardraft_Network_FusionSession_o *x;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,this);
		if (bVar2) {
			return;
		}
		ppSVar1 = &"back";
		if (!focus) {
			ppSVar1 = &"lost";
		}
		pSVar3 = System_String.Concat("[Network] App focus ",*ppSVar1," (the session keeps running while the app is not paused).");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar5 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = UnityEngine_Debug.s_Logger;
		lVar6 = *(long *)pUVar9;
		uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
		if (uVar7 != 0) {
			piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar7 = uVar7 - 1;
				piVar8 = piVar8 + 4;
			} while (uVar7 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar4)(pUVar9,3,pSVar3,puVar4[1]);
		return;
	}

	private void HandOffMasterBeforePause()
	{
		Wardraft_Network_FusionSession_c *method_00;
		float fVar1;
		bool bVar2;
		Fusion_PlayerRef_o player;
		Fusion_PlayerRef_o FVar3;
		Fusion_PlayerRef_o FVar4;
		int item;
		int iVar5;
		System_Collections_Generic_IEnumerable_PlayerRef__o *pSVar6;
		undefined8 *puVar7;
		long *plVar8;
		System_String_o *pSVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *arg2;
		System_String_o *pSVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		Fusion_NetworkRunner_o *__this_00;
		float fVar15;
		float fVar16;
		undefined1 auVar17 [16];
		int iStack_8c;
		int iStack_88;
		float fStack_84;
		int iStack_78;
		float fStack_74;

		fStack_74 = 0.0;
		__this_00 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_03 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar2) {
			return;
		}
		bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00);
		if (!bVar2) {
			return;
		}
		bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00);
		if (bVar2) {
			return;
		}
		if (this._State_k__BackingField != 4) {
			return;
		}
		bVar2 = Fusion_NetworkRunner.get_IsSharedModeMasterClient(__this_00);
		if (!bVar2) {
			return;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		player = Fusion_PlayerRef.get_None();
		fVar15 = UnityEngine_Time.get_realtimeSinceStartup();
		pSVar6 = Fusion_NetworkRunner.get_ActivePlayers(__this_00);
		lVar12 = *(long *)pSVar6;
		uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
		if (uVar13 != 0) {
			piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
			do {
				if (*(System_Collections_Generic_IEnumerable_PlayerRef__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerable<PlayerRef>_TypeInfo) {
					puVar7 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
					goto LAB_02758b88;
				}
				uVar13 = uVar13 - 1;
				piVar14 = piVar14 + 4;
			} while (uVar13 != 0);
		}
		method_03 = 0x0;
		puVar7 = (undefined8 *)func_0x025e35b8(pSVar6);
		LAB_02758b88:
		plVar8 = (long *)(*(code *)*puVar7)(pSVar6,puVar7[1]);
		iStack_8c = 0x7fffffff;
		iVar5 = 0;
		fVar16 = -1.0;
		do {
			lVar12 = *plVar8;
			uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar7 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_02758c10;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			method_03 = 0x0;
			puVar7 = (undefined8 *)func_0x025e35b8(plVar8);
		LAB_02758c10:
			auVar17 = (*(code *)*puVar7)(plVar8,puVar7[1]);
			method_01 = auVar17._8_8_;
			if ((auVar17._0_8_ & 1) == 0) {
				if (plVar8 == (long *)0x0) goto LAB_02758dd8;
				lVar12 = *plVar8;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 == 0) goto LAB_02758db0;
				piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				break;
			}
			lVar12 = *plVar8;
			uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_PlayerRef__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<PlayerRef>_TypeInfo) {
						puVar7 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_02758c6c;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			method_03 = 0x0;
			puVar7 = (undefined8 *)func_0x025e35b8(plVar8);
		LAB_02758c6c:
			FVar3.Raw = (*(code *)*puVar7)(plVar8,puVar7[1]);
			FVar4 = Fusion_NetworkRunner.get_LocalPlayer(__this_00);
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((FVar3.Raw != FVar4.Raw) && (item = Wardraft_Network_FusionSession.ActorOf(this,FVar3,method_03), 0 < item)) {
				method_03 = Method_System_Collections_Generic_HashSet<int>_Contains__;
				bVar2 = System_Collections_Generic_HashSet<int>.Contains(this.leftActors,item,  Method_System_Collections_Generic_HashSet<int>_Contains__);
				if (!bVar2) {
					method_03 = Method_System_Collections_Generic_HashSet<int>_Contains__;
					bVar2 = System_Collections_Generic_HashSet<int>.Contains(this.excluded,item,  Method_System_Collections_Generic_HashSet<int>_Contains__);
					if (!bVar2) {
						iVar5 = iVar5 + 1;
						method_03 = &fStack_74;
						bVar2 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.headMovedAt,item,(float *)method_03,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
						fVar1 = fStack_74;
						if (bVar2) {
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((item < iStack_8c) && (fVar15 - fVar1 <= Wardraft_Network_FusionSession.ActiveSeconds)) {
								fVar16 = fVar15 - fStack_74;
								player.Raw = FVar3.Raw;
								iStack_8c = item;
							}
						}
					}
				}
			}
		} while( true );
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar7 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_02758dcc;
			}
		}
		LAB_02758db0:
		puVar7 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_02758dcc:
		(*(code *)*puVar7)(plVar8,puVar7[1]);
		method_01 = extraout_x1_00;
		LAB_02758dd8:
		if (iVar5 == 0) {
			pSVar9 = Wardraft_Network_FusionSession.get_SessionName(this,method_01);
			pSVar9 = System_String.Concat("[Network] pausing as master of '",pSVar9,"': nobody else in the session, master kept.");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar9);
		}
		else {
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			FVar3 = Fusion_PlayerRef.get_None();
			if (player.Raw == FVar3.Raw) {
				pSVar9 = Wardraft_Network_FusionSession.get_SessionName(this,method_02);
				iStack_78 = iVar5;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_78);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_84 = Wardraft_Network_FusionSession.ActiveSeconds;
				arg2 = func_0x02600b74(float_TypeInfo,&fStack_84);
				pSVar9 = System_String.Format("[Network] pausing as master of '{0}': none of the {1} other player(s) moved in {2:F0} s (paused / loading), master kept.",pSVar9,pIVar10,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar9);
			}
			else {
				Fusion_NetworkRunner.SetMasterClient(__this_00,player);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = Wardraft_Network_FusionSession_TypeInfo;
				Wardraft_Network_FusionSession.MasterHandoffs = Wardraft_Network_FusionSession.MasterHandoffs + 1;
				iVar5 = Wardraft_Network_BackgroundKeepAlive.FlushAll(method_00);
				iStack_78 = iStack_8c;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_78);
				pSVar9 = System_String.Format("[Network] pausing as master: master handed to actor {0} ",pIVar10);
				fStack_84 = fVar16;
				auVar17 = func_0x02600b74(float_TypeInfo,&fStack_84);
				pSVar11 = Wardraft_Network_FusionSession.get_SessionName(this,auVar17._8_8_);
				iStack_88 = iVar5;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
				pSVar11 = System_String.Format("(active: head moved {0:F1} s ago, session '{1}', {2} Photon connection(s) flushed).",auVar17._0_8_,pSVar11,pIVar10);
				pSVar9 = System_String.Concat(pSVar9,pSVar11);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar9);
			}
		}
		return;
	}

	public bool IsActorActive(int actor, float seconds)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		float fVar3;
		float fStack_24;

		method_00 = (ulong)(uint)actor;
		fStack_24 = 0.0;
		iVar2 = Wardraft_Network_FusionSession.get_LocalActor(this,method_00);
		if (iVar2 == actor) {
			bVar1 = true;
		}
		else {
			if (this.excluded == null) {
		LAB_0274c3a8:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.excluded,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
			if (!bVar1) {
				if (this.headMovedAt == null) goto LAB_0274c3a8;
				bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.headMovedAt,actor,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
				if (bVar1) {
					fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
					return fVar3 - fStack_24 <= seconds;
				}
			}
			bVar1 = false;
		}
		return bVar1;
	}

	private void SampleRemoteActivity(NetworkRunner r)
	{
		ushort uVar1;
		bool bVar2;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar3;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		UnityEngine_Transform_o *x;
		float value;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UStack_90;

		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		if (r == null) goto LAB_027569c0;
		bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(r);
		if (bVar2) {
			return;
		}
		if (this._State_k__BackingField != 4) {
			return;
		}
		if (r != this.activityRunner) {
			this.activityRunner = r;
			func_0x026009b8(&this.activityRunner,r);
			if (this.headSeenAt == null) goto LAB_027569c0;
			System_Collections_Generic_Dictionary<int,_Vector3>.Clear(this.headSeenAt,  Method_System_Collections_Generic_Dictionary<int,_Vector3>_Clear__);
			if (this.headMovedAt == null) goto LAB_027569c0;
			System_Collections_Generic_Dictionary<int,_float>.Clear(this.headMovedAt,  Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
		}
		value = UnityEngine_Time.get_realtimeSinceStartup();
		if (value < this.nextActivitySample) {
			return;
		}
		this.nextActivitySample = value + 0.25;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Network_NetworkedPlayer.get_All();
		if (pSVar3 != null) {
			pSVar7 = pSVar3.klass;
			uVar1._0_1_ = (pSVar7._2).rank;
			uVar1._1_1_ = (pSVar7._2).minimumAlignment;
			uVar9 = (ulong)uVar1;
			if (uVar9 != 0) {
				piVar10 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
						pVVar4 = pSVar7.vtable + *piVar10;
						goto LAB_02756708;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pSVar3,System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_02756708:
			plVar5 = (long *)(*pVVar4.methodPtr)(pSVar3,pVVar4.method);
		LAB_02756754:
			do {
				do {
					lVar8 = *plVar5;
					uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
					if (uVar9 != 0) {
						piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar10 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar6 = (undefined8 *)(lVar8 + (long)*piVar10 * 0x10 + 0x138);
								goto LAB_027567a0;
							}
							uVar9 = uVar9 - 1;
							piVar10 = piVar10 + 4;
						} while (uVar9 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027567a0:
					uVar9 = (*(code *)*puVar6)(plVar5,puVar6[1]);
					if ((uVar9 & 1) == 0) {
						if (plVar5 == (long *)0x0) {
							return;
						}
						lVar8 = *plVar5;
						uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
						if (uVar9 == 0) goto LAB_02756964;
						piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
						goto LAB_0275694c;
					}
					lVar8 = *plVar5;
					uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
					if (uVar9 != 0) {
						piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar10 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
								puVar6 = (undefined8 *)(lVar8 + (long)*piVar10 * 0x10 + 0x138);
								goto LAB_027567fc;
							}
							uVar9 = uVar9 - 1;
							piVar10 = piVar10 + 4;
						} while (uVar9 != 0);
					}
					puVar6 = (undefined8 *) func_0x025e35b8(plVar5, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_027567fc:
					__this_00 = (*(code *)*puVar6)(plVar5,puVar6[1]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
				} while (bVar2);
				x = __this_00.Head;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
			} while (((bVar2) || (*(int *)&__this_00.writtenPf < 1)) || (bVar2 = Wardraft_Network_NetworkedPlayer.get_IsLocal(__this_00), bVar2));
			value_00 = UnityEngine_Transform.get_position(__this_00.Head);
			bVar2 = System_Collections_Generic_Dictionary<int,_Vector3>.TryGetValue(this.headSeenAt,*(int *)&__this_00.writtenPf,&UStack_90,  Method_System_Collections_Generic_Dictionary<int,_Vector3>_TryGetValue__);
			if (bVar2) {
				fVar11 = value_00.x - UStack_90.x;
				fVar12 = value_00.y - UStack_90.y;
				fVar13 = value_00.z - UStack_90.z;
				if (fVar11 * fVar11 + fVar12 * fVar12 + fVar13 * fVar13 <= 2.5000003e-07) goto LAB_02756754;
			}
			System_Collections_Generic_Dictionary<int,_Vector3>.set_Item(this.headSeenAt,*(int *)&__this_00.writtenPf,value_00,  Method_System_Collections_Generic_Dictionary<int,_Vector3>_set_Item__);
			if (bVar2) {
				System_Collections_Generic_Dictionary<int,_float>.set_Item(this.headMovedAt,*(int *)&__this_00.writtenPf,value,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
			}
			goto LAB_02756754;
		}
		LAB_027569c0:
		ThrowNullReferenceException();
		while( true ) {
			uVar9 = uVar9 - 1;
			piVar10 = piVar10 + 4;
			if (uVar9 == 0) break;
		LAB_0275694c:
			if (*(System_IDisposable_c **)(piVar10 + -2) == System_IDisposable_TypeInfo) {
				puVar6 = (undefined8 *)(lVar8 + (long)*piVar10 * 0x10 + 0x138);
				goto LAB_02756980;
			}
		}
		LAB_02756964:
		puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_02756980:
		(*(code *)*puVar6)(plVar5,puVar6[1]);
		return;
	}

	public bool RequestMasterReassign(string why)
	{
		bool bVar1;
		System_Object_array *args;
		System_String_o *pSVar2;
		long lVar3;
		Il2CppObject *pIVar4;
		undefined8 uVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Fusion_NetworkRunner_o *__this_00;
		undefined1 auVar6 [16];
		int iStack_28;
		int iStack_24;

		__this_00 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if (((((bVar1) && (bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00), !bVar1)) && (this._State_k__BackingField == 4)) && ((this.userLeaving == false && (this.starting == false)))) && (bVar1 = Fusion_NetworkRunner.get_IsSharedModeMasterClient(__this_00), !bVar1)) {
				Fusion_NetworkRunner.RequestMasterClientReassign(__this_00);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_FusionSession.MasterRequests = Wardraft_Network_FusionSession.MasterRequests + 1;
				auVar6 = func_0x02600adc(object___TypeInfo,4);
				args = auVar6._0_8_;
				pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,auVar6._8_8_);
				args[0] = pSVar2;
				func_0x026009b8(args.m_Items,pSVar2);
				args[1] = why;
				func_0x026009b8(args.m_Items + 1,why);
				iStack_24 = Wardraft_Network_FusionSession.get_MasterActor(this,method_00);
				pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_24);
				args[2] = pIVar4;
				func_0x026009b8(args.m_Items + 2,pIVar4);
				iStack_28 = Wardraft_Network_FusionSession.get_LocalActor(this,method_01);
				pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_28);
				if (3 < (uint)args.Length) {
					args[3] = pIVar4;
					func_0x026009b8(args.m_Items + 3,pIVar4);
					pSVar2 = System_String.Format("[Network] Asking to become the master client of '{0}' ({1}); master now actor {2}, me {3}.",args);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar2);
					return true;
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return false;
	}

	private void OnCloudConnectionLost(NetworkRunner runner, ShutdownReason reason, bool reconnecting)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_Object_array *args;
		Il2CppObject *pIVar3;
		long lVar4;
		System_String_o *pSVar5;
		undefined8 uVar6;
		System_String_o *pSVar7;
		Wardraft_Network_FusionSession_o *x;
		int iStack_44;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,this);
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(runner,null);
			if ((!bVar2) && (this._Runner_k__BackingField == runner)) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_FusionSession.CloudLostEvents = Wardraft_Network_FusionSession.CloudLostEvents + 1;
				this.cloudLostRunner = runner;
				func_0x026009b8(&this.cloudLostRunner,runner);
				func_0x02600a90();
				if (reconnecting) {
					this.cloudLostPending = true;
				}
				else {
					this.cloudGaveUp = true;
				}
				args = func_0x02600adc(object___TypeInfo,4);
				iStack_44 = reason;
				pIVar3 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&iStack_44);
				if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02759874:
					uVar6 = func_0x02600cac();
					FUN_02600b5c(uVar6,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar3;
					func_0x026009b8(args.m_Items,pIVar3);
					pSVar5 = "[Network] Cloud connection lost ({0}): Fusion {1} (session '{2}', app {3}).";
					ppSVar1 = &"is re-joining by itself";
					if (!reconnecting) {
						ppSVar1 = &"GAVE UP re-joining";
					}
					pSVar7 = *ppSVar1;
					if ((pSVar7 != null) && (lVar4 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02759874;
					if (1 < (uint)args.Length) {
						args[1] = pSVar7;
						func_0x026009b8(args.m_Items + 1,pSVar7);
						pSVar7 = this.knownSession;
						if ((pSVar7 != null) && (lVar4 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02759874;
						if (2 < (uint)args.Length) {
							args[2] = pSVar7;
							func_0x026009b8(args.m_Items + 2,pSVar7);
							ppSVar1 = &"running";
							if (0.0 <= this.pausedAt) {
								ppSVar1 = &"paused";
							}
							pSVar7 = *ppSVar1;
							if ((pSVar7 != null) && (lVar4 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02759874;
							if (3 < (uint)args.Length) {
								args[3] = pSVar7;
								func_0x026009b8(args.m_Items + 3,pSVar7);
								pSVar5 = System_String.Format(pSVar5,args);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar5);
								return;
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return;
	}

	private void ResetWatch(float now)
	{
		this.stallLogged = false;
		this.lastProgressAt = now;
		this.lastWatchFrame = now;
		if (0.0 <= this.cloudLostAt) {
			this.cloudLostAt = now;
		}
		return;
	}

	private static bool TryServerTick(NetworkRunner r, out int tick)
	{
		Fusion_Tick_o FVar1;

		*tick = 0;
		if (r != null) {
			FVar1 = Fusion_NetworkRunner.get_LatestServerTick(r);
			*tick = FVar1.Raw;
			return true;
		}
		ThrowNullReferenceException();
	}

	private bool ConnectionWatchdog(NetworkRunner r)
	{
		System_String_o **ppSVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_FusionSession_c *pWVar4;
		float fVar5;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		System_String_o *pSVar9;
		ulong uVar10;
		System_Object_array *args;
		Il2CppObject *pIVar11;
		long lVar12;
		Il2CppObject *arg1;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar14;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x3;
		Wardraft_Network_FusionSession_StaticFields *pWVar15;
		float now;
		float fVar16;
		undefined1 auVar17 [16];
		int iStack_64;
		float fStack_60;
		float fStack_5c;
		int iStack_58;
		float fStack_54;

		_iStack_58 = 0;
		now = UnityEngine_Time.get_realtimeSinceStartup();
		fVar16 = 0.0;
		if (0.0 <= this.lastWatchFrame) {
			fVar16 = now - this.lastWatchFrame;
		}
		this.lastWatchFrame = now;
		if (r == this.droppedRunner) {
			if (10.0 <= now - this.droppedAt) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Network] The dead session's runner is still running 10 s after its shutdown: checking it again.");
				this.droppedRunner = 0x0;
				func_0x026009b8(&this.droppedRunner,0);
				goto LAB_02756d84;
			}
		LAB_02756ee4:
			bVar7 = true;
		}
		else {
			if (r != this.watchedRunner) {
				this.watchedRunner = r;
				func_0x026009b8(&this.watchedRunner,r);
				this.droppedRunner = 0x0;
				func_0x026009b8(&this.droppedRunner,0);
				this.tickSeen = false;
				this.unarmedLogged = false;
				this.tickMoves = 0;
				this.lastProgressAt = now;
				this.stallLogged = false;
				this.cloudLostAt = -1.0;
				func_0x02600a90();
				this.cloudLostPending = false;
				func_0x02600a90();
				this.cloudGaveUp = false;
				this.sawOutOfSession = false;
			}
			if (this.cloudLostRunner != r) {
				func_0x02600a90();
				this.cloudLostPending = false;
				func_0x02600a90();
				this.cloudGaveUp = false;
			}
			if (r == null) {
		LAB_02757378:
				ThrowNullReferenceException();
			}
			bVar7 = Fusion_NetworkRunner.get_IsSinglePlayer(r);
			if (((((!bVar7) && (this._State_k__BackingField == 4)) && (this.userLeaving == false)) && ((this.starting == false && (this.switching == false)))) && ((this.reconnectSession == 0x0 && ((this.pausedAt < 0.0 && (Wardraft_Maps_MapState.Pending == false)))))) {
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = Wardraft_Loading_LoadingScreen.get_Active();
				if (!bVar7) {
					if (2.0 < fVar16) {
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_FusionSession.NetHealthFreezes = Wardraft_Network_FusionSession.NetHealthFreezes + 1;
						fStack_5c = fVar16;
						auVar17 = func_0x02600b74(float_TypeInfo,&fStack_5c);
						pSVar9 = Wardraft_Network_FusionSession.get_SessionName(this,auVar17._8_8_);
						pSVar9 = System_String.Format("[NetHealth] the game did not run for {0:F1} s while online in '{1}' (not paused, not loading): others saw you frozen, then you moved on.",auVar17._0_8_,pSVar9);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(pSVar9);
						this.stallLogged = false;
						this.lastProgressAt = now;
						this.lastWatchFrame = now;
						if (this.cloudLostAt < 0.0) {
							return false;
						}
						this.cloudLostAt = now;
						return false;
					}
					Wardraft_Network_FusionSession.NetHealthRtt(this,r,now,method);
					bVar7 = this.cloudLostPending;
					uVar10 = func_0x02600a90();
					if (bVar7 != false) {
						uVar10 = func_0x02600a90();
						this.cloudLostPending = false;
						if (this.cloudLostAt < 0.0) {
							this.cloudLostAt = now;
							this.sawOutOfSession = false;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = Wardraft_Network_FusionSession.TryServerTick(r,&this.cloudLostTick,method);
							uVar10 = (ulong)bVar7;
						}
					}
					bVar7 = this.cloudGaveUp;
					func_0x02600a90(uVar10);
					if ((bVar7 != false) || ((0.0 <= this.cloudLostAt && (bVar7 = Fusion_NetworkRunner.get_HasGivenUpReconnecting(r), bVar7)))) {
						func_0x02600a90();
						this.cloudGaveUp = false;
						pSVar9 = "the cloud connection was lost and Fusion gave up re-joining";
					}
					else if (this.cloudLostAt < 0.0) {
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = Wardraft_Network_FusionSession.TryServerTick(r,(int *)&fStack_54,method);
						if (!bVar7) {
							return false;
						}
						cVar2 = this.tickSeen;
						if (((bool)cVar2 == false) || (fVar5 = fStack_54, fStack_54 != (float)this.lastServerTick)) {
							if (this.stallLogged != false) {
								this.stallLogged = false;
								fStack_5c = now - this.lastProgressAt;
								auVar17 = func_0x02600b74(float_TypeInfo,&fStack_5c);
								pSVar9 = Wardraft_Network_FusionSession.get_SessionName(this,auVar17._8_8_);
								pSVar9 = System_String.Format("[NetHealth] server updates back after {0:F1} s in '{1}' (others may have jumped / snapped into place).",auVar17._0_8_,pSVar9);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar9);
								cVar2 = this.tickSeen;
							}
							if (cVar2 != '\0') {
								this.tickMoves = this.tickMoves + 1;
							}
							this.tickSeen = true;
							this.lastProgressAt = now;
							this.lastServerTick = (int)fStack_54;
							return false;
						}
						if (this.tickMoves < 2) {
							if (this.unarmedLogged != false) {
								return false;
							}
							fVar16 = this.lastProgressAt;
							pMVar14 = extraout_x1;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar14 = extraout_x1_01;
							}
							if (now - fVar16 <= Wardraft_Network_FusionSession.StallSeconds) {
								return false;
							}
							this.unarmedLogged = true;
							pSVar9 = Wardraft_Network_FusionSession.get_SessionName(this,pMVar14);
							fStack_5c = fVar5;
							pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_5c);
							pSVar9 = System_String.Format("[Network] Session watchdog not armed in '{0}': the server tick never moved ({1}).",pSVar9,pIVar11);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.LogWarning(pSVar9);
							return false;
						}
						if ((fVar16 < 0.5) && (this.stallLogged == false)) {
							fVar16 = this.lastProgressAt;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar4 = Wardraft_Network_FusionSession_TypeInfo;
							pWVar15 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
							if (pWVar15.NetHealthStallSeconds < now - fVar16) {
								this.stallLogged = true;
								if ((pWVar4._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar15 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
								}
								pWVar15.NetHealthStalls = pWVar15.NetHealthStalls + 1;
								args = func_0x02600adc(object___TypeInfo,4);
								fStack_5c = now - this.lastProgressAt;
								pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_5c);
								if (args == null) goto LAB_02757378;
								if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_02757380:
									uVar13 = func_0x02600cac();
									FUN_02600b5c(uVar13,0);
								}
								if ((int)args.Length == 0) {
		LAB_0275737c:
									ThrowIndexOutOfRangeException();
								}
								args[0] = pIVar11;
								func_0x026009b8(args.m_Items,pIVar11);
								pSVar9 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
								if ((pSVar9 != null) && (lVar12 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02757380;
								if ((uint)args.Length < 2) goto LAB_0275737c;
								args[1] = pSVar9;
								func_0x026009b8(args.m_Items + 1,pSVar9);
								fStack_60 = fVar5;
								pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_60);
								if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02757380;
								if ((uint)args.Length < 3) goto LAB_0275737c;
								args[2] = pIVar11;
								func_0x026009b8(args.m_Items + 2,pIVar11);
								iStack_64 = this.lastRttMs;
								pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_64);
								if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02757380;
								if ((uint)args.Length < 4) goto LAB_0275737c;
								args[3] = pIVar11;
								func_0x026009b8(args.m_Items + 3,pIVar11);
								pSVar9 = System_String.Format("[NetHealth] no server update for {0:F1} s in '{1}' (tick {2}, rtt {3} ms): the world is frozen for this player.",args);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar9);
							}
						}
						fVar16 = this.lastProgressAt;
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (now - fVar16 <= Wardraft_Network_FusionSession.StallSeconds)
						{
							return false;
						}
						fStack_5c = now - this.lastProgressAt;
						pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_5c);
						fStack_60 = fVar5;
						arg1 = func_0x02600b74(int_TypeInfo,&fStack_60);
						in_x3 = 0x0;
						pSVar9 = System_String.Format("no server update for {0:F0} s (server tick stuck at {1})",pIVar11,arg1);
					}
					else {
						bVar7 = Fusion_NetworkRunner.get_IsInSession(r);
						if (!bVar7) {
							this.sawOutOfSession = true;
						}
						if (this.tickMoves < 2) {
							bVar8 = false;
							bVar3 = true;
							pMVar14 = extraout_x1_00;
		LAB_02757440:
							if (this.sawOutOfSession == false) {
								bVar6 = 5.0 <= now - this.cloudLostAt;
							}
							else {
								bVar6 = true;
							}
						}
						else {
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar8 = Wardraft_Network_FusionSession.TryServerTick(r,&iStack_58,method);
							if (bVar8) {
								bVar8 = iStack_58 != this.cloudLostTick;
							}
							else {
								bVar8 = false;
							}
							bVar3 = !bVar8;
							pMVar14 = extraout_x1_02;
							if (this.tickMoves < 2) goto LAB_02757440;
							bVar6 = false;
						}
						if (bVar7 && (bVar6 || bVar8)) {
							pSVar9 = Wardraft_Network_FusionSession.get_SessionName(this,pMVar14);
							fStack_5c = now - this.cloudLostAt;
							pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_5c);
							ppSVar1 = &"in the session again, tick not a signal here";
							if (!bVar3) {
								ppSVar1 = &"server tick moving";
							}
							pSVar9 = System_String.Format("[Network] Cloud connection back: Fusion re-joined '{0}' by itself after {1:F1} s ({2}).",pSVar9,pIVar11, *ppSVar1);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar9);
							this.cloudLostAt = -1.0;
		LAB_02756d84:
							this.lastProgressAt = now;
							return false;
						}
						fVar16 = this.cloudLostAt;
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_5c = Wardraft_Network_FusionSession.CloudRejoinSeconds;
						if (now - fVar16 <= fStack_5c) {
							return false;
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							fStack_5c = Wardraft_Network_FusionSession.CloudRejoinSeconds;
						}
						pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_5c);
						pSVar9 = System_String.Format("Fusion's own re-join did not finish in {0:F0} s",pIVar11);
					}
					Wardraft_Network_FusionSession.DropDeadSession(this,r,pSVar9,in_x3);
					goto LAB_02756ee4;
				}
			}
			bVar7 = false;
			this.stallLogged = false;
			this.lastProgressAt = now;
			this.lastWatchFrame = now;
			if (0.0 <= this.cloudLostAt) {
				bVar7 = false;
				this.cloudLostAt = now;
			}
		}
		return bVar7;
	}

	private void NetHealthRtt(NetworkRunner r, float now)
	{
		int iVar1;
		Fusion_PlayerRef_o playerRef;
		System_String_o *pSVar2;
		double dVar3;
		undefined1 auVar4 [16];
		int iStack_28;
		int iStack_24;

		if (this.nextRttCheck <= now) {
			this.nextRttCheck = now + 2.0;
			playerRef = Fusion_NetworkRunner.get_LocalPlayer(r);
			dVar3 = Fusion_NetworkRunner.GetPlayerRtt(r,playerRef);
			iVar1 = -0x80000000;
			if (dVar3 * 1000.0 != INFINITY) {
				iVar1 = (int)(dVar3 * 1000.0);
			}
			this.lastRttMs = iVar1;
			if ((iVar1 < 400) || (this.rttHigh != false)) {
				if ((iVar1 < 0xfa) && (this.rttHigh != false)) {
					this.rttHigh = false;
					iStack_28 = iVar1;
					auVar4 = func_0x02600b74(int_TypeInfo,&iStack_28);
					pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,auVar4._8_8_);
					pSVar2 = System_String.Format("[NetHealth] ping back to {0} ms in '{1}'.",auVar4._0_8_,pSVar2);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar2);
				}
			}
			else {
				this.rttHigh = true;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_FusionSession.NetHealthHighRtt = Wardraft_Network_FusionSession.NetHealthHighRtt + 1;
				iStack_24 = iVar1;
				auVar4 = func_0x02600b74(int_TypeInfo,&iStack_24);
				pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,auVar4._8_8_);
				pSVar2 = System_String.Format("[NetHealth] high ping {0} ms in '{1}' (players may lag / snap).",auVar4._0_8_,pSVar2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar2);
			}
		}
		return;
	}

	private bool DropDeadSession(NetworkRunner r, string why)
	{
		bool bVar1;
		System_String_array *values;
		System_String_o *pSVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_String_o *method_02;
		float fVar3;

		method_02 = why;
		this.droppedRunner = r;
		func_0x026009b8(&this.droppedRunner,r);
		fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
		this.droppedAt = fVar3;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Network_FusionSession.DeadSessionDrops = Wardraft_Network_FusionSession.DeadSessionDrops + 1;
		this.cloudLostAt = -1.0;
		func_0x02600a90();
		this.cloudLostPending = false;
		func_0x02600a90();
		this.cloudGaveUp = false;
		this.pendingNetReason = why;
		func_0x026009b8(&this.pendingNetReason,why);
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "[Network] Session '";
				func_0x026009b8();
				pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
				bVar1 = System_String.IsNullOrEmpty(pSVar2);
				if (bVar1) {
					pSVar2 = this.knownSession;
				}
				else {
					pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,method_01);
				}
				if (1 < (uint)values.Length) {
					values[1] = pSVar2;
					func_0x026009b8(values.m_Items + 1);
					if (2 < (uint)values.Length) {
						values[2] = "' is dead (";
						func_0x026009b8(values.m_Items + 2);
						if (3 < (uint)values.Length) {
							values[3] = why;
							func_0x026009b8(values.m_Items + 3,why);
							if (4 < (uint)values.Length) {
								values[4] = "): shutting it down, then the normal reconnect.";
								func_0x026009b8();
								pSVar2 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar2);
								this.userLeaving = false;
								Wardraft_Network_FusionSession.HubSessionEnded(this,r,method_02);
								if (r != null) {
									Fusion_NetworkRunner.Shutdown(r,true,0xe,false);
									return true;
								}
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void NoteKnownSession(NetworkRunner r)
	{
		bool bVar1;
		System_Action_NetworkRunner__o *pSVar2;

		if (r != null) {
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(r);
			if ((((!bVar1) && (this._State_k__BackingField == 4)) && (pSVar2 = r[1]._onGameStartAction, pSVar2 != null)) && ((((char)pSVar2.delegate_trampoline != '\0' && (bVar1 = System_String.IsNullOrEmpty(pSVar2.method_ptr), !bVar1)) && ((this.knownRunner != r || (this.knownSession != pSVar2.method_ptr)))))) {
				this.knownRunner = r;
				func_0x026009b8(&this.knownRunner,r);
				this.knownSession = pSVar2.method_ptr;
				func_0x026009b8(&this.knownSession);
				this.knownPrivate = (bool)(*(byte *)((long)&pSVar2.delegate_trampoline + 2) ^ 1);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[AsyncStateMachine(typeof(FusionSession.<Reconnect>d__184))]
	private Task Reconnect()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
		Wardraft_Network_FusionSession__Reconnect_d__184_o WStack_70;

		WStack_70._inMatch_5__2 = false;
		WStack_70._41_7_ = 0;
		WStack_70.__4__this = 0x0;
		WStack_70.__u__2.m_task = 0x0;
		WStack_70.__u__1.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_70.__1__state = 0;
		WStack_70._4_4_ = 0;
		WStack_70.__t__builder.m_builder.m_task = 0x0;
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_88);
		__this_00 = ((ulong)&WStack_70 | 8);
		WStack_70.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_88.m_builder.m_coreState.m_defaultContextAction;
		WStack_70.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_88.m_builder.m_coreState.m_stateMachine;
		WStack_70.__t__builder.m_builder.m_task = SStack_88.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_70.__4__this = this;
		func_0x026009b8(&WStack_70.__4__this,this);
		WStack_70.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<Reconnect>d__184>(__this_00,&WStack_70,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<Reconnect>d__184>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	public static string ReconnectLine()
	{
		System_String_o **ppSVar1;
		int iVar2;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_Application.get_internetReachability();
		ppSVar1 = &"NO INTERNET - RECONNECTING";
		if (iVar2 != 0) {
			ppSVar1 = &"CONNECTION LOST - RECONNECTING";
		}
		return *ppSVar1;
	}

	private void ReconnectToPlane(string why)
	{
		bool bVar1;
		int iVar2;
		int dest;
		System_String_o *message;
		System_Collections_IEnumerator_o *pSVar3;
		Wardraft_CargoPlane_Destinations_c *pWVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar8;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		Wardraft_Maps_MapDefinition_o *pWVar9;

		method_01 = 0x0;
		message = System_String.Concat("[Network] Reconnect: ",why,": back to the plane.");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(message);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		if (pWVar8.LastPubMode == 1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			pWVar8.LastPubOffer = false;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		dest = Wardraft_CargoPlane_Destinations.ReturnDestination(pWVar4);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
			return;
		}
		if (__this_00 == null) {
		LAB_02cc02d4:
			ThrowNullReferenceException();
		}
		if (__this_00.travelling != false) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar4);
			if ((dest != 3) && (iVar2 == dest)) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar4);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((dest != 2) && (dest != 4)) {
					pWVar9 = Wardraft_Maps_MapState._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
					if (bVar1) {
						pWVar9 = Wardraft_Maps_MapState._Current_k__BackingField;
						if (pWVar9 == null) goto LAB_02cc02d4;
						if ((pWVar9.noDamage != false) && (__this_00.waitingForPlace == false)) {
							pSVar3 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_00,dest,false,method_01);
							goto LAB_02cc02a4;
						}
					}
				}
			}
		}
		pSVar3 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,dest,method_00);
		LAB_02cc02a4:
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

	private static void ShowStartFailure(string reason)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		System_String_o *a;
		UnityEngine_Object_o *target;
		Wardraft_Loading_NetNotice_StaticFields *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Loading_NetNotice_o *pWVar6;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (Wardraft_CargoPlane_Destinations.QuietSwitch == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			iVar4 = UnityEngine_Application.get_internetReachability();
			a = Wardraft_Loading_NetMessages.ForFailure(reason,iVar4 != 0,false,false);
			bVar3 = System_String.op_Inequality(a,"COULD NOT JOIN - TRY AGAIN");
			if (bVar3) {
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = System_String.IsNullOrEmpty(a);
				if (bVar3) {
					return;
				}
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Application.get_isPlaying();
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
				}
				if (!bVar3) {
					if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = (Wardraft_Loading_NetNotice_StaticFields *) &Wardraft_Loading_NetNotice._Last_k__BackingField;
					*(System_String_o **)pWVar5 = a;
		code_r0x026009b8:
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
				pWVar6 = Wardraft_Loading_NetNotice.instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar6,null);
				if (bVar3) {
					target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(target,"[NetNotice]");
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DontDestroyOnLoad(target);
					if (target != null) {
						pWVar6 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<NetNotice>__);
						if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
						}
						Wardraft_Loading_NetNotice.instance = pWVar6;
						pWVar5 = Wardraft_Loading_NetNotice_TypeInfo.static_fields;
						goto code_r0x026009b8;
					}
				}
				else {
					if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Loading_NetNotice.instance;
					if (pWVar6 != null) {
						bVar3 = System_String.op_Equality(a,pWVar6.message);
						if (bVar3) {
							if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_Loading_NetNotice.instance == null) goto LAB_02864208;
							UnityEngine_Time.get_unscaledTime();
						}
						if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Loading_NetNotice.instance;
						if (pWVar6 != null) {
							pWVar5 = (Wardraft_Loading_NetNotice_StaticFields *)&pWVar6.message;
							*(System_String_o **)pWVar5 = a;
							goto code_r0x026009b8;
						}
					}
				}
		LAB_02864208:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static ConnectionState GetConnectionState()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_FusionSession_o *pWVar3;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
			iVar2 = pWVar3._State_k__BackingField;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	public static bool FallbackMayGoOnline()
	{
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar1;
		System_Collections_Generic_HashSet_OnlineGate_Reason__o *pSVar2;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		if (pWVar1.NetFallbackOffline != false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			if (pWVar1.ForceOffline == false) {
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Backend_OnlineGate.closed;
				if (pSVar2 != null) {
					return *(int *)(pSVar2 + 0x20) == 0;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(FusionSession.<StartSession>d__191))]
	private Task StartSession(GameMode mode, string privateRoom, string rejoinSession, bool mayCreate = True)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_b8;
		Wardraft_Network_FusionSession__StartSession_d__191_o WStack_a0;

		WStack_a0.rejoinSession = 0x0;
		WStack_a0.privateRoom = 0x0;
		WStack_a0.__u__1.m_task = 0x0;
		WStack_a0.mayCreate = false;
		WStack_a0._65_3_ = 0;
		WStack_a0._change_5__2 = 0;
		WStack_a0.__t__builder.m_builder.m_task = 0x0;
		WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_a0.mode = 0;
		WStack_a0._44_4_ = 0;
		WStack_a0.__4__this = 0x0;
		WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_a0.__1__state = 0;
		WStack_a0._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_b8);
		__this_00 = ((ulong)&WStack_a0 | 8);
		WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_b8.m_builder.m_coreState.m_defaultContextAction;
		WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_b8.m_builder.m_coreState.m_stateMachine;
		WStack_a0.__t__builder.m_builder.m_task = SStack_b8.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_a0.__4__this = this;
		func_0x026009b8(&WStack_a0.__4__this,this);
		WStack_a0.mode = mode;
		WStack_a0.privateRoom = privateRoom;
		func_0x026009b8(&WStack_a0.privateRoom,privateRoom);
		WStack_a0.rejoinSession = rejoinSession;
		func_0x026009b8(&WStack_a0.rejoinSession,rejoinSession);
		WStack_a0.mayCreate = mayCreate;
		WStack_a0.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartSession>d__191>(__this_00,&WStack_a0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartSession>d__191>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<StartSessionLimited>d__192))]
	private Task StartSessionLimited(GameMode mode, string privateRoom, string rejoinSession, bool mayCreate)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_c8;
		Wardraft_Network_FusionSession__StartSessionLimited_d__192_o WStack_b0;

		WStack_b0._tokenWait_5__3 = 0.0;
		WStack_b0.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		WStack_b0._77_3_ = 0;
		WStack_b0.mayCreate = false;
		WStack_b0._65_3_ = 0;
		WStack_b0._waitUntil_5__2 = 0.0;
		WStack_b0.__u__3.m_task = 0x0;
		WStack_b0.__u__2.m_task = 0x0;
		WStack_b0.privateRoom = 0x0;
		WStack_b0.mode = 0;
		WStack_b0._36_4_ = 0;
		WStack_b0.__4__this = 0x0;
		WStack_b0.rejoinSession = 0x0;
		WStack_b0.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_b0.__1__state = 0;
		WStack_b0._4_4_ = 0;
		WStack_b0.__t__builder.m_builder.m_task = 0x0;
		WStack_b0.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_c8);
		__this_00 = ((ulong)&WStack_b0 | 8);
		WStack_b0.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_c8.m_builder.m_coreState.m_defaultContextAction;
		WStack_b0.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_c8.m_builder.m_coreState.m_stateMachine;
		WStack_b0.__t__builder.m_builder.m_task = SStack_c8.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_b0.__4__this = this;
		func_0x026009b8(&WStack_b0.__4__this,this);
		WStack_b0.mode = mode;
		WStack_b0.privateRoom = privateRoom;
		func_0x026009b8(&WStack_b0.privateRoom,privateRoom);
		WStack_b0.rejoinSession = rejoinSession;
		func_0x026009b8(&WStack_b0.rejoinSession,rejoinSession);
		WStack_b0.mayCreate = mayCreate;
		WStack_b0.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartSessionLimited>d__192>(__this_00,&WStack_b0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartSessionLimited>d__192>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<StartSessionInner>d__193))]
	private Task StartSessionInner(GameMode mode, string privateRoom, string rejoinSession, bool mayCreate)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_d8;
		Wardraft_Network_FusionSession__StartSessionInner_d__193_o WStack_c0;

		WStack_c0._startTask_5__4 = 0x0;
		WStack_c0.__u__1.m_task = 0x0;
		WStack_c0.__u__3.m_task = 0x0;
		WStack_c0.__u__2.m_task = 0x0;
		WStack_c0.privateRoom = 0x0;
		WStack_c0.mode = 0;
		WStack_c0.mayCreate = false;
		WStack_c0._53_3_ = 0;
		WStack_c0._inTime_5__3 = false;
		WStack_c0._73_7_ = 0;
		WStack_c0._runner_5__2 = 0x0;
		WStack_c0.__t__builder.m_builder.m_task = 0x0;
		WStack_c0.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_c0.rejoinSession = 0x0;
		WStack_c0.__4__this = 0x0;
		WStack_c0.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_c0.__1__state = 0;
		WStack_c0._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_d8);
		__this_00 = ((ulong)&WStack_c0 | 8);
		WStack_c0.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_d8.m_builder.m_coreState.m_defaultContextAction;
		WStack_c0.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_d8.m_builder.m_coreState.m_stateMachine;
		WStack_c0.__t__builder.m_builder.m_task = SStack_d8.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_c0.__4__this = this;
		func_0x026009b8(&WStack_c0.__4__this,this);
		WStack_c0.mode = mode;
		WStack_c0.privateRoom = privateRoom;
		func_0x026009b8(&WStack_c0.privateRoom,privateRoom);
		WStack_c0.rejoinSession = rejoinSession;
		func_0x026009b8(&WStack_c0.rejoinSession,rejoinSession);
		WStack_c0.mayCreate = mayCreate;
		WStack_c0.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartSessionInner>d__193>(__this_00,&WStack_c0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartSessionInner>d__193>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	private void StartVoice(NetworkRunner runner)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Network_FusionSession_c *method_00;
		Photon_Voice_Unity_VoiceConnection_o *__this_00;
		Photon_Realtime_AuthenticationValues_o *pPVar4;
		System_String_array *values;
		undefined8 *puVar5;
		MethodInfo *method_01;
		undefined8 uVar6;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;
		Photon_Voice_Realtime5Transport_o *pPVar11;
		Photon_Realtime_AuthenticationValues_o **ppPVar12;
		System_String_o *pSVar13;

		if (runner == null) goto LAB_0275a9d4;
		bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(runner);
		if (!bVar2) {
			method_00 = Wardraft_Network_FusionSession_TypeInfo;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Network_FusionSession.InCodeVoice(method_00);
			if (!bVar2) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Network_FusionSession.TestVoiceRefuse == false) {
					__this_00 =  UnityEngine_Component.GetComponent<object>(runner,  Method_UnityEngine_Component_GetComponent<FusionVoiceClient>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar2) {
						if (__this_00 != null) {
							if (__this_00.client == null) {
								return;
							}
							iVar3 = Photon_Voice_Unity_VoiceConnection.get_ClientState(__this_00);
							if ((iVar3 != 0xe) && (iVar3 != 0)) {
								return;
							}
							pPVar11 = __this_00.client;
							pSVar13 = this.VoiceAppId;
							if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pPVar4 = Wardraft_Network_PhotonAuth.For(pSVar13,"VOICE_AUTH session voice");
							if (pPVar11 != null) {
								ppPVar12 = &pPVar11._AuthValues_k__BackingField;
								*ppPVar12 = pPVar4;
								func_0x026009b8(ppPVar12,pPVar4);
								bVar2 = Photon_Voice_VoiceFollowClient.ConnectAndJoinRoom(__this_00);
								values = func_0x02600adc(string___TypeInfo,6);
								if (values != null) {
									if ((int)values.Length != 0) {
										values[0] = "[Network] Voice: connecting to '";
										func_0x026009b8(values.m_Items);
										pSVar13 = Wardraft_Network_FusionSession.get_SessionName(this,method_01);
										if (1 < (uint)values.Length) {
											values[1] = pSVar13;
											func_0x026009b8(values.m_Items + 1,pSVar13);
											if (2 < (uint)values.Length) {
												values[2] = "_voice' (app ";
												func_0x026009b8();
												if (this.VoiceAppId == null) goto LAB_0275a9d4;
												pSVar13 = System_String.Substring(this.VoiceAppId,0,8);
												if (3 < (uint)values.Length) {
													values[3] = pSVar13;
													func_0x026009b8(values.m_Items + 3,pSVar13);
													if (4 < (uint)values.Length) {
														values[4] = "...): ";
														func_0x026009b8(values.m_Items + 4);
														ppSVar1 = &"ok";
														if (!bVar2) {
															ppSVar1 = &"FAILED";
														}
														if (5 < (uint)values.Length) {
															values[5] = *ppSVar1;
															func_0x026009b8();
															pSVar13 = System_String.Concat(values);
															if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(UnityEngine_Debug_TypeInfo);
															}
															uVar6 = 0;
															if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																uVar6 = extraout_x1_00;
															}
															if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pUVar10 = UnityEngine_Debug.s_Logger;
															lVar7 = *(long *)pUVar10;
															uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
															if (uVar8 != 0) {
																piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
																do {
																	if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
																		puVar5 = (undefined8 *) (lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
																		goto LAB_05438b74;
																	}
																	uVar8 = uVar8 - 1;
																	piVar9 = piVar9 + 4;
																} while (uVar8 != 0);
															}
															puVar5 = (undefined8 *) func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
															(*(code *)*puVar5)(pUVar10,3,pSVar13,puVar5[1]);
															return;
														}
													}
												}
											}
										}
									}
									ThrowIndexOutOfRangeException();
								}
							}
						}
		LAB_0275a9d4:
						ThrowNullReferenceException();
					}
				}
			}
		}
		return;
	}

	private static void StopVoice(NetworkRunner runner)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		UnityEngine_Object_c *this;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(runner,null);
		if (bVar1) {
			x =  UnityEngine_Component.GetComponent<object>(runner,  Method_UnityEngine_Component_GetComponent<FusionVoiceClient>__);
		}
		else {
			x = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			this = x[4].klass;
		}
		else {
			this = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			*(undefined1 *)((long)&x[9].klass + 5) = 0;
		}
		if (this != null) {
			bVar1 = Photon_Realtime_RealtimeClient.get_IsConnected(this);
			if (bVar1) {
				Photon_Voice_VoiceFollowClient.Disconnect(x);
			}
		}
		return;
	}

	public static void QuietVoiceLogs()
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		ulong uVar4;
		UnityEngine_Object_o *x;
		ulong uVar5;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Application.get_isEditor();
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<VoiceLogger>__);
			if (0 < (int)pSVar3.Length) {
				uVar5 = 0;
				uVar4 = pSVar3.Length & 0xffffffff;
				do {
					x = pSVar3[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (1 < *(int *)&x[1].monitor) {
							*(undefined4 *)&x[1].monitor = 1;
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
		}
		return;
	}

	private void AddVoice(GameObject runnerObject)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_FusionSession_c *method_00;
		Photon_Voice_Unity_Recorder_o *rec;
		Il2CppObject *pIVar3;
		void *pvVar4;
		Photon_Realtime_AppSettings_o *__this_00;
		Il2CppClass *pIVar5;
		Wardraft_Network_CodeVoiceClient_c *method_01;
		Photon_Voice_Unity_VoiceConnection_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar6;
		System_String_o *appId;
		void **ppvVar7;
		Il2CppClass *pIVar8;
		Il2CppClass **ppIVar9;
		undefined8 *puVar10;

		method_00 = Wardraft_Network_FusionSession_TypeInfo;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Network_FusionSession.QuietVoiceLogs(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		rec =  UnityEngine_Object.FindObjectOfType<object>(true,Method_UnityEngine_Object_FindObjectOfType<Recorder>__);
		if ((runnerObject == null) || (pIVar3 = UnityEngine_GameObject.AddComponent<object>(runnerObject,  Method_UnityEngine_GameObject_AddComponent<FusionVoiceClient>__), pIVar3 == null)) goto LAB_0275ad4c;
		ppvVar7 = &pIVar3[0xb].monitor;
		pvVar4 = *ppvVar7;
		*(undefined2 *)((long)&pIVar3[0xf].klass + 1) = 0;
		if (pvVar4 == (void *)0x0) {
			__this_00 =  func_0x02600c80(Photon_Realtime_AppSettings_TypeInfo);
			Photon_Realtime_AppSettings.ctor(__this_00);
			*ppvVar7 = __this_00;
			func_0x026009b8(ppvVar7,__this_00);
			pvVar4 = *ppvVar7;
			if (pvVar4 == (void *)0x0) goto LAB_0275ad4c;
		}
		*(System_String_o **)((long)pvVar4 + 0x30) = this.VoiceAppId;
		func_0x026009b8();
		pvVar4 = *ppvVar7;
		if (pvVar4 == (void *)0x0) goto LAB_0275ad4c;
		puVar10 = (undefined8 *)((long)pvVar4 + 0x40);
		*puVar10 = "63";
		func_0x026009b8(puVar10);
		if (*ppvVar7 == (void *)0x0) goto LAB_0275ad4c;
		*(System_String_o **)((long)*ppvVar7 + 0x50) = this.Region;
		func_0x026009b8();
		if (*ppvVar7 == (void *)0x0) goto LAB_0275ad4c;
		*(undefined1 *)((long)*ppvVar7 + 0x48) = 1;
		pIVar8 = pIVar3[6].klass;
		if (pIVar8 != null) {
			appId = this.VoiceAppId;
			if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pIVar5 =  Wardraft_Network_PhotonAuth.For(appId,"VOICE_AUTH session voice");
			ppIVar9 = &(pIVar8._1).element_class;
			*ppIVar9 = pIVar5;
			func_0x026009b8(ppIVar9,pIVar5);
		}
		method_01 = Wardraft_Network_CodeVoiceClient_TypeInfo;
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Network_CodeVoiceClient.get_WantsCodeVoice(method_01);
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar2 != 3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
				bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
				method_02 = extraout_x1;
				if (bVar1) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_02 = extraout_x1_00;
					}
					pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					if (pWVar6.MatchPrivate != false) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
						}
						bVar1 = System_String.IsNullOrEmpty(pWVar6.PartyCode);
						method_02 = extraout_x1_01;
						if (!bVar1) goto LAB_0275ac2c;
					}
				}
				if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_02 = extraout_x1_02;
				}
				__this_01 = Wardraft_Network_CodeVoiceClient.HolderOf(rec,method_02);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar1) {
					if (__this_01 == null) {
		LAB_0275ad4c:
						ThrowNullReferenceException();
					}
					Photon_Voice_Unity_VoiceConnection.RemoveRecorder(__this_01,rec);
				}
				pIVar3[9].monitor = rec;
				func_0x026009b8(&pIVar3[9].monitor,rec);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Network_FusionSession.TestVoiceRefuse == false) {
					return;
				}
				goto LAB_0275ac3c;
			}
		}
		LAB_0275ac2c:
		pIVar3[9].monitor = (void *)0x0;
		func_0x026009b8(&pIVar3[9].monitor,0);
		LAB_0275ac3c:
		*(undefined1 *)((long)&pIVar3[0xd].monitor + 5) = 0;
		return;
	}

	private static bool InCodeVoice()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_CodeVoiceClient_c *method_00;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar3;

		method_00 = Wardraft_Network_CodeVoiceClient_TypeInfo;
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Network_CodeVoiceClient.get_WantsCodeVoice(method_00);
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar2 != 3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
				bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
				if (bVar1) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					if (pWVar3.MatchPrivate != false) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
						}
						bVar1 = System_String.IsNullOrEmpty(pWVar3.PartyCode);
						return !bVar1;
					}
				}
				return false;
			}
		}
		return true;
	}

	public static void DetachSessionVoice()
	{
		System_String_o *pSVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Object_c *this;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Network_FusionSession_o *pWVar9;
		UnityEngine_Object_o *x;
		Fusion_NetworkRunner_o *x_00;
		UnityEngine_ILogger_o *pUVar10;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		x_00 = 0x0;
		if (bVar2) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar9 == null) goto LAB_027415dc;
			x_00 = pWVar9._Runner_k__BackingField;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		x = 0x0;
		if (bVar2) {
			if (x_00 == null) goto LAB_027415dc;
			x =  UnityEngine_Component.GetComponent<object>(x_00,  Method_UnityEngine_Component_GetComponent<FusionVoiceClient>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			if (x == null) {
		LAB_027415dc:
				ThrowNullReferenceException();
			}
			x[6].monitor = (void *)0x0;
			func_0x026009b8(&x[6].monitor,0);
			if (*(char *)((long)&x[9].klass + 5) == '\0') {
				if (x[4].klass == null) {
					bVar2 = false;
				}
				else {
					bVar2 = Photon_Realtime_RealtimeClient.get_IsConnected(x[4].klass);
				}
			}
			else {
				bVar2 = true;
			}
			this = x[4].klass;
			*(undefined1 *)((long)&x[9].klass + 5) = 0;
			if ((this != null) && (bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(this), bVar3)) {
				Photon_Voice_VoiceFollowClient.Disconnect(x);
			}
			if (bVar2 != false) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "[Network] Voice: the session voice is off (the code's voice room is used).";
				uVar5 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar5 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar10 = UnityEngine_Debug.s_Logger;
				lVar6 = *(long *)pUVar10;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar4)(pUVar10,3,pSVar1,puVar4[1]);
				return;
			}
		}
		return;
	}

	public static void ReattachSessionVoice()
	{
		ushort uVar1;
		bool bVar2;
		Photon_Voice_Unity_Recorder_o *rec;
		Photon_Voice_Unity_VoiceConnection_o *this;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar3;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		Photon_Voice_Unity_VoiceConnection_o *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *pMVar7;
		undefined4 uVar8;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Network_FusionSession_o *__this_01;
		Fusion_NetworkRunner_o *__this_02;
		Photon_Voice_Unity_VoiceConnection_o *__this_03;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		long lVar13;
		System_Span_int__o SStack_70;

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
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		__this_02 = 0x0;
		if (bVar2) {
			value = 0x1;
			if (__this_01 == null) goto LAB_027412ac;
			__this_02 = __this_01._Runner_k__BackingField;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
		__this_03 = 0x0;
		if (bVar2) {
			value = 0x1;
			if (__this_02 == null) goto LAB_027412ac;
			__this_03 =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<FusionVoiceClient>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		rec =  UnityEngine_Object.FindObjectOfType<object>(true,Method_UnityEngine_Object_FindObjectOfType<Recorder>__);
		bVar2 = UnityEngine_Object.op_Equality(__this_03,null);
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(rec,null);
			value = (ulong)bVar2;
			if (!bVar2) {
				if (__this_02 != null) {
					bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_02);
					if (bVar2) {
						return;
					}
					value = 0x0;
					if (__this_03 != null) {
						__this_03.primaryRecorder = rec;
						func_0x026009b8(&__this_03.primaryRecorder,rec);
						pMVar7 = extraout_x1;
						if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar7 = extraout_x1_00;
						}
						this = Wardraft_Network_CodeVoiceClient.HolderOf(rec,pMVar7);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(this,null);
						if ((bVar2) && (this != __this_03)) {
							value = 0x1;
							if (this == null) goto LAB_027412ac;
							Photon_Voice_Unity_VoiceConnection.RemoveRecorder(this,rec);
						}
						if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Network_NetworkedPlayer.get_All();
						value = 0x0;
						if (pSVar3 != null) {
							pSVar9 = pSVar3.klass;
							uVar1._0_1_ = (pSVar9._2).rank;
							uVar1._1_1_ = (pSVar9._2).minimumAlignment;
							uVar11 = (ulong)uVar1;
							if (uVar11 != 0) {
								piVar12 = &((pSVar9._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo)
									{
										pVVar4 = pSVar9.vtable + *piVar12;
										goto LAB_02740f14;
									}
									uVar11 = uVar11 - 1;
									piVar12 = piVar12 + 4;
								} while (uVar11 != 0);
							}
							pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pSVar3, System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_02740f14:
							plVar5 = (long *)(*pVVar4.methodPtr)(pSVar3,pVVar4.method);
							do {
								do {
									lVar10 = *plVar5;
									uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
									if (uVar11 != 0) {
										piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar12 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar6 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
												goto LAB_02740f84;
											}
											uVar11 = uVar11 - 1;
											piVar12 = piVar12 + 4;
										} while (uVar11 != 0);
									}
									puVar6 = (undefined8 *) func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02740f84:
									uVar11 = (*(code *)*puVar6)(plVar5,puVar6[1]);
									if ((uVar11 & 1) == 0) {
										__this_00 = 0x0;
										goto LAB_02741038;
									}
									lVar10 = *plVar5;
									uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
									if (uVar11 != 0) {
										piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **) (piVar12 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
												puVar6 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
												goto LAB_02740fe0;
											}
											uVar11 = uVar11 - 1;
											piVar12 = piVar12 + 4;
										} while (uVar11 != 0);
									}
									puVar6 = (undefined8 *) func_0x025e35b8(plVar5, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_02740fe0:
									__this_00 =  (*(code *)*puVar6)(plVar5,puVar6[1]);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
								} while (!bVar2);
								bVar2 = Wardraft_Network_NetworkedPlayer.get_IsLocal(__this_00);
							} while (!bVar2);
		LAB_02741038:
							if (plVar5 != (long *)0x0) {
								lVar10 = *plVar5;
								uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
								if (uVar11 != 0) {
									piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
									do {
										if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
											puVar6 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
											goto LAB_02741094;
										}
										uVar11 = uVar11 - 1;
										piVar12 = piVar12 + 4;
									} while (uVar11 != 0);
								}
								puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_02741094:
								(*(code *)*puVar6)(plVar5,puVar6[1]);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
							x = 0x0;
							if (bVar2) {
								value = 0x1;
								if (__this_00 == null) goto LAB_027412ac;
								x =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<VoiceNetworkObject>__);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar7 = 0x0;
							bVar2 = UnityEngine_Object.op_Inequality(x,null);
							value = (ulong)bVar2;
							if (bVar2) {
								if (x == null) goto LAB_027412ac;
								x_00 = x[2].m_CachedPtr;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar7 = 0x0;
								bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
								value = (ulong)bVar2;
								if (bVar2) {
									lVar10 = x[2].m_CachedPtr;
									if (lVar10 == 0) goto LAB_027412ac;
									SStack_70._pointer._value = 0;
									SStack_70._length = 0;
									SStack_70._12_4_ = 0;
									lVar13 = *(long *)(lVar10 + 0x20);
									if (lVar13 == 0) {
										SStack_70._8_8_ = 0;
									}
									else {
										if ((long)*(short *)(lVar13 + 4) < 0) {
											System_ThrowHelper.ThrowArgumentOutOfRangeException();
										}
										SStack_70._8_8_ = (long)*(short *)(lVar13 + 4) & 0xffffffff;
									}
									SStack_70._pointer._value = lVar13;
									bVar2 = System_Span<int>.get_IsEmpty(&SStack_70, Method_System_Span<int>_get_IsEmpty__);
									if (bVar2) {
										uVar8 = 0;
									}
									else {
										uVar8 = **(undefined4 **)(lVar10 + 0x20);
									}
									SStack_70._pointer._value._0_4_ = uVar8;
									value =  func_0x02600b74(Fusion_NetworkId_TypeInfo,&SStack_70);
									if (rec == null) goto LAB_027412ac;
									pMVar7 = 0x0;
									Photon_Voice_Unity_Recorder.set_UserData(rec,value);
									method_00 = extraout_x1_01;
									if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										method_00 = extraout_x1_02;
									}
									value = Wardraft_Network_CodeVoiceClient.HolderOf(rec,method_00);
									if (value != __this_03) {
										pMVar7 = 0x0;
										bVar2 = Photon_Voice_Unity_VoiceConnection.AddRecorder(__this_03,rec);
										value = (ulong)bVar2;
									}
								}
							}
							__this_03.field_0xdd = 1;
							if (__this_01 != null) {
								if (__this_01._State_k__BackingField == 4) {
									Wardraft_Network_FusionSession.StartVoice(__this_01,__this_02,pMVar7);
								}
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.Log("[Network] Voice: the microphone is back on the session voice.");
								return;
							}
						}
					}
				}
		LAB_027412ac:
				ThrowNullReferenceException(value);
			}
		}
		return;
	}

	public int ActorOf(PlayerRef player)
	{
		bool bVar1;
		System_Nullable_int__o SVar2;
		Fusion_NetworkRunner_o *pFVar3;
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		FStack_28.Raw = player.Raw;
		iStack_24 = 0;
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (player.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (player.Raw < 1) {
			return 0;
		}
		if (this.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(this.actors,player,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (bVar1) {
			if (this._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(this._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (this._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar2 = Fusion_NetworkRunner.GetPlayerActorId(this._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar2.value;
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
		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (this._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(this._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (this.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(this.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (this.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(this.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public static int ActorOfStatic(PlayerRef player)
	{
		bool bVar1;
		uint uVar2;
		System_Nullable_int__o SVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Fusion_NetworkRunner_o *pFVar4;
		Wardraft_Network_FusionSession_o *pWVar5;
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		FStack_28.Raw = player.Raw;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar5 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (!bVar1) {
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar2 = Fusion_PlayerRef.get_PlayerId(&FStack_28);
			return uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Network_FusionSession._Main_k__BackingField;
		FStack_28.Raw = player.Raw;
		iStack_24 = 0;
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (player.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (player.Raw < 1) {
			return 0;
		}
		if (pWVar5.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar5.actors,player,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar5._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar5._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar5._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar5._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar3 = Fusion_NetworkRunner.GetPlayerActorId(pWVar5._Runner_k__BackingField,FStack_28);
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
		pFVar4 = pWVar5._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar5._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar5._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar5.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar5.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar5.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar5.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public static int OwnerActorStatic(NetworkObject obj)
	{
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		int iVar3;
		System_Nullable_int__o SVar4;
		Fusion_Simulation_o *pFVar5;
		ulong uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar7;
		Fusion_NetworkRunner_o *pFVar8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(obj,null);
		if (bVar1) {
			return 0;
		}
		if (obj == null) {
		LAB_0275b034:
			ThrowNullReferenceException();
		}
		if (obj.Ptr == (int *)0x0) {
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			FVar2 = Fusion_PlayerRef.get_None();
			method_00 = extraout_x1_01;
		}
		else {
			if ((obj._runner == null) || (pFVar5 = obj._runner._simulation, pFVar5 == null)) goto LAB_0275b034;
			FVar2.Raw = func_0x02763e74(pFVar5,obj.Ptr[8],0);
			method_00 = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
			method_00 = extraout_x1_02;
		}
		iVar3 = Wardraft_Network_FusionSession.ActorOfStatic(FVar2,method_00);
		if (0 < iVar3) {
			return iVar3;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (!bVar1) {
			return iVar3;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if (pWVar7 == null) goto LAB_0275b034;
		pFVar8 = pWVar7._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar8,null);
		if (!bVar1) {
			return iVar3;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((pWVar7 == null) || (pFVar8 = pWVar7._Runner_k__BackingField, pFVar8 == null)) goto LAB_0275b034;
		bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pFVar8);
		if (!bVar1) {
			return iVar3;
		}
		uVar6 = func_0x02763d4c(obj,0);
		if ((uVar6 & 1) == 0) {
			return iVar3;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if (pWVar7 == null) goto LAB_0275b034;
		pFVar8 = pWVar7._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar8,null);
		if (!bVar1) {
			return 0;
		}
		if (pWVar7._Runner_k__BackingField == null) {
		LAB_02745390:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar7._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar7._Runner_k__BackingField == null) goto LAB_02745390;
		FVar2 = Fusion_NetworkRunner.get_LocalPlayer(pWVar7._Runner_k__BackingField);
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (FVar2.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (FVar2.Raw < 1) {
			return 0;
		}
		if (pWVar7.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar7.actors,FVar2,(int *)&stack0xffffffffffffffdc,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return 0;
		}
		pFVar8 = pWVar7._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar8,null);
		if (bVar1) {
			if (pWVar7._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar7._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar7._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar4 = Fusion_NetworkRunner.GetPlayerActorId(pWVar7._Runner_k__BackingField,FVar2);
			iVar3 = SVar4.value;
			if (iVar3 < 1) {
				return 0;
			}
		}
		else {
		LAB_0274d1ac:
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Fusion_PlayerRef.get_PlayerId(&stack0xffffffffffffffd8);
			if (iVar3 < 2) {
				iVar3 = 1;
			}
		}
		pFVar8 = pWVar7._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar8,null);
		if (!bVar1) {
			return iVar3;
		}
		if (pWVar7._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar7._Runner_k__BackingField,FVar2);
			if (!bVar1) {
				return iVar3;
			}
			if (pWVar7.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar7.departedRefs,FVar2,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iVar3;
				}
				if (pWVar7.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar7.actors,FVar2,iVar3,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iVar3;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public PlayerRef PlayerOf(int actor)
	{
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *x;
		Fusion_PlayerRef_o aFStack_28 [2];

		aFStack_28[0].Raw = 0;
		x = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((0 < actor) && (!bVar1)) {
			if (this.leftActors != null) {
				bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.leftActors,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
				if (bVar1) goto LAB_02748638;
				if (this.excluded != null) {
					bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.excluded,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
					if (bVar1) goto LAB_02748638;
					Wardraft_Network_FusionSession.RefreshActivePlayers(this,method_00);
					if (this.activeByActor != null)
					{
						bVar1 = System_Collections_Generic_Dictionary<int,_PlayerRef>.TryGetValue(this.activeByActor,actor,aFStack_28,  Method_System_Collections_Generic_Dictionary<int,_PlayerRef>_TryGetValue__);
						if (bVar1) {
							return (Fusion_PlayerRef_o)aFStack_28[0].Raw;
						}
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						FVar2 = Fusion_PlayerRef.get_None();
						return (Fusion_PlayerRef_o)FVar2.Raw;
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02748638:
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		FVar2 = Fusion_PlayerRef.get_None();
		return (Fusion_PlayerRef_o)FVar2.Raw;
	}

	private void RefreshActivePlayers()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Fusion_PlayerRef_o player;
		System_Collections_Generic_IEnumerable_PlayerRef__o *pSVar4;
		undefined8 *puVar5;
		long *plVar6;
		MethodInfo *in_x2;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Fusion_NetworkRunner_o *x;
		Fusion_NetworkRunner_o *y;
		MethodInfo *pMVar10;

		iVar3 = this.activeFrame;
		iVar2 = UnityEngine_Time.get_frameCount();
		if (iVar3 == iVar2) {
			x = this.activeRunner;
			y = this._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(x,y);
			if (bVar1) {
				return;
			}
		}
		iVar3 = UnityEngine_Time.get_frameCount();
		this.activeFrame = iVar3;
		this.activeRunner = this._Runner_k__BackingField;
		func_0x026009b8(&this.activeRunner);
		if (this.activeByActor != null) {
			System_Collections_Generic_Dictionary<int,_PlayerRef>.Clear(this.activeByActor,  Method_System_Collections_Generic_Dictionary<int,_PlayerRef>_Clear__);
			if ((this._Runner_k__BackingField != null) && (pSVar4 = Fusion_NetworkRunner.get_ActivePlayers(this._Runner_k__BackingField), pSVar4 != null)) {
				lVar7 = *(long *)pSVar4;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_PlayerRef__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerable<PlayerRef>_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
							goto LAB_0275b1ac;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				in_x2 = 0x0;
				puVar5 = (undefined8 *)func_0x025e35b8(pSVar4);
		LAB_0275b1ac:
				plVar6 = (long *)(*(code *)*puVar5)(pSVar4,puVar5[1]);
				do {
					lVar7 = *plVar6;
					uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
								goto LAB_0275b22c;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					in_x2 = 0x0;
					puVar5 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_0275b22c:
					uVar8 = (*(code *)*puVar5)(plVar6,puVar5[1]);
					if ((uVar8 & 1) == 0) {
						if (plVar6 == (long *)0x0) {
							return;
						}
						lVar7 = *plVar6;
						uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
						if (uVar8 == 0) goto LAB_0275b324;
						piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
						goto LAB_0275b30c;
					}
					lVar7 = *plVar6;
					uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_PlayerRef__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerator<PlayerRef>_TypeInfo) {
								puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
								goto LAB_0275b288;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					in_x2 = 0x0;
					puVar5 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_0275b288:
					player.Raw = (*(code *)*puVar5)(plVar6,puVar5[1]);
					pMVar10 = (ulong)(uint)player.Raw;
					iVar3 = Wardraft_Network_FusionSession.ActorOf(this,player,in_x2);
					if (0 < iVar3) {
						in_x2 = Method_System_Collections_Generic_Dictionary<int,_PlayerRef>_ContainsKey__;
						bVar1 = System_Collections_Generic_Dictionary<int,_PlayerRef>.ContainsKey(this.activeByActor,iVar3,  Method_System_Collections_Generic_Dictionary<int,_PlayerRef>_ContainsKey__);
						if (!bVar1) {
							System_Collections_Generic_Dictionary<int,_PlayerRef>.set_Item(this.activeByActor,iVar3,player,  Method_System_Collections_Generic_Dictionary<int,_PlayerRef>_set_Item__);
							in_x2 = pMVar10;
						}
					}
				} while( true );
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar9 = piVar9 + 4;
			if (uVar8 == 0) break;
		LAB_0275b30c:
			if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
				puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
				goto LAB_0275b340;
			}
		}
		LAB_0275b324:
		puVar5 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_0275b340:
		(*(code *)*puVar5)(plVar6,puVar5[1]);
		return;
	}

	private void InvalidateActivePlayers()
	{
		this.activeFrame = -1;
		return;
	}

	public int get_LocalActor()
	{
		bool bVar1;
		Fusion_PlayerRef_o key;
		System_Nullable_int__o SVar2;
		MethodInfo *extraout_x1;
		Fusion_NetworkRunner_o *pFVar3;
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (!bVar1) {
			return 0;
		}
		if (this._Runner_k__BackingField == null) {
		LAB_02745390:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (this._Runner_k__BackingField == null) goto LAB_02745390;
		key = Fusion_NetworkRunner.get_LocalPlayer(this._Runner_k__BackingField);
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
		if (this.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(this.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (bVar1) {
			if (this._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(this._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (this._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar2 = Fusion_NetworkRunner.GetPlayerActorId(this._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar2.value;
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
		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (this._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(this._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (this.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(this.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (this.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(this.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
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
		System_Nullable_int__o SVar2;
		MethodInfo *extraout_x1;
		Fusion_NetworkRunner_o *pFVar3;
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar3,null);
		if (bVar1) {
			return 0;
		}
		if (this._Runner_k__BackingField == null) {
		LAB_027452e8:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (this._Runner_k__BackingField == null) goto LAB_027452e8;
		bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(this._Runner_k__BackingField);
		if (bVar1) {
			pFVar3 = this._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
			if (!bVar1) {
				return 0;
			}
			if (this._Runner_k__BackingField == null) {
		LAB_02745390:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(this._Runner_k__BackingField);
			if (!bVar1) {
				return 0;
			}
			if (this._Runner_k__BackingField == null) goto LAB_02745390;
			key = Fusion_NetworkRunner.get_LocalPlayer(this._Runner_k__BackingField);
		}
		else {
			if (this._Runner_k__BackingField == null) goto LAB_027452e8;
			key = Fusion_NetworkRunner.GetMasterClient(this._Runner_k__BackingField);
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
		if (this.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(this.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (bVar1) {
			if (this._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(this._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (this._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar2 = Fusion_NetworkRunner.GetPlayerActorId(this._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar2.value;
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
		pFVar3 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (this._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(this._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (this.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(this.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (this.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(this.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public bool IsActorInRoom(int actor)
	{
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		Fusion_PlayerRef_o FVar3;

		if (actor < 1) {
			bVar1 = false;
		}
		else {
			FVar2 = Wardraft_Network_FusionSession.PlayerOf(this,actor,method);
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
			}
			FVar3 = Fusion_PlayerRef.get_None();
			bVar1 = FVar2.Raw != FVar3.Raw;
		}
		return bVar1;
	}

	public int get_ServerTimeMs()
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		Fusion_NetworkRunner_o *__this_00;
		Fusion_NetworkRunner_o *x;
		float fVar3;
		double dVar4;
		double dVar5;
		double dStack_38;

		__this_00 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar2) {
			bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if (bVar2) {
				x = this.clockReadyRunner;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,__this_00);
				if (bVar2) {
					fVar3 = Fusion_NetworkRunner.get_LocalRenderTime(__this_00);
					iVar1 = -0x80000000;
					if (fVar3 * 1000.0 != INFINITY) {
						iVar1 = (int)(fVar3 * 1000.0);
					}
					this.lastServerMs = iVar1;
					this.clockReadyRunner = __this_00;
					func_0x026009b8(&this.clockReadyRunner,__this_00);
					return this.lastServerMs;
				}
				fVar3 = Fusion_NetworkRunner.get_LocalRenderTime(__this_00);
				iVar1 = -0x80000000;
				if (fVar3 * 1000.0 != INFINITY) {
					iVar1 = (int)(fVar3 * 1000.0);
				}
				goto LAB_02748a70;
			}
		}
		fVar3 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)(fVar3 * 1000.0);
		dVar4 = (double)func_0x05699b50(dVar5,&dStack_38);
		if (0.0 <= fVar3 * 1000.0) {
			if (dVar4 == 0.5) {
				dVar4 = 1.0;
				goto LAB_02748a30;
			}
			dStack_38 = (double)(long)(dVar5 + 0.5);
		}
		else if (dVar4 == -0.5) {
			dVar4 = -1.0;
		LAB_02748a30:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar4;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar5 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar1 = (int)dStack_38;
		}
		LAB_02748a70:
		this.lastServerMs = iVar1;
		return iVar1;
	}

	public string NickName(int actor)
	{
		long lVar1;
		bool bVar2;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_String_o *pSVar3;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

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
		pFVar4 = __this_00._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = __this_00._object;
			if (pFVar4 == null) {
		LAB_0277d3d4:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277d3d4;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetName(&FStack_d0,__this_00,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	public static void SetUsername(string name)
	{
		long lVar1;
		bool bVar2;
		ulong uVar3;
		System_String_o *str;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar4;
		Wardraft_Network_FusionSession_o *pWVar5;
		Wardraft_Network_NetworkedPlayer_o *pWVar6;
		Fusion_NetworkObject_o *pFVar7;
		Fusion_NetworkRunner_o *exists;
		Fusion_NetworkString__32__o FStack_158;
		undefined1 auStack_d0 [136];
		long lStack_48;

		UnityEngine_PlayerPrefs.SetString("Username",name);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if (pWVar5 != null) {
			pWVar6 = pWVar5.LocalPlayer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (!bVar2) {
				return;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((pWVar5 != null) && (pWVar6 = pWVar5.LocalPlayer, pWVar6 != null)) {
				lVar1 = tpidr_el0;
				lStack_48 = *(long *)(lVar1 + 0x28);
				pFVar7 = pWVar6._object;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pFVar7,null);
				if (!bVar2) {
					pFVar7 = pWVar6._object;
					if (pFVar7 == null) {
		LAB_0277f6d0:
						ThrowNullReferenceException();
					}
					exists = pFVar7._runner;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Implicit(exists);
					if (bVar2) {
						if (pFVar7._runner == null) goto LAB_0277f6d0;
						uVar3 = func_0x026bdfb8(pFVar7._runner,pFVar7,0);
						if (((((uVar3 & 1) != 0) && (pFVar7 = pWVar6._object, pFVar7 != null)) && (((byte)pFVar7.RuntimeFlags >> 1 & 1) == 0)) && (uVar3 = func_0x02763d4c(pFVar7,0), (uVar3 & 1) != 0)) {
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar5 = Wardraft_Network_FusionSession._Main_k__BackingField;
							str = UnityEngine_PlayerPrefs.GetString("Username");
							Fusion_NetworkString<_32>.op_Implicit(str,Method_Fusion_NetworkString<_32>_op_Implicit__);
							pMVar4 = 0x84;
							func_0x05699ae0(&FStack_158,auStack_d0);
							Wardraft_Network_NetworkedPlayer.set_NetName(pWVar6,&FStack_158,pMVar4);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
							pMVar4 = method_00;
							if (bVar2) {
								if (pWVar5 == null) goto LAB_0277f6d0;
								Wardraft_Network_NetworkedPlayer.set_NetColour(pWVar6,pWVar5.Colour,method_00);
								*(undefined8 *)&(pWVar6._NetMetaId)._data._data31 = 0;
								func_0x026009b8(&(pWVar6._NetMetaId)._data._data31,0);
								Wardraft_Network_NetworkedPlayer.WriteCosmetics(pWVar6,method_01);
								pMVar4 = extraout_x1;
							}
							Wardraft_Network_NetworkedPlayer.RefreshPlayerValues(pWVar6,pMVar4);
						}
					}
				}
				if (*(long *)(lVar1 + 0x28) != lStack_48) {
					FUN_05699c00();
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void SetColour(Color colour)
	{
		bool bVar1;
		Il2CppObject *obj;
		System_String_o *value;
		Wardraft_Network_FusionSession_o *pWVar2;
		Wardraft_Network_NetworkedPlayer_o *pWVar3;
		float fStack_60;
		float fStack_5c;
		float fStack_58;
		float fStack_54;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar2 == null) goto LAB_0275b720;
			(pWVar2.Colour).r = colour.r;
			(pWVar2.Colour).g = colour.g;
			(pWVar2.Colour).b = colour.b;
			(pWVar2.Colour).a = colour.a;
		}
		fStack_60 = colour.r;
		fStack_5c = colour.g;
		fStack_58 = colour.b;
		fStack_54 = colour.a;
		obj = func_0x02600b74(UnityEngine_Color_TypeInfo,&fStack_60);
		value = UnityEngine_JsonUtility.ToJson(obj);
		UnityEngine_PlayerPrefs.SetString("Colour",value);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar2 == null) {
		LAB_0275b720:
				ThrowNullReferenceException();
			}
			pWVar3 = pWVar2.LocalPlayer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar1) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((pWVar2 == null) || (pWVar3 = pWVar2.LocalPlayer, pWVar3 == null)) goto LAB_0275b720;
				Wardraft_Network_NetworkedPlayer.PushPlayerValues(pWVar3);
			}
		}
		return;
	}

	public static void SetCosmetics(Dictionary<string, string> cosmetics)
	{
		long lVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_string__string__o **ppSVar3;
		ulong uVar4;
		System_String_o *str;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar5;
		Wardraft_Network_NetworkedPlayer_o *pWVar6;
		Wardraft_Network_FusionSession_o *pWVar7;
		Fusion_NetworkObject_o *pFVar8;
		Fusion_NetworkRunner_o *exists;
		Fusion_NetworkString__32__o FStack_158;
		undefined1 auStack_d0 [136];
		long lStack_48;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if (pWVar7 != null) {
			ppSVar3 = &pWVar7._Cosmetics_k__BackingField;
			*ppSVar3 = cosmetics;
			func_0x026009b8(ppSVar3,cosmetics);
			Photon_VR_Saving_PhotonVRValueSaver.SaveDictionary("Cosmetics",cosmetics);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar7 != null) {
				pWVar6 = pWVar7.LocalPlayer;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
				if (!bVar2) {
					return;
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((pWVar7 != null) && (pWVar6 = pWVar7.LocalPlayer, pWVar6 != null)) {
					lVar1 = tpidr_el0;
					lStack_48 = *(long *)(lVar1 + 0x28);
					pFVar8 = pWVar6._object;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pFVar8,null);
					if (!bVar2) {
						pFVar8 = pWVar6._object;
						if (pFVar8 == null) {
		LAB_0277f6d0:
							ThrowNullReferenceException();
						}
						exists = pFVar8._runner;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Implicit(exists);
						if (bVar2) {
							if (pFVar8._runner == null) goto LAB_0277f6d0;
							uVar4 = func_0x026bdfb8(pFVar8._runner,pFVar8,0);
							if (((((uVar4 & 1) != 0) && (pFVar8 = pWVar6._object, pFVar8 != null)) && (((byte)pFVar8.RuntimeFlags >> 1 & 1) == 0)) && (uVar4 = func_0x02763d4c(pFVar8,0), (uVar4 & 1) != 0)) {
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
								str = UnityEngine_PlayerPrefs.GetString("Username");
								Fusion_NetworkString<_32>.op_Implicit(str,Method_Fusion_NetworkString<_32>_op_Implicit__);
								pMVar5 = 0x84;
								func_0x05699ae0(&FStack_158,auStack_d0);
								Wardraft_Network_NetworkedPlayer.set_NetName(pWVar6,&FStack_158,pMVar5);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
								pMVar5 = method_00;
								if (bVar2) {
									if (pWVar7 == null) goto LAB_0277f6d0;
									Wardraft_Network_NetworkedPlayer.set_NetColour(pWVar6,pWVar7.Colour,method_00);
									*(undefined8 *)&(pWVar6._NetMetaId)._data._data31 = 0;
									func_0x026009b8(&(pWVar6._NetMetaId)._data._data31,0);
									Wardraft_Network_NetworkedPlayer.WriteCosmetics(pWVar6,method_01);
									pMVar5 = extraout_x1_03;
								}
								Wardraft_Network_NetworkedPlayer.RefreshPlayerValues(pWVar6,pMVar5);
							}
						}
					}
					if (*(long *)(lVar1 + 0x28) != lStack_48) {
						FUN_05699c00();
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void SetCosmetic(string type, string cosmeticId)
	{
		long lVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_string__string__o *this;
		ulong uVar3;
		System_String_o *str;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar4;
		Wardraft_Network_NetworkedPlayer_o *pWVar5;
		Fusion_NetworkObject_o *pFVar6;
		Wardraft_Network_FusionSession_o *pWVar7;
		Fusion_NetworkRunner_o *exists;
		Fusion_NetworkString__32__o FStack_158;
		undefined1 auStack_d0 [136];
		long lStack_48;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((pWVar7 != null) && (this = pWVar7._Cosmetics_k__BackingField, this != null)) {
			System_Collections_Generic_Dictionary<object,_object>.set_Item(this, type,cosmeticId,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar7 != null) {
				Photon_VR_Saving_PhotonVRValueSaver.SaveDictionary("Cosmetics",pWVar7._Cosmetics_k__BackingField);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if (pWVar7 != null) {
					pWVar5 = pWVar7.LocalPlayer;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
					if (!bVar2) {
						return;
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar7 = Wardraft_Network_FusionSession._Main_k__BackingField;
					if ((pWVar7 != null) && (pWVar5 = pWVar7.LocalPlayer, pWVar5 != null)) {
						lVar1 = tpidr_el0;
						lStack_48 = *(long *)(lVar1 + 0x28);
						pFVar6 = pWVar5._object;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pFVar6,null);
						if (!bVar2) {
							pFVar6 = pWVar5._object;
							if (pFVar6 == null) {
		LAB_0277f6d0:
								ThrowNullReferenceException();
							}
							exists = pFVar6._runner;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Implicit(exists);
							if (bVar2) {
								if (pFVar6._runner == null) goto LAB_0277f6d0;
								uVar3 = func_0x026bdfb8(pFVar6._runner,pFVar6,0);
								if (((((uVar3 & 1) != 0) && (pFVar6 = pWVar5._object, pFVar6 != null)) && (((byte)pFVar6.RuntimeFlags >> 1 & 1) == 0)) && (uVar3 = func_0x02763d4c(pFVar6,0), (uVar3 & 1) != 0)) {
									if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar7 = Wardraft_Network_FusionSession. _Main_k__BackingField;
									str = UnityEngine_PlayerPrefs.GetString("Username");
									Fusion_NetworkString<_32>.op_Implicit(str,Method_Fusion_NetworkString<_32>_op_Implicit__);
									pMVar4 = 0x84;
									func_0x05699ae0(&FStack_158,auStack_d0);
									Wardraft_Network_NetworkedPlayer.set_NetName(pWVar5,&FStack_158,pMVar4);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
									pMVar4 = method_00;
									if (bVar2) {
										if (pWVar7 == null) goto LAB_0277f6d0;
										Wardraft_Network_NetworkedPlayer.set_NetColour(pWVar5,pWVar7.Colour,method_00);
										*(undefined8 *)&(pWVar5._NetMetaId)._data._data31 = 0;
										func_0x026009b8(&(pWVar5._NetMetaId)._data._data31,0);
										Wardraft_Network_NetworkedPlayer.WriteCosmetics(pWVar5,method_01);
										pMVar4 = extraout_x1;
									}
									Wardraft_Network_NetworkedPlayer.RefreshPlayerValues(pWVar5,pMVar4);
								}
							}
						}
						if (*(long *)(lVar1 + 0x28) != lStack_48) {
							FUN_05699c00();
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private string Where()
	{
		bool bVar1;
		System_String_array *values;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		UnityEngine_RuntimePlatform_c *pUStack_48;
		undefined8 uStack_40;
		int iStack_38;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isEditor();
		pSVar2 = "EDITOR";
		if (!bVar1) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_38 = UnityEngine_Application.get_platform();
			pUStack_48 = UnityEngine_RuntimePlatform_TypeInfo;
			uStack_40 = 0xffffffffffffffff;
			pSVar2 = System_Enum.ToString(&pUStack_48);
		}
		values = func_0x02600adc(string___TypeInfo,5);
		if ((int)values.Length != 0) {
			values[0] = pSVar2;
			func_0x026009b8(values.m_Items,pSVar2);
			if (1 < (uint)values.Length) {
				values[1] = ", game version '";
				func_0x026009b8();
				if (2 < (uint)values.Length) {
					values[2] = "63";
					func_0x026009b8(values.m_Items + 2);
					if (3 < (uint)values.Length) {
						values[3] = "' / app ";
						func_0x026009b8();
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = UnityEngine_Application.get_version();
						if (4 < (uint)values.Length) {
							values[4] = pSVar2;
							func_0x026009b8();
							pSVar2 = System_String.Concat(values);
							return pSVar2;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void LogJoined()
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_Object_array *pSVar3;
		System_String_o *pSVar4;
		undefined8 *puVar5;
		MethodInfo *method_00;
		undefined8 uVar6;
		MethodInfo *method_01;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;
		Fusion_NetworkRunner_o *__this_00;
		Il2CppObject *pIVar11;
		System_Action_NetworkRunner__o *pSVar12;
		undefined1 auVar13 [16];
		undefined1 auVar14 [16];
		int iStack_44;
		int iStack_40;
		undefined4 uStack_3c;
		undefined4 uStack_38;
		undefined4 uStack_34;

		auVar13._8_8_ = method;
		auVar13._0_8_ = this;
		__this_00 = this._Runner_k__BackingField;
		if (__this_00 != null) {
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00);
			if (bVar1) {
				pSVar2 = Wardraft_Network_FusionSession.Where(0x1,method_00);
				pSVar2 = System_String.Concat("[Network] Mode: OFFLINE (Fusion Single Player, no server, nobody can join you). ",pSVar2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar6 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar6 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar10 = UnityEngine_Debug.s_Logger;
				lVar7 = *(long *)pUVar10;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
							goto LAB_05439808;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
				(*(code *)*puVar5)(pUVar10,2,pSVar2,puVar5[1]);
				return;
			}
			pSVar12 = __this_00[1]._onGameStartAction;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.NetFallbackOffline = false;
			pSVar3 = func_0x02600adc(object___TypeInfo,4);
			uStack_34 = *(undefined4 *)&__this_00[1]._remoteDestroyQueue;
			auVar13 = func_0x02600b74(Fusion_GameMode_TypeInfo,&uStack_34);
			pIVar11 = auVar13._0_8_;
			if (pSVar3 != null) {
				if ((pIVar11 != null) && (lVar7 = func_0x02600b70(pIVar11,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0275c234;
				if ((int)pSVar3.Length == 0) goto LAB_0275c22c;
				pSVar3[0] = pIVar11;
				auVar13 = func_0x026009b8(pSVar3.m_Items,pIVar11);
				if (pSVar12 == null) goto LAB_0275c230;
				pIVar11 = pSVar12.invoke_impl;
				if ((pIVar11 != null) && (lVar7 = func_0x02600b70(pIVar11,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_0275c234:
					uVar6 = func_0x02600cac();
					FUN_02600b5c(uVar6,0);
				}
				if (1 < (uint)pSVar3.Length) {
					pSVar3[1] = pIVar11;
					func_0x026009b8(pSVar3.m_Items + 1,pIVar11);
					pSVar2 = this.Region;
					if ((pSVar2 != null) && (lVar7 = func_0x02600b70(pSVar2,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0275c234;
					if (2 < (uint)pSVar3.Length) {
						pSVar3[2] = pSVar2;
						auVar13 = func_0x026009b8(pSVar3.m_Items + 2,pSVar2);
						pSVar2 = Wardraft_Network_FusionSession.Where(auVar13._0_8_,auVar13._8_8_);
						if ((pSVar2 != null) && (lVar7 = func_0x02600b70(pSVar2,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0275c234;
						if (3 < (uint)pSVar3.Length) {
							pSVar3[3] = pSVar2;
							func_0x026009b8(pSVar3.m_Items + 3,pSVar2);
							pSVar2 = System_String.Format("[Network] Mode: ONLINE (Fusion {0}), region '{1}' (fixed region setting '{2}'). {3}",pSVar3);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar2);
							auVar13 = func_0x02600adc(object___TypeInfo,4);
							pSVar3 = auVar13._0_8_;
							auVar14._8_8_ = 0;
							auVar14._0_8_ = auVar13._8_8_;
							auVar13 = auVar14 << 0x40;
							if (pSVar3 == null) goto LAB_0275c230;
							pIVar11 = pSVar12.method_ptr;
							if ((pIVar11 != null) && (lVar7 = func_0x02600b70(pIVar11,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0275c234;
							if ((int)pSVar3.Length != 0) {
								pSVar3[0] = pIVar11;
								func_0x026009b8(pSVar3.m_Items,pIVar11);
								uStack_38 = (undefined4)pSVar12.method;
								pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_38);
								if ((pIVar11 != null) && (lVar7 = func_0x02600b70(pIVar11,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0275c234;
								if (1 < (uint)pSVar3.Length) {
									pSVar3[1] = pIVar11;
									func_0x026009b8(pSVar3.m_Items + 1,pIVar11);
									uStack_3c = *(undefined4 *)((long)&pSVar12.method + 4);
									pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_3c);
									if ((pIVar11 != null) && (lVar7 = func_0x02600b70(pIVar11,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0275c234;
									if (2 < (uint)pSVar3.Length) {
										pSVar3[2] = pIVar11;
										func_0x026009b8(pSVar3.m_Items + 2,pIVar11);
										pIVar11 = pSVar12.invoke_impl;
										if ((pIVar11 != null) && (lVar7 = func_0x02600b70(pIVar11,(((pSVar3.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0275c234;
										if (3 < (uint)pSVar3.Length) {
											pSVar3[3] = pIVar11;
											func_0x026009b8(pSVar3.m_Items + 3,pIVar11);
											pSVar2 = System_String.Format("[Network] Joined room '{0}' ({1}/{2} players), ONLINE region '{3}', ",pSVar3);
											iStack_40 = Wardraft_Network_FusionSession.get_LocalActor(this,method_01);
											auVar13 = func_0x02600b74(int_TypeInfo,&iStack_40);
											iStack_44 = Wardraft_Network_FusionSession.get_MasterActor(this,auVar13._8_8_);
											auVar14 = func_0x02600b74(int_TypeInfo,&iStack_44);
											pSVar4 = Wardraft_Network_FusionSession.Where(auVar14._0_8_,auVar14._8_8_);
											pSVar4 = System_String.Format("I am actor {0}, master {1}. {2}",auVar13._0_8_, auVar14._0_8_,pSVar4);
											pSVar2 = System_String.Concat(pSVar2,pSVar4);
											UnityEngine_Debug.Log(pSVar2);
											return;
										}
									}
								}
							}
						}
					}
				}
		LAB_0275c22c:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_0275c230:
		ThrowNullReferenceException(auVar13._0_8_,auVar13._8_8_);
	}

	public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
	{
		System_String_o **ppSVar1;
		Fusion_PlayerRef_o FVar2;
		bool bVar3;
		int item;
		Fusion_PlayerRef_o FVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *arg1;
		System_String_o *pSVar6;
		MethodInfo *method_00;
		System_Action_NetworkRunner__o *pSVar7;
		System_Action_int__o *pSVar8;
		Fusion_NetworkRunner_o *y;
		undefined1 auVar9 [16];
		int iStack_54;
		Fusion_PlayerRef_o FStack_48;
		int iStack_44;

		FStack_48.Raw = player.Raw;
		y = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(runner,y);
		if (bVar3) {
			return;
		}
		this.activeFrame = -1;
		if (this.departedRefs != null) {
			System_Collections_Generic_HashSet<PlayerRef>.Remove(this.departedRefs,player, Method_System_Collections_Generic_HashSet<PlayerRef>_Remove__);
			if (this.actors != null) {
				method_00 = Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_Remove__;
				System_Collections_Generic_Dictionary<PlayerRef,_int>.Remove(this.actors,player,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_Remove__);
				item = Wardraft_Network_FusionSession.ActorOf(this,player,method_00);
				if (this.leftActors != null) {
					System_Collections_Generic_HashSet<int>.Remove(this.leftActors,item, Method_System_Collections_Generic_HashSet<int>_Remove__);
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iStack_44 = Fusion_PlayerRef.get_PlayerId(&FStack_48);
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
					iStack_54 = item;
					arg1 = func_0x02600b74(int_TypeInfo,&iStack_54);
					FVar2.Raw = FStack_48.Raw;
					if (runner != null) {
						FVar4 = Fusion_NetworkRunner.get_LocalPlayer(runner);
						ppSVar1 = &" (me)";
						if (FVar2.Raw != FVar4.Raw) {
							ppSVar1 = &"";
						}
						pSVar6 = System_String.Format("[Network] Player ref {0} = actor {1}{2}.",pIVar5,arg1,*ppSVar1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar6);
						FVar2.Raw = FStack_48.Raw;
						FVar4 = Fusion_NetworkRunner.get_LocalPlayer(runner);
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
						}
						if (FVar2.Raw == FVar4.Raw) {
							pSVar7 = this.LocalJoined;
							if (pSVar7 != null) {
								(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,runner,pSVar7.method);
							}
						}
						else {
							bVar3 = Fusion_NetworkRunner.get_IsSinglePlayer(runner);
							if (!bVar3) {
								iStack_44 = item;
								auVar9 = func_0x02600b74(int_TypeInfo,&iStack_44);
								pSVar6 = Wardraft_Network_FusionSession.get_SessionName(this,auVar9._8_8_);
								if (runner[1]._onGameStartAction == null) goto LAB_0275c590;
								iStack_54 = (int)(runner[1]._onGameStartAction).method;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_54);
								pSVar6 = System_String.Format("[Network] Player joined: (#{0}). Room '{1}' now has {2} players.",auVar9._0_8_,pSVar6,pIVar5);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar6);
							}
						}
						pSVar8 = this.PlayerJoined;
						if (pSVar8 == null) {
							return;
						}
						(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,item,pSVar8.method);
						return;
					}
				}
			}
		}
		LAB_0275c590:
		ThrowNullReferenceException();
	}

	public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
	{
		bool bVar1;
		uint actor;
		System_String_o *pSVar2;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		System_Action_int__o *pSVar4;
		Fusion_NetworkRunner_o *y;
		int iStack_40;
		uint uStack_3c;
		Fusion_PlayerRef_o aFStack_38 [2];

		aFStack_38[0].Raw = player.Raw;
		y = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(runner,y);
		if (bVar1) {
			return;
		}
		this.activeFrame = -1;
		actor = Wardraft_Network_FusionSession.ActorOf(this,player,pMVar3);
		pSVar2 = Wardraft_Network_FusionSession.NickName((ulong)actor,actor,pMVar3);
		uStack_3c = actor;
		arg1 = func_0x02600b74(int_TypeInfo,&uStack_3c);
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
		}
		iStack_40 = Fusion_PlayerRef.get_PlayerId(aFStack_38);
		arg2 = func_0x02600b74(int_TypeInfo,&iStack_40);
		pSVar2 = System_String.Format("[Network] Player left: '{0}' (#{1}, ref {2}).",pSVar2,arg1,arg2);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar2);
		if (this.excluded != null) {
			bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.excluded,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
			if (0 < (int)actor) {
				if (this.leftActors == null) goto LAB_0275c7e8;
				System_Collections_Generic_HashSet<int>.Add(this.leftActors,actor, Method_System_Collections_Generic_HashSet<int>_Add__);
			}
			if (this.actors != null) {
				System_Collections_Generic_Dictionary<PlayerRef,_int>.Remove(this.actors,aFStack_38[0],  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_Remove__);
				if (this.departedRefs != null) {
					System_Collections_Generic_HashSet<PlayerRef>.Add(this.departedRefs,aFStack_38[0], Method_System_Collections_Generic_HashSet<PlayerRef>_Add__);
					if (bVar1) {
						return;
					}
					pSVar4 = this.PlayerLeft;
					pMVar3 = extraout_x1;
					if (pSVar4 != null) {
						(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,actor,pSVar4.method);
						pMVar3 = extraout_x1_00;
					}
					Wardraft_Network_FusionSession.MergeOnPlayerLeft(this,pMVar3);
					return;
				}
			}
		}
		LAB_0275c7e8:
		ThrowNullReferenceException();
	}

	public void OnShutdown(NetworkRunner runner, ShutdownReason reason)
	{
		System_String_o **ppSVar1;
		int iVar2;
		ulong uVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		int iVar9;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_String_o *arg1;
		System_String_array *pSVar12;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		byte bVar13;
		System_Action_NetworkRunner__o *pSVar14;
		System_Action_o *pSVar15;
		Fusion_NetworkRunner_o *y;
		Wardraft_Network_FusionSession_o *pWVar16;
		System_String_o *pSStack_78;
		undefined1 auStack_6c [4];
		int iStack_68;
		char acStack_64 [4];

		method_03 = (ulong)(uint)reason;
		Wardraft_Network_FusionSession.HubSessionEnded(this,runner,method_03);
		y = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(runner,y);
		if (!bVar5) {
			iVar2 = this._State_k__BackingField;
			if (runner == null) {
		LAB_0275d280:
				ThrowNullReferenceException();
			}
			bVar5 = Fusion_NetworkRunner.get_IsSinglePlayer(runner);
			pSStack_78 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
			pSVar14 = runner[1]._onGameStartAction;
			if ((pSVar14 == null) || ((char)pSVar14.delegate_trampoline == '\0')) {
				bVar4 = false;
			}
			else {
				bVar4 = *(char *)((long)&pSVar14.delegate_trampoline + 2) == '\0';
			}
			bVar5 = !bVar5;
			bVar6 = System_String.IsNullOrEmpty(pSStack_78);
			if ((((iVar2 == 4) && (bVar6 && bVar5)) && (this.knownRunner == runner)) && (bVar6 = System_String.IsNullOrEmpty(this.knownSession), !bVar6)) {
				acStack_64[0] = this.knownPrivate;
				pSStack_78 = this.knownSession;
				bVar4 = (bool)acStack_64[0] != false;
				pIVar10 = func_0x02600b74(bool_TypeInfo,acStack_64);
				pSVar11 = System_String.Format("[Network] Shutdown: session info no longer valid, using the last known session '{0}' (private {1}).",pSStack_78,pIVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar11);
			}
			this._State_k__BackingField = 0;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.CurrentPubCode = "";
			func_0x026009b8();
			if (this.actors == null) goto LAB_0275d280;
			System_Collections_Generic_Dictionary<PlayerRef,_int>.Clear(this.actors,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_Clear__);
			if (this.leftActors == null) goto LAB_0275d280;
			System_Collections_Generic_HashSet<int>.Clear(this.leftActors, Method_System_Collections_Generic_HashSet<int>_Clear__);
			if (this.excluded == null) goto LAB_0275d280;
			System_Collections_Generic_HashSet<int>.Clear(this.excluded, Method_System_Collections_Generic_HashSet<int>_Clear__);
			if (this.departedRefs == null) goto LAB_0275d280;
			System_Collections_Generic_HashSet<PlayerRef>.Clear(this.departedRefs, Method_System_Collections_Generic_HashSet<PlayerRef>_Clear__);
			bVar6 = this.userLeaving;
			this.activeFrame = -1;
			if ((reason != 0) || (bVar6 == false)) {
				iStack_68 = reason;
				pIVar10 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&iStack_68);
				pSVar11 = "{0}{1}";
				arg1 = "";
				if (this.pendingNetReason != null) {
					arg1 = System_String.Concat(" / ",this.pendingNetReason);
				}
				pSVar11 = System_String.Format(pSVar11,pIVar10,arg1);
				this._LastDisconnectReason_k__BackingField = pSVar11;
				func_0x026009b8(&this._LastDisconnectReason_k__BackingField);
				pSVar12 = func_0x02600adc(string___TypeInfo,5);
				pSVar11 = this._LastDisconnectReason_k__BackingField;
				auStack_6c[0] = iVar2 == 4;
				pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_6c);
				pSVar11 = System_String.Format("[Network] Disconnected: {0} (session '{1}', was in room {2}, ",pSVar11,pSStack_78, pIVar10);
				if (pSVar12 == null) goto LAB_0275d280;
				if ((int)pSVar12.Length == 0) goto LAB_0275d284;
				pSVar12[0] = pSVar11;
				func_0x026009b8(pSVar12.m_Items,pSVar11);
				bVar8 = this.userLeaving;
				ppSVar1 = &"NOT requested";
				uVar3 = (ulong)bVar8 ^ 1;
				if (bVar8 != false) {
					ppSVar1 = &"we left";
					uVar3 = (ulong)bVar8;
				}
				if ((uint)pSVar12.Length <= (uint)uVar3) goto LAB_0275d284;
				pSVar12[uVar3] = *ppSVar1;
				func_0x026009b8();
				if ((uint)pSVar12.Length < 3) goto LAB_0275d284;
				pSVar12[2] = ", app ";
				func_0x026009b8(pSVar12.m_Items + 2);
				ppSVar1 = &"running";
				if (0.0 <= this.pausedAt) {
					ppSVar1 = &"paused";
				}
				if ((uint)pSVar12.Length < 4) goto LAB_0275d284;
				pSVar12[3] = *ppSVar1;
				func_0x026009b8(pSVar12.m_Items + 3);
				if ((uint)pSVar12.Length < 5) goto LAB_0275d284;
				pSVar12[4] = ").";
				func_0x026009b8();
				pSVar11 = System_String.Concat(pSVar12);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar11);
			}
			this.pendingNetReason = 0x0;
			func_0x026009b8(&this.pendingNetReason,0);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log("Disconnected from server");
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar9 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar9 == 2) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar13 = Wardraft_CargoPlane_Destinations.MatchPrivate ^ 1;
			}
			else {
				bVar13 = 0;
			}
			bVar8 = iVar2 == 4 && ((reason != 0 && bVar6 == false) && bVar5);
			if (bVar8) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar7 = UnityEngine_Object.op_Equality(pWVar16,this);
				if (bVar7) {
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Application.get_isPlaying();
					if ((bVar13 == 0) && (bVar7)) {
						if ((Wardraft_Player_ReconnectRestore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Player_ReconnectRestore.Capture();
					}
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar7 = UnityEngine_Object.op_Equality(pWVar16,this);
				if (bVar7) {
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Application.get_isPlaying();
					if (bVar7) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar9 = Wardraft_CargoPlane_Destinations.get_Current();
						if (iVar9 == 2) {
							if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_DzRejoin.RecordLocalOffer("connection lost");
						}
					}
				}
			}
			this._Runner_k__BackingField = 0x0;
			func_0x026009b8(&this._Runner_k__BackingField,0);
			Wardraft_Network_FusionSession.ReportSessionName(this,method_01);
			if (iVar2 == 4) {
				pSVar15 = this.SessionEnded;
				if (pSVar15 != null) {
					(*(code *)pSVar15.invoke_impl)(pSVar15.method_code,pSVar15.method);
				}
				if (bVar8) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar8 = UnityEngine_Object.op_Equality(pWVar16,this);
					if (bVar8) {
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Application.get_isPlaying();
						if (bVar8) {
							if ((this._LastDisconnectReason_k__BackingField == null) || (pSVar12 = System_String.Split(this._LastDisconnectReason_k__BackingField,0x20,0), pSVar12 == null)) goto LAB_0275d280;
							if ((int)pSVar12.Length == 0) {
		LAB_0275d284:
								ThrowIndexOutOfRangeException();
							}
							pSVar11 = pSVar12[0];
							if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Application_TypeInfo);
							}
							iVar9 = UnityEngine_Application.get_internetReachability();
							pSVar11 = Wardraft_Loading_NetMessages.ForFailure(pSVar11,iVar9 != 0,false,true);
							if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
							}
							Wardraft_Loading_NetNotice.Show(pSVar11,8.0);
						}
					}
				}
			}
			if (reason != 0 && bVar6 == false) {
				bVar13 = 1;
			}
			else {
				bVar13 = iVar2 == 4 & (this.userLeaving ^ 0xffU);
			}
			if (((bVar13 & (iVar2 == 4 && bVar5)) != 0) && (bVar5 = System_String.IsNullOrEmpty(pSStack_78), !bVar5)) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Equality(pWVar16,this);
				if (bVar5) {
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Application.get_isPlaying();
					if (bVar5) {
						pSVar11 = this.reconnectSession;
						this.reconnectSession = pSStack_78;
						func_0x026009b8(&this.reconnectSession);
						this.reconnectPrivate = bVar4;
						if (pSVar11 == null) {
							this.reconnectAttempt = 0;
							if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Hub_WardraftHubLink.ConnectionDropped();
							Wardraft_Network_FusionSession.Reconnect(this,method_02);
						}
					}
				}
			}
		}
		return;
	}

	public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Fusion_PlayerRef_o playerRef;
		System_String_o *pSVar3;
		Il2CppObject *arg0;
		Il2CppObject *arg2;
		int iVar4;
		System_String_o *arg1;
		double dVar5;
		double dVar6;
		Fusion_Sockets_NetDisconnectReason_c *pFVar7;
		double dVar8;
		byte abStack_7c [4];
		Fusion_Sockets_NetDisconnectReason_c *pFStack_78;
		undefined8 uStack_70;
		byte bStack_68;

		pFStack_78 = Fusion_Sockets_NetDisconnectReason_TypeInfo;
		uStack_70 = 0xffffffffffffffff;
		bStack_68 = reason;
		pSVar3 = System_Enum.ToString(&pFStack_78);
		this.pendingNetReason = pSVar3;
		func_0x026009b8(&this.pendingNetReason);
		abStack_7c[0] = reason;
		arg0 = func_0x02600b74(Fusion_Sockets_NetDisconnectReason_TypeInfo,abStack_7c);
		pSVar3 = "[Network] Disconnected from server: {0} (app {1}, ping {2} ms).";
		ppSVar1 = &"running";
		if (0.0 <= this.pausedAt) {
			ppSVar1 = &"paused";
		}
		arg1 = *ppSVar1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(runner,null);
		if (bVar2) {
			bVar2 = Fusion_NetworkRunner.get_IsRunning(runner);
			if (bVar2) {
				playerRef = Fusion_NetworkRunner.get_LocalPlayer(runner);
				dVar5 = Fusion_NetworkRunner.GetPlayerRtt(runner,playerRef);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar8 = (double)(float)(dVar5 * 1000.0);
				dVar6 = (double)func_0x05699b50(dVar8,&pFStack_78);
				if (0.0 <= (float)(dVar5 * 1000.0)) {
					if (dVar6 == 0.5) {
						dVar5 = 1.0;
						goto LAB_0275d5b0;
					}
					pFVar7 = (long)(dVar8 + 0.5);
				}
				else if (dVar6 == -0.5) {
					dVar5 = -1.0;
		LAB_0275d5b0:
					pFVar7 = pFStack_78;
					if (((long)(double)pFStack_78 & 1U) != 0) {
						pFVar7 = ((double)pFStack_78 + dVar5);
					}
				}
				else {
					pFVar7 = (long)(dVar8 + -0.5);
				}
				iVar4 = -0x80000000;
				if ((double)pFVar7 != INFINITY) {
					iVar4 = (int)(double)pFVar7;
				}
				goto LAB_0275d5f0;
			}
		}
		iVar4 = -1;
		LAB_0275d5f0:
		pFStack_78 = CONCAT44(pFStack_78._4_4_,iVar4);
		arg2 = func_0x02600b74(int_TypeInfo,&pFStack_78);
		pSVar3 = System_String.Format(pSVar3,arg0,arg1,arg2);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(pSVar3);
		return;
	}

	public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
	{
		Il2CppObject *arg0;
		System_String_o *message;
		byte abStack_34 [4];

		abStack_34[0] = reason;
		arg0 = func_0x02600b74(Fusion_Sockets_NetConnectFailedReason_TypeInfo,abStack_34);
		message = System_String.Format("[Network] Connect failed: {0}.",arg0);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(message);
		return;
	}

	public void OnConnectedToServer(NetworkRunner runner)
	{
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

	public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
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

	public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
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

	private static string PubNameFor(Destination d, ICollection<string> refused)
	{
		System_String_o **ppSVar1;
		ushort uVar2;
		bool bVar3;
		System_DateTime_o d1;
		System_String_o *pSVar4;
		VirtualInvokeData *pVVar5;
		System_Collections_Generic_HashSet_object__o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_04;
		System_Collections_Generic_ICollection_string__c *pSVar6;
		ulong uVar7;
		int *piVar8;
		System_String_o *pSVar9;
		System_Collections_Generic_HashSet_string__o *obj;
		double dVar10;
		undefined1 auVar11 [16];
		System_DateTime_o SStack_88;
		bool abStack_80 [4];
		int iStack_7c;
		System_TimeSpan_o SStack_78;
		long lStack_68;

		lStack_68 = 0;
		SStack_78._ticks = 0;
		iStack_7c = 0;
		abStack_80[0] = false;
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		d1 = System_DateTime.get_UtcNow();
		SStack_88._dateData = 0;
		System_DateTime.ctor(&SStack_88,0x7ea,1,1,0,0,0,1);
		SStack_78 = System_DateTime.op_Subtraction(d1,SStack_88);
		if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_TimeSpan_TypeInfo);
		}
		dVar10 = System_TimeSpan.get_TotalSeconds(&SStack_78);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lStack_68 = -0x8000000000000000;
		if ((double)(long)(dVar10 / 30.0) != INFINITY) {
			lStack_68 = (long)(dVar10 / 30.0);
		}
		ppSVar1 = &"DM_P";
		if (d != 4) {
			ppSVar1 = &"DZ_P";
		}
		pSVar9 = *ppSVar1;
		pSVar4 = System_Int64.ToString((longlong)&lStack_68,"x");
		pSVar4 = System_String.Concat(pSVar9,pSVar4,"_");
		iStack_7c = 0;
		do {
			pSVar9 = System_Int32.ToString((int)&iStack_7c);
			pSVar9 = System_String.Concat(pSVar4,pSVar9);
			method_00 = extraout_x1;
			if (refused == null) {
		LAB_0275d9f0:
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				bVar3 = Wardraft_Network_FusionSession.HostRemoved(pSVar9,method_00);
				method_00 = extraout_x1_01;
				if (!bVar3) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					obj = Wardraft_Network_FusionSession.listedPubCodes;
					abStack_80[0] = false;
					System_Threading_Monitor.Enter(obj,abStack_80);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this =  Wardraft_Network_FusionSession.listedNames;
					bVar3 = System_Collections_Generic_HashSet<object>.Contains(this,pSVar9,  Method_System_Collections_Generic_HashSet<string>_Contains__);
					method_00 = extraout_x1_02;
					if (abStack_80[0] != false) {
						System_Threading_Monitor.Exit(obj);
						method_00 = extraout_x1_03;
					}
					if (!bVar3) {
						return pSVar9;
					}
				}
			}
			else {
				pSVar6 = refused.klass;
				uVar2._0_1_ = (pSVar6._2).rank;
				uVar2._1_1_ = (pSVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar2;
				if (uVar7 != 0) {
					piVar8 = &((pSVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_Generic_ICollection<string>_TypeInfo) {
							pVVar5 = pSVar6.vtable + (*piVar8 + 4);
							goto LAB_0275d9dc;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(refused,System_Collections_Generic_ICollection<string>_TypeInfo,4);
		LAB_0275d9dc:
				auVar11 = (*pVVar5.methodPtr)(refused,pSVar9,pVVar5.method);
				method_00 = auVar11._8_8_;
				if ((auVar11._0_8_ & 1) == 0) goto LAB_0275d9f0;
			}
			iStack_7c = iStack_7c + 1;
			if (0x27 < iStack_7c) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_04;
				}
				pSVar4 = Wardraft_Network_FusionSession.NewMatchName(d,method_00);
				return pSVar4;
			}
		} while( true );
	}

	private static string PrevBucketPubName(Destination d)
	{
		long lVar1;
		System_String_o **ppSVar2;
		System_DateTime_o d1;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		System_String_o *str0;
		double dVar4;
		System_DateTime_o SStack_48;
		long lStack_40;
		System_TimeSpan_o SStack_38;

		lStack_40 = 0;
		SStack_38._ticks = 0;
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo,method);
		}
		d1 = System_DateTime.get_UtcNow();
		SStack_48._dateData = 0;
		System_DateTime.ctor(&SStack_48,0x7ea,1,1,0,0,0,1);
		SStack_38 = System_DateTime.op_Subtraction(d1,SStack_48);
		if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_TimeSpan_TypeInfo);
		}
		dVar4 = System_TimeSpan.get_TotalSeconds(&SStack_38);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar1 = -0x8000000000000000;
		if ((double)(long)(dVar4 / 30.0) != INFINITY) {
			lVar1 = (long)(dVar4 / 30.0);
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((double)Wardraft_Network_FusionSession.BucketProbeSeconds <= dVar4 + (double)lVar1 * -30.0) {
			pSVar3 = 0x0;
		}
		else {
			ppSVar2 = &"DM_P";
			if (d != 4) {
				ppSVar2 = &"DZ_P";
			}
			str0 = *ppSVar2;
			lStack_40 = lVar1 + -1;
			pSVar3 = System_Int64.ToString((longlong)&lStack_40,"x");
			pSVar3 = System_String.Concat(str0,pSVar3,"_0");
		}
		return pSVar3;
	}

	[CompilerGenerated]
	public static float get_LastMergedAt()
	{
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionSession._LastMergedAt_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastMergedAt(float value)
	{
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Network_FusionSession._LastMergedAt_k__BackingField = value;
		return;
	}

	public static bool get_MergedRecently()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return fVar1 - Wardraft_Network_FusionSession. _LastMergedAt_k__BackingField < 120.0;
	}

	[CompilerGenerated]
	public static int get_LoneMerges()
	{
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionSession._LoneMerges_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LoneMerges(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		Wardraft_Network_FusionSession._LoneMerges_k__BackingField = value;
		return;
	}

	private void MergeNote(string line)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		System_Collections_Generic_List_string__o *pSVar4;
		System_String_array *pSVar5;
		ulonglong uStack_28;

		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uStack_28 = (ulonglong)System_DateTime.get_UtcNow();
		arg0 = func_0x02600b74(System_DateTime_TypeInfo,&uStack_28);
		pSVar3 = System_String.Format("{0:HH:mm:ss} {1}",arg0,line);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
		}
		pSVar4 = Wardraft_Network_FusionSession.MergeLog;
		if (pSVar4 != null) {
			if (0x3c < pSVar4._size) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
					pSVar4 = Wardraft_Network_FusionSession.MergeLog;
					if (pSVar4 == null) goto LAB_0275e2a8;
				}
				System_Collections_Generic_List<object>.RemoveAt(pSVar4,0, Method_System_Collections_Generic_List<string>_RemoveAt__);
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
			}
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			pSVar4 = Wardraft_Network_FusionSession.MergeLog;
			if (pSVar4 != null) {
				pSVar5 = pSVar4._items;
				pSVar4._version = pSVar4._version + 1;
				if (pSVar5 != null) {
					uVar1 = pSVar4._size;
					if (uVar1 < (uint)pSVar5.Length) {
						pSVar4._size = uVar1 + 1;
						pSVar5[(int)uVar1] = pSVar3;
						func_0x026009b8(pSVar5.m_Items + (int)uVar1,pSVar3);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar4,pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					pSVar3 = System_String.Concat("[Network] MERGE ",line);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					return;
				}
			}
		}
		LAB_0275e2a8:
		ThrowNullReferenceException();
	}

	private void NoteMergeStart(string from, string to, string kind)
	{
		MethodInfo *pMVar1;
		Il2CppObject *arg0;
		System_String_o *item;
		System_Collections_Generic_List_string__o *pSVar2;
		System_String_o **ppSVar3;
		System_String_array *pSVar4;
		System_String_o *pSVar5;
		Wardraft_Network_FusionSession_StaticFields *pWVar6;
		uint uVar7;
		float fVar8;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this.prevMergedAt = Wardraft_Network_FusionSession._LastMergedAt_k__BackingField;
		fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
		uVar7 = (Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished;
		if (uVar7 == 0) {
			func_0x02600b6c();
			uVar7 = (Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished;
		}
		pWVar6 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
		pWVar6._LastMergedAt_k__BackingField = fVar8;
		pSVar5 = "";
		if (from != null) {
			pSVar5 = from;
		}
		if (uVar7 == 0) {
			func_0x02600b6c();
			pWVar6 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
		}
		pWVar6.LastMergeFrom = pSVar5;
		func_0x026009b8(&pWVar6.LastMergeFrom,pSVar5);
		pSVar5 = "";
		if (to != null) {
			pSVar5 = to;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar3 = &Wardraft_Network_FusionSession.LastMergeTo;
		*ppSVar3 = pSVar5;
		func_0x026009b8(ppSVar3,pSVar5);
		ppSVar3 = &Wardraft_Network_FusionSession.LastMergeKind;
		*ppSVar3 = kind;
		func_0x026009b8(ppSVar3,kind);
		Wardraft_Network_FusionSession.MergesStarted = Wardraft_Network_FusionSession.MergesStarted + 1;
		pSVar4 = func_0x02600adc(string___TypeInfo,7);
		if ((int)pSVar4.Length != 0) {
			pSVar4[0] = "start ";
			func_0x026009b8(pSVar4.m_Items);
			if (1 < (uint)pSVar4.Length) {
				pSVar4[1] = kind;
				func_0x026009b8(pSVar4.m_Items + 1,kind);
				if (2 < (uint)pSVar4.Length) {
					pSVar4[2] = " '";
					func_0x026009b8(pSVar4.m_Items + 2);
					if (3 < (uint)pSVar4.Length) {
						pSVar4[3] = from;
						func_0x026009b8(pSVar4.m_Items + 3,from);
						if (4 < (uint)pSVar4.Length) {
							pSVar4[4] = "' -> '";
							func_0x026009b8(pSVar4.m_Items + 4);
							if (5 < (uint)pSVar4.Length) {
								pSVar4[5] = to;
								func_0x026009b8(pSVar4.m_Items + 5,to);
								if (6 < (uint)pSVar4.Length) {
									pSVar4[6] = "'";
									func_0x026009b8();
									pSVar5 = System_String.Concat(pSVar4);
									if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									System_DateTime.get_UtcNow();
									arg0 =  func_0x02600b74(System_DateTime_TypeInfo,&stack0xffffffffffffffd8);
									item = System_String.Format("{0:HH:mm:ss} {1}",arg0,pSVar5);
									if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
									}
									pSVar2 = Wardraft_Network_FusionSession.MergeLog;
									if (pSVar2 != null) {
										if (0x3c < pSVar2._size) {
											if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
												pSVar2 = Wardraft_Network_FusionSession.MergeLog;
												if (pSVar2 == null) goto LAB_0275e2a8;
											}
											System_Collections_Generic_List<object>.RemoveAt(pSVar2,0,  Method_System_Collections_Generic_List<string>_RemoveAt__);
										}
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
										}
										pMVar1 = Method_System_Collections_Generic_List<string>_Add__;
										pSVar2 = Wardraft_Network_FusionSession.MergeLog;
										if (pSVar2 != null) {
											pSVar4 = pSVar2._items;
											pSVar2._version = pSVar2._version + 1;
											if (pSVar4 != null) {
												uVar7 = pSVar2._size;
												if (uVar7 < (uint)pSVar4.Length) {
													pSVar2._size = uVar7 + 1;
													pSVar4[(int)uVar7] = item;
													func_0x026009b8(pSVar4.m_Items + (int)uVar7,item);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar2, item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
												}
												pSVar5 = System_String.Concat("[Network] MERGE ",pSVar5);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar5);
												return;
											}
										}
									}
		LAB_0275e2a8:
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void CancelMergeStart()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *arg0;
		System_String_o *item;
		System_Collections_Generic_List_string__o *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_String_array *pSVar5;
		Wardraft_Network_FusionSession_StaticFields *pWVar6;
		float fVar7;
		ulonglong uStack_28;

		fVar7 = this.prevMergedAt;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		pWVar6 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
		pWVar6._LastMergedAt_k__BackingField = fVar7;
		pWVar6.MergesStarted = pWVar6.MergesStarted + -1;
		pSVar4 = "cancelled (a trip was running)";
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uStack_28 = (ulonglong)System_DateTime.get_UtcNow();
		arg0 = func_0x02600b74(System_DateTime_TypeInfo,&uStack_28);
		item = System_String.Format("{0:HH:mm:ss} {1}",arg0,pSVar4);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
		}
		pSVar3 = Wardraft_Network_FusionSession.MergeLog;
		if (pSVar3 != null) {
			if (0x3c < pSVar3._size) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
					pSVar3 = Wardraft_Network_FusionSession.MergeLog;
					if (pSVar3 == null) goto LAB_0275e2a8;
				}
				System_Collections_Generic_List<object>.RemoveAt(pSVar3,0, Method_System_Collections_Generic_List<string>_RemoveAt__);
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
			}
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			pSVar3 = Wardraft_Network_FusionSession.MergeLog;
			if (pSVar3 != null) {
				pSVar5 = pSVar3._items;
				pSVar3._version = pSVar3._version + 1;
				if (pSVar5 != null) {
					uVar1 = pSVar3._size;
					if (uVar1 < (uint)pSVar5.Length) {
						pSVar3._size = uVar1 + 1;
						pSVar5[(int)uVar1] = item;
						func_0x026009b8(pSVar5.m_Items + (int)uVar1,item);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar3,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					pSVar4 = System_String.Concat("[Network] MERGE ",pSVar4);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar4);
					return;
				}
			}
		}
		LAB_0275e2a8:
		ThrowNullReferenceException();
	}

	private void NoteMergeResult(bool joined)
	{
		uint uVar1;
		Wardraft_Network_FusionSession_c *pWVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		Wardraft_Network_FusionSession_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		Wardraft_Network_FusionSession_StaticFields *pWVar5;
		float fVar6;
		int iStack_34;

		method_00 = (ulong)joined;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		pWVar2 = Wardraft_Network_FusionSession_TypeInfo;
		pWVar5 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
		if (joined) {
			pWVar5.MergesJoined = pWVar5.MergesJoined + 1;
			pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
			this.announceMergedIn = pSVar3;
			func_0x026009b8(&this.announceMergedIn);
			this.mergeOrigin = 0x0;
			func_0x026009b8(&this.mergeOrigin,0);
			pSVar4 = Wardraft_Network_FusionSession.get_SessionName(this,method_01);
			pSVar3 = "'";
			__this_00 =  System_String.Concat("joined '",pSVar4,"'");
		}
		else {
			pWVar5.MergesFellBack = pWVar5.MergesFellBack + 1;
			fVar6 = this.prevMergedAt;
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar1 = (Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished;
				pWVar5 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
				pWVar5._LastMergedAt_k__BackingField = fVar6;
				if (uVar1 == 0) {
					func_0x02600b6c();
					pWVar5 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
				}
			}
			else {
				pWVar5 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
				pWVar5._LastMergedAt_k__BackingField = fVar6;
			}
			pSVar4 = pWVar5.LastMergeTo;
			iStack_34 = this.lastStartFailure;
			pSVar3 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&iStack_34);
			__this_00 =  System_String.Format("target '{0}' refused ({1}): back to '{2}' first, else normal matchmaking",pSVar4,pSVar3,  Wardraft_Network_FusionSession.LastMergeFrom);
		}
		Wardraft_Network_FusionSession.MergeNote(__this_00,__this_00,pSVar3);
		return;
	}

	private void OnMergedInSeen(int actor)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Network_FusionSession_o *pWVar3;
		System_String_o *a;
		System_Collections_Generic_Dictionary_int__float__o *__this_00;
		float value;
		undefined1 auVar4 [16];
		int iStack_24;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,this);
		if (!bVar1) {
			a = this.mergedInSession;
			pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
			bVar1 = System_String.op_Inequality(a,pSVar2);
			if (bVar1) {
				if (this.mergedInAt == null) goto LAB_0275ea10;
				System_Collections_Generic_Dictionary<int,_float>.Clear(this.mergedInAt,  Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
				pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,method_01);
				this.mergedInSession = pSVar2;
				func_0x026009b8(&this.mergedInSession,pSVar2);
			}
			__this_00 = this.mergedInAt;
			value = UnityEngine_Time.get_realtimeSinceStartup();
			if (__this_00 == null) {
		LAB_0275ea10:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<int,_float>.set_Item(__this_00,actor,value,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
			iStack_24 = actor;
			auVar4 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,auVar4._8_8_);
			pWVar3 =  System_String.Format("actor {0} merged into '{1}'",auVar4._0_8_,pSVar2);
			Wardraft_Network_FusionSession.MergeNote(pWVar3,pWVar3,pSVar2);
		}
		return;
	}

	private bool RoomMergedRecently(out string who)
	{
		float fVar1;
		bool bVar2;
		bool bVar3;
		System_String_o *pSVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		int iVar5;
		System_String_o *a;
		float fVar6;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		Il2CppObject *pIStack_48;

		SStack_88._36_4_ = 0;
		uStack_58._0_4_ = 0;
		uStack_58._4_4_ = 0;
		pSStack_60 = 0x0;
		pIStack_48 = 0x0;
		uStack_50 = 0x0;
		*who = 0x0;
		func_0x026009b8(who,0);
		a = this.mergedInSession;
		pSVar4 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
		method_01 = 0x0;
		bVar2 = System_String.op_Inequality(a,pSVar4);
		bVar3 = false;
		if (!bVar2) {
			System_Collections_Generic_Dictionary<int,_float>.GetEnumerator(&SStack_88,this.mergedInAt,  Method_System_Collections_Generic_Dictionary<int,_float>_GetEnumerator__);
			uStack_58._0_4_ = SStack_88._version;
			uStack_58._4_4_ = SStack_88._index;
			pSStack_60 = SStack_88._dictionary;
			pIStack_48 = SStack_88._current.value;
			uStack_50 = SStack_88._current.key;
			do {
				bVar3 = System_Collections_Generic_Dictionary_Enumerator<int,_float>.MoveNext( &pSStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_float>_MoveNext__);
				if (!bVar3) {
					iVar5 = 6;
					goto LAB_0275eb9c;
				}
				iVar5 = (int)uStack_50;
				fVar1 = uStack_50._4_4_;
				fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
			} while ((120.0 <= fVar6 - fVar1) || (bVar2 = Wardraft_Network_FusionSession.IsActorInRoom(this,iVar5,method_01), !bVar2));
			SStack_88._36_4_ = iVar5;
			pSVar4 = System_Int32.ToString((int)&SStack_88 + 0x24);
			pSVar4 = System_String.Concat("actor ",pSVar4);
			*who = pSVar4;
			func_0x026009b8(who);
			iVar5 = 5;
		LAB_0275eb9c:
			System_Collections_Generic_Dictionary_Enumerator<int,_float>.Dispose(&pSStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_float>_Dispose__);
			bVar3 = bVar3 && iVar5 == 5;
		}
		return bVar3;
	}

	private void MergedInAnnounceTick()
	{
		System_String_o **ppSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		System_String_o *a;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchDirector_o *__this_00;

		if ((this.announceMergedIn != null) && (this._State_k__BackingField == 4))
		{
			ppSVar1 = &this.announceMergedIn;
			a = Wardraft_Network_FusionSession.get_SessionName(this,method);
			bVar4 = System_String.op_Inequality(a,this.announceMergedIn);
			if (bVar4) {
				*ppSVar1 = 0x0;
		code_r0x026009b8:
				if (iRam0000000006032b30 != 0) {
					puVar2 = (ulong *)(((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
						if (bVar4) {
							*puVar2 = *puVar2 | 1L << ((ulong)ppSVar1 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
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
			bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar4) {
				bVar4 = Wardraft_Match_MatchDirector.get_Running(__this_00);
				if (bVar4) {
					this.announceMergedIn = 0x0;
					goto code_r0x026009b8;
				}
			}
		}
		return;
	}

	private static bool LocalDeadOrBusy(out string why)
	{
		bool bVar1;
		System_String_o **ppSVar2;
		Wardraft_Combat_LocalPlayerLife_o *this;

		*why = 0x0;
		func_0x026009b8(why,0);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
		if (bVar1) {
			ppSVar2 = &"a trip runs";
		}
		else {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Jumping();
			if (bVar1) {
				ppSVar2 = &"jumping";
			}
			else {
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(this,null);
				if (!bVar1) goto LAB_0275eebc;
				bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(this);
				if (!bVar1) goto LAB_0275eebc;
				ppSVar2 = &"dead (death screen)";
			}
		}
		*why = *ppSVar2;
		func_0x026009b8(why,*ppSVar2);
		LAB_0275eebc:
		return *why != 0x0;
	}

	private static SessionInfo BestMergeTarget(List<SessionInfo> list, Destination dest, string mine, int myCount, string eliminatedFrom)
	{
		int aCount;
		int bCount;
		Il2CppObject *s;
		Fusion_SessionInfo_o *pFVar1;
		bool bVar2;
		int mode;
		Fusion_SessionInfo_o *pFVar3;
		System_String_o *b;
		System_String_o *a;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		mode = Wardraft_CargoPlane_Destinations.ModeValue(dest);
		if (list != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,list,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			pFVar1 = 0x0;
			while( true ) {
				do {
					do {
						pFVar3 = pFVar1;
						bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__);
						s = SStack_80._current;
						if (!bVar2) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
							return pFVar3;
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Network_FusionSession.MergeTargetOk(s,mode,mine,myCount,eliminatedFrom,method);
						pFVar1 = pFVar3;
					} while (!bVar2);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Network_FusionSession.YieldsTo(list,mode,mine,myCount,s,method);
				} while ((bVar2) || (pFVar1 = s, pFVar3 == null));
				if (s == null) break;
				a = *(System_String_o **)((long)s + 0x10);
				aCount = *(int *)((long)s + 0x28);
				b = pFVar3._Name_k__BackingField;
				bCount = pFVar3._PlayerCount_k__BackingField;
				if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Match_PubMergeRules.Better(a,aCount,b,bCount);
				pFVar1 = pFVar3;
				if (bVar2) {
					pFVar1 = s;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private static bool MergeTargetOk(SessionInfo s, int mode, string mine, int myCount, string eliminatedFrom)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		int joinable;
		System_String_o *b;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar4;
		System_String_o *pSVar5;
		System_Collections_ObjectModel_ReadOnlyDictionary_string__SessionProperty__o *this;
		Il2CppObject *pIStack_70;
		Il2CppObject *pIStack_68;
		Il2CppObject *pIStack_58;

		pIStack_58 = 0x0;
		pIStack_70 = 0x0;
		pIStack_68 = 0x0;
		if ((((s != null) && (s._isValid != false)) && (s._isOpen != false)) && ((s._isVisible != false && (bVar1 = System_String.op_Equality(s._Name_k__BackingField,mine), !bVar1)))) {
			pSVar5 = s._Name_k__BackingField;
			pMVar4 = extraout_x1;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_00;
			}
			bVar1 = Wardraft_Network_FusionSession.HostRemoved(pSVar5,pMVar4);
			if (!bVar1) {
				pSVar5 = s._Name_k__BackingField;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pSVar5);
				if (((!bVar1) && (this = s._Properties_k__BackingField, this !=  0x0)) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( this,"mode",&pIStack_58,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar1)) {
					if (pIStack_58 == null) {
		LAB_0275f598:
						ThrowNullReferenceException();
					}
					bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_58);
					if (((bVar1) && (iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_58), iVar2 == mode)) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( this,"version",&pIStack_68,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar1)) {
						if (pIStack_68 == null) goto LAB_0275f598;
						bVar1 = Fusion_SessionProperty.get_IsString(pIStack_68);
						if (bVar1) {
							pSVar5 = Fusion_SessionProperty.op_Implicit(pIStack_68);
							if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Application_TypeInfo);
							}
							b = UnityEngine_Application.get_version();
							bVar1 = System_String.op_Inequality(pSVar5,b);
							if (!bVar1) {
								bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"public",&pIStack_70,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
								if (bVar1) {
									if (pIStack_70 == null) goto LAB_0275f598;
									bVar1 = Fusion_SessionProperty.get_IsBool(pIStack_70);
									if ((bVar1) && (bVar1 = Fusion_SessionProperty.op_Implicit(pIStack_70), !bVar1)) {
										return false;
									}
								}
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar2 = Wardraft_CargoPlane_Destinations.ModeValue(4);
								pMVar4 = extraout_x1_01;
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
									pMVar4 = extraout_x1_02;
								}
								iVar3 = Wardraft_Network_FusionSession.ListedPhase(s,pMVar4);
								joinable = Wardraft_Network_FusionSession.ListedJoinable(s,method_00);
								if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Match_PubMergeRules_TypeInfo);
								}
								bVar1 = Wardraft_Match_PubMergeRules.TargetOk(iVar2 == mode,iVar3,joinable);
								if (bVar1) {
									bVar1 = System_String.op_Equality(s._Name_k__BackingField,eliminatedFrom);
									pMVar4 = extraout_x1_03;
									if (bVar1) {
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pMVar4 = extraout_x1_04;
										}
										iVar2 = Wardraft_Network_FusionSession.ListedPhase(s,pMVar4);
										pMVar4 = extraout_x1_05;
										if (iVar2 == 2) {
											return false;
										}
									}
									pSVar5 = s._Name_k__BackingField;
									iVar2 = s._PlayerCount_k__BackingField;
									if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar4 = extraout_x1_06;
									}
									iVar3 = Wardraft_Network_FusionSession.CapOfListed(s,pMVar4);
									if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Match_PubMergeRules_TypeInfo);
									}
									bVar1 = Wardraft_Match_PubMergeRules.MayMoveInto(mine,myCount,pSVar5,iVar2,iVar3);
									return bVar1;
								}
							}
						}
					}
				}
			}
		}
		return false;
	}

	private static int CapOfListed(SessionInfo s)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		int iVar1;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (s != null) {
			iVar1 = s._MaxPlayers_k__BackingField;
			if (0 < Wardraft_CargoPlane_Destinations.TestMatchCapacity) {
				return iVar1;
			}
			if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_PubMergeRules_TypeInfo,method);
			}
			if (8 < iVar1 - 1U) {
				iVar1 = 10;
			}
			return iVar1;
		}
		ThrowNullReferenceException();
	}

	private static int ListedPhase(SessionInfo s)
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIStack_18;

		pIStack_18 = 0x0;
		if (s != null) {
			if ((s._Properties_k__BackingField != null) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( s._Properties_k__BackingField,"phase", &pIStack_18,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar1)) {
				if (pIStack_18 == null) goto LAB_0275fd1c;
				bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_18);
				if (bVar1) {
					iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_18);
					return iVar2;
				}
			}
			return -1;
		}
		LAB_0275fd1c:
		ThrowNullReferenceException();
	}

	private static int ListedJoinable(SessionInfo s)
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIStack_18;

		pIStack_18 = 0x0;
		if (s != null) {
			if ((s._Properties_k__BackingField != null) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( s._Properties_k__BackingField,"joinable", &pIStack_18,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar1)) {
				if (pIStack_18 == null) goto LAB_0275fdc0;
				bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_18);
				if (bVar1) {
					iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_18);
					return iVar2;
				}
			}
			return 1;
		}
		LAB_0275fdc0:
		ThrowNullReferenceException();
	}

	private static bool YieldsTo(List<SessionInfo> list, int mode, string mine, int myCount, SessionInfo target)
	{
		int iVar1;
		Fusion_SessionInfo_o *pFVar2;
		Il2CppObject *s;
		Il2CppObject *s_00;
		Fusion_SessionInfo_o *pFVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		int phase;
		int joinable;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		System_Collections_ObjectModel_ReadOnlyDictionary_string__SessionProperty__o *this;
		Fusion_SessionInfo_o *pFStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;
		Il2CppObject *pIStack_98;
		Il2CppObject *pIStack_90;
		Il2CppObject *pIStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		pMVar10 = (ulong)(uint)mode;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pIStack_90 = 0x0;
		pIStack_88 = 0x0;
		SStack_b0._current = 0x0;
		pIStack_98 = 0x0;
		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar10 = extraout_x1_00;
		}
		iVar6 = Wardraft_Network_FusionSession.CapOfListed(target,pMVar10);
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,list,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
		SStack_80._index = SStack_c8._index;
		SStack_80._version = SStack_c8._version;
		SStack_80._list = SStack_c8._list;
		SStack_80._current = SStack_c8._current;
		LAB_0275f6ec:
		do {
			do {
				do {
					do {
						do {
							do {
								bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__);
								s_00 = SStack_80._current;
								if (!bVar4) {
									iVar6 = 10;
									goto LAB_0275fae8;
								}
							} while (((SStack_80._current == null) || (*(bool *)((long)SStack_80._current + 0x30) == false)) || (bVar5 = System_String.op_Equality(*(System_String_o **)((long)SStack_80._current + 0x10),mine), bVar5));
							bVar5 = System_String.op_Equality(*(System_String_o **)((long)s_00 + 0x10), target._Name_k__BackingField);
						} while (((bVar5) || (*(int *)((long)s_00 + 0x28) < 1)) || ((this = *(System_Collections_ObjectModel_ReadOnlyDictionary_string__SessionProperty__o **)((long)s_00 + 0x20), this == 0x0 || (bVar5 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"mode",&pIStack_88,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), !bVar5))));
						bVar5 = Fusion_SessionProperty.get_IsInt(pIStack_88);
					} while (((!bVar5) || (iVar7 = Fusion_SessionProperty.op_Implicit(pIStack_88), iVar7 != mode)) || (bVar5 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"version",&pIStack_90,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), !bVar5));
					bVar5 = Fusion_SessionProperty.get_IsString(pIStack_90);
				} while (!bVar5);
				pSVar8 = Fusion_SessionProperty.op_Implicit(pIStack_90);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = UnityEngine_Application.get_version();
				bVar5 = System_String.op_Inequality(pSVar8,pSVar9);
			} while (bVar5);
			pSVar8 = *(System_String_o **)((long)s_00 + 0x10);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pSVar8);
		} while (bVar5);
		bVar5 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this, "public",&pIStack_98,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
		if (bVar5) {
			bVar5 = Fusion_SessionProperty.get_IsBool(pIStack_98);
			if ((bVar5) && (bVar5 = Fusion_SessionProperty.op_Implicit(pIStack_98), !bVar5)) goto LAB_0275f6ec;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar7 = Wardraft_CargoPlane_Destinations.ModeValue(4);
		pMVar10 = extraout_x1_01;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar10 = extraout_x1_02;
		}
		phase = Wardraft_Network_FusionSession.ListedPhase(s_00,pMVar10);
		iVar1 = *(int *)((long)s_00 + 0x28);
		joinable = Wardraft_Network_FusionSession.ListedJoinable(s_00,method_00);
		if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = Wardraft_Match_PubMergeRules.ListedMayMove(iVar7 == mode,phase,iVar1,joinable);
		if (bVar5) {
			pSVar8 = *(System_String_o **)((long)s_00 + 0x10);
			iVar7 = *(int *)((long)s_00 + 0x28);
			if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Match_PubMergeRules.Better(pSVar8,iVar7,mine,myCount);
			if ((bVar5) && (iVar6 < *(int *)((long)s_00 + 0x28) + myCount + target._PlayerCount_k__BackingField)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,list,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
				pFStack_e0 = 0x0;
				SStack_b0._index = SStack_c8._index;
				SStack_b0._version = SStack_c8._version;
				SStack_b0._list = SStack_c8._list;
				SStack_b0._current = SStack_c8._current;
				pFVar3 = pFStack_e0;
				while (pFStack_e0 = pFVar3, pFVar2 = pFStack_e0, bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__), s = SStack_b0._current, bVar5) {
					pSVar8 = *(System_String_o **)((long)s_00 + 0x10);
					iVar7 = *(int *)((long)s_00 + 0x28);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pFStack_e0 = s;
					bVar5 = Wardraft_Network_FusionSession.MergeTargetOk(s,mode,pSVar8,iVar7,0x0,method);
					pFVar3 = pFVar2;
					if ((bVar5) && (pFVar3 = pFStack_e0, pFVar2 != null)) {
						pSVar9 = *(System_String_o **)((long)s + 0x10);
						iVar7 = *(int *)((long)s + 0x28);
						pSVar8 = pFVar2._Name_k__BackingField;
						iVar1 = pFVar2._PlayerCount_k__BackingField;
						if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = Wardraft_Match_PubMergeRules.Better(pSVar9,iVar7,pSVar8,iVar1);
						pFVar3 = pFVar2;
						if (bVar5) {
							pFVar3 = pFStack_e0;
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
				if ((pFStack_e0 != null) && (bVar5 = System_String.op_Equality(pFStack_e0._Name_k__BackingField,target._Name_k__BackingField), bVar5)) {
					iVar6 = 9;
		LAB_0275fae8:
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
					return bVar4 && iVar6 == 9;
				}
			}
		}
		goto LAB_0275f6ec;
	}

	[AsyncStateMachine(typeof(FusionSession.<StartMatchSession>d__299))]
	private Task StartMatchSession(string name, bool mayCreate, bool isMerge)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_98;
		Wardraft_Network_FusionSession__StartMatchSession_d__299_o WStack_80;

		WStack_80.name = 0x0;
		WStack_80.__4__this = 0x0;
		WStack_80.__u__1.m_task = 0x0;
		WStack_80.mayCreate = false;
		WStack_80.isMerge = false;
		WStack_80._50_2_ = 0;
		WStack_80._timeouts_5__2 = 0;
		WStack_80.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_80.__1__state = 0;
		WStack_80._4_4_ = 0;
		WStack_80.__t__builder.m_builder.m_task = 0x0;
		WStack_80.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_98);
		__this_00 = ((ulong)&WStack_80 | 8);
		WStack_80.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_98.m_builder.m_coreState.m_defaultContextAction;
		WStack_80.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_98.m_builder.m_coreState.m_stateMachine;
		WStack_80.__t__builder.m_builder.m_task = SStack_98.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_80.__4__this = this;
		func_0x026009b8(&WStack_80.__4__this,this);
		WStack_80.name = name;
		func_0x026009b8(&WStack_80.name,name);
		WStack_80.isMerge = isMerge;
		WStack_80.mayCreate = mayCreate;
		WStack_80.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartMatchSession>d__299>(__this_00,&WStack_80,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartMatchSession>d__299>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	private void TriggerMergeEvaluation(string room, string why)
	{
		bool bVar1;
		int iVar2;
		System_Collections_IEnumerator_o *pSVar3;
		ulong uVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		MethodInfo *in_x4;
		Wardraft_Network_FusionSession_StaticFields *pWVar7;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *__this_00;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,this);
		if (!bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
			if (pWVar7.FreshMergeEnabled == false) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
				}
				if (pWVar7.RoundEndMergeEnabled == false) {
					return;
				}
			}
			__this_00 = this._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar1) {
				bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00);
				if ((bVar1) && (bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00), !bVar1)) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
					bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
					if (bVar1) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Destinations.MatchPrivate == false) && (bVar1 = System_String.IsNullOrEmpty(room), !bVar1)) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(room);
							if (!bVar1) {
								iVar2 = this.evalRun + 1;
								this.evalRun = iVar2;
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Network_FusionSession.MergeEvaluations = Wardraft_Network_FusionSession.MergeEvaluations + 1;
								pSVar3 = Wardraft_Network_FusionSession.MergeEvaluation(this,iVar2,room,why,in_x4);
								if (pSVar3 == null) {
									func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
									uVar5 = func_0x02600c80();
									uVar6 = func_0x02600a20(&"routine is null");
									FUN_04b526d4(uVar5,uVar6,0);
								}
								else {
									if (pcRam0000000005e1aed0 == (code *)0x0) {
										pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
									}
									uVar4 = (*pcRam0000000005e1aed0)(this);
									if ((uVar4 & 1) != 0) {
										if (pcRam0000000005e1aee0 == (code *)0x0) {
											pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
										}
										(*pcRam0000000005e1aee0)(this,pSVar3);
										return;
									}
									func_0x02600a20(&System_ArgumentException_TypeInfo);
									uVar5 = func_0x02600c80();
									uVar6 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
									FUN_04aa56bc(uVar5,uVar6,0);
								}
								uVar6 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
								FUN_02600b5c(uVar5,uVar6);
							}
						}
					}
				}
			}
		}
		return;
	}

	private void MergeTick()
	{
		bool bVar1;
		int d;
		System_Action_int__o *__this_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		System_String_o *pSVar3;
		MethodInfo *in_x3;
		MethodInfo *pMVar4;
		Wardraft_Match_MatchDirector_o *__this_01;
		Fusion_NetworkRunner_o *__this_02;
		Wardraft_Network_FusionSession_o *x;
		int iStack_34;

		iStack_34 = 0;
		if (this.mergeHooked == false) {
			this.mergeHooked = true;
			__this_00 = func_0x02600c80(System_Action<int>_TypeInfo);
			in_x3 = 0x0;
			System_Action<int>.ctor(__this_00,this, (longlong)Method_Wardraft_Network_FusionSession_OnMergedInSeen__, 0x0);
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchDirector.add_MergedInSeen(__this_00);
			method = extraout_x1_00;
		}
		Wardraft_Network_FusionSession.MergedInAnnounceTick(this,method);
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = this._Runner_k__BackingField;
		__this_01 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar1) {
				if (__this_01 == null) {
		LAB_02756480:
					ThrowNullReferenceException();
				}
				bVar1 = Wardraft_Match_MatchDirector.get_Running(__this_01);
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
					if (bVar1) {
						if (__this_02 == null) goto LAB_02756480;
						bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_02);
						if (((bVar1) && (bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_02), !bVar1)) && (this._State_k__BackingField == 4)) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							d = Wardraft_CargoPlane_Destinations.get_Current();
							bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(d);
							if (bVar1) {
								pMVar4 = extraout_x1_01;
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_02;
								}
								if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
									pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,pMVar4);
									bVar1 = System_String.IsNullOrEmpty(pSVar2);
									if (!bVar1) {
										pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
										if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
										}
										bVar1 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pSVar2);
										if (!bVar1) {
											bVar1 = Wardraft_Match_MatchDirector.get_IsAuthority(__this_01);
											if (bVar1) {
												pMVar4 = method_01;
												if (this.wasRoomAuthority == false) {
													pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,method_01);
													pSVar3 = "became the room's authority";
													Wardraft_Network_FusionSession.TriggerMergeEvaluation(this,pSVar2,"became the room's authority",in_x3);
													pMVar4 = extraout_x1_03;
												}
												this.wasRoomAuthority = bVar1;
												if (__this_01._Phase_k__BackingField == 4) {
													pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this,pMVar4);
													iStack_34 = __this_01._MatchId_k__BackingField;
													pSVar2 = System_Int32.ToString((int)&iStack_34);
													pMVar4 = 0x0;
													pSVar2 = System_String.Concat(pSVar3,"#",pSVar2);
													pSVar3 = 0x0;
													bVar1 = System_String.op_Inequality(pSVar2,this.resultsTriggerKey);
													if (bVar1) {
														this.resultsTriggerKey = pSVar2;
														func_0x026009b8(&this.resultsTriggerKey,pSVar2);
														pSVar2 = Wardraft_Network_FusionSession.get_SessionName(this,method_02);
														pSVar3 = "results";
														Wardraft_Network_FusionSession.TriggerMergeEvaluation(this,pSVar2,"results",pMVar4);
													}
												}
											}
											else {
												this.wasRoomAuthority = bVar1;
											}
											Wardraft_Network_FusionSession.FollowMove(this,__this_01,pSVar3);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		this.wasRoomAuthority = false;
		return;
	}

	private void MergeOnPlayerLeft()
	{
		System_String_o *trigger;
		bool bVar1;
		int iVar2;
		int iVar3;
		System_String_o *value;
		System_Collections_IEnumerator_o *pSVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		Wardraft_Network_FusionSession_StaticFields *pWVar8;
		Wardraft_Network_FusionSession_o *pWVar9;
		Fusion_NetworkRunner_o *__this_00;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar9 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,this);
		if (bVar1) {
			iVar2 = Wardraft_Network_FusionSession.get_MasterActor(this,method_00);
			iVar3 = Wardraft_Network_FusionSession.get_LocalActor(this,method_01);
			if (iVar2 == iVar3) {
				value = Wardraft_Network_FusionSession.get_SessionName(this,method_02);
				trigger = "a player left";
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar9,this);
				if (!bVar1) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar8 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
					if (pWVar8.FreshMergeEnabled == false) {
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar8 = Wardraft_Network_FusionSession_TypeInfo.static_fields;
						}
						if (pWVar8.RoundEndMergeEnabled == false) {
							return;
						}
					}
					__this_00 = this._Runner_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar1) {
						bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00);
						if ((bVar1) && (bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00), !bVar1)) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
							bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
							if (bVar1) {
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_CargoPlane_Destinations.MatchPrivate == false) && (bVar1 = System_String.IsNullOrEmpty(value), !bVar1)) {
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(value);
									if (!bVar1) {
										iVar2 = this.evalRun + 1;
										this.evalRun = iVar2;
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Network_FusionSession.MergeEvaluations = Wardraft_Network_FusionSession.MergeEvaluations + 1;
										pSVar4 = Wardraft_Network_FusionSession.MergeEvaluation(this,iVar2,value,trigger,in_x4);
										if (pSVar4 == null) {
											func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
											uVar6 = func_0x02600c80();
											uVar7 = func_0x02600a20(&"routine is null");
											FUN_04b526d4(uVar6,uVar7,0);
										}
										else {
											if (pcRam0000000005e1aed0 == (code *)0x0) {
												pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
											}
											uVar5 = (*pcRam0000000005e1aed0)(this);
											if ((uVar5 & 1) != 0) {
												if (pcRam0000000005e1aee0 == (code *)0x0) {
													pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
												}
												(*pcRam0000000005e1aee0)(this,pSVar4);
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
							}
						}
					}
				}
				return;
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(FusionSession.<MergeEvaluation>d__309))]
	private IEnumerator MergeEvaluation(int run, string mine, string trigger)
	{
		Wardraft_Network_FusionSession__MergeEvaluation_d__309_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Network_FusionSession_<MergeEvaluation>d__309_TypeInfo);
		Wardraft_Network_FusionSession_<MergeEvaluation>d__309.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.run = run;
			__this_00.mine = mine;
			func_0x026009b8(&__this_00.mine,mine);
			__this_00.trigger = trigger;
			func_0x026009b8(&__this_00.trigger,trigger);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private string RoomGone(string mine)
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_String_o **ppSVar8;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *__this_00;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,this);
		if (bVar2) {
			ppSVar8 = &"not the main session";
		}
		else {
			__this_00 = this._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar2) {
				bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00);
				if (((bVar2) && (bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00), !bVar2)) && (this._State_k__BackingField == 4)) {
					pSVar4 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
					bVar2 = System_String.IsNullOrEmpty(pSVar4);
					if (!bVar2) {
						pSVar4 = Wardraft_Network_FusionSession.get_SessionName(this,method_01);
						bVar2 = System_String.op_Inequality(pSVar4,mine);
						if (bVar2) {
							pSVar5 = Wardraft_Network_FusionSession.get_SessionName(this,method_02);
							pSVar1 = "in another session ('";
							pSVar4 = "')";
							pSVar7 = pSVar5;
							pSVar6 = "')";
							if (((("in another session ('" != null) && ("in another session ('"._stringLength != 0)) && ((pSVar7 = "in another session ('", pSVar5 != 0x0 && ((pSVar5._stringLength != 0 && (pSVar6 = pSVar5, "')" != null)))))) && ("')"._stringLength != 0)) {
								pSVar6 =  func_0x026167fc(pSVar5._stringLength + "in another session ('"._stringLength + "')"._stringLength);
								FUN_049b0c54(pSVar6,0,pSVar1);
								FUN_049b0c54(pSVar6,pSVar1._stringLength,pSVar5);
								FUN_049b0c54(pSVar6,pSVar5._stringLength + pSVar1._stringLength,pSVar4);
								return pSVar6;
							}
							if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
								bVar2 = true;
							}
							else {
								bVar2 = false;
							}
							if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
								pSVar6 = pSVar7;
								if (bVar2) {
									pSVar6 = string.Empty;
								}
							}
							else if (!bVar2) {
								iVar3 = pSVar7._stringLength;
								pSVar4 = func_0x026167fc(pSVar6._stringLength + iVar3);
								FUN_049b0c54(pSVar4,0,pSVar7);
								FUN_049b0c54(pSVar4,iVar3,pSVar6);
								pSVar6 = pSVar4;
							}
							return pSVar6;
						}
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar3 = Wardraft_CargoPlane_Destinations.get_Current();
					bVar2 = Wardraft_CargoPlane_Destinations.IsMatch(iVar3);
					if (bVar2) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
							return 0x0;
						}
					}
					ppSVar8 = &"not in a pub";
					goto LAB_02760adc;
				}
			}
			ppSVar8 = &"no online session";
		}
		LAB_02760adc:
		return *ppSVar8;
	}

	private string MayMoveNow(string mine, out PubMergeRules.Row row, out Destination dest, out int here)
	{
		int myCount;
		byte phase;
		bool bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_String_o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *pMVar6;
		System_String_o **ppSVar7;
		Wardraft_Match_MatchDirector_o *__this_00;
		System_Action_NetworkRunner__o *s;
		float fVar8;
		float secondsLeft;
		float fVar9;
		System_String_o *pSStack_68;

		pMVar6 = row;
		pSStack_68 = 0x0;
		*row = 0;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
		*dest = iVar4;
		*here = 0;
		pSVar5 = Wardraft_Network_FusionSession.RoomGone(this,mine,pMVar6);
		if (pSVar5 != null) {
			return pSVar5;
		}
		if (this._Runner_k__BackingField == null) {
		LAB_02760f20:
			ThrowNullReferenceException();
		}
		s = this._Runner_k__BackingField[1]._onGameStartAction;
		pSVar5 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
		bVar3 = System_String.IsNullOrEmpty(pSVar5);
		if (((s != null) && (!bVar3)) && ((char)s.delegate_trampoline != '\0')) {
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
			pMVar6 = 0x0;
			bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar3) {
				if (__this_00 == null) goto LAB_02760f20;
				bVar3 = Wardraft_Match_MatchDirector.get_Running(__this_00);
				if ((bVar3) && (bVar3 = Wardraft_Match_MatchDirector.get_PhaseKnown(__this_00), bVar3))
				{
					bVar3 = Wardraft_Match_MatchDirector.get_Moving(__this_00);
					if (bVar3) {
						pSVar5 = System_String.Concat("the room is moving to '",__this_00._MoveTarget_k__BackingField, "'");
						return pSVar5;
					}
					bVar3 = Wardraft_Match_MatchDirector.get_IsAuthority(__this_00);
					if (bVar3) {
						*here = (int)s.method;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
						}
						iVar4 = Wardraft_Network_FusionSession.DestOfSession(s,iVar4,pMVar6);
						*dest = iVar4;
						if ((iVar4 == 4) || (__this_00._Phase_k__BackingField != 0)) {
							bVar3 = false;
						}
						else {
							fVar8 = Wardraft_Match_MatchDirector.get_LobbyElapsed(__this_00);
							if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = Wardraft_Match_DzPubLobby.Joinable(fVar8);
						}
						phase = __this_00._Phase_k__BackingField;
						myCount = *here;
						if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar8 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
						fVar9 = this.roomJoinedAt;
						secondsLeft = Wardraft_Match_MatchDirector.get_SecondsLeft(__this_00);
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = Wardraft_Network_FusionSession.FreshMergeEnabled;
						bVar2 = Wardraft_Network_FusionSession.RoundEndMergeEnabled;
						if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar4 = Wardraft_Match_PubMergeRules.MayMove(iVar4 == 4,phase,myCount,fVar8 - fVar9,secondsLeft,bVar3,bVar1 != false,bVar2 != false,&pSStack_68);
						*row = iVar4;
						if (iVar4 == 0) {
							return pSStack_68;
						}
						return 0x0;
					}
					ppSVar7 = &"the room's authority decides";
					goto LAB_02760d74;
				}
			}
		}
		ppSVar7 = &"(transient)";
		LAB_02760d74:
		return *ppSVar7;
	}

	private static string Describe(List<SessionInfo> list)
	{
		bool bVar1;
		System_Text_StringBuilder_o *this;
		System_Object_array *args;
		long lVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar7;
		undefined1 auStack_a8 [4];
		undefined4 uStack_a4;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		Il2CppClass *pIStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pIStack_88 = 0x0;
		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(this);
		if (list != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_a0,list,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
			SStack_80._list =  CONCAT44(SStack_a0._list._4_4_,SStack_a0._list._0_4_);
			SStack_80._index = SStack_a0._index;
			SStack_80._version = SStack_a0._version;
			SStack_80._current = SStack_a0._current;
			while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__), pIVar4 = SStack_80._current, bVar1) {
				if ((SStack_80._current != null) && (*(char *)&SStack_80._current[3].klass != '\0')) {
					pIStack_88 = SStack_80._current[2].klass;
					func_0x026009b8(&pIStack_88);
					args = func_0x02600adc(object___TypeInfo,9);
					pIVar7 = pIVar4[1].klass;
					args[0] = pIVar7;
					func_0x026009b8(args.m_Items,pIVar7);
					SStack_a0._list._0_4_ = *(undefined4 *)&pIVar4[2].monitor;
					pIVar3 = func_0x02600b74(int_TypeInfo,&SStack_a0);
					args[1] = pIVar3;
					func_0x026009b8(args.m_Items + 1,pIVar3);
					uStack_a4 = *(undefined4 *)((long)&pIVar4[2].monitor + 4);
					pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_a4);
					args[2] = pIVar3;
					func_0x026009b8(args.m_Items + 2,pIVar3);
					auStack_a8[0] = *(undefined1 *)((long)&pIVar4[3].klass + 1);
					pIVar4 = func_0x02600b74(bool_TypeInfo,auStack_a8);
					args[3] = pIVar4;
					func_0x026009b8(args.m_Items + 3,pIVar4);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pIVar4 =  Wardraft_Network_FusionSession.<Describe>g__Prop_312_0("mode",&pIStack_88);
					args[4] = pIVar4;
					func_0x026009b8(args.m_Items + 4,pIVar4);
					pIVar4 =  Wardraft_Network_FusionSession.<Describe>g__Prop_312_0("version",&pIStack_88);
					args[5] = pIVar4;
					func_0x026009b8(args.m_Items + 5,pIVar4);
					pIVar4 =  Wardraft_Network_FusionSession.<Describe>g__Prop_312_0("public",&pIStack_88);
					args[6] = pIVar4;
					func_0x026009b8(args.m_Items + 6,pIVar4);
					pIVar4 =  Wardraft_Network_FusionSession.<Describe>g__Prop_312_0("joinable",&pIStack_88);
					args[7] = pIVar4;
					func_0x026009b8(args.m_Items + 7,pIVar4);
					pIVar4 =  Wardraft_Network_FusionSession.<Describe>g__Prop_312_0("phase",&pIStack_88);
					args[8] = pIVar4;
					func_0x026009b8(args.m_Items + 8,pIVar4);
					pSVar5 = System_String.Format(" [{0} {1}/{2} open={3} mode={4} ver={5} pub={6} join={7} phase={8}]",args);
					System_Text_StringBuilder.Append(this,pSVar5);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
			if (this != null) {
				pSVar5 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
				return pSVar5;
			}
		}
		ThrowNullReferenceException();
	}

	private static string MoveKey(string room, int round, string target)
	{
		System_String_array *values;
		System_String_o *pSVar1;
		int iStack_24;

		iStack_24 = round;
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = room;
				func_0x026009b8(values.m_Items,room);
				if (1 < (uint)values.Length) {
					values[1] = "#";
					func_0x026009b8(values.m_Items + 1);
					pSVar1 = System_Int32.ToString((int)&iStack_24);
					if (2 < (uint)values.Length) {
						values[2] = pSVar1;
						func_0x026009b8(values.m_Items + 2,pSVar1);
						if (3 < (uint)values.Length) {
							values[3] = "#";
							func_0x026009b8(values.m_Items + 3);
							if (4 < (uint)values.Length) {
								values[4] = target;
								func_0x026009b8(values.m_Items + 4,target);
								pSVar1 = System_String.Concat(values);
								return pSVar1;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void FollowMove(MatchDirector dir)
	{
		long lVar1;
		int iVar2;
		bool bVar3;
		int dest;
		System_String_o *pSVar4;
		Wardraft_Network_FusionSession_o *pWVar5;
		System_String_o *pSVar6;
		System_String_array *values;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *pMVar7;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		System_String_o **ppSVar8;
		System_String_o *target;
		System_String_o *pSStack_58;

		pSStack_58 = 0x0;
		if (dir == null) {
		LAB_027608f4:
			ThrowNullReferenceException();
		}
		bVar3 = Wardraft_Match_MatchDirector.get_Moving(dir);
		if (bVar3) {
			target = dir._MoveTarget_k__BackingField;
			pSVar4 = Wardraft_Network_FusionSession.get_SessionName(this,method_00);
			iVar2 = dir._MoveRound_k__BackingField;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
			}
			pSVar4 = Wardraft_Network_FusionSession.MoveKey(pSVar4,iVar2,target,in_x3);
			bVar3 = System_String.op_Equality(pSVar4,this.followedMove);
			if (!bVar3) {
				bVar3 = System_String.op_Equality(pSVar4,this.refusedMove);
				if (bVar3) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_FusionSession.MergeOrdersIgnored = Wardraft_Network_FusionSession.MergeOrdersIgnored + 1;
					pSVar4 = "' not followed: that target refused this player on this move";
					pWVar5 =  System_String.Concat("order -> '",target,"' not followed: that target refused this player on this move");
					Wardraft_Network_FusionSession.MergeNote(pWVar5,pWVar5,pSVar4);
					pSVar6 = "its target refused this player";
				}
				else {
					iVar2 = dir._MoveRound_k__BackingField;
					pMVar7 = extraout_x1;
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
						pMVar7 = extraout_x1_00;
					}
					lVar1 = 0x6d;
					if (iVar2 != -1) {
						lVar1 = 0x6e;
					}
					if (*(char *)((long)&Wardraft_Network_FusionSession. _Main_k__BackingField + lVar1) == '\x01') {
						pSVar6 = Wardraft_Network_FusionSession.get_SessionName(this,pMVar7);
						bVar3 = System_String.op_Equality(target,pSVar6);
						pMVar7 = extraout_x1_01;
						pSVar6 = "the target is this room";
						if (!bVar3) {
							pSVar6 = 0x0;
						}
					}
					else {
						if (iVar2 == -1) {
							ppSVar8 = &"fresh merge off";
						}
						else {
							ppSVar8 = &"room merges off";
						}
						pSVar6 = *ppSVar8;
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
						pMVar7 = extraout_x1_02;
					}
					if (pSVar6 == null) {
						bVar3 = Wardraft_Network_FusionSession.LocalDeadOrBusy(&pSStack_58,pMVar7);
						if (!bVar3) {
							bVar3 = Wardraft_Match_MatchDirector.get_IsAuthority(dir);
							pMVar7 = extraout_x1_03;
							if ((bVar3) && (bVar3 = Wardraft_Match_MatchDirector.MoveSentAgo(dir,0.6), pMVar7 = extraout_x1_04, !bVar3)) {
								return;
							}
							pSVar6 = Wardraft_Network_FusionSession.get_SessionName(this,pMVar7);
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
							}
							dest = Wardraft_CargoPlane_Destinations.get_Current();
							if (iVar2 == -1) {
								ppSVar8 = &"fresh";
							}
							else if (dir._Phase_k__BackingField == 4) {
								ppSVar8 = &"roundend";
							}
							else {
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
								ppSVar8 = &"midround";
								if (!bVar3) {
									ppSVar8 = &"lobby";
								}
							}
							Wardraft_Network_FusionSession.NoteMergeStart(this,pSVar6,target,*ppSVar8,in_x4);
							this.mergeTarget = target;
							func_0x026009b8(&this.mergeTarget,target);
							this.mergeOrigin = pSVar6;
							func_0x026009b8(&this.mergeOrigin,pSVar6);
							this.mergeMoveKey = pSVar4;
							func_0x026009b8(&this.mergeMoveKey,pSVar4);
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppSVar8 = &Wardraft_CargoPlane_Destinations.MatchSession;
							*ppSVar8 = target;
							func_0x026009b8(ppSVar8,target);
							if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = Wardraft_CargoPlane_PlaneFlow.MergeTrip(dest);
							if (bVar3) {
								this.followedMove = pSVar4;
								func_0x026009b8(&this.followedMove,pSVar4);
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar2 = Wardraft_Network_FusionSession. _LoneMerges_k__BackingField;
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Network_FusionSession._LoneMerges_k__BackingField = iVar2 + 1;
								return;
							}
							Wardraft_Network_FusionSession.CancelMergeStart(this,method_01);
							this.mergeTarget = 0x0;
							func_0x026009b8(&this.mergeTarget,0);
							this.mergeOrigin = 0x0;
							func_0x026009b8(&this.mergeOrigin,0);
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppSVar8 = &Wardraft_CargoPlane_Destinations.MatchSession;
							*ppSVar8 = pSVar6;
							func_0x026009b8(ppSVar8,pSVar6);
							return;
						}
						pMVar7 = 0x0;
						bVar3 = System_String.op_Inequality(this.notedMove,pSVar4);
						if (!bVar3) {
							return;
						}
						this.notedMove = pSVar4;
						func_0x026009b8(&this.notedMove,pSVar4);
						values = func_0x02600adc(string___TypeInfo,5);
						if (values != null) {
							if ((int)values.Length != 0) {
								values[0] = "order -> '";
								func_0x026009b8(values.m_Items);
								if (1 < (uint)values.Length) {
									values[1] = target;
									func_0x026009b8(values.m_Items + 1,target);
									if (2 < (uint)values.Length) {
										values[2] = "': ";
										func_0x026009b8(values.m_Items + 2);
										if (3 < (uint)values.Length) {
											values[3] = pSStack_58;
											func_0x026009b8(values.m_Items + 3);
											if (4 < (uint)values.Length) {
												values[4] = ", follows when that is over";
												func_0x026009b8();
												pWVar5 =  System_String.Concat(values);
												Wardraft_Network_FusionSession.MergeNote(pWVar5,pWVar5,pMVar7);
												return;
											}
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
						goto LAB_027608f4;
					}
					Wardraft_Network_FusionSession.MergeOrdersIgnored = Wardraft_Network_FusionSession.MergeOrdersIgnored + 1;
					pSVar4 = "' not followed: ";
					pWVar5 =  System_String.Concat("order -> '",target,"' not followed: ",pSVar6);
					Wardraft_Network_FusionSession.MergeNote(pWVar5,pWVar5,pSVar4);
				}
				Wardraft_Match_MatchDirector.DropMove(dir,pSVar6);
			}
		}
		return;
	}

	private bool TakeMergeOrigin(out string origin)
	{
		bool bVar1;

		*origin = this.mergeOrigin;
		func_0x026009b8(origin);
		this.mergeOrigin = 0x0;
		func_0x026009b8(&this.mergeOrigin,0);
		bVar1 = System_String.IsNullOrEmpty(*origin);
		if (!bVar1) {
			this.refusedMove = this.mergeMoveKey;
			func_0x026009b8(&this.refusedMove);
		}
		return (bool)(~bVar1 & 1);
	}

	private bool PlaneSceneLoaded()
	{
		bool bVar1;
		System_String_o *scenePath;
		UnityEngine_SceneManagement_Scene_o aUStack_18 [2];

		scenePath = Wardraft_Maps_StartMapSettings.ScenePathOf(2);
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_SceneManagement_SceneManager_TypeInfo);
		}
		aUStack_18[0] = UnityEngine_SceneManagement_SceneManager.GetSceneByPath(scenePath);
		bVar1 = UnityEngine_SceneManagement_Scene.IsValid(aUStack_18);
		if (bVar1) {
			bVar1 = UnityEngine_SceneManagement_Scene.get_isLoaded(aUStack_18);
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<SwitchPlaneSeamless>d__323))]
	private Task<bool> SwitchPlaneSeamless(Destination from, Destination dest)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_a8;
		Wardraft_Network_FusionSession__SwitchPlaneSeamless_d__323_o WStack_90;

		WStack_90._prevCode_5__2 = 0x0;
		WStack_90.dest = 0;
		WStack_90._52_4_ = 0;
		WStack_90.__u__1.m_task = 0x0;
		WStack_90._wasOffline_5__3 = false;
		WStack_90._65_7_ = 0;
		WStack_90.__t__builder.m_task = 0x0;
		WStack_90.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_90.__4__this = 0x0;
		WStack_90.from = 0;
		WStack_90._36_4_ = 0;
		WStack_90.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_90.__1__state = 0;
		WStack_90._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Create(&SStack_a8,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
		__this_00 =  ((ulong)&WStack_90 | 8);
		WStack_90.__t__builder.m_coreState.m_defaultContextAction = SStack_a8.m_coreState.m_defaultContextAction;
		WStack_90.__t__builder.m_coreState.m_stateMachine = SStack_a8.m_coreState.m_stateMachine;
		WStack_90.__t__builder.m_task = SStack_a8.m_task;
		func_0x026009b8(__this_00,0);
		WStack_90.__4__this = this;
		func_0x026009b8(&WStack_90.__4__this,this);
		WStack_90.dest = dest;
		WStack_90.from = from;
		WStack_90.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Start<FusionSession_<SwitchPlaneSeamless>d__323>(__this_00,&WStack_90,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<FusionSession_<SwitchPlaneSeamless>d__323>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.get_Task(__this_00,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
		return pSVar1;
	}

	private void NotePlane(Destination d)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		if (d == 3) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar4 = &Wardraft_CargoPlane_Destinations.JoinCode;
		}
		else {
			ppSVar4 = &"";
		}
		if (this != null) {
			this.inPlaneCode = *ppSVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)&this.inPlaneCode >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)&this.inPlaneCode >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[AsyncStateMachine(typeof(FusionSession.<SwitchToMatch>d__325))]
	private Task<bool> SwitchToMatch(Destination dest, bool offline, bool localIfUnreachable = False)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_e8;
		Wardraft_Network_FusionSession__SwitchToMatch_d__325_o WStack_d0;

		WStack_d0.__u__3.m_task = 0x0;
		WStack_d0._prev_5__5 = 0x0;
		WStack_d0.__u__2.m_task = 0x0;
		WStack_d0._refused_5__7 = 0x0;
		WStack_d0._retry_5__6 = 0;
		WStack_d0._100_4_ = 0;
		WStack_d0.__u__1.m_task = 0x0;
		WStack_d0.offline = false;
		WStack_d0.localIfUnreachable = false;
		WStack_d0._50_2_ = 0;
		WStack_d0._back_5__2 = 0;
		WStack_d0._found_5__4 = 0x0;
		WStack_d0._isMerge_5__3 = false;
		WStack_d0._65_7_ = 0;
		WStack_d0.__t__builder.m_task = 0x0;
		WStack_d0.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_d0.__4__this = 0x0;
		WStack_d0.dest = 0;
		WStack_d0._36_4_ = 0;
		WStack_d0.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_d0.__1__state = 0;
		WStack_d0._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Create(&SStack_e8,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
		__this_00 =  ((ulong)&WStack_d0 | 8);
		WStack_d0.__t__builder.m_coreState.m_defaultContextAction = SStack_e8.m_coreState.m_defaultContextAction;
		WStack_d0.__t__builder.m_coreState.m_stateMachine = SStack_e8.m_coreState.m_stateMachine;
		WStack_d0.__t__builder.m_task = SStack_e8.m_task;
		func_0x026009b8(__this_00,0);
		WStack_d0.__4__this = this;
		func_0x026009b8(&WStack_d0.__4__this,this);
		WStack_d0.localIfUnreachable = localIfUnreachable;
		WStack_d0.offline = offline;
		WStack_d0.dest = dest;
		WStack_d0.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Start<FusionSession_<SwitchToMatch>d__325>(__this_00,&WStack_d0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<FusionSession_<SwitchToMatch>d__325>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.get_Task(__this_00,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
		return pSVar1;
	}

	private static string NewMatchName(Destination d)
	{
		System_String_o *this;
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		System_Guid_o SStack_40;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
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

	private Dictionary<string, SessionProperty> MatchProperties(Destination d, bool joinable, int open)
	{
		int v;
		System_Collections_Generic_Dictionary_string__SessionProperty__o *__this_00;
		Il2CppObject *pIVar1;
		System_String_o *pSVar2;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_SessionProperty>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>__ctor__);
		pSVar2 = this.DefaultQueue;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_CargoPlane_Destinations.QueueOf(d,pSVar2);
		pIVar1 = Fusion_SessionProperty.op_Implicit(pSVar2);
		if (__this_00 != null) {
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "queue",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = UnityEngine_Application.get_version();
			pIVar1 = Fusion_SessionProperty.op_Implicit(pSVar2);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "version",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			v = Wardraft_CargoPlane_Destinations.ModeValue(d);
			pIVar1 = Fusion_SessionProperty.op_Implicit(v);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "mode",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			pIVar1 = Fusion_SessionProperty.op_Implicit(1);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "map",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			pIVar1 = Fusion_SessionProperty.op_Implicit(true);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "public",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			pSVar2 = "joinable";
			pIVar1 = Fusion_SessionProperty.op_Implicit((uint)joinable);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, pSVar2,pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			pSVar2 = "open";
			if (open < 1) {
				open = 9;
			}
			pIVar1 = Fusion_SessionProperty.op_Implicit(open);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, pSVar2,pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			pIVar1 = Fusion_SessionProperty.op_Implicit(0);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "phase",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			pIVar1 =  Fusion_SessionProperty.op_Implicit("");
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "pc",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			pIVar1 =  Fusion_SessionProperty.op_Implicit("");
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "party",pIVar1,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	public static Task<string> FindOpenMatch(Destination dest, int party)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *__return_storage_ptr__;
		Wardraft_Network_FusionSession__FindOpenMatch_d__331_o WStack_90;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_90.exclude = 0x0;
		WStack_90.dest = 0;
		WStack_90.party = 0;
		WStack_90.__u__1.m_task = 0x0;
		WStack_90.excludeAlso = 0x0;
		WStack_90.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_90.__1__state = 0;
		WStack_90._4_4_ = 0;
		WStack_90.__t__builder.m_task = 0x0;
		WStack_90.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__return_storage_ptr__ = ((ulong)&WStack_90 | 8);
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Create(__return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Create__);
		func_0x026009b8(__return_storage_ptr__,0);
		WStack_90.party = party;
		WStack_90.dest = dest;
		WStack_90.exclude = 0x0;
		func_0x026009b8(&WStack_90.exclude,0);
		WStack_90.excludeAlso = 0x0;
		func_0x026009b8(&WStack_90.excludeAlso,0);
		WStack_90.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Start<FusionSession_<FindOpenMatch>d__331>( __return_storage_ptr__,&WStack_90,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Start<FusionSession_<FindOpenMatch>d__331>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.get_Task( __return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_get_Task__);
		return pSVar1;
	}

	public static Task<string> FindOpenMatch(Destination dest, int party, string exclude)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *__return_storage_ptr__;
		Wardraft_Network_FusionSession__FindOpenMatch_d__331_o WStack_90;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_90.exclude = 0x0;
		WStack_90.dest = 0;
		WStack_90.party = 0;
		WStack_90.__u__1.m_task = 0x0;
		WStack_90.excludeAlso = 0x0;
		WStack_90.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_90.__1__state = 0;
		WStack_90._4_4_ = 0;
		WStack_90.__t__builder.m_task = 0x0;
		WStack_90.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__return_storage_ptr__ = ((ulong)&WStack_90 | 8);
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Create(__return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Create__);
		func_0x026009b8(__return_storage_ptr__,0);
		WStack_90.party = party;
		WStack_90.dest = dest;
		WStack_90.exclude = exclude;
		func_0x026009b8(&WStack_90.exclude,exclude);
		WStack_90.excludeAlso = 0x0;
		func_0x026009b8(&WStack_90.excludeAlso,0);
		WStack_90.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Start<FusionSession_<FindOpenMatch>d__331>( __return_storage_ptr__,&WStack_90,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Start<FusionSession_<FindOpenMatch>d__331>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.get_Task( __return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_get_Task__);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<FindOpenMatch>d__331))]
	public static Task<string> FindOpenMatch(Destination dest, int party, string exclude, ICollection<string> excludeAlso)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *__return_storage_ptr__;
		Wardraft_Network_FusionSession__FindOpenMatch_d__331_o WStack_90;

		WStack_90.exclude = 0x0;
		WStack_90.dest = 0;
		WStack_90.party = 0;
		WStack_90.__u__1.m_task = 0x0;
		WStack_90.excludeAlso = 0x0;
		WStack_90.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_90.__1__state = 0;
		WStack_90._4_4_ = 0;
		WStack_90.__t__builder.m_task = 0x0;
		WStack_90.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__return_storage_ptr__ = ((ulong)&WStack_90 | 8);
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Create(__return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Create__);
		func_0x026009b8(__return_storage_ptr__,0);
		WStack_90.party = party;
		WStack_90.dest = dest;
		WStack_90.exclude = exclude;
		func_0x026009b8(&WStack_90.exclude,exclude);
		WStack_90.excludeAlso = excludeAlso;
		func_0x026009b8(&WStack_90.excludeAlso,excludeAlso);
		WStack_90.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Start<FusionSession_<FindOpenMatch>d__331>( __return_storage_ptr__,&WStack_90,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Start<FusionSession_<FindOpenMatch>d__331>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.get_Task( __return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_get_Task__);
		return pSVar1;
	}

	public static bool NewerVersionListed(List<SessionInfo> list, int mode)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_String_o *a;
		System_String_o *b;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		Il2CppObject *pIStack_80;
		Il2CppObject *pIStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		pIStack_80 = 0x0;
		pIStack_78 = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,list,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
		SStack_70._index = SStack_98._index;
		SStack_70._version = SStack_98._version;
		SStack_70._list = SStack_98._list;
		SStack_70._current = SStack_98._current;
		LAB_02762308:
		do {
			do {
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__);
					pIVar1 = SStack_70._current;
					if (!bVar2) {
						iVar4 = 6;
						goto LAB_027623f0;
					}
				} while ((((SStack_70._current == null) || (*(char *)&SStack_70._current[3].klass == '\0')) || (SStack_70._current[2].klass == null)) || (bVar3 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(SStack_70._current[2].klass, "version",&pIStack_78,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), !bVar3));
				bVar3 = Fusion_SessionProperty.get_IsString(pIStack_78);
			} while (!bVar3);
			if (mode != 0) {
				bVar3 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( pIVar1[2].klass,"mode",&pIStack_80,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
				if (!bVar3) goto LAB_02762308;
				bVar3 = Fusion_SessionProperty.get_IsInt(pIStack_80);
				if ((!bVar3) || (iVar4 = Fusion_SessionProperty.op_Implicit(pIStack_80), iVar4 != mode)) goto LAB_02762308;
			}
			a = Fusion_SessionProperty.op_Implicit(pIStack_78);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			b = UnityEngine_Application.get_version();
			iVar4 = Wardraft_Loading_NetMessages.CompareVersions(a,b);
			if (0 < iVar4) {
				iVar4 = 5;
		LAB_027623f0:
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
				return bVar2 && iVar4 == 5;
			}
		} while( true );
	}

	private static SessionInfo BestOpenPub(List<SessionInfo> list, Destination dest, int party, string exclude, ICollection<string> excludeAlso)
	{
		ushort uVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Fusion_SessionInfo_o *pFVar6;
		VirtualInvokeData *pVVar7;
		System_String_o *b;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x6;
		System_Collections_Generic_ICollection_string__c *pSVar8;
		ulong uVar9;
		int *piVar10;
		System_String_o *pSVar11;
		System_Collections_ObjectModel_ReadOnlyDictionary_string__SessionProperty__o *this;
		undefined1 auVar12 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		Il2CppObject *pIStack_a8;
		Il2CppObject *pIStack_a0;
		Il2CppObject *pIStack_98;
		Il2CppObject *pIStack_90;
		Il2CppObject *pIStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar6 = Wardraft_Network_FusionSession.BestOpenPub(list,dest,party,exclude,excludeAlso,false,in_x6);
		if (pFVar6 != null) {
			return pFVar6;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pIStack_90 = 0x0;
		pIStack_88 = 0x0;
		pIStack_a0 = 0x0;
		pIStack_98 = 0x0;
		pIStack_a8 = 0x0;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_CargoPlane_Destinations.ModeValue(dest);
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_c0,list,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
		SStack_80._index = SStack_c0._index;
		SStack_80._version = SStack_c0._version;
		SStack_80._list = SStack_c0._list;
		SStack_80._current = SStack_c0._current;
		pFVar6 = 0x0;
		if (party < 2) {
			party = 1;
		}
		LAB_02762740:
		do {
			bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__);
			pIVar2 = SStack_80._current;
			if (!bVar3) {
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
				return pFVar6;
			}
		} while ((((SStack_80._current == null) || (*(bool *)((long)SStack_80._current + 0x30) == false)) || (*(bool *)((long)SStack_80._current + 0x31) == false)) || ((*(bool *)((long)SStack_80._current + 0x32) == false || (bVar3 = System_String.op_Equality(*(System_String_o **)((long)SStack_80._current + 0x10),exclude), bVar3))));
		method_00 = extraout_x1;
		if (excludeAlso != null) goto code_r0x02762788;
		goto LAB_027627f0;
		code_r0x02762788:
		pSVar8 = excludeAlso.klass;
		pSVar11 = *(System_String_o **)((long)pIVar2 + 0x10);
		uVar1._0_1_ = (pSVar8._2).rank;
		uVar1._1_1_ = (pSVar8._2).minimumAlignment;
		uVar9 = (ulong)uVar1;
		if (uVar9 != 0) {
			piVar10 = &((pSVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_ICollection<string>_TypeInfo) {
					pVVar7 = pSVar8.vtable + (*piVar10 + 4);
					goto LAB_027627dc;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		pVVar7 = (VirtualInvokeData *) func_0x025e35b8(excludeAlso,System_Collections_Generic_ICollection<string>_TypeInfo,4);
		LAB_027627dc:
		auVar12 = (*pVVar7.methodPtr)(excludeAlso,pSVar11,pVVar7.method);
		method_00 = auVar12._8_8_;
		if ((auVar12._0_8_ & 1) == 0) {
		LAB_027627f0:
			pSVar11 = *(System_String_o **)((long)pIVar2 + 0x10);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			bVar3 = Wardraft_Network_FusionSession.HostRemoved(pSVar11,method_00);
			if (!bVar3) {
				pSVar11 = *(System_String_o **)((long)pIVar2 + 0x10);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pSVar11);
				if (((!bVar3) && (*(int *)((long)pIVar2 + 0x28) + party <= *(int *)((long)pIVar2 + 0x2c))) && ((this = *(System_Collections_ObjectModel_ReadOnlyDictionary_string__SessionProperty__o **)((long)pIVar2 + 0x20), this !=  0x0 && (bVar3 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( this,"mode",&pIStack_88,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar3)))) {
					bVar3 = Fusion_SessionProperty.get_IsInt(pIStack_88);
					if (((bVar3) && (iVar5 = Fusion_SessionProperty.op_Implicit(pIStack_88), iVar5 == iVar4)) && (bVar3 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( this,"version",&pIStack_90,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar3)) {
						bVar3 = Fusion_SessionProperty.get_IsString(pIStack_90);
						if (bVar3) {
							pSVar11 = Fusion_SessionProperty.op_Implicit(pIStack_90);
							if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							b = UnityEngine_Application.get_version();
							bVar3 = System_String.op_Inequality(pSVar11,b);
							if (!bVar3) {
								bVar3 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"public",&pIStack_98,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
								if (bVar3) {
									bVar3 = Fusion_SessionProperty.get_IsBool(pIStack_98);
									if ((bVar3) && (bVar3 = Fusion_SessionProperty.op_Implicit(pIStack_98), !bVar3)) goto LAB_02762740;
								}
								bVar3 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"joinable",&pIStack_a0,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
								if (bVar3) {
									bVar3 = Fusion_SessionProperty.get_IsInt(pIStack_a0);
									if ((bVar3) && (iVar5 = Fusion_SessionProperty.op_Implicit(pIStack_a0), iVar5 < 1)) goto LAB_02762740;
								}
								pSVar11 = *(System_String_o **)((long)pIVar2 + 0x10);
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = System_String.op_Equality(pSVar11,Wardraft_Network_FusionSession. EliminatedFrom);
								if ((bVar3) && (bVar3 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"phase",&pIStack_a8,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar3)) {
									bVar3 = Fusion_SessionProperty.get_IsInt(pIStack_a8);
									if ((bVar3) && (iVar5 = Fusion_SessionProperty.op_Implicit(pIStack_a8), iVar5 == 2)) goto LAB_02762740;
								}
								if (((pFVar6 == null) || (pFVar6._PlayerCount_k__BackingField < *(int *)((long)pIVar2 + 0x28))) || ((*(int *)((long)pIVar2 + 0x28) == pFVar6._PlayerCount_k__BackingField && (iVar5 = System_String.CompareOrdinal(*(System_String_o **)((long)pIVar2 + 0x10), pFVar6._Name_k__BackingField), iVar5 < 0)))) {
									pFVar6 = pIVar2;
								}
							}
						}
					}
				}
			}
		}
		goto LAB_02762740;
	}

	private static bool OnResults(SessionInfo s)
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIStack_18;

		pIStack_18 = 0x0;
		if (s != null) {
			if ((s._Properties_k__BackingField != null) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( s._Properties_k__BackingField,"phase", &pIStack_18,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar1)) {
				if (pIStack_18 == null) goto LAB_02762c88;
				bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_18);
				if (bVar1) {
					iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_18);
					return iVar2 == 4;
				}
			}
			return false;
		}
		LAB_02762c88:
		ThrowNullReferenceException();
	}

	private static SessionInfo BestOpenPub(List<SessionInfo> list, Destination dest, int party, string exclude, ICollection<string> excludeAlso, bool resultsToo)
	{
		ushort uVar1;
		Il2CppObject *s;
		bool bVar2;
		int iVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		System_String_o *b;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x1_05;
		System_Collections_Generic_ICollection_string__c *pSVar7;
		ulong uVar8;
		int *piVar9;
		Fusion_SessionInfo_o *pFVar10;
		System_String_o *pSVar11;
		System_Collections_ObjectModel_ReadOnlyDictionary_string__SessionProperty__o *this;
		undefined1 auVar12 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		Il2CppObject *pIStack_a8;
		Il2CppObject *pIStack_a0;
		Il2CppObject *pIStack_98;
		Il2CppObject *pIStack_90;
		Il2CppObject *pIStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pIStack_90 = 0x0;
		pIStack_88 = 0x0;
		pIStack_a0 = 0x0;
		pIStack_98 = 0x0;
		pIStack_a8 = 0x0;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession.LegacyPubPick == false) || (resultsToo)) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_Destinations.ModeValue(dest);
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_c0,list,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
			SStack_80._index = SStack_c0._index;
			SStack_80._version = SStack_c0._version;
			SStack_80._list = SStack_c0._list;
			SStack_80._current = SStack_c0._current;
			pFVar10 = 0x0;
			if (party < 2) {
				party = 1;
			}
		LAB_02762740:
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__);
			s = SStack_80._current;
			if (bVar2) {
				if ((((SStack_80._current != null) && (*(bool *)((long)SStack_80._current + 0x30) != false)) && (*(bool *)((long)SStack_80._current + 0x31) != false)) && ((*(bool *)((long)SStack_80._current + 0x32) != false && (bVar2 = System_String.op_Equality(*(System_String_o **)((long)SStack_80._current + 0x10),exclude), !bVar2)))) {
					pMVar6 = extraout_x1;
					if (excludeAlso != null) {
						pSVar7 = excludeAlso.klass;
						pSVar11 = *(System_String_o **)((long)s + 0x10);
						uVar1._0_1_ = (pSVar7._2).rank;
						uVar1._1_1_ = (pSVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar1;
						if (uVar8 != 0) {
							piVar9 = &((pSVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_ICollection<string>_TypeInfo) {
									pVVar5 = pSVar7.vtable + (*piVar9 + 4);
									goto LAB_027627dc;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar5 = (VirtualInvokeData *) func_0x025e35b8(excludeAlso, System_Collections_Generic_ICollection<string>_TypeInfo,4);
		LAB_027627dc:
						auVar12 = (*pVVar5.methodPtr)(excludeAlso,pSVar11,pVVar5.method);
						pMVar6 = auVar12._8_8_;
						if ((auVar12._0_8_ & 1) != 0) goto LAB_02762740;
					}
					pSVar11 = *(System_String_o **)((long)s + 0x10);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar6 = extraout_x1_00;
					}
					bVar2 = Wardraft_Network_FusionSession.HostRemoved(pSVar11,pMVar6);
					if (!bVar2) {
						pSVar11 = *(System_String_o **)((long)s + 0x10);
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pSVar11);
						if (((!bVar2) && (*(int *)((long)s + 0x28) + party <= *(int *)((long)s + 0x2c))) && ((this = *(System_Collections_ObjectModel_ReadOnlyDictionary_string__SessionProperty__o **)((long)s + 0x20), this != 0x0 && (bVar2 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"mode",&pIStack_88,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar2)))) {
							bVar2 = Fusion_SessionProperty.get_IsInt(pIStack_88);
							if (((bVar2) && (iVar4 = Fusion_SessionProperty.op_Implicit(pIStack_88), iVar4 == iVar3)) && (bVar2 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"version",&pIStack_90,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar2)) {
								bVar2 = Fusion_SessionProperty.get_IsString(pIStack_90);
								if (bVar2) {
									pSVar11 = Fusion_SessionProperty.op_Implicit(pIStack_90);
									if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									b = UnityEngine_Application.get_version();
									bVar2 = System_String.op_Inequality(pSVar11,b);
									if (!bVar2) {
										bVar2 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"public",&pIStack_98,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
										if (bVar2) {
											bVar2 = Fusion_SessionProperty.get_IsBool(pIStack_98);
											if ((bVar2) && (bVar2 = Fusion_SessionProperty.op_Implicit(pIStack_98), !bVar2)) goto LAB_02762740;
										}
										bVar2 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"joinable",&pIStack_a0,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__);
										if (bVar2) {
											bVar2 = Fusion_SessionProperty.get_IsInt(pIStack_a0);
											if ((bVar2) && (iVar4 = Fusion_SessionProperty.op_Implicit(pIStack_a0), iVar4 < 1)) goto LAB_02762740;
										}
										pSVar11 = *(System_String_o **)((long)s + 0x10);
										if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = System_String.op_Equality(pSVar11,Wardraft_Network_FusionSession_TypeInfo.static_fields .EliminatedFrom);
										pMVar6 = extraout_x1_01;
										if ((bVar2) && (bVar2 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue(this,"phase",&pIStack_a8, Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), pMVar6 = extraout_x1_02, bVar2)) {
											bVar2 = Fusion_SessionProperty.get_IsInt(pIStack_a8);
											pMVar6 = extraout_x1_03;
											if ((bVar2) && (iVar4 = Fusion_SessionProperty.op_Implicit(pIStack_a8), pMVar6 = extraout_x1_04, iVar4 == 2)) goto LAB_02762740;
										}
										if (!resultsToo) {
											if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar6 = extraout_x1_05;
											}
											bVar2 = Wardraft_Network_FusionSession.OnResults(s,pMVar6);
											if (bVar2) goto LAB_02762740;
										}
										if (((pFVar10 == null) || (pFVar10._PlayerCount_k__BackingField < *(int *)((long)s + 0x28))) || ((*(int *)((long)s + 0x28) == pFVar10._PlayerCount_k__BackingField && (iVar4 = System_String.CompareOrdinal(*(System_String_o **)((long)s + 0x10), pFVar10._Name_k__BackingField), iVar4 < 0)))) {
											pFVar10 = s;
										}
									}
								}
							}
						}
					}
				}
				goto LAB_02762740;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
		}
		else {
			pFVar10 = 0x0;
		}
		return pFVar10;
	}

	[AsyncStateMachine(typeof(FusionSession.<FindOpenMatchRetry>d__337))]
	private static Task<string> FindOpenMatchRetry(Destination dest, int party)
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *__return_storage_ptr__;
		Wardraft_Network_FusionSession__FindOpenMatchRetry_d__337_o WStack_70;

		WStack_70._until_5__2 = 0.0;
		WStack_70._44_4_ = 0;
		WStack_70.dest = 0;
		WStack_70.party = 0;
		WStack_70.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		WStack_70._57_7_ = 0;
		WStack_70.__u__1.m_task = 0x0;
		WStack_70.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_70.__1__state = 0;
		WStack_70._4_4_ = 0;
		WStack_70.__t__builder.m_task = 0x0;
		WStack_70.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__return_storage_ptr__ = ((ulong)&WStack_70 | 8);
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Create(__return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Create__);
		func_0x026009b8(__return_storage_ptr__,0);
		WStack_70.party = party;
		WStack_70.dest = dest;
		WStack_70.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Start<FusionSession_<FindOpenMatchRetry>d__337>( __return_storage_ptr__,&WStack_70,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_Start<FusionSession_<FindOpenMatchRetry>d__337>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.get_Task( __return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<string>_get_Task__);
		return pSVar1;
	}

	private static Destination DestOfSession(SessionInfo s, Destination fallback)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		iVar4 = fallback;
		if ((((s != null) && (s._isValid != false)) && (s._Properties_k__BackingField != null)) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( s._Properties_k__BackingField,"mode", &pIStack_28,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar1)) {
			bVar1 = Fusion_SessionProperty.get_IsInt(pIStack_28);
			if (bVar1) {
				iVar2 = Fusion_SessionProperty.op_Implicit(pIStack_28);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				iVar3 = Wardraft_CargoPlane_Destinations.ModeValue(4);
				iVar4 = 4;
				if (iVar2 != iVar3) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar3 = Wardraft_CargoPlane_Destinations.ModeValue(2);
					iVar4 = 2;
					if (iVar2 != iVar3) {
						iVar4 = fallback;
					}
				}
			}
		}
		return iVar4;
	}

	public static bool HostRemoved(string session)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_HashSet_string__o *pSVar6;
		VirtualInvokeData *pVVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		Il2CppClass *pIVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar14;
		Il2CppObject *pIVar15;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar16;
		uint uVar17;
		int iVar18;

		bVar4 = System_String.IsNullOrEmpty(session);
		if (bVar4) {
			return false;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		pSVar6 = Wardraft_Network_FusionSession.hostRemoved;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_0469ccb8(pSVar6,session, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar9 = pSVar6._buckets;
			if (pSVar9 == null) {
		LAB_04698560:
				ThrowNullReferenceException();
			}
			uVar17 = (uint)pSVar9.Length;
			iVar18 = 0;
			if (uVar17 != 0) {
				iVar18 = iVar5 / (int)uVar17;
			}
			uVar2 = iVar5 - iVar18 * uVar17;
			if (uVar17 <= uVar2) {
		LAB_04698520:
				ThrowIndexOutOfRangeException();
			}
			uVar17 = pSVar9[(int)uVar2] - 1;
			if (-1 < (int)uVar17) {
				pSVar16 = pSVar6._slots;
				if (pSVar16 == null) goto LAB_04698560;
				uVar10 = pSVar16.Length;
				iVar18 = 0;
				do {
					if ((uint)uVar10 <= uVar17) goto LAB_04698520;
					if (pSVar16[uVar17].hashCode == iVar5) {
						pSVar14 = pSVar6._comparer;
						if (pSVar14 == null) goto LAB_04698560;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
						pIVar15 = pSVar16[uVar17].value;
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar11 = pSVar14.klass;
						uVar1._0_1_ = (pSVar11._2).rank;
						uVar1._1_1_ = (pSVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar1;
						if (uVar12 != 0) {
							piVar13 = &((pSVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == pIVar8) {
									pVVar7 = pSVar11.vtable + *piVar13;
									goto LAB_046984bc;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar14,pIVar8,0);
		LAB_046984bc:
						uVar12 = (*pVVar7.methodPtr)(pSVar14,pIVar15,session,pVVar7.method);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = pSVar16.Length;
					}
					if ((int)(uint)uVar10 <= iVar18) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,pMVar3);
					}
					if ((uint)uVar10 <= uVar17) goto LAB_04698520;
					uVar17 = pSVar16[uVar17].next;
					iVar18 = iVar18 + 1;
				} while (-1 < (int)uVar17);
			}
		}
		return false;
	}

	[CompilerGenerated]
	public static int get_HostRemovedTrips()
	{
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionSession._HostRemovedTrips_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_HostRemovedTrips(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		Wardraft_Network_FusionSession._HostRemovedTrips_k__BackingField = value;
		return;
	}

	public void CheckExcludedMaster(string why)
	{
		bool bVar1;
		int item;
		int iVar2;
		System_String_o *pSVar3;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Object_array *args;
		Il2CppObject *pIVar4;
		long lVar5;
		System_String_o **ppSVar6;
		undefined8 uVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		System_String_o *pSVar8;
		Wardraft_Network_FusionSession_o *x;
		int iStack_44;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,this);
		if ((((!bVar1) && (bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(this,method_00), bVar1)) && (item = Wardraft_Network_FusionSession.get_MasterActor(this,method_01), 0 < item)) && (iVar2 = Wardraft_Network_FusionSession.get_LocalActor(this,method_02), item != iVar2)) {
			if (this.excluded == null) goto LAB_027546b0;
			bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.excluded,item,  Method_System_Collections_Generic_HashSet<int>_Contains__);
			if (bVar1) {
				pSVar3 = Wardraft_Network_FusionSession.get_SessionName(this,method_03);
				bVar1 = System_String.IsNullOrEmpty(pSVar3);
				if (!bVar1) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 =  Wardraft_Network_FusionSession.hostRemoved;
					if (__this_00 != null) {
						bVar1 = System_Collections_Generic_HashSet<object>.Add(__this_00,pSVar3,  Method_System_Collections_Generic_HashSet<string>_Add__);
						if (!bVar1) {
							return;
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = Wardraft_Network_FusionSession. _HostRemovedTrips_k__BackingField;
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_FusionSession._HostRemovedTrips_k__BackingField = iVar2 + 1;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
						bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
						if (bVar1) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = Wardraft_CargoPlane_Destinations.IsCodeMatchName(pSVar3);
						}
						else {
							bVar1 = true;
						}
						args = func_0x02600adc(object___TypeInfo,4);
						iStack_44 = item;
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_44);
						if (args != null) {
							if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_027546b8:
								uVar7 = func_0x02600cac();
								FUN_02600b5c(uVar7,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pIVar4;
								func_0x026009b8(args.m_Items,pIVar4);
								if ((pSVar3 != null) && (lVar5 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027546b8;
								if (1 < (uint)args.Length) {
									args[1] = pSVar3;
									func_0x026009b8(args.m_Items + 1,pSVar3);
									if ((why != null) && (lVar5 = func_0x02600b70(why,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027546b8;
									if (2 < (uint)args.Length) {
										args[2] = why;
										func_0x026009b8(args.m_Items + 2,why);
										pSVar3 = "[Network] the host (actor {0}) of '{1}' is banned ({2}): {3}.";
										ppSVar6 = &"back to our plane";
										if (bVar1 == false) {
											ppSVar6 = &"moving to another pub";
										}
										pSVar8 = *ppSVar6;
										if ((pSVar8 != null) && (lVar5 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027546b8;
										if (3 < (uint)args.Length) {
											args[3] = pSVar8;
											func_0x026009b8(args.m_Items + 3,pSVar8);
											pSVar3 = System_String.Format(pSVar3,args);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.LogWarning(pSVar3);
											if (bVar1 != false) {
												if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Loading_NetNotice.Show("LOBBY HOST REMOVED",6.0);
												if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_CargoPlane_PlaneFlow.Travel(0);
												return;
											}
											if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											ppSVar6 = &Wardraft_CargoPlane_Destinations. MatchSession;
											*ppSVar6 = 0x0;
											func_0x026009b8(ppSVar6,0);
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_CargoPlane_PlaneFlow.MergeTrip(iVar2);
											return;
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
		LAB_027546b0:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	[AsyncStateMachine(typeof(FusionSession.<ReadLobby>d__349))]
	private static Task<List<SessionInfo>> ReadLobby(string why)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_List_SessionInfo___o *__return_storage_ptr__;
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		Wardraft_Network_FusionSession__ReadLobby_d__349_o WStack_c8;

		func_0x05699bf0(&WStack_c8,0,0x88);
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_TypeInfo._2). cctor_finished == 0) {
			func_0x02600b6c();
		}
		__return_storage_ptr__ = &WStack_c8.__t__builder;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Create( __return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_Create__);
		func_0x026009b8(__return_storage_ptr__,0);
		WStack_c8.why = why;
		func_0x026009b8(&WStack_c8.why,why);
		WStack_c8.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.Start<FusionSession_<ReadLobby>d__349>( __return_storage_ptr__,&WStack_c8,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_Start<FusionSession_<ReadLobby>d__349>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<object>.get_Task( __return_storage_ptr__,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<List<SessionInfo>>_get_Task__);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(FusionSession.<ProbePub>d__350))]
	public static Task<PubInfo> ProbePub(string session, string code)
	{
		System_Threading_Tasks_Task_PubInfo__o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_PubInfo__o *this;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_c8;
		Wardraft_Network_FusionSession__ProbePub_d__350_o WStack_b0;

		WStack_b0.__u__1.m_task = 0x0;
		WStack_b0._info_5__2.mode = 0;
		WStack_b0._info_5__2._25_3_ = 0;
		WStack_b0._info_5__2.players = 0;
		WStack_b0._info_5__2.code = 0x0;
		WStack_b0._info_5__2.phase = 0;
		WStack_b0._info_5__2._44_4_ = 0;
		WStack_b0._info_5__2.maxPlayers = 0;
		WStack_b0._info_5__2.open = false;
		WStack_b0._info_5__2._37_3_ = 0;
		WStack_b0.code = 0x0;
		WStack_b0.session = 0x0;
		WStack_b0._info_5__2.session = 0x0;
		WStack_b0._info_5__2.status = 0;
		WStack_b0._info_5__2._1_7_ = 0;
		WStack_b0.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_b0.__1__state = 0;
		WStack_b0._4_4_ = 0;
		WStack_b0.__t__builder.m_task = 0x0;
		WStack_b0.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>.Create(&SStack_c8,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_Create__);
		this =  ((ulong)&WStack_b0 | 8);
		WStack_b0.__t__builder.m_coreState.m_defaultContextAction = SStack_c8.m_coreState.m_defaultContextAction;
		WStack_b0.__t__builder.m_coreState.m_stateMachine = SStack_c8.m_coreState.m_stateMachine;
		WStack_b0.__t__builder.m_task = SStack_c8.m_task;
		func_0x026009b8(this,0);
		WStack_b0.session = session;
		func_0x026009b8(&WStack_b0.session,session);
		WStack_b0.code = code;
		func_0x026009b8(&WStack_b0.code,code);
		WStack_b0.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>.Start<FusionSession_<ProbePub>d__350>(this,&WStack_b0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_Start<FusionSession_<ProbePub>d__350>__);
		pSVar1 =  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>.get_Task(this, Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PubInfo>_get_Task__);
		return pSVar1;
	}

	private static string NewPubCode()
	{
		System_String_o *pSVar1;
		System_Collections_Generic_HashSet_string__o *obj;
		System_Collections_Generic_HashSet_string__o *taken;
		bool abStack_24 [4];

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		obj = Wardraft_Network_FusionSession.listedPubCodes;
		abStack_24[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_24);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		taken = Wardraft_Network_FusionSession.listedPubCodes;
		if ((Wardraft_CargoPlane_PubCodes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubCodes_TypeInfo);
		}
		pSVar1 = Wardraft_CargoPlane_PubCodes.New(taken);
		if (abStack_24[0] != false) {
			System_Threading_Monitor.Exit(obj);
		}
		return pSVar1;
	}

	public void UpdateMatchProperties(int joinable, int phase, bool sessionOpen)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		System_Action_NetworkRunner__o *pSVar6;
		System_String_o *message;
		System_Collections_Generic_Dictionary_string__SessionProperty__o *customProperties;
		Il2CppObject *pIVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Fusion_NetworkRunner_o *__this_00;
		float fVar8;

		__this_00 = this._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar3) {
			bVar3 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if (((bVar3) && (bVar3 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00), !bVar3)) && (this._State_k__BackingField == 4)) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
				bVar3 = Wardraft_CargoPlane_Destinations.IsMatch(iVar4);
				if (bVar3) {
					iVar4 = Wardraft_Network_FusionSession.get_MasterActor(this,method_00);
					iVar5 = Wardraft_Network_FusionSession.get_LocalActor(this,method_01);
					if (((iVar4 == iVar5) && (pSVar6 = __this_00[1]._onGameStartAction, pSVar6 != null)) && ((*(bool *)&pSVar6.delegate_trampoline != false && ((*(bool *)((long)&pSVar6.delegate_trampoline + 1) != false) != sessionOpen)))) {
						Fusion_SessionInfo.set_IsOpen(pSVar6,sessionOpen);
						ppSVar1 = &"OPEN again";
						if (!sessionOpen) {
							ppSVar1 = &"CLOSED (3-2-1 / round: no late join)";
						}
						message = System_String.Concat("[Network] Match session ",*ppSVar1,".");
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log(message);
					}
					fVar8 = UnityEngine_Time.get_unscaledTime();
					if (this.nextPropCheck <= fVar8) {
						fVar8 = UnityEngine_Time.get_unscaledTime();
						this.nextPropCheck = fVar8 + 0.5;
						iVar4 = Wardraft_Network_FusionSession.get_MasterActor(this,method_02);
						iVar5 = Wardraft_Network_FusionSession.get_LocalActor(this,method_03);
						if (((iVar4 == iVar5) && (pSVar6 = __this_00[1]._onGameStartAction, pSVar6 != null)) && (((char)pSVar6.delegate_trampoline != '\0' && (((uVar2 = *(int *)((long)&pSVar6.method + 4) - (int)pSVar6.method, uVar2 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU), this.shownJoinable != joinable || (uVar2 != this.shownOpen)) || (this.shownPhase != phase)))))) {
							this.shownJoinable = joinable;
							this.shownOpen = uVar2;
							this.shownPhase = phase;
							customProperties =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_SessionProperty>_TypeInfo);
							System_Collections_Generic_Dictionary<object,_object>.ctor(customProperties,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>__ctor__);
							pIVar7 = Fusion_SessionProperty.op_Implicit(joinable);
							System_Collections_Generic_Dictionary<object,_object>.Add(customProperties, "joinable",pIVar7,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
							pIVar7 = Fusion_SessionProperty.op_Implicit(uVar2);
							System_Collections_Generic_Dictionary<object,_object>.Add(customProperties, "open",pIVar7,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
							pIVar7 = Fusion_SessionProperty.op_Implicit(phase);
							System_Collections_Generic_Dictionary<object,_object>.Add(customProperties, "phase",pIVar7,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
							Fusion_SessionInfo.UpdateCustomProperties(pSVar6,customProperties);
						}
					}
				}
			}
		}
		return;
	}

	private void ResetMatchProperties()
	{
		this.shownPhase = -1;
		this.shownJoinable = -1;
		this.shownOpen = -1;
		return;
	}

	private void NoteMatchSession(NetworkRunner r)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		System_String_o **ppSVar4;
		System_String_array *values;
		Il2CppObject *arg1;
		Il2CppObject *method_00;
		byte bVar5;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar6;
		Il2CppObject *arg0;
		System_String_o *pSVar7;
		System_Action_NetworkRunner__o *pSVar8;
		float fVar9;
		undefined4 uStack_4c;
		Il2CppObject *pIStack_48;

		pIStack_48 = 0x0;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.CurrentPubCode = "";
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(r,null);
		if (!bVar1) {
			if (r == null) {
		LAB_027636b8:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(r);
			if (!bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
				bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
				if (((bVar1) && (pSVar8 = r[1]._onGameStartAction, pSVar8 != null)) && ((char)pSVar8.delegate_trampoline != '\0')) {
					pSVar3 = "";
					if ((pSVar8.m_target != null) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( pSVar8.m_target,"pc",&pIStack_48,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), pSVar3 = "", bVar1)) {
						if (pIStack_48 == null) goto LAB_027636b8;
						bVar1 = Fusion_SessionProperty.get_IsString(pIStack_48);
						pSVar3 = "";
						if (bVar1) {
							pSVar3 = Fusion_SessionProperty.op_Implicit(pIStack_48);
						}
					}
					if (*(char *)((long)&pSVar8.delegate_trampoline + 2) != '\0') {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
						if (pWVar6.MatchPrivate == false) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
							}
							pWVar6.CurrentPubCode = pSVar3;
							func_0x026009b8(&pWVar6.CurrentPubCode,pSVar3);
							Wardraft_CargoPlane_Destinations.LastPubSession = pSVar8.method_ptr;
							func_0x026009b8();
							ppSVar4 = &Wardraft_CargoPlane_Destinations.LastPubCode;
							*ppSVar4 = pSVar3;
							func_0x026009b8(ppSVar4,pSVar3);
							iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
							bVar5 = 1;
							if (iVar2 == 2) {
								bVar5 = 2;
							}
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
							pWVar6.LastPubMode = bVar5;
							pWVar6.LastPubOffer = false;
							pSVar7 = pSVar8.method_ptr;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = System_String.op_Equality(pSVar7,Wardraft_Network_FusionSession. EliminatedFrom);
							if (bVar1) {
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppSVar4 = &Wardraft_Network_FusionSession.EliminatedFrom;
								*ppSVar4 = 0x0;
								func_0x026009b8(ppSVar4,0);
							}
							values = func_0x02600adc(string___TypeInfo,5);
							if (values != null) {
								if ((int)values.Length != 0) {
									values[0] = "[Network] In PUB '";
									func_0x026009b8(values.m_Items);
									if (1 < (uint)values.Length) {
										values[1] = pSVar8.method_ptr;
										func_0x026009b8(values.m_Items + 1);
										if (2 < (uint)values.Length) {
											values[2] = "', code ";
											func_0x026009b8(values.m_Items + 2);
											if (3 < (uint)values.Length) {
												values[3] = pSVar3;
												func_0x026009b8(values.m_Items + 3,pSVar3);
												if (4 < (uint)values.Length) {
													values[4] = ".";
													func_0x026009b8();
													pSVar3 = System_String.Concat(values);
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													UnityEngine_Debug.Log(pSVar3);
													arg0 = pSVar8.method_ptr;
													uStack_4c = (undefined4)pSVar8.method;
													arg1 = func_0x02600b74(int_TypeInfo,&uStack_4c);
													method_00 = arg1;
													if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
														method_00 =  func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
													}
													bVar1 = Wardraft_Network_FusionSession.get_MergedRecently(method_00);
													ppSVar4 = &" (this player merged in the last 2 min)";
													if (!bVar1) {
														ppSVar4 = &"";
													}
													pSVar7 = *ppSVar4;
													pSVar3 = System_String.Format("[Network] Pub '{0}': {1} player(s) on joining{2}.",arg0,arg1,pSVar7);
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													UnityEngine_Debug.Log(pSVar3);
													if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar9 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
													this.roomJoinedAt = fVar9;
													Wardraft_Network_FusionSession.TriggerMergeEvaluation(this,pSVar8.method_ptr, "joined",pSVar7);
													return;
												}
											}
										}
									}
								}
								ThrowIndexOutOfRangeException();
							}
							goto LAB_027636b8;
						}
					}
				}
			}
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_string__string__o *__this_00;
		System_Collections_Generic_Dictionary_PlayerRef__int__o *__this_01;
		System_Collections_Generic_HashSet_int__o *pSVar1;
		System_Collections_Generic_Dictionary_int__Vector3__o *__this_02;
		System_Collections_Generic_Dictionary_int__float__o *pSVar2;
		System_Collections_Generic_HashSet_PlayerRef__o *__this_03;
		System_Collections_Generic_Dictionary_int__PlayerRef__o *__this_04;
		undefined8 uVar3;

		this.Region = "us";
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
		this._Cosmetics_k__BackingField = __this_00;
		func_0x026009b8(&this._Cosmetics_k__BackingField,__this_00);
		this.DefaultQueue = "Default";
		func_0x026009b8();
		this.DefaultRoomLimit = 0x10;
		this.ConnectOnAwake = true;
		this.JoinRoomOnConnect = true;
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<PlayerRef,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<PlayerRef,_int>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>__ctor__);
		this.actors = __this_01;
		func_0x026009b8(&this.actors,__this_01);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(pSVar1,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.leftActors = pSVar1;
		func_0x026009b8(&this.leftActors,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(pSVar1,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.excluded = pSVar1;
		func_0x026009b8(&this.excluded,pSVar1);
		this.changeEnd = -1.0;
		this.voiceDownSince = -1.0;
		this.pausedAt = -1.0;
		this._LastDisconnectReason_k__BackingField = "";
		func_0x026009b8(&this._LastDisconnectReason_k__BackingField);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_Vector3>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_Vector3>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<int,_Vector3>__ctor__);
		this.headSeenAt = __this_02;
		func_0x026009b8(&this.headSeenAt,__this_02);
		pSVar2 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_float>.ctor(pSVar2, Method_System_Collections_Generic_Dictionary<int,_float>__ctor__);
		this.headMovedAt = pSVar2;
		func_0x026009b8(&this.headMovedAt,pSVar2);
		uVar3 = NEON_fmov(0xbf800000,4);
		this.cloudLostAt = -1.0;
		this.lastWatchFrame = (float)(int)uVar3;
		this.lastProgressAt = (float)(int)((ulong)uVar3 >> 0x20);
		this.knownSession = "";
		func_0x026009b8(&this.knownSession);
		__this_03 =  func_0x02600c80(System_Collections_Generic_HashSet<PlayerRef>_TypeInfo);
		System_Collections_Generic_HashSet<PlayerRef>.ctor(__this_03, Method_System_Collections_Generic_HashSet<PlayerRef>__ctor__);
		this.departedRefs = __this_03;
		func_0x026009b8(&this.departedRefs,__this_03);
		__this_04 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_PlayerRef>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_PlayerRef>.ctor(__this_04,  Method_System_Collections_Generic_Dictionary<int,_PlayerRef>__ctor__);
		this.activeByActor = __this_04;
		func_0x026009b8(&this.activeByActor,__this_04);
		this.activeFrame = -1;
		this.prevMergedAt = -1000.0;
		pSVar2 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_float>.ctor(pSVar2, Method_System_Collections_Generic_Dictionary<int,_float>__ctor__);
		this.mergedInAt = pSVar2;
		func_0x026009b8(&this.mergedInAt,pSVar2);
		this.roomJoinedAt = -1000.0;
		this.inPlaneCode = "";
		func_0x026009b8(&this.inPlaneCode);
		this.shownJoinable = -1;
		this.shownOpen = -1;
		this.shownPhase = -1;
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
		System_Single_array *array;
		System_Single_array **ppSVar4;

		Wardraft_Network_FusionSession.StartLimitSeconds = 60.0;
		array = func_0x02600adc(float___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_6DA47E8517DA324847860FA222726898CFFE60A7268F85801A49222BA7BDF08E);
		ppSVar4 = &Wardraft_Network_FusionSession.ReconnectDelays;
		*ppSVar4 = array;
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
	internal static string <Describe>g__Prop|312_0(string k, ref FusionSession.<>c__DisplayClass312_0 )
	{
		bool bVar1;
		Il2CppClass *pIVar2;
		System_String_o *pSVar3;
		void *pvVar4;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		pSVar3 = "-";
		if ((*param_2 != null) && (bVar1 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( *param_2,param_1,&pIStack_28,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), pSVar3 = "-", bVar1)) {
			pIVar2 = pIStack_28[1].klass;
			pSVar3 = 0x0;
			if (pIVar2 != null) {
				pvVar4 = (pIVar2._1).image;
				pSVar3 =  (**(code **)((long)pvVar4 + 0x168))(pIVar2,*(undefined8 *)((long)pvVar4 + 0x170));
			}
		}
		return pSVar3;
	}
}

