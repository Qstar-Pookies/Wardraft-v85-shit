// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct ConnectReady.<WaitAsync>d__45 : IAsyncStateMachine // TypeDefIndex: 397
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	private float <from>5__2; // 0x20
	private TaskAwaiter <>u__1; // 0x28
	private float <until>5__3; // 0x30
	private YieldAwaitable.YieldAwaiter <>u__2; // 0x34

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Threading_Tasks_Task_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Network_ConnectReady_c *pWVar2;
		float fVar3;
		float fVar4;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_50 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_48 [8];
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_38;

		SStack_38.m_task = 0x0;
		aSStack_48[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_50[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		if (this.__1__state == 0) {
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
			goto LAB_02744094;
		}
		if (this.__1__state != 1) {
			fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
			this._from_5__2 = fVar4;
			goto LAB_0274405c;
		}
		aSStack_48[0] = this.__u__2;
		this.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		this.__1__state = -1;
		do {
			if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_48);
			while (fVar4 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__3 <= fVar4) {
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Hub_WardraftHubLink.get_IntegrityPending();
				if (bVar1) goto LAB_0274405c;
				do {
					do {
						pWVar2 = Wardraft_Network_ConnectReady_TypeInfo;
						if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Network_ConnectReady.Begin(pWVar2);
						if (!bVar1) {
		LAB_02744340:
							this.__1__state = -2;
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
							return;
						}
		LAB_0274405c:
						if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 = Wardraft_Hub_WardraftHubLink.WaitIntegrityAsync();
						SStack_38 = System_Threading_Tasks_Task.GetAwaiter(__this_00);
						bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_38);
						if (!bVar1) {
							this.__1__state = 0;
							(this.__u__1).m_task = SStack_38.m_task;
							func_0x026009b8(&this.__u__1,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_ConnectReady_<WaitAsync>d__45>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_ConnectReady_<WaitAsync>d__45>__);
							return;
						}
		LAB_02744094:
						System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_38);
						pWVar2 = Wardraft_Network_ConnectReady_TypeInfo;
						if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						Wardraft_Network_ConnectReady.Look(pWVar2);
						bVar1 = Wardraft_Network_ConnectReady.get_MayConnect(method_00);
						if (bVar1) goto LAB_02744340;
						if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					} while (Wardraft_Network_ConnectReady.tries < 1);
					fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
					if (25.0 < fVar4 - this._from_5__2) goto LAB_02744340;
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
				} while (2 < Wardraft_Network_ConnectReady.tries);
				fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar3 = (float)Wardraft_Network_ConnectReady.tries;
				this._until_5__3 = fVar4 + fVar3 + fVar3;
			}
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
				this.__u__2 = aSStack_48[0];
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_ConnectReady_<WaitAsync>d__45>(&this.__t__builder,aSStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_ConnectReady_<WaitAsync>d__45>__);
				return;
			}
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
public sealed class ConnectReady : MonoBehaviour // TypeDefIndex: 398
{
	// Fields
	public const double FreshSeconds = 120;
	public const double InPlaySeconds = 180;
	public const double WakeSeconds = 60;
	public const double RefusedGapSeconds = 30;
	public const int MaxTries = 3;
	public const double GiveUpSeconds = 300;
	public const float RetryGapSeconds = 2;
	public const float MaxWaitSeconds = 25;
	private static int seen; // 0x0
	private static int tries; // 0x4
	private static DateTime startedAt; // 0x8
	private static DateTime acceptedAt; // 0x10
	private static DateTime endedAt; // 0x18
	private static DateTime lastOnline; // 0x20
	private static DateTime lastFrame; // 0x28
	private static DateTime awayAt; // 0x30
	private static bool running; // 0x38
	private static bool accepted; // 0x39
	private static bool refused; // 0x3A
	private static bool slept; // 0x3B
	private static bool woke; // 0x3C
	private static readonly PropertyInfo Passed; // 0x40

	// Properties
	private static DateTime UtcNow { get; }
	private static Nullable<bool> Answer { get; }
	private static bool Online { get; }
	private static bool RefusedSince { get; }
	private static bool Fresh { get; }
	private static bool InPlay { get; }
	private static bool GaveUp { get; }
	private static bool MayConnect { get; }

	// Methods

	private static DateTime get_UtcNow()
	{
		long lVar1;

		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar1 = func_0x025b4c40();
		return (System_DateTime_o)(lVar1 + 0x701ce1722770000U | 0x4000000000000000);
	}

	private static void Forget()
	{
		Wardraft_Network_ConnectReady_c *pWVar1;
		ulonglong uVar2;
		Wardraft_Network_ConnectReady_StaticFields *pWVar3;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Network_ConnectReady_TypeInfo;
		pWVar3 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
		pWVar3.seen = 0;
		pWVar3.tries = 0;
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo);
			pWVar3 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
			pWVar1 = Wardraft_Network_ConnectReady_TypeInfo;
		}
		uVar2 = (System_DateTime.MinValue)._dateData;
		(pWVar3.awayAt)._dateData = uVar2;
		(pWVar1.static_fields.lastFrame)._dateData = uVar2;
		(pWVar1.static_fields.lastOnline)._dateData = uVar2;
		(pWVar1.static_fields.endedAt)._dateData = uVar2;
		(pWVar1.static_fields.acceptedAt)._dateData = uVar2;
		(pWVar1.static_fields.startedAt)._dateData = uVar2;
		pWVar3 = pWVar1.static_fields;
		pWVar3.woke = false;
		pWVar3.running = false;
		pWVar3.accepted = false;
		pWVar3.refused = false;
		pWVar3.slept = false;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		MethodInfo *pMVar1;
		Wardraft_Network_ConnectReady_c *method_00;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar2;
		undefined8 uVar3;
		long lVar4;
		long lVar5;
		longlong *plVar6;
		long lVar7;
		System_RuntimeTypeHandle_o handle;

		method_00 = Wardraft_Network_ConnectReady_TypeInfo;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Network_ConnectReady.Forget(method_00);
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[ConnectReady]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<ConnectReady>__;
		plVar6 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<ConnectReady>__ + 0x38);
		if (plVar6 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar6 = *(longlong **)(pMVar1 + 0x38);
			if (plVar6 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar6 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar6;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = System_Type.GetTypeFromHandle(handle);
		uVar3 = FUN_054637c4(target,pSVar2,0);
		lVar5 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
			lVar5 = func_0x025e34b4(lVar5);
		}
		lVar5 = func_0x02600b70(uVar3,lVar5);
		lVar7 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
			lVar7 = func_0x025e34b4(lVar7);
		}
		if ((lVar5 != 0) && (lVar4 = func_0x02600b70(lVar5,lVar7), lVar4 == 0)) {
			ThrowInvalidCastException(lVar5,lVar7);
		}
		return;
	}

	private static void ClearAnswer()
	{
		System_Reflection_PropertyInfo_o *this;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Network_ConnectReady.Passed;
		if (this != null) {
			System_Reflection_PropertyInfo.SetValue(this,0x0,null);
		}
		return;
	}

	private static Nullable<bool> get_Answer()
	{
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return WardraftHub._IntegrityPassed_k__BackingField;
	}

	private static bool get_Online()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		Fusion_NetworkRunner_o *x;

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

	private static double Since(DateTime t)
	{
		bool bVar1;
		Wardraft_Network_ConnectReady_c *method_00;
		System_DateTime_o d1;
		MethodInfo *extraout_x1;
		double dVar2;
		double dVar3;
		System_TimeSpan_o SStack_28;

		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo,method);
		}
		bVar1 = System_DateTime.op_Equality(t,(System_DateTime_o) (System_DateTime.MinValue)._dateData);
		if (bVar1) {
			dVar3 = 1.79769313486232e+308;
		}
		else {
			method_00 = Wardraft_Network_ConnectReady_TypeInfo;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			d1 = Wardraft_Network_ConnectReady.get_UtcNow(method_00);
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_DateTime_TypeInfo);
			}
			SStack_28 = System_DateTime.op_Subtraction(d1,t);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar2 = System_TimeSpan.get_TotalSeconds(&SStack_28);
			dVar3 = 1.79769313486232e+308;
			if (-5.0 <= dVar2) {
				dVar3 = dVar2;
			}
		}
		return dVar3;
	}

	private static bool get_RefusedSince()
	{
		bool bVar1;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Network_ConnectReady_StaticFields *pWVar2;
		double dVar3;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		pWVar2 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
		if (pWVar2.refused == false) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
				in_x1 = extraout_x1_01;
			}
			dVar3 = Wardraft_Network_ConnectReady.Since((System_DateTime_o)(pWVar2.startedAt)._dateData,in_x1);
			bVar1 = 30.0 <= dVar3;
		}
		return bVar1;
	}

	private static bool get_Fresh()
	{
		bool bVar1;
		Wardraft_Network_ConnectReady_c *method_00;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		double dVar2;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		dVar2 = Wardraft_Network_ConnectReady.Since((System_DateTime_o) (Wardraft_Network_ConnectReady.acceptedAt)._dateData, in_x1);
		if (dVar2 <= 120.0) {
			method_00 = Wardraft_Network_ConnectReady_TypeInfo;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Network_ConnectReady.get_RefusedSince(method_00);
			bVar1 = !bVar1;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static bool get_InPlay()
	{
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Network_ConnectReady_StaticFields *pWVar1;
		double dVar2;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		dVar2 = Wardraft_Network_ConnectReady.Since((System_DateTime_o) (Wardraft_Network_ConnectReady.lastOnline)._dateData, in_x1);
		if (dVar2 <= 180.0) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
			if (pWVar1.slept == false) {
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar1 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
				}
				if (pWVar1.refused == false) {
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar1 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
					}
					return pWVar1.tries == 0;
				}
			}
		}
		return false;
	}

	private static bool get_GaveUp()
	{
		bool bVar1;
		Wardraft_Network_ConnectReady_c *method_00;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Network_ConnectReady_StaticFields *pWVar2;
		double dVar3;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		pWVar2 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
		if (2 < pWVar2.tries) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
				in_x1 = extraout_x1_01;
			}
			dVar3 = Wardraft_Network_ConnectReady.Since((System_DateTime_o)(pWVar2.endedAt)._dateData,in_x1);
			if (dVar3 < 300.0) {
				method_00 = Wardraft_Network_ConnectReady_TypeInfo;
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar1 = Wardraft_Network_ConnectReady.get_RefusedSince(method_00);
				return !bVar1;
			}
		}
		return false;
	}

	private static bool get_MayConnect()
	{
		bool bVar1;
		Wardraft_Network_ConnectReady_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		Wardraft_Network_ConnectReady_StaticFields *pWVar3;
		double dVar4;

		pWVar2 = Wardraft_Network_ConnectReady_TypeInfo;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Network_ConnectReady.get_Fresh(pWVar2);
		if (bVar1) {
			return true;
		}
		pWVar2 = Wardraft_Network_ConnectReady_TypeInfo;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Network_ConnectReady.get_InPlay(pWVar2);
		if (bVar1) {
			return true;
		}
		method_00 = extraout_x1_02;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_03;
		}
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		pWVar3 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
		if (2 < pWVar3.tries) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
				method_00 = extraout_x1_01;
			}
			dVar4 = Wardraft_Network_ConnectReady.Since((System_DateTime_o)(pWVar3.endedAt)._dateData,method_00);
			if (dVar4 < 300.0) {
				pWVar2 = Wardraft_Network_ConnectReady_TypeInfo;
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				bVar1 = Wardraft_Network_ConnectReady.get_RefusedSince(pWVar2);
				return !bVar1;
			}
		}
		return false;
	}

	private static void Look()
	{
		int iVar1;
		bool bVar2;
		System_Nullable_bool__o SVar3;
		Wardraft_Network_ConnectReady_c *pWVar4;
		System_DateTime_o SVar5;
		int iVar6;
		Wardraft_Network_ConnectReady_StaticFields *pWVar7;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo);
		}
		iVar6 = Wardraft_Hub_WardraftHubLink._ChecksStarted_k__BackingField;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
		if (iVar6 != pWVar7.seen) {
			pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
				pWVar7 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
			}
			pWVar7.seen = iVar6;
			SVar5 = Wardraft_Network_ConnectReady.get_UtcNow(pWVar4);
			pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
			(Wardraft_Network_ConnectReady.startedAt)._dateData = SVar5._dateData;
			pWVar7 = pWVar4.static_fields;
			pWVar7.running = true;
			pWVar7.accepted = false;
			pWVar7.refused = false;
			pWVar7.woke = false;
			Wardraft_Network_ConnectReady.ClearAnswer(SVar5._dateData);
		}
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
		if (pWVar7.accepted == false) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar7 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
			}
			SVar5._dateData = (pWVar7.startedAt)._dateData;
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_DateTime.op_Inequality(SVar5,(System_DateTime_o) (System_DateTime.MinValue)._dateData);
			if (bVar2) {
				pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					pWVar4 = func_0x02600b6c();
				}
				SVar3 = Wardraft_Network_ConnectReady.get_Answer(pWVar4);
				if ((((ushort)SVar3 & 0xff00) != 0) && (((ushort)SVar3 & 0xff) != 0)) {
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
					Wardraft_Network_ConnectReady.accepted = true;
					SVar5 = Wardraft_Network_ConnectReady.get_UtcNow(pWVar4);
					pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
					(Wardraft_Network_ConnectReady.acceptedAt)._dateData = SVar5._dateData;
					pWVar7 = pWVar4.static_fields;
					pWVar7.tries = 0;
					pWVar7.slept = false;
				}
			}
		}
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Network_ConnectReady.running != false) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Hub_WardraftHubLink.get_IntegrityPending();
			if (!bVar2) {
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
				Wardraft_Network_ConnectReady.running = false;
				SVar5 = Wardraft_Network_ConnectReady.get_UtcNow(pWVar4);
				pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
				(Wardraft_Network_ConnectReady.endedAt)._dateData = SVar5._dateData;
				pWVar7 = pWVar4.static_fields;
				if (pWVar7.accepted == false) {
					if ((pWVar4._2).cctor_finished == 0) {
						SVar5._dateData = func_0x02600b6c(pWVar4);
						pWVar7 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
					}
					iVar1 = pWVar7.tries;
					SVar3 = Wardraft_Network_ConnectReady.get_Answer(SVar5._dateData);
					iVar6 = 1;
					if (((ushort)SVar3 & 0xff00) == 0 && ((ushort)SVar3 & 0xff) != 0) {
						iVar6 = 2;
					}
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_ConnectReady.tries = iVar6 + iVar1;
				}
			}
		}
		return;
	}

	private static bool Begin()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_ConnectReady_c *method_00;
		Wardraft_Network_ConnectReady_StaticFields *pWVar3;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_Application.get_internetReachability();
		bVar1 = false;
		if (iVar2 != 0) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
			if (2 < pWVar3.tries) {
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
				}
				pWVar3.tries = 0;
			}
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Hub_WardraftHubLink._ChecksStarted_k__BackingField;
			Wardraft_Hub_WardraftHubLink.ConnectionDropped();
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Hub_WardraftHubLink._ChecksStarted_k__BackingField == iVar2) {
				bVar1 = false;
			}
			else {
				method_00 = Wardraft_Network_ConnectReady_TypeInfo;
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				Wardraft_Network_ConnectReady.Look(method_00);
				bVar1 = true;
			}
		}
		return bVar1;
	}

	public static bool Hold()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_ConnectReady_c *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		Wardraft_Network_ConnectReady_StaticFields *pWVar4;
		double dVar5;
		float fVar6;

		pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		Wardraft_Network_ConnectReady.Look(pWVar3);
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Hub_WardraftHubLink.get_IntegrityPending();
		if (bVar1) {
			return true;
		}
		pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Network_ConnectReady.get_MayConnect(pWVar3);
		if (!bVar1) {
			method_00 = extraout_x1;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			pWVar4 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
			iVar2 = pWVar4.tries;
			if (0 < iVar2) {
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
					iVar2 = pWVar4.tries;
					method_00 = extraout_x1_01;
				}
				if (iVar2 < 3) {
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
						method_00 = extraout_x1_02;
					}
					dVar5 = Wardraft_Network_ConnectReady.Since((System_DateTime_o)(pWVar4.endedAt)._dateData,method_00);
					fVar6 = (float)Wardraft_Network_ConnectReady.tries;
					if (dVar5 < (double)(fVar6 + fVar6)) {
						return true;
					}
				}
			}
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_internetReachability();
			bVar1 = false;
			if (iVar2 != 0) {
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
				if (2 < pWVar4.tries) {
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
					}
					pWVar4.tries = 0;
				}
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Hub_WardraftHubLink._ChecksStarted_k__BackingField;
				Wardraft_Hub_WardraftHubLink.ConnectionDropped();
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Hub_WardraftHubLink._ChecksStarted_k__BackingField == iVar2) {
					bVar1 = false;
				}
				else {
					pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						pWVar3 = func_0x02600b6c();
					}
					Wardraft_Network_ConnectReady.Look(pWVar3);
					bVar1 = true;
				}
			}
			return bVar1;
		}
		return false;
	}

	[AsyncStateMachine(typeof(ConnectReady.<WaitAsync>d__45))]
	public static Task WaitAsync()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *this;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		Wardraft_Network_ConnectReady__WaitAsync_d__45_o WStack_60;

		WStack_60._until_5__3 = 0.0;
		WStack_60.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		WStack_60._53_3_ = 0;
		WStack_60.__t__builder.m_builder.m_task = 0x0;
		WStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_60.__u__1.m_task = 0x0;
		WStack_60._from_5__2 = 0.0;
		WStack_60._36_4_ = 0;
		WStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_60.__1__state = 0;
		WStack_60._4_4_ = 0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
		this = ((ulong)&WStack_60 | 8);
		WStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_78.m_builder.m_coreState.m_defaultContextAction;
		WStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_78.m_builder.m_coreState.m_stateMachine;
		WStack_60.__t__builder.m_builder.m_task = SStack_78.m_builder.m_task;
		func_0x026009b8(this,0);
		WStack_60.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<ConnectReady_<WaitAsync>d__45>(this,&WStack_60,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<ConnectReady_<WaitAsync>d__45>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(this);
		return pSVar1;
	}

	public static void Refused()
	{
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Network_ConnectReady.refused = true;
		return;
	}

	private void Update()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_ConnectReady_c *pWVar3;
		MethodInfo *method_00;
		System_DateTime_o d1;
		MethodInfo *extraout_x1;
		Wardraft_Network_ConnectReady_StaticFields *pWVar4;
		System_DateTime_o SVar5;
		double dVar6;
		System_TimeSpan_o SStack_28;

		SStack_28._ticks = 0;
		pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			pWVar3 =  func_0x02600b6c(Wardraft_Network_ConnectReady_TypeInfo,method);
		}
		Wardraft_Network_ConnectReady.Look(pWVar3);
		d1 = Wardraft_Network_ConnectReady.get_UtcNow(method_00);
		SVar5._dateData = (Wardraft_Network_ConnectReady.lastFrame)._dateData;
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo);
		}
		bVar1 = System_DateTime.op_Inequality(SVar5,(System_DateTime_o) (System_DateTime.MinValue)._dateData);
		if (bVar1) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar5._dateData = (Wardraft_Network_ConnectReady.lastFrame)._dateData;
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_DateTime_TypeInfo);
			}
			SStack_28 = System_DateTime.op_Subtraction(d1,SVar5);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar6 = System_TimeSpan.get_TotalSeconds(&SStack_28);
			if (60.0 <= dVar6) {
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Network_ConnectReady_TypeInfo.static_fields;
				pWVar4.slept = true;
				pWVar4.woke = true;
			}
		}
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
		(Wardraft_Network_ConnectReady.lastFrame)._dateData = d1._dateData;
		bVar1 = Wardraft_Network_ConnectReady.get_Online(pWVar3);
		pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
		if (bVar1) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_ConnectReady_TypeInfo);
			}
			pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
			(Wardraft_Network_ConnectReady.lastOnline)._dateData = d1._dateData;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar3);
			pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
		}
		if (pWVar3.static_fields.woke != false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_internetReachability();
			if (iVar2 != 0) {
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_ConnectReady.woke = false;
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Hub_WardraftHubLink.get_IntegrityPending();
				if (!bVar1) {
					pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						pWVar3 = func_0x02600b6c();
					}
					bVar1 = Wardraft_Network_ConnectReady.get_Fresh(pWVar3);
					if (!bVar1) {
						pWVar3 = Wardraft_Network_ConnectReady_TypeInfo;
						if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
							pWVar3 = func_0x02600b6c();
						}
						Wardraft_Network_ConnectReady.Begin(pWVar3);
					}
				}
			}
		}
		return;
	}

	private void OnApplicationPause(bool paused)
	{
		bool bVar1;
		Wardraft_Network_ConnectReady_c *method_00;
		System_DateTime_o d2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		System_DateTime_o SVar2;
		double dVar3;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SVar2._dateData = (Wardraft_Network_ConnectReady.awayAt)._dateData;
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo);
		}
		d2._dateData = (System_DateTime.MinValue)._dateData;
		if (paused) {
			bVar1 = System_DateTime.op_Equality(SVar2,d2);
			if (!bVar1) {
				return;
			}
			method_00 = Wardraft_Network_ConnectReady_TypeInfo;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			SVar2 = Wardraft_Network_ConnectReady.get_UtcNow(method_00);
		}
		else {
			bVar1 = System_DateTime.op_Inequality(SVar2,d2);
			if (bVar1) {
				method_01 = extraout_x1;
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_00;
				}
				dVar3 = Wardraft_Network_ConnectReady.Since((System_DateTime_o) (Wardraft_Network_ConnectReady.awayAt)._dateData, method_01);
				if (60.0 <= dVar3) {
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_ConnectReady.woke = true;
				}
			}
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar2._dateData = (System_DateTime.MinValue)._dateData;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_ConnectReady_TypeInfo);
			}
		}
		(Wardraft_Network_ConnectReady.awayAt)._dateData = SVar2._dateData;
		return;
	}

	private void OnApplicationFocus(bool focus)
	{
		bool bVar1;
		Wardraft_Network_ConnectReady_c *method_00;
		System_DateTime_o d2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		System_DateTime_o SVar2;
		double dVar3;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SVar2._dateData = (Wardraft_Network_ConnectReady.awayAt)._dateData;
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo);
		}
		d2._dateData = (System_DateTime.MinValue)._dateData;
		if ((~focus & 1U) == 0) {
			bVar1 = System_DateTime.op_Inequality(SVar2,d2);
			if (bVar1) {
				method_01 = extraout_x1;
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_00;
				}
				dVar3 = Wardraft_Network_ConnectReady.Since((System_DateTime_o) (Wardraft_Network_ConnectReady.awayAt)._dateData, method_01);
				if (60.0 <= dVar3) {
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_ConnectReady.woke = true;
				}
			}
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar2._dateData = (System_DateTime.MinValue)._dateData;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_ConnectReady_TypeInfo);
			}
		}
		else {
			bVar1 = System_DateTime.op_Equality(SVar2,d2);
			if (!bVar1) {
				return;
			}
			method_00 = Wardraft_Network_ConnectReady_TypeInfo;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			SVar2 = Wardraft_Network_ConnectReady.get_UtcNow(method_00);
		}
		(Wardraft_Network_ConnectReady.awayAt)._dateData = SVar2._dateData;
		return;
	}

	private static void Away(bool away)
	{
		bool bVar1;
		Wardraft_Network_ConnectReady_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_DateTime_o d2;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		System_DateTime_o SVar2;
		double dVar3;

		if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_ConnectReady_TypeInfo,method);
			method = extraout_x1_00;
		}
		SVar2._dateData = (Wardraft_Network_ConnectReady.awayAt)._dateData;
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo,method);
		}
		d2._dateData = (System_DateTime.MinValue)._dateData;
		if (away) {
			bVar1 = System_DateTime.op_Equality(SVar2,d2);
			if (!bVar1) {
				return;
			}
			method_00 = Wardraft_Network_ConnectReady_TypeInfo;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			SVar2 = Wardraft_Network_ConnectReady.get_UtcNow(method_00);
		}
		else {
			bVar1 = System_DateTime.op_Inequality(SVar2,d2);
			if (bVar1) {
				method_01 = extraout_x1_01;
				if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_02;
				}
				dVar3 = Wardraft_Network_ConnectReady.Since((System_DateTime_o) (Wardraft_Network_ConnectReady.awayAt)._dateData, method_01);
				if (60.0 <= dVar3) {
					if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_ConnectReady.woke = true;
				}
			}
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar2._dateData = (System_DateTime.MinValue)._dateData;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_ConnectReady_TypeInfo);
			}
		}
		(Wardraft_Network_ConnectReady.awayAt)._dateData = SVar2._dateData;
		return;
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
		Il2CppType *handle;
		Wardraft_Network_ConnectReady_c *pWVar4;
		System_DateTime_c *pSVar5;
		System_Type_o *this;
		System_Reflection_PropertyInfo_o *pSVar6;
		System_Reflection_PropertyInfo_o **ppSVar7;

		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = System_DateTime_TypeInfo;
		pWVar4 = Wardraft_Network_ConnectReady_TypeInfo;
		(Wardraft_Network_ConnectReady.startedAt)._dateData = (System_DateTime.MinValue)._dateData;
		(pWVar4.static_fields.acceptedAt)._dateData = (pSVar5.static_fields.MinValue)._dateData;
		(pWVar4.static_fields.endedAt)._dateData = (pSVar5.static_fields.MinValue)._dateData;
		(pWVar4.static_fields.lastOnline)._dateData = (pSVar5.static_fields.MinValue)._dateData;
		(pWVar4.static_fields.lastFrame)._dateData = (pSVar5.static_fields.MinValue)._dateData;
		(pWVar4.static_fields.awayAt)._dateData = (pSVar5.static_fields.MinValue)._dateData;
		handle = WardraftHub_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (this != null) {
			pSVar6 = System_Type.GetProperty(this,"IntegrityPassed",0x18);
			ppSVar7 = &Wardraft_Network_ConnectReady.Passed;
			*ppSVar7 = pSVar6;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppSVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppSVar7 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

