// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public sealed class BackgroundKeepAlive : MonoBehaviour // TypeDefIndex: 395
{
	// Fields
	public const int KeepAliveMs = 660000;
	[CompilerGenerated]
	private static BackgroundKeepAlive <Instance>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Handlers>k__BackingField; // 0x8
	[CompilerGenerated]
	private static float <LastPauseSeconds>k__BackingField; // 0xC
	private float nextScan; // 0x20
	private float pausedAt; // 0x24

	// Properties
	public static BackgroundKeepAlive Instance { get; set; }
	public static int Handlers { get; set; }
	public static float LastPauseSeconds { get; set; }

	// Methods

	[CompilerGenerated]
	public static BackgroundKeepAlive get_Instance()
	{
		return Wardraft_Network_BackgroundKeepAlive._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(BackgroundKeepAlive value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_BackgroundKeepAlive_StaticFields *pWVar4;

		Wardraft_Network_BackgroundKeepAlive._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Network_BackgroundKeepAlive_TypeInfo.static_fields;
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
	public static int get_Handlers()
	{
		return Wardraft_Network_BackgroundKeepAlive._Handlers_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Handlers(int value)
	{
		Wardraft_Network_BackgroundKeepAlive._Handlers_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static float get_LastPauseSeconds()
	{
		return Wardraft_Network_BackgroundKeepAlive. _LastPauseSeconds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastPauseSeconds(float value)
	{
		Wardraft_Network_BackgroundKeepAlive._LastPauseSeconds_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Network_BackgroundKeepAlive_StaticFields *pWVar4;
		Wardraft_Network_BackgroundKeepAlive_o *pWVar5;

		pWVar5 = Wardraft_Network_BackgroundKeepAlive._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[BackgroundKeepAlive]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<BackgroundKeepAlive>__);
			Wardraft_Network_BackgroundKeepAlive._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_Network_BackgroundKeepAlive_TypeInfo.static_fields;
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
		uint uVar2;
		Il2CppType *handle;
		bool bVar3;
		System_Object_array *pSVar4;
		System_Type_o *left;
		System_Type_o *right;
		ulong uVar5;
		int iVar6;
		Photon_Realtime_ConnectionHandler_o *__this_00;
		ulong uVar7;
		float fVar8;

		fVar8 = UnityEngine_Time.get_unscaledTime();
		if (fVar8 < this.nextScan) {
			return;
		}
		fVar8 = UnityEngine_Time.get_unscaledTime();
		this.nextScan = fVar8 + 10.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<ConnectionHandler>__);
		if (pSVar4 != null) {
			if ((int)pSVar4.Length < 1) {
				iVar6 = 0;
			}
			else {
				iVar6 = 0;
				uVar7 = 0;
				uVar5 = pSVar4.Length & 0xffffffff;
				do {
					__this_00 = pSVar4[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar3) {
						if (__this_00 == null) goto LAB_0273ebfc;
						left = System_Object.GetType(__this_00);
						handle = Photon_Realtime_ConnectionHandler_var;
						if ((System_Type_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(System_Type_TypeInfo);
						}
						right = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
						bVar3 = System_Type.op_Equality(left,right);
						if ((bVar3) && (((__this_00._Client_k__BackingField == 0x0 || (iVar1 = __this_00._Client_k__BackingField.state, iVar1 == 0xe)) || (iVar1 == 0))))
						{
							Photon_Realtime_ConnectionHandler.StopFallbackSendAckThread(__this_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(__this_00);
						}
						else {
							if (__this_00.KeepAliveInBackground != 660000) {
								__this_00.KeepAliveInBackground = 660000;
							}
							iVar6 = iVar6 + 1;
							if (((__this_00._FallbackThreadRunning_k__BackingField == false) && (__this_00._Client_k__BackingField != null)) && (bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(__this_00._Client_k__BackingField), bVar3)) {
								Photon_Realtime_ConnectionHandler.StartFallbackSendAckThread(__this_00);
							}
						}
					}
					uVar2 = (uint)pSVar4.Length;
					uVar5 = (ulong)uVar2;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar2);
			}
			Wardraft_Network_BackgroundKeepAlive._Handlers_k__BackingField = iVar6;
			return;
		}
		LAB_0273ebfc:
		ThrowNullReferenceException();
	}

	public static int Apply()
	{
		int iVar1;
		uint uVar2;
		Il2CppType *handle;
		bool bVar3;
		System_Object_array *pSVar4;
		System_Type_o *left;
		System_Type_o *right;
		ulong uVar5;
		int iVar6;
		Photon_Realtime_ConnectionHandler_o *this;
		ulong uVar7;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<ConnectionHandler>__);
		if (pSVar4 == null) {
		LAB_0273ebfc:
			ThrowNullReferenceException();
		}
		if ((int)pSVar4.Length < 1) {
			iVar6 = 0;
		}
		else {
			iVar6 = 0;
			uVar7 = 0;
			uVar5 = pSVar4.Length & 0xffffffff;
			do {
				this = pSVar4[uVar7];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(this,null);
				if (!bVar3) {
					if (this == null) goto LAB_0273ebfc;
					left = System_Object.GetType(this);
					handle = Photon_Realtime_ConnectionHandler_var;
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(System_Type_TypeInfo);
					}
					right = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
					bVar3 = System_Type.op_Equality(left,right);
					if ((bVar3) && (((this._Client_k__BackingField == 0x0 || (iVar1 = this._Client_k__BackingField.state, iVar1 == 0xe)) || (iVar1 == 0)))) {
						Photon_Realtime_ConnectionHandler.StopFallbackSendAckThread(this);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(this);
					}
					else {
						if (this.KeepAliveInBackground != 660000) {
							this.KeepAliveInBackground = 660000;
						}
						iVar6 = iVar6 + 1;
						if (((this._FallbackThreadRunning_k__BackingField == false) && (this._Client_k__BackingField != null)) && (bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(this._Client_k__BackingField), bVar3)) {
							Photon_Realtime_ConnectionHandler.StartFallbackSendAckThread(this);
						}
					}
				}
				uVar2 = (uint)pSVar4.Length;
				uVar5 = (ulong)uVar2;
				uVar7 = uVar7 + 1;
			} while ((long)uVar7 < (long)(int)uVar2);
		}
		Wardraft_Network_BackgroundKeepAlive._Handlers_k__BackingField = iVar6;
		return iVar6;
	}

	private void OnApplicationPause(bool paused)
	{
		MethodInfo *method_00;
		Il2CppObject *pIVar1;
		Il2CppObject *arg1;
		System_String_o *message;
		float fVar2;
		float fStack_34;
		undefined4 uStack_28;
		int iStack_24;

		if (paused) {
			fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
			this.pausedAt = fVar2;
			iStack_24 = Wardraft_Network_BackgroundKeepAlive.Apply(method_00);
			pIVar1 = func_0x02600b74(int_TypeInfo,&iStack_24);
			uStack_28 = 0x41300000;
			arg1 = func_0x02600b74(float_TypeInfo,&uStack_28);
			message = System_String.Format("[KeepAlive] app paused: {0} Photon connections kept alive in the background for up to {1:F0} min.",pIVar1,arg1);
		}
		else {
			if (this.pausedAt < 0.0) {
				return;
			}
			fStack_34 = UnityEngine_Time.get_realtimeSinceStartup();
			fStack_34 = fStack_34 - this.pausedAt;
			Wardraft_Network_BackgroundKeepAlive._LastPauseSeconds_k__BackingField = fStack_34;
			this.pausedAt = -1.0;
			if (cRam0000000005e0950f == '\0') {
				func_0x02600a0c(&Wardraft_Network_BackgroundKeepAlive_TypeInfo);
				cRam0000000005e0950f = '\x01';
				fStack_34 = Wardraft_Network_BackgroundKeepAlive. _LastPauseSeconds_k__BackingField;
			}
			pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
			message = System_String.Format("[KeepAlive] app resumed after {0:F1} s.",pIVar1);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		return;
	}

	public static int FlushAll()
	{
		bool bVar1;
		uint uVar2;
		System_Object_array *pSVar3;
		ulong uVar4;
		int iVar5;
		UnityEngine_Object_o *x;
		long *plVar6;
		ulong uVar7;
		int iVar8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<ConnectionHandler>__);
		if (pSVar3 == null) {
		LAB_0273efd4:
			ThrowNullReferenceException();
		}
		if ((int)pSVar3.Length < 1) {
			iVar5 = 0;
		}
		else {
			iVar5 = 0;
			uVar7 = 0;
			uVar4 = pSVar3.Length & 0xffffffff;
			do {
				x = pSVar3[uVar7];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if (x == null) goto LAB_0273efd4;
					if ((x[1].monitor != null) && (bVar1 = Photon_Realtime_RealtimeClient.get_IsConnected(x[1].monitor), bVar1)) {
						plVar6 = *(long **)((long)x[1].monitor + 0x10);
						iVar8 = 3;
						do {
							uVar2 = (**(code **)(*plVar6 + 0x1f8))(plVar6,*(undefined8 *)(*plVar6 + 0x200));
							if (iVar8 == 0) break;
							iVar8 = iVar8 + -1;
						} while (((uVar2 ^ 1) & 1) == 0);
						iVar5 = iVar5 + 1;
					}
				}
				uVar2 = (uint)pSVar3.Length;
				uVar4 = (ulong)uVar2;
				uVar7 = uVar7 + 1;
			} while ((long)uVar7 < (long)(int)uVar2);
		}
		return iVar5;
	}

	public static void TestFreeze(float seconds)
	{
		int millisecondsTimeout;
		MethodInfo *pMVar1;
		Il2CppObject *arg0;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		double dVar2;
		double dVar3;
		float fStack_5c;
		double dStack_58;

		pMVar1 = 0x1;
		Wardraft_Network_BackgroundKeepAlive.Apply(pMVar1);
		pMVar1 = extraout_x1;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar1 = extraout_x1_00;
		}
		Wardraft_Network_FusionSession.TestPauseHooks(true,pMVar1);
		fStack_5c = seconds;
		arg0 = func_0x02600b74(float_TypeInfo,&fStack_5c);
		message = System_String.Format("[KeepAlive] TEST: main thread frozen for {0:F0} s ({1}).",arg0,"a paused app");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)(seconds * 1000.0);
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_58);
		if (0.0 <= seconds * 1000.0) {
			if (dVar2 != 0.5) {
				dStack_58 = (double)(long)(dVar3 + 0.5);
				goto LAB_0273f1f4;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_58 = (double)(long)(dVar3 + -0.5);
				goto LAB_0273f1f4;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_58 & 1U) != 0) {
			dStack_58 = dStack_58 + dVar2;
		}
		LAB_0273f1f4:
		millisecondsTimeout = -0x80000000;
		if (dStack_58 != INFINITY) {
			millisecondsTimeout = (int)dStack_58;
		}
		System_Threading_Thread.Sleep(millisecondsTimeout);
		Wardraft_Network_BackgroundKeepAlive._LastPauseSeconds_k__BackingField = seconds;
		UnityEngine_Debug.Log("[KeepAlive] TEST: main thread running again.");
		pMVar1 = extraout_x1_01;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar1 = extraout_x1_02;
		}
		Wardraft_Network_FusionSession.TestPauseHooks(false,pMVar1);
		return;
	}

	public static void TestFreeze(float seconds, bool pauseHooks)
	{
		int millisecondsTimeout;
		MethodInfo *pMVar1;
		Il2CppObject *arg0;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o **ppSVar2;
		double dVar3;
		double dVar4;
		float fStack_5c;
		double dStack_58;

		pMVar1 = (ulong)pauseHooks;
		Wardraft_Network_BackgroundKeepAlive.Apply(pMVar1);
		if (pauseHooks) {
			pMVar1 = extraout_x1;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar1 = extraout_x1_00;
			}
			Wardraft_Network_FusionSession.TestPauseHooks(true,pMVar1);
			ppSVar2 = &"a paused app";
		}
		else {
			ppSVar2 = &"a hung main thread, no pause callback";
		}
		fStack_5c = seconds;
		arg0 = func_0x02600b74(float_TypeInfo,&fStack_5c);
		message = System_String.Format("[KeepAlive] TEST: main thread frozen for {0:F0} s ({1}).",arg0,*ppSVar2);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar4 = (double)(seconds * 1000.0);
		dVar3 = (double)func_0x05699b50(dVar4,&dStack_58);
		if (0.0 <= seconds * 1000.0) {
			if (dVar3 != 0.5) {
				dStack_58 = (double)(long)(dVar4 + 0.5);
				goto LAB_0273f1f4;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_58 = (double)(long)(dVar4 + -0.5);
				goto LAB_0273f1f4;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_58 & 1U) != 0) {
			dStack_58 = dStack_58 + dVar3;
		}
		LAB_0273f1f4:
		millisecondsTimeout = -0x80000000;
		if (dStack_58 != INFINITY) {
			millisecondsTimeout = (int)dStack_58;
		}
		System_Threading_Thread.Sleep(millisecondsTimeout);
		Wardraft_Network_BackgroundKeepAlive._LastPauseSeconds_k__BackingField = seconds;
		UnityEngine_Debug.Log("[KeepAlive] TEST: main thread running again.");
		if (pauseHooks) {
			pMVar1 = extraout_x1_01;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar1 = extraout_x1_02;
			}
			Wardraft_Network_FusionSession.TestPauseHooks(false,pMVar1);
		}
		return;
	}

	public void .ctor()
	{
		this.pausedAt = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

