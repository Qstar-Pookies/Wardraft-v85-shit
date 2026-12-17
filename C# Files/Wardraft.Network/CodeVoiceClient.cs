// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public sealed class CodeVoiceClient : VoiceConnection // TypeDefIndex: 396
{
	// Fields
	[CompilerGenerated]
	private static CodeVoiceClient <Instance>k__BackingField; // 0x0
	public static bool TestRefuse; // 0x8
	public static int Joins; // 0xC
	public static int Reconnects; // 0x10
	public static float LastJoinSeconds; // 0x14
	public static string LastError; // 0x18
	private string want; // 0xE0
	private string inRoomFor; // 0xE8
	private Recorder recorder; // 0xF0
	private float retryAt; // 0xF8
	private int failures; // 0xFC
	private bool connecting; // 0x100
	private static GameObject speakerTemplate; // 0x20
	private readonly Dictionary<Speaker, string> speakerUids; // 0x108
	public const bool CodeVoiceEnabled = True;
	private float joinAt; // 0x110
	private float switchAt; // 0x114
	private float masterAt; // 0x118
	private float nextOwnCheck; // 0x11C
	public static int Takes; // 0x28
	private static FieldInfo holderField; // 0x30

	// Properties
	public static CodeVoiceClient Instance { get; set; }
	public static bool Active { get; }
	public static bool Joined { get; }
	public IEnumerable<KeyValuePair<Speaker, string>> Speakers { get; }
	public static bool WantsCodeVoice { get; }

	// Methods

	[CompilerGenerated]
	public static CodeVoiceClient get_Instance()
	{
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(CodeVoiceClient value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_CodeVoiceClient_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_CodeVoiceClient_TypeInfo,method);
		}
		Wardraft_Network_CodeVoiceClient._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Network_CodeVoiceClient_TypeInfo.static_fields;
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

	public static bool get_Active()
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_Network_CodeVoiceClient_o *pWVar3;

		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
			bVar1 = 0 < pSVar2._stringLength;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static bool get_Joined()
	{
		bool bVar1;
		Photon_Voice_Realtime5Transport_o *pPVar2;
		System_String_o *pSVar3;
		Wardraft_Network_CodeVoiceClient_o *pWVar4;

		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (!bVar1) {
			return false;
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
		if ((pWVar4 != null) && (pSVar3 = pWVar4.want, pSVar3 != null)) {
			if (pSVar3._stringLength < 1) {
				return false;
			}
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
			if (pWVar4 != null) {
				if (pWVar4.client == null) {
					return false;
				}
				if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
				if ((pWVar4 != null) && (pPVar2 = pWVar4.client, pPVar2 != null)) {
					if (pPVar2.state != 9) {
						return false;
					}
					return pPVar2._CurrentRoom_k__BackingField != 0x0;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static string RoomOf(string code)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		bool bVar8;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		pSVar2 = UnityEngine_Application.get_version();
		pSVar4 = "_";
		pSVar3 = "WDCVOICE_";
		pSVar5 = pSVar2;
		pSVar6 = "_";
		pSVar7 = code;
		if ((((("WDCVOICE_" != null) && ("WDCVOICE_"._stringLength != 0)) && (pSVar5 = "WDCVOICE_", pSVar2 != null)) && ((pSVar2._stringLength != 0 && (pSVar6 = pSVar2, "_" != null)))) && (("_"._stringLength != 0 && ((pSVar7 = "_", code != 0x0 && (code._stringLength != 0)))))) {
			pSVar5 =  func_0x026167fc(pSVar2._stringLength + "WDCVOICE_"._stringLength + "_"._stringLength + code._stringLength);
			FUN_049b0c54(pSVar5,0,pSVar3);
			FUN_049b0c54(pSVar5,pSVar3._stringLength,pSVar2);
			FUN_049b0c54(pSVar5,pSVar2._stringLength + pSVar3._stringLength,pSVar4);
			FUN_049b0c54(pSVar5,pSVar2._stringLength + pSVar3._stringLength + pSVar4._stringLength,code);
			return pSVar5;
		}
		pSVar4 = pSVar6;
		pSVar3 = pSVar7;
		if ((((pSVar5 != null) && (pSVar5._stringLength != 0)) && (pSVar4 = pSVar5, pSVar6 != null)) && (((pSVar6._stringLength != 0 && (pSVar3 = pSVar6, pSVar7 != null)) && (pSVar7._stringLength != 0)))) {
			pSVar3 =  func_0x026167fc(pSVar6._stringLength + pSVar5._stringLength + pSVar7._stringLength);
			FUN_049b0c54(pSVar3,0,pSVar5);
			FUN_049b0c54(pSVar3,pSVar5._stringLength,pSVar6);
			FUN_049b0c54(pSVar3,pSVar6._stringLength + pSVar5._stringLength,pSVar7);
			return pSVar3;
		}
		if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
			bVar8 = true;
		}
		else {
			bVar8 = false;
		}
		if ((pSVar3 == null) || (pSVar3._stringLength == 0)) {
			pSVar3 = pSVar4;
			if (bVar8) {
				pSVar3 = string.Empty;
			}
		}
		else if (!bVar8) {
			iVar1 = pSVar4._stringLength;
			pSVar5 = func_0x026167fc(pSVar3._stringLength + iVar1);
			FUN_049b0c54(pSVar5,0,pSVar4);
			FUN_049b0c54(pSVar5,iVar1,pSVar3);
			pSVar3 = pSVar5;
		}
		return pSVar3;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		System_Object_array *pSVar4;
		ulong uVar5;
		Wardraft_Network_CodeVoiceClient_o *pWVar6;
		ulong uVar7;

		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar2) {
			return;
		}
		pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar3,"[CodeVoice]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(pUVar3);
		pWVar6 =  UnityEngine_GameObject.AddComponent<object>(pUVar3,  Method_UnityEngine_GameObject_AddComponent<CodeVoiceClient>__);
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_CodeVoiceClient_TypeInfo);
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Network_CodeVoiceClient._Instance_k__BackingField = pWVar6;
		func_0x026009b8(Wardraft_Network_CodeVoiceClient_TypeInfo.static_fields,pWVar6);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Application.get_isEditor();
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<VoiceLogger>__);
			if (0 < (int)pSVar4.Length) {
				uVar7 = 0;
				uVar5 = pSVar4.Length & 0xffffffff;
				do {
					pUVar3 = pSVar4[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
					if (bVar2) {
						if (1 < *(int *)&pUVar3[1].monitor) {
							*(undefined4 *)&pUVar3[1].monitor = 1;
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar5 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
		}
		return;
	}

	public IEnumerable<KeyValuePair<Speaker, string>> get_Speakers()
	{
		return  this.speakerUids;
	}

	private static string WantedCode()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar4;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *x_00;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		pSVar1 = "";
		if (pWVar4.PartyCode != null) {
			pSVar1 = pWVar4.PartyCode;
		}
		if (pSVar1 == null) goto LAB_0273fe28;
		pSVar3 = "";
		if (pSVar1._stringLength != 0) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			pSVar3 = "";
			if (pWVar4.ForceOffline == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				pSVar3 = "";
				if (pWVar4.NetFallbackOffline == false) {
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
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					pSVar3 = "";
					if (!bVar2) {
						if (x == null) goto LAB_0273fe28;
						bVar2 = System_String.IsNullOrEmpty(x.VoiceAppId);
						pSVar3 = "";
						if (!bVar2) {
							x_00 = x._Runner_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
							pSVar3 = pSVar1;
							if (bVar2) {
								if (x._Runner_k__BackingField == null) {
		LAB_0273fe28:
									ThrowNullReferenceException();
								}
								bVar2 = Fusion_NetworkRunner.get_IsRunning(x._Runner_k__BackingField);
								if (bVar2) {
									if (x._Runner_k__BackingField == null) goto LAB_0273fe28;
									bVar2 = Fusion_NetworkRunner.get_IsSinglePlayer(x._Runner_k__BackingField);
									pSVar3 = "";
									if (!bVar2) {
										pSVar3 = pSVar1;
									}
								}
							}
						}
					}
				}
			}
		}
		return pSVar3;
	}

	public static bool get_WantsCodeVoice()
	{
		Wardraft_Network_CodeVoiceClient_c *method_00;
		System_String_o *pSVar1;

		method_00 = Wardraft_Network_CodeVoiceClient_TypeInfo;
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar1 = Wardraft_Network_CodeVoiceClient.WantedCode(method_00);
		if (pSVar1 != null) {
			return 0 < pSVar1._stringLength;
		}
		ThrowNullReferenceException();
	}

	protected override void Update()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		System_String_o **ppSVar5;
		Wardraft_Network_CodeVoiceClient_c *method_00;
		System_String_o *pSVar6;
		Photon_Voice_Realtime5Transport_o *pPVar7;
		Photon_Realtime_EnterRoomArgs_o *__this_00;
		Photon_Realtime_AppSettings_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar8;
		MethodInfo *method_01;
		Wardraft_Network_FusionSession_o *pWVar9;
		float fVar10;

		Photon_Voice_Unity_VoiceConnection.Update(this);
		method_00 = Wardraft_Network_CodeVoiceClient_TypeInfo;
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar6 = Wardraft_Network_CodeVoiceClient.WantedCode(method_00);
		method_01 = 0x0;
		bVar3 = System_String.op_Inequality(pSVar6,this.want);
		pMVar8 = extraout_x1;
		if (bVar3) {
			Wardraft_Network_CodeVoiceClient.Switch(this,pSVar6,method_01);
			pMVar8 = extraout_x1_00;
		}
		if (this.want == null) {
		LAB_02740054:
			ThrowNullReferenceException();
		}
		if (this.want._stringLength == 0) {
			return;
		}
		Wardraft_Network_CodeVoiceClient.KeepRecorder(this,pMVar8);
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pPVar7 = this.client;
		if (pPVar7 == null) goto LAB_02740054;
		if (Wardraft_Network_CodeVoiceClient.TestRefuse == false) {
			bVar3 = Photon_Realtime_RealtimeClient.get_InRoom(pPVar7);
			if (!bVar3) {
				iVar4 = Photon_Voice_Unity_VoiceConnection.get_ClientState(this);
				fVar10 = UnityEngine_Time.get_unscaledTime();
				if (iVar4 == 0xf) {
					if (fVar10 < this.joinAt) {
						return;
					}
					__this_00 =  func_0x02600c80(Photon_Realtime_EnterRoomArgs_TypeInfo);
					Photon_Realtime_EnterRoomArgs.ctor(__this_00);
					pSVar6 = this.want;
					pMVar8 = extraout_x1_01;
					if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar8 = extraout_x1_02;
					}
					pSVar6 = Wardraft_Network_CodeVoiceClient.RoomOf(pSVar6,pMVar8);
					ppSVar5 = &__this_00.RoomName;
					*ppSVar5 = pSVar6;
				}
				else {
					if (fVar10 < this.retryAt) {
						return;
					}
					if ((iVar4 != 0xe) && (iVar4 != 0)) {
						return;
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar9 = Wardraft_Network_FusionSession._Main_k__BackingField;
					__this_01 =  func_0x02600c80(Photon_Realtime_AppSettings_TypeInfo);
					Photon_Realtime_AppSettings.ctor(__this_01);
					ppSVar5 = &__this_01.AppIdVoice;
					*ppSVar5 = pWVar9.VoiceAppId;
				}
				goto code_r0x026009b8;
			}
			bVar3 = System_String.op_Inequality(this.inRoomFor,this.want);
			if (!bVar3) {
				return;
			}
			pPVar7 = this.client;
			if (pPVar7 == null) goto LAB_02740054;
			(*(pPVar7.klass.vtable)._19_OpLeaveRoom.methodPtr) (pPVar7,0,(pPVar7.klass.vtable)._19_OpLeaveRoom.method);
			this.inRoomFor = "";
		}
		else {
			bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(pPVar7);
			if (bVar3) {
				if (this.client == null) goto LAB_02740054;
				Photon_Realtime_RealtimeClient.Disconnect(this.client);
			}
			this.inRoomFor = "";
		}
		ppSVar5 = &this.inRoomFor;
		code_r0x026009b8:
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Switch(string w)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this.want;
		*ppSVar4 = w;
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

	private void ConnectNow()
	{
		int iVar1;
		Wardraft_Network_CodeVoiceClient_o *pWVar2;
		Wardraft_Network_CodeVoiceClient_o *pWVar3;
		bool bVar4;
		Photon_Realtime_AppSettings_o *__this_00;
		Wardraft_Network_ConnectReady_c *method_00;
		Photon_Realtime_AuthenticationValues_o *pPVar5;
		ulong uVar6;
		undefined8 *puVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 uVar8;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		System_String_o **ppSVar9;
		long lVar10;
		int *piVar11;
		UnityEngine_ILogger_o *pUVar12;
		Photon_Voice_Realtime5Transport_o *pPVar13;
		Photon_Realtime_AuthenticationValues_o **ppPVar14;
		Wardraft_Network_FusionSession_o *pWVar15;
		System_String_o *pSVar16;
		float fVar17;
		float fVar18;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
		__this_00 = func_0x02600c80(Photon_Realtime_AppSettings_TypeInfo);
		Photon_Realtime_AppSettings.ctor(__this_00);
		if ((pWVar15 == null) || (__this_00 == null)) goto LAB_02740afc;
		__this_00.AppIdVoice = pWVar15.VoiceAppId;
		func_0x026009b8();
		__this_00.AppVersion = "63";
		func_0x026009b8();
		__this_00.FixedRegion = pWVar15.Region;
		func_0x026009b8(&__this_00.FixedRegion);
		__this_00.UseNameServer = true;
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Backend_OnlineGate.get_Allowed();
		if (bVar4) {
			method_00 = Wardraft_Network_ConnectReady_TypeInfo;
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar4 = Wardraft_Network_ConnectReady.Hold(method_00);
			if (!bVar4) {
				pPVar13 = this.client;
				pSVar16 = pWVar15.VoiceAppId;
				if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pPVar5 = Wardraft_Network_PhotonAuth.For(pSVar16,"VOICE_AUTH code voice");
				if (pPVar13 != null) {
					ppPVar14 = &pPVar13._AuthValues_k__BackingField;
					*ppPVar14 = pPVar5;
					func_0x026009b8(ppPVar14,pPVar5);
					uVar6 = (*(this.klass.vtable)._8_ConnectUsingSettings.methodPtr) (this,__this_00,(this.klass.vtable)._8_ConnectUsingSettings.method);
					fVar17 = UnityEngine_Time.get_unscaledTime();
					bVar4 = (uVar6 & 1) == 0;
					pWVar2 = 0x0;
					if (bVar4) {
						pWVar2 = this;
					}
					pWVar3 = this;
					fVar18 = 0.0;
					if (bVar4) {
						pWVar3 = 0x0;
						fVar18 = fVar17;
					}
					if ((uVar6 & 1) == 0) {
						iVar1 = this.failures + 1;
						this.failures = iVar1;
						if (pWVar2 != null) {
							fVar17 = (float)iVar1 * 1.5;
							if (30.0 < fVar17) {
								fVar17 = 30.0;
							}
							pWVar2.retryAt = fVar18 + fVar17;
							this.joinAt = 0.0;
							ppSVar9 = &"FAILED";
							goto LAB_02740a98;
						}
					}
					else if (pWVar3 != null) {
						pWVar3.retryAt = fVar17 + 8.0;
						this.joinAt = 0.0;
						if (0 < this.failures) {
							if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Network_CodeVoiceClient.Reconnects = Wardraft_Network_CodeVoiceClient.Reconnects + 1;
						}
						ppSVar9 = &"ok";
		LAB_02740a98:
						pSVar16 = System_String.Concat("[CodeVoice] connecting for '",this.want,"': ",*ppSVar9);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						uVar8 = 0;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							uVar8 = extraout_x1_03;
						}
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar12 = UnityEngine_Debug.s_Logger;
						lVar10 = *(long *)pUVar12;
						uVar6 = (ulong)*(ushort *)(lVar10 + 0x12e);
						if (uVar6 != 0) {
							piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
							do {
								if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
									puVar7 = (undefined8 *)(lVar10 + (long)(*piVar11 + 3) * 0x10 + 0x138);
									goto LAB_05438b74;
								}
								uVar6 = uVar6 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar6 != 0);
						}
						puVar7 = (undefined8 *)func_0x025e35b8(pUVar12,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
						(*(code *)*puVar7)(pUVar12,3,pSVar16,puVar7[1]);
						return;
					}
				}
		LAB_02740afc:
				ThrowNullReferenceException();
			}
		}
		fVar17 = UnityEngine_Time.get_unscaledTime();
		iVar1 = this.failures + 1;
		fVar18 = (float)iVar1 * 1.5;
		if (30.0 < fVar18) {
			fVar18 = 30.0;
		}
		this.failures = iVar1;
		this.retryAt = fVar17 + fVar18;
		return;
	}

	private float Backoff()
	{
		int iVar1;
		float fVar2;

		iVar1 = this.failures + 1;
		fVar2 = (float)iVar1 * 1.5;
		if (30.0 < fVar2) {
			fVar2 = 30.0;
		}
		this.failures = iVar1;
		return fVar2;
	}

	private void JoinRoomNow()
	{
		int iVar1;
		bool bVar2;
		Photon_Realtime_EnterRoomArgs_o *__this_00;
		Photon_Realtime_RoomOptions_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		System_String_o *pSVar3;
		float fVar4;
		float fVar5;

		__this_00 =  func_0x02600c80(Photon_Realtime_EnterRoomArgs_TypeInfo,method);
		Photon_Realtime_EnterRoomArgs.ctor(__this_00);
		pSVar3 = this.want;
		method_00 = extraout_x1_00;
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		pSVar3 = Wardraft_Network_CodeVoiceClient.RoomOf(pSVar3,method_00);
		if (__this_00 != null) {
			__this_00.RoomName = pSVar3;
			func_0x026009b8();
			__this_01 =  func_0x02600c80(Photon_Realtime_RoomOptions_TypeInfo);
			Photon_Realtime_RoomOptions.ctor(__this_01);
			if (__this_01 != null) {
				__this_01[0x10] = (Photon_Realtime_RoomOptions_o)0x0;
				*(undefined8 *)(__this_01 + 0x18) = 0;
				*(undefined4 *)(__this_01 + 0x14) = 0;
				__this_00.RoomOptions = __this_01;
				func_0x026009b8(&__this_00.RoomOptions,__this_01);
				if (this.client != null) {
					bVar2 = Photon_Realtime_RealtimeClient.OpJoinOrCreateRoom(this.client,__this_00);
					fVar4 = UnityEngine_Time.get_unscaledTime();
					fVar5 = 8.0;
					if (!bVar2) {
						iVar1 = this.failures + 1;
						fVar5 = (float)iVar1 * 1.5;
						if (30.0 < fVar5) {
							fVar5 = 30.0;
						}
						this.failures = iVar1;
					}
					this.retryAt = fVar4 + fVar5;
					this.joinAt = fVar4 + fVar5;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	protected override void OnVoiceStateChanged(ClientState fromState, ClientState toState)
	{
		bool bVar1;
		int iVar2;
		System_Object_array *args;
		long lVar3;
		Il2CppObject *pIVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Photon_Realtime_Room_o *pPVar6;
		System_String_o *pSVar7;
		Photon_Voice_Realtime5Transport_o *pPVar8;
		System_String_o **ppSVar9;
		System_String_o *a;
		System_String_o **ppSVar10;
		float fVar11;
		float fVar12;
		Photon_Realtime_DisconnectCause_c *pPStack_60;
		undefined8 uStack_58;
		int iStack_50;
		float fStack_44;

		Photon_Voice_Unity_VoiceConnection.OnVoiceStateChanged(this,fromState,toState);
		if (toState == 9) {
			if (this.client != null) {
				pPVar6 = this.client._CurrentRoom_k__BackingField;
				ppSVar10 = &"";
				if (pPVar6 != null) {
					ppSVar10 = &pPVar6.name;
				}
				a = *ppSVar10;
				pSVar7 = this.want;
				if (pSVar7 != null) {
					iVar2 = pSVar7._stringLength;
					ppSVar10 = &"";
					if (0 < iVar2) {
						method_00 = extraout_x1;
						if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_00;
						}
						pSVar7 = Wardraft_Network_CodeVoiceClient.RoomOf(pSVar7,method_00);
						bVar1 = System_String.op_Equality(a,pSVar7);
						ppSVar10 = &this.want;
						if (!bVar1) {
							ppSVar10 = &"";
						}
						if ((iVar2 < 1) || (this == null)) goto LAB_02741dd8;
					}
					ppSVar9 = &this.inRoomFor;
					*ppSVar9 = *ppSVar10;
					func_0x026009b8(ppSVar9);
					if (*ppSVar9 != null) {
						if ((*ppSVar9)._stringLength == 0) {
							pPVar8 = this.client;
							if (pPVar8 != null) {
								(*(pPVar8.klass.vtable)._19_OpLeaveRoom.methodPtr) (pPVar8,0,(pPVar8.klass.vtable)._19_OpLeaveRoom.method);
								return;
							}
						}
						else {
							this.failures = 0;
							if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Network_CodeVoiceClient.Joins = Wardraft_Network_CodeVoiceClient.Joins + 1;
							fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
							fVar11 = -1.0;
							if (0.0 <= this.switchAt) {
								fVar11 = fVar12 - this.switchAt;
							}
							if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Network_CodeVoiceClient.LastJoinSeconds = fVar11;
							args = func_0x02600adc(object___TypeInfo,4);
							if (args != null) {
								if ((a != null) && (lVar3 = func_0x02600b70(a,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02741de0;
								if ((int)args.Length == 0) goto LAB_02741ddc;
								args[0] = a;
								func_0x026009b8(args.m_Items,a);
								if ((this.client == null) || (pPVar6 = this.client._CurrentRoom_k__BackingField, pPVar6 == null)) goto LAB_02741dd8;
								iVar2 = Photon_Realtime_Room.get_PlayerCount(pPVar6);
								pPStack_60 = CONCAT44(pPStack_60._4_4_,iVar2);
								pIVar4 = func_0x02600b74(int_TypeInfo,&pPStack_60);
								if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_02741de0:
									uVar5 = func_0x02600cac();
									FUN_02600b5c(uVar5,0);
								}
								if (1 < (uint)args.Length) {
									args[1] = pIVar4;
									func_0x026009b8(args.m_Items + 1,pIVar4);
									fStack_44 = Wardraft_Network_CodeVoiceClient. LastJoinSeconds;
									pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_44);
									if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02741de0;
									if (2 < (uint)args.Length) {
										args[2] = pIVar4;
										func_0x026009b8(args.m_Items + 2,pIVar4);
										pSVar7 = "[CodeVoice] in the code's voice room '{0}' ({1} in it) {2:F2} s after the code switch (master after {3:F2} s)";
										fVar11 = -1.0;
										if (0.0 <= this.masterAt) {
											fVar11 = this.masterAt - this.switchAt;
										}
										pPStack_60 =  CONCAT44(pPStack_60._4_4_,fVar11);
										pIVar4 = func_0x02600b74(float_TypeInfo,&pPStack_60);
										if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02741de0;
										if (3 < (uint)args.Length) {
											args[3] = pIVar4;
											func_0x026009b8(args.m_Items + 3,pIVar4);
											pSVar7 = System_String.Format(pSVar7,args);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar7);
											if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Voice_VoiceRecovery.RequestRestart("code voice joined");
											return;
										}
									}
								}
		LAB_02741ddc:
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
			}
		}
		else {
			if (toState != 0xe) {
				if (toState != 0xf) {
					return;
				}
				if (0.0 <= this.masterAt) {
					return;
				}
				fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
				this.masterAt = fVar11;
				return;
			}
			pSVar7 = this.inRoomFor;
			if (pSVar7 != null) {
				if (0 < pSVar7._stringLength) {
					if (this.client == null) goto LAB_02741dd8;
					pPStack_60 =  CONCAT44(pPStack_60._4_4_,this.client._DisconnectedCause_k__BackingField);
					pIVar4 =  func_0x02600b74(Photon_Realtime_DisconnectCause_TypeInfo,&pPStack_60);
					pSVar7 = System_String.Format("[CodeVoice] disconnected ({0})",pIVar4);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar7);
				}
				this.inRoomFor = "";
				func_0x026009b8(&this.inRoomFor);
				if (this.want != null) {
					if (0 < this.want._stringLength) {
						fVar11 = UnityEngine_Time.get_unscaledTime();
						iVar2 = this.failures + 1;
						fVar12 = (float)iVar2 * 1.5;
						if (30.0 < fVar12) {
							fVar12 = 30.0;
						}
						this.failures = iVar2;
						this.retryAt = fVar11 + fVar12;
					}
					pPVar8 = this.client;
					if (pPVar8 != null) {
						if (pPVar8._DisconnectedCause_k__BackingField == 0xc) {
							if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Network_CodeVoiceClient.LastError = "MaxCcuReached";
							func_0x026009b8();
							pPVar8 = this.client;
							if (pPVar8 == null) goto LAB_02741dd8;
						}
						iStack_50 = pPVar8._DisconnectedCause_k__BackingField;
						pPStack_60 = Photon_Realtime_DisconnectCause_TypeInfo;
						uStack_58 = 0xffffffffffffffff;
						pSVar7 = System_Enum.ToString(&pPStack_60);
						if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Network_PhotonAuth_TypeInfo);
						}
						bVar1 = Wardraft_Network_PhotonAuth.IsAuthRefusal(pSVar7);
						if (bVar1) {
							if (this.client == null) goto LAB_02741dd8;
							pPStack_60 = Photon_Realtime_DisconnectCause_TypeInfo;
							iStack_50 = this.client._DisconnectedCause_k__BackingField;
							uStack_58 = 0xffffffffffffffff;
							pSVar7 = System_Enum.ToString(&pPStack_60);
							if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Network_PhotonAuth_TypeInfo);
							}
							Wardraft_Network_PhotonAuth.NoteRefusal("VOICE_AUTH code voice",pSVar7);
						}
						return;
					}
				}
			}
		}
		LAB_02741dd8:
		ThrowNullReferenceException();
	}

	protected override void OnOperationResponseReceived(OperationResponse r)
	{
		int iVar1;
		System_String_o **ppSVar2;
		System_String_o *pSVar3;
		float fVar4;
		float fVar5;

		Photon_Voice_Unity_VoiceConnection.OnOperationResponseReceived(this,r);
		if (r != null) {
			if ((r.ReturnCode != 0) && (r.OperationCode == 0xe2)) {
				pSVar3 = r.DebugMessage;
				if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_Network_CodeVoiceClient.LastError;
				*ppSVar2 = pSVar3;
				func_0x026009b8(ppSVar2,pSVar3);
				fVar4 = UnityEngine_Time.get_unscaledTime();
				iVar1 = this.failures + 1;
				fVar5 = (float)iVar1 * 1.5;
				if (30.0 < fVar5) {
					fVar5 = 30.0;
				}
				this.failures = iVar1;
				this.retryAt = fVar4 + fVar5;
				this.joinAt = fVar4 + fVar5;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void KeepRecorder()
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o *a;
		Wardraft_Network_CodeVoiceClient_o *__this_00;
		Wardraft_Network_FusionSession_c *method_00;
		undefined8 *puVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		undefined8 uVar4;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Photon_Voice_Unity_Recorder_o **ppPVar8;
		UnityEngine_ILogger_o *pUVar9;
		Photon_Voice_Unity_Recorder_o *pPVar10;
		Wardraft_Voice_VoiceTransmitGate_o *x;
		float fVar11;

		ppPVar8 = &this.recorder;
		pPVar10 = *ppPVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pPVar10,null);
		if (bVar1) {
			x = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x == null) goto LAB_02740624;
				pPVar10 = x.recorder;
			}
			else {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pPVar10 =  UnityEngine_Object.FindObjectOfType<object>(true, Method_UnityEngine_Object_FindObjectOfType<Recorder>__);
			}
			*ppPVar8 = pPVar10;
			func_0x026009b8(ppPVar8);
			pPVar10 = *ppPVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pPVar10,null);
			if (bVar1) {
				return;
			}
		}
		pSVar2 = Wardraft_Player_PlayerIdentity.get_Uid();
		pPVar10 = *ppPVar8;
		if (pPVar10 == null) goto LAB_02740624;
		a = pPVar10.userData;
		if ((a == null) || (a.klass != string_TypeInfo)) {
		LAB_027404e8:
			Photon_Voice_Unity_Recorder.set_UserData(pPVar10,pSVar2);
		}
		else {
			bVar1 = System_String.op_Inequality(a,pSVar2);
			if (bVar1) {
				pPVar10 = *ppPVar8;
				if (pPVar10 == null) goto LAB_02740624;
				goto LAB_027404e8;
			}
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		if (this.nextOwnCheck <= fVar11) {
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this.nextOwnCheck = fVar11 + 0.25;
			pPVar10 = this.recorder;
			method_01 = extraout_x1_00;
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_01;
			}
			__this_00 =  Wardraft_Network_CodeVoiceClient.HolderOf(pPVar10,method_01);
			if (__this_00 != this) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) {
		LAB_02740624:
						ThrowNullReferenceException();
					}
					Photon_Voice_Unity_VoiceConnection.RemoveRecorder(__this_00,*ppPVar8);
				}
				method_00 = Wardraft_Network_FusionSession_TypeInfo;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				Wardraft_Network_FusionSession.DetachSessionVoice(method_00);
				bVar1 = Photon_Voice_Unity_VoiceConnection.AddRecorder(this,this.recorder);
				if (bVar1) {
					if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_CodeVoiceClient.Takes = Wardraft_Network_CodeVoiceClient.Takes + 1;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar2 = "[CodeVoice] microphone -> the code's voice room";
					uVar4 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar4 = extraout_x1_03;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar9 = UnityEngine_Debug.s_Logger;
					lVar5 = *(long *)pUVar9;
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
					puVar3 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
					(*(code *)*puVar3)(pUVar9,3,pSVar2,puVar3[1]);
					return;
				}
			}
		}
		return;
	}

	private void ReleaseRecorder()
	{
		System_String_o *pSVar1;
		bool bVar2;
		Wardraft_Network_CodeVoiceClient_o *pWVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		undefined8 uVar5;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Photon_Voice_Unity_Recorder_o *pPVar9;
		UnityEngine_ILogger_o *pUVar10;

		pPVar9 = this.recorder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pPVar9,null);
		if (bVar2) {
			pPVar9 = this.recorder;
			method_00 = extraout_x1_00;
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			pWVar3 =  Wardraft_Network_CodeVoiceClient.HolderOf(pPVar9,method_00);
			if (pWVar3 == this) {
				Photon_Voice_Unity_VoiceConnection.RemoveRecorder(this,this.recorder);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "[CodeVoice] microphone released";
				uVar5 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar5 = extraout_x1_03;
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

	public static VoiceConnection HolderOf(Recorder rec)
	{
		byte bVar1;
		Il2CppType *handle;
		bool bVar2;
		Photon_Voice_Unity_VoiceConnection_o *pPVar3;
		System_Type_o *pSVar4;
		System_Reflection_FieldInfo_o *pSVar5;
		System_Reflection_FieldInfo_o **ppSVar6;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(rec,null);
		pPVar3 = 0x0;
		if (!bVar2) {
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_Reflection_FieldInfo.op_Equality(Wardraft_Network_CodeVoiceClient.holderField, 0x0);
			handle = Photon_Voice_Unity_Recorder_var;
			if (bVar2) {
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if (pSVar4 == null) goto LAB_027420bc;
				pSVar5 =  (*(pSVar4.klass.vtable)._87_unknown.methodPtr) (pSVar4,"voiceConnection",0x24, (pSVar4.klass.vtable)._87_unknown.method);
				if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_CodeVoiceClient_TypeInfo);
				}
				ppSVar6 = &Wardraft_Network_CodeVoiceClient.holderField;
				*ppSVar6 = pSVar5;
				func_0x026009b8(ppSVar6,pSVar5);
			}
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_Reflection_FieldInfo.op_Inequality(Wardraft_Network_CodeVoiceClient.holderField, 0x0);
			pPVar3 = 0x0;
			if (bVar2) {
				if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Network_CodeVoiceClient.holderField;
				if (pSVar5 == null) {
		LAB_027420bc:
					ThrowNullReferenceException();
				}
				pPVar3 =  (*(pSVar5.klass.vtable)._25_unknown.methodPtr) (pSVar5,rec,(pSVar5.klass.vtable)._25_unknown.method);
				if (pPVar3 != null) {
					bVar1 = (Photon_Voice_Unity_VoiceConnection_TypeInfo._2).naturalAligment;
					if ((pPVar3.klass._2).naturalAligment < bVar1) {
						pPVar3 = 0x0;
					}
					else if ((pPVar3.klass._2).typeHierarchy[(ulong)bVar1 - 1] != Photon_Voice_Unity_VoiceConnection_TypeInfo) {
						pPVar3 = 0x0;
					}
				}
			}
		}
		return pPVar3;
	}

	protected override Speaker InstantiateSpeakerForRemoteVoice(int playerId, byte voiceId, object userData)
	{
		System_Action_Speaker__c *pSVar1;
		bool bVar2;
		System_String_o *b;
		UnityEngine_Object_o *x;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar3;
		MethodInfo *method_00;
		System_Action_Speaker__o **ppSVar4;
		Photon_Voice_Unity_Speaker_o *x_00;
		System_Action_Speaker__o *pSVar5;

		if ((userData != null) && (userData.klass != string_TypeInfo)) {
			userData = 0x0;
		}
		bVar2 = System_String.IsNullOrEmpty(userData);
		x_00 = 0x0;
		if (!bVar2) {
			b = Wardraft_Player_PlayerIdentity.get_Uid();
			method_00 = 0x0;
			bVar2 = System_String.op_Equality(userData,b);
			if (bVar2) {
				return 0x0;
			}
			x =  Wardraft_Network_CodeVoiceClient.NewSpeakerObject(this,userData,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			x_00 = 0x0;
			if (bVar2) {
				if (x == null) goto LAB_0274230c;
				x_00 =  UnityEngine_GameObject.GetComponent<object>(x, Method_UnityEngine_GameObject_GetComponent<Speaker>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x_00,null);
			if (bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				x_00 = 0x0;
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(x);
					x_00 = 0x0;
				}
			}
			else {
				if ((this.speakerUids == null) || (System_Collections_Generic_Dictionary<object,_object>.set_Item( this.speakerUids,x_00,userData,  Method_System_Collections_Generic_Dictionary<Speaker,_string>_set_Item__), x_00 == null)) {
		LAB_0274230c:
					ThrowNullReferenceException();
				}
				ppSVar4 = &x_00._OnRemoteVoiceRemoveAction_k__BackingField;
				pSVar5 = *ppSVar4;
				__this_00 = func_0x02600c80(System_Action<Speaker>_TypeInfo);
				System_Action<object>.ctor(__this_00,this, (longlong) Method_Wardraft_Network_CodeVoiceClient_<InstantiateSpeakerForRemoteVoice>b__45_0__,null);
				pSVar3 = System_Delegate.Combine(pSVar5,__this_00);
				pSVar1 = System_Action<Speaker>_TypeInfo;
				if (pSVar3 == null) {
					pSVar5 = 0x0;
				}
				else {
					pSVar5 = func_0x02600b70(pSVar3,System_Action<Speaker>_TypeInfo);
					if (pSVar5 == null) {
						ThrowInvalidCastException(pSVar3,pSVar1);
					}
				}
				*ppSVar4 = pSVar5;
				func_0x026009b8(ppSVar4);
			}
		}
		return x_00;
	}

	private GameObject NewSpeakerObject(string uid)
	{
		bool bVar1;
		System_Object_array *pSVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_GameObject_o **ppUVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *parent;
		System_String_o *value;
		Wardraft_Voice_VoiceSpeakerSetup_o *__this_00;
		UnityEngine_Object_o *pUVar6;

		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 =  Wardraft_Network_CodeVoiceClient.speakerTemplate;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar1) {
			pUVar6 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar1) {
				if ((pUVar6 == null) || (pSVar2 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar6,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Speaker>__), pSVar2 == null)) goto LAB_02742704;
				if (0 < (int)pSVar2.Length) {
					if (pSVar2[0] == null) goto LAB_02742704;
					pUVar3 = UnityEngine_Component.get_gameObject(pSVar2[0]);
					if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Network_CodeVoiceClient_TypeInfo);
					}
					ppUVar4 = &Wardraft_Network_CodeVoiceClient.speakerTemplate;
					*ppUVar4 = pUVar3;
					func_0x026009b8(ppUVar4,pUVar3);
				}
			}
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 =  Wardraft_Network_CodeVoiceClient.speakerTemplate;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar1) {
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar3 = Wardraft_Network_CodeVoiceClient.speakerTemplate;
			pUVar5 = UnityEngine_Component.get_transform(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pUVar6 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar5, Method_UnityEngine_Object_Instantiate<GameObject>__);
		}
		else {
			pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"CodeSpeaker");
			if (pUVar6 == null) goto LAB_02742704;
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar6);
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar5 == null) goto LAB_02742704;
			UnityEngine_Transform.SetParent(pUVar5,parent,false);
			UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<Speaker>__);
			UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<VoiceSpeakerSetup>__);
		}
		value = System_String.Concat("CodeSpeaker ",uid);
		if (pUVar6 != null) {
			UnityEngine_Object.set_name(pUVar6,value);
			pUVar5 = UnityEngine_GameObject.get_transform(pUVar6);
			if (pUVar5 != null) {
				UnityEngine_Transform.set_localPosition(pUVar5,UnityEngine_Vector3.zeroVector);
				__this_00 =  UnityEngine_GameObject.GetComponent<object>(pUVar6,  Method_UnityEngine_GameObject_GetComponent<VoiceSpeakerSetup>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) goto LAB_02742704;
					Wardraft_Voice_VoiceSpeakerSetup.LinkUid(__this_00,uid);
				}
				return pUVar6;
			}
		}
		LAB_02742704:
		ThrowNullReferenceException();
	}

	protected override void OnDestroy()
	{
		bool bVar1;
		ulong uVar2;
		Photon_Voice_VoiceClient_o *pPVar3;
		undefined8 uVar4;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		Wardraft_Network_CodeVoiceClient_o *x;
		Photon_Voice_Realtime5Transport_o *pPVar5;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_118;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_f0;
		undefined8 uStack_e8;
		Il2CppObject *pIStack_e0;
		Il2CppObject *pIStack_d8;
		undefined8 uStack_d0;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c0;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_90;
		undefined8 uStack_88;
		Il2CppObject *pIStack_80;
		Il2CppObject *pIStack_78;
		undefined8 uStack_70;

		Wardraft_Network_CodeVoiceClient.ReleaseRecorder(this,method);
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_CodeVoiceClient._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_CodeVoiceClient_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_CodeVoiceClient._Instance_k__BackingField = 0x0;
			func_0x026009b8(Wardraft_Network_CodeVoiceClient_TypeInfo.static_fields,0);
		}
		pPVar5 = this.client;
		uVar4 = func_0x02600c80(System_Action<ClientState,_ClientState>_TypeInfo);
		FUN_0443b170(uVar4,this,(this.klass.vtable)._13_OnVoiceStateChanged.method,0);
		if (pPVar5 != null) {
			FUN_04c39154(pPVar5,uVar4,0);
			pPVar5 = this.client;
			__this_00 =  func_0x02600c80(System_Action<OperationResponse>_TypeInfo);
			System_Action<object>.ctor(__this_00,this, (longlong)(this.klass.vtable)._14_OnOperationResponseReceived.method, 0x0);
			if (pPVar5 != null) {
				FUN_04c39574(pPVar5,__this_00,0);
				if (this.client != null) {
					Photon_Realtime_RealtimeClient.Disconnect(this.client);
					pPVar5 = this.client;
					if (pPVar5 != null) {
						if (pPVar5.RealtimePeer != null) {
							Photon_Realtime_RealtimeClient.Disconnect(pPVar5);
							pPVar5 = this.client;
							if (pPVar5 == null) goto LAB_04caafe8;
						}
						pPVar3 = pPVar5.voiceClient;
						if (pPVar3 == null) {
							ThrowNullReferenceException(0,0);
						}
						uStack_70._0_4_ = 0;
						uStack_70._4_4_ = 0;
						SStack_c0._getEnumeratorRetType = 0;
						SStack_c0._36_4_ = 0;
						uStack_d0._0_4_ = 0;
						uStack_d0._4_4_ = 0;
						uStack_88._0_4_ = 0;
						uStack_88._4_4_ = 0;
						pSStack_90 = 0x0;
						pIStack_78 = 0x0;
						pIStack_80 = 0x0;
						SStack_c0._version = 0;
						SStack_c0._index = 0;
						SStack_c0._dictionary = 0x0;
						SStack_c0._current.value = 0x0;
						SStack_c0._current.key = 0x0;
						uStack_e8._0_4_ = 0;
						uStack_e8._4_4_ = 0;
						pSStack_f0 = 0x0;
						pIStack_d8 = 0x0;
						pIStack_e0 = 0x0;
						if (pPVar3.localVoices != null) {
							FUN_041f62a8(&SStack_118,pPVar3.localVoices, Method_System_Collections_Generic_Dictionary<byte,_LocalVoice>_GetEnumerator__);
							uStack_88._0_4_ = SStack_118._version;
							uStack_88._4_4_ = SStack_118._index;
							pSStack_90 = SStack_118._dictionary;
							pIStack_78 = SStack_118._current.value;
							pIStack_80 = SStack_118._current.key;
							uStack_70._0_4_ = SStack_118._getEnumeratorRetType;
							uStack_70._4_4_ = SStack_118._36_4_;
							while (uVar2 = FUN_04482a24(&pSStack_90, Method_System_Collections_Generic_Dictionary_Enumerator<byte,_LocalVoice>_MoveNext__), (uVar2 & 1) != 0) {
								(*pIStack_78.klass.vtable[6].methodPtr) (pIStack_78,pIStack_78.klass.vtable[6].method);
							}
							FUN_04482b48(&pSStack_90, Method_System_Collections_Generic_Dictionary_Enumerator<byte,_LocalVoice>_Dispose__);
							if (pPVar3.remoteVoices != null) {
								System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_118,  pPVar3.remoteVoices,  Method_System_Collections_Generic_Dictionary<int,_Dictionary<byte,_RemoteVoice>>_GetEnumerator__);
								SStack_c0._version = SStack_118._version;
								SStack_c0._index = SStack_118._index;
								SStack_c0._dictionary = SStack_118._dictionary;
								SStack_c0._current.value = SStack_118._current.value;
								SStack_c0._current.key = SStack_118._current.key;
								SStack_c0._getEnumeratorRetType = SStack_118._getEnumeratorRetType;
								SStack_c0._36_4_ = SStack_118._36_4_;
								while( true ) {
									bVar1 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Dictionary<byte,_RemoteVoice>>_MoveNext__);
									if (!bVar1) {
										System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Dictionary<byte,_RemoteVoice>>_Dispose__);
										return;
									}
									if (SStack_c0._current.value == null) break;
									FUN_041f62a8(&SStack_118,SStack_c0._current.value, Method_System_Collections_Generic_Dictionary<byte,_RemoteVoice>_GetEnumerator__);
									uStack_e8._0_4_ = SStack_118._version;
									uStack_e8._4_4_ = SStack_118._index;
									pSStack_f0 = SStack_118._dictionary;
									pIStack_d8 = SStack_118._current.value;
									pIStack_e0 = SStack_118._current.key;
									uStack_d0._0_4_ = SStack_118._getEnumeratorRetType;
									uStack_d0._4_4_ = SStack_118._36_4_;
									while (uVar2 = FUN_04482a24(&pSStack_f0, Method_System_Collections_Generic_Dictionary_Enumerator<byte,_RemoteVoice>_MoveNext__), (uVar2 & 1) != 0) {
										FUN_04c941c0();
									}
									FUN_04482b48(&pSStack_f0, Method_System_Collections_Generic_Dictionary_Enumerator<byte,_RemoteVoice>_Dispose__);
								}
								ThrowNullReferenceException();
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		LAB_04caafe8:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		int iVar1;
		System_Collections_Generic_Dictionary_Speaker__string__o *__this_00;
		System_Diagnostics_Stopwatch_o *__this_01;
		Photon_Voice_Unity_VoiceComponentImpl_o *pPVar2;
		System_Collections_Generic_List_RemoteVoiceLink__o *__this_02;
		System_Collections_Generic_List_Speaker__o *__this_03;
		System_Collections_Generic_List_Recorder__o *__this_04;
		undefined8 uVar3;

		this.want = "";
		func_0x026009b8();
		this.inRoomFor = "";
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Speaker,_string>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Speaker,_string>__ctor__);
		this.speakerUids = __this_00;
		func_0x026009b8(&this.speakerUids,__this_00);
		uVar3 = NEON_fmov(0xbf800000,4);
		this.switchAt = (float)(int)uVar3;
		this.masterAt = (float)(int)((ulong)uVar3 >> 0x20);
		pPVar2 =  func_0x02600c80(Photon_Voice_Unity_VoiceComponentImpl_TypeInfo);
		FUN_04cb74cc();
		this.voiceComponentImpl = pPVar2;
		func_0x026009b8(&this.voiceComponentImpl,pPVar2);
		this.runInBackground = true;
		this.statsResetInterval = 1000;
		iVar1 = System_Environment.get_TickCount();
		this.lastService = iVar1;
		iVar1 = System_Environment.get_TickCount();
		this.lastStatsUpdate = iVar1;
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<RemoteVoiceLink>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02, Method_System_Collections_Generic_List<RemoteVoiceLink>__ctor__);
		this.cachedRemoteVoices = __this_02;
		func_0x026009b8(&this.cachedRemoteVoices,__this_02);
		__this_03 =  func_0x02600c80(System_Collections_Generic_List<Speaker>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_03, Method_System_Collections_Generic_List<Speaker>__ctor__);
		this.linkedSpeakers = __this_03;
		func_0x026009b8(&this.linkedSpeakers,__this_03);
		__this_04 =  func_0x02600c80(System_Collections_Generic_List<Recorder>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_04, Method_System_Collections_Generic_List<Recorder>__ctor__);
		this.recorders = __this_04;
		func_0x026009b8(&this.recorders,__this_04);
		this.ApplyDontDestroyOnLoad = true;
		this.KeepAliveInBackground = 60000;
		this.timeWarnAboutMissingService = 5000;
		__this_01 =  func_0x02600c80(System_Diagnostics_Stopwatch_TypeInfo);
		System_Diagnostics_Stopwatch.ctor(__this_01);
		this.backgroundStopwatch = __this_01;
		func_0x026009b8(&this.backgroundStopwatch,__this_01);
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
		Wardraft_Network_CodeVoiceClient_StaticFields *pWVar4;
		System_String_o **ppSVar5;

		pWVar4 = Wardraft_Network_CodeVoiceClient_TypeInfo.static_fields;
		pWVar4.LastJoinSeconds = -1.0;
		ppSVar5 = &pWVar4.LastError;
		*ppSVar5 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	private void <InstantiateSpeakerForRemoteVoice>b__45_0(Speaker s)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;

		if (this.speakerUids != null) {
			System_Collections_Generic_Dictionary<object,_object>.Remove(this.speakerUids, s,  Method_System_Collections_Generic_Dictionary<Speaker,_string>_Remove__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(s,null);
			if (!bVar1) {
				return;
			}
			if (s != null) {
				pUVar2 = UnityEngine_Component.get_gameObject(s);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pcRam0000000005e1af70 == (code *)0x0) {
					pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam0000000005e1af70)(0,pUVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

