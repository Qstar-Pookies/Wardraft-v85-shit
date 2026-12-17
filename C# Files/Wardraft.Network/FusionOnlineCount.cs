// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public sealed class FusionOnlineCount : MonoBehaviour, IConnectionCallbacks // TypeDefIndex: 408
{
	// Fields
	public const float RefreshSeconds = 6;
	public const float IdleDisconnectSeconds = 1.5;
	private static FusionOnlineCount instance; // 0x0
	private RealtimeClient client; // 0x20
	private float connectedAt; // 0x28
	private float lastWanted; // 0x2C
	private float retryAt; // 0x30
	private bool statsSeen; // 0x34
	public static int Connects; // 0x8
	public static int Updates; // 0xC

	// Methods

	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Network_FusionOnlineCount_StaticFields *pWVar4;
		Wardraft_Network_FusionOnlineCount_o *pWVar5;

		pWVar5 = Wardraft_Network_FusionOnlineCount.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FusionOnlineCount]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FusionOnlineCount>__);
			Wardraft_Network_FusionOnlineCount.instance = pWVar5;
			pWVar4 = Wardraft_Network_FusionOnlineCount_TypeInfo.static_fields;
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
		bool bVar3;
		Photon_Realtime_RealtimeClient_o *pPVar4;
		Fusion_Photon_Realtime_PhotonAppSettings_o *pFVar5;
		Fusion_Photon_Realtime_FusionAppSettings_o *pFVar6;
		Wardraft_Network_ConnectReady_c *method_00;
		Photon_Realtime_AuthenticationValues_o *pPVar7;
		ulong uVar8;
		Photon_Client_PhotonPeer_o *pPVar9;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		System_Action_ClientState__ClientState__o *pSVar10;
		Photon_Realtime_RealtimeClient_o **ppPVar11;
		Wardraft_Network_FusionSession_o *__this_00;
		System_String_o *appId;
		Photon_Realtime_AuthenticationValues_o **ppPVar12;
		float fVar13;
		float fVar14;

		ppPVar11 = &this.client;
		if (*ppPVar11 != null) {
			Photon_Realtime_RealtimeClient.Service(*ppPVar11);
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar3) {
			if (__this_00 == null) goto LAB_02750b58;
			bVar3 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00,method_01);
		}
		else {
			bVar3 = false;
		}
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((bVar3 & Wardraft_CargoPlane_OnlineCount._Wanted_k__BackingField) != 0) {
			fVar13 = UnityEngine_Time.get_unscaledTime();
			this.lastWanted = fVar13;
		}
		if (bVar3 == false) {
			if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_OnlineCount.Target = -1;
			pPVar4 = *ppPVar11;
		LAB_0275095c:
			if ((pPVar4 == null) || (bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(pPVar4), !bVar3))
			{
				return;
			}
		}
		else {
			fVar13 = UnityEngine_Time.get_unscaledTime();
			pPVar4 = this.client;
			if (1.5 <= fVar13 - this.lastWanted) goto LAB_0275095c;
			method_02 = extraout_x1;
			if (pPVar4 == null) {
				pPVar4 =  func_0x02600c80(Photon_Realtime_RealtimeClient_TypeInfo);
				Photon_Realtime_RealtimeClient.ctor(pPVar4,0);
				if (pPVar4 == null) goto LAB_02750b58;
				pPVar4._ClientType_k__BackingField = 4;
				*ppPVar11 = pPVar4;
				func_0x026009b8(ppPVar11,pPVar4);
				if (*ppPVar11 == null) goto LAB_02750b58;
				Photon_Realtime_RealtimeClient.AddCallbackTarget(*ppPVar11,this);
				pPVar4 = this.client;
				method_02 = extraout_x1_00;
				if (pPVar4 == null) goto LAB_02750b58;
			}
			if (pPVar4.state != 0xf) {
				bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(pPVar4);
				if (bVar3) {
					return;
				}
				fVar13 = UnityEngine_Time.get_unscaledTime();
				if (fVar13 < this.retryAt) {
					return;
				}
				if (*ppPVar11 != null) {
					iVar1 = (*ppPVar11).state;
					if ((iVar1 != 0xe) && (iVar1 != 0)) {
						return;
					}
					pFVar5 = Fusion_Photon_Realtime_PhotonAppSettings.get_Global();
					if ((((pFVar5 == null) || (*(Fusion_Photon_Realtime_FusionAppSettings_o **)(pFVar5 + 0x20) == null)) || (pFVar6 = Fusion_Photon_Realtime_FusionAppSettings.GetCopy(*(Fusion_Photon_Realtime_FusionAppSettings_o **)(pFVar5 + 0x20)), __this_00 == null)) || (pFVar6 == null)) goto LAB_02750b58;
					pFVar6.AppIdFusion = __this_00.AppId;
					func_0x026009b8();
					pFVar6.FixedRegion = __this_00.Region;
					func_0x026009b8();
					pFVar6.AppVersion = "63";
					func_0x026009b8();
					this.statsSeen = false;
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = Wardraft_Backend_OnlineGate.get_Allowed();
					if (bVar3) {
						method_00 = Wardraft_Network_ConnectReady_TypeInfo;
						if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Network_ConnectReady.Hold(method_00);
						if (!bVar3) {
							pPVar4 = *ppPVar11;
							appId = __this_00.AppId;
							if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pPVar7 = Wardraft_Network_PhotonAuth.For(appId,"FUSION_AUTH online count");
							if (pPVar4 == null) goto LAB_02750b58;
							ppPVar12 = &pPVar4._AuthValues_k__BackingField;
							*ppPVar12 = pPVar7;
							func_0x026009b8(ppPVar12,pPVar7);
							pPVar4 = *ppPVar11;
							if (pPVar4 == null) goto LAB_02750b58;
							uVar8 = (*(pPVar4.klass.vtable)._10_ConnectUsingSettings.methodPtr) (pPVar4,pFVar6,(pPVar4.klass.vtable)._10_ConnectUsingSettings.method);
							Wardraft_Network_FusionOnlineCount.Connects = Wardraft_Network_FusionOnlineCount.Connects + 1;
							fVar14 = UnityEngine_Time.get_unscaledTime();
							fVar13 = 2.0;
							if ((uVar8 & 1) == 0) {
								fVar13 = 10.0;
							}
							fVar13 = fVar13 + fVar14;
							goto LAB_02750b40;
						}
					}
					fVar13 = UnityEngine_Time.get_unscaledTime();
					fVar13 = fVar13 + 10.0;
		LAB_02750b40:
					this.retryAt = fVar13;
					return;
				}
				goto LAB_02750b58;
			}
			Wardraft_Network_FusionOnlineCount.ReadStats(this,method_02);
			fVar13 = UnityEngine_Time.get_unscaledTime();
			if (fVar13 - this.connectedAt <= 6.0) {
				return;
			}
		}
		pPVar4 = *ppPVar11;
		if (pPVar4 != null) {
			FUN_04c3a930();
			uVar2 = pPVar4.state;
			if ((uVar2 < 0xf) && ((1 << (ulong)(uVar2 & 0x1f) & 0x6001U) != 0)) {
				return;
			}
			pSVar10 = pPVar4.StateChanged;
			pPVar4.state = 0xd;
			if (pSVar10 != null) {
				(*(code *)pSVar10.invoke_impl)(pSVar10.method_code,uVar2,0xd,pSVar10.method);
			}
			pPVar9 = pPVar4.RealtimePeer;
			pPVar4._DisconnectedCause_k__BackingField = 0xf;
			(*(pPVar9.klass.vtable)._8_Disconnect.methodPtr) (pPVar9,(pPVar9.klass.vtable)._8_Disconnect.method);
			return;
		}
		LAB_02750b58:
		ThrowNullReferenceException();
	}

	private void ReadStats()
	{
		int iVar1;
		Wardraft_CargoPlane_OnlineCount_c *pWVar2;
		Photon_Realtime_RealtimeClient_o *pPVar3;
		float fVar4;
		undefined1 auVar5 [16];

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		pPVar3 = this.client;
		if (pPVar3 == null) {
			ThrowNullReferenceException(auVar5._0_8_,auVar5._8_8_);
		}
		if ((pPVar3._PlayersOnMasterCount_k__BackingField < 1) && (pPVar3._PlayersInRoomsCount_k__BackingField < 1)) {
			return;
		}
		iVar1 = pPVar3._PlayersOnMasterCount_k__BackingField + pPVar3._PlayersInRoomsCount_k__BackingField + -1;
		if (iVar1 < 2) {
			iVar1 = 1;
		}
		if (this.statsSeen != false) {
			if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			if (iVar1 == Wardraft_CargoPlane_OnlineCount.Target) goto LAB_02750c1c;
		}
		pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		this.statsSeen = true;
		Wardraft_Network_FusionOnlineCount.Updates = Wardraft_Network_FusionOnlineCount.Updates + 1;
		LAB_02750c1c:
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		}
		pWVar2.static_fields.Target = iVar1;
		fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
		Wardraft_CargoPlane_OnlineCount.TargetAt = fVar4;
		return;
	}

	private void OnDestroy()
	{
		uint uVar1;
		bool bVar2;
		Photon_Realtime_RealtimeClient_o *pPVar3;
		Photon_Client_PhotonPeer_o *pPVar4;
		System_Action_ClientState__ClientState__o *pSVar5;

		if (this.client == null) {
			return;
		}
		Photon_Realtime_RealtimeClient.RemoveCallbackTarget(this.client,this);
		if (this.client != null) {
			bVar2 = Photon_Realtime_RealtimeClient.get_IsConnected(this.client);
			if (!bVar2) {
				return;
			}
			pPVar3 = this.client;
			if (pPVar3 != null) {
				FUN_04c3a930();
				uVar1 = pPVar3.state;
				if ((uVar1 < 0xf) && ((1 << (ulong)(uVar1 & 0x1f) & 0x6001U) != 0)) {
					return;
				}
				pSVar5 = pPVar3.StateChanged;
				pPVar3.state = 0xd;
				if (pSVar5 != null) {
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,uVar1,0xd,pSVar5.method);
				}
				pPVar4 = pPVar3.RealtimePeer;
				pPVar3._DisconnectedCause_k__BackingField = 0xf;
				(*(pPVar4.klass.vtable)._8_Disconnect.methodPtr) (pPVar4,(pPVar4.klass.vtable)._8_Disconnect.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void OnConnected()
	{
		return;
	}

	public void OnConnectedToMaster()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		this.connectedAt = fVar1;
		return;
	}

	public void OnDisconnected(DisconnectCause cause)
	{
		System_String_o *pSVar1;
		float fVar2;
		Photon_Realtime_DisconnectCause_c *pPStack_38;
		undefined8 uStack_30;
		int iStack_28;

		if ((cause != 0) && (cause != 0xf)) {
			fVar2 = UnityEngine_Time.get_unscaledTime();
			this.retryAt = fVar2 + 10.0;
			pPStack_38 = Photon_Realtime_DisconnectCause_TypeInfo;
			uStack_30 = 0xffffffffffffffff;
			iStack_28 = cause;
			pSVar1 = System_Enum.ToString(&pPStack_38);
			pSVar1 = System_String.Concat("[Online] count connection: ",pSVar1);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar1);
		}
		return;
	}

	public void OnRegionListReceived(RegionHandler regionHandler)
	{
		return;
	}

	public void OnCustomAuthenticationResponse(Dictionary<string, object> data)
	{
		return;
	}

	public void OnCustomAuthenticationFailed(string debugMessage)
	{
		return;
	}

	public void .ctor()
	{
		this.connectedAt = -100.0;
		this.lastWanted = -100.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

