// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public class FusionMessages : SimulationBehaviour // TypeDefIndex: 407
{
	// Fields
	[CompilerGenerated]
	private static Action<NetworkRunner, int, byte, byte[]> Received; // 0x0
	public const int MaxSmallPayload = 400;
	[CompilerGenerated]
	private static int <MessagesSent>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <BytesSent>k__BackingField; // 0xC
	[CompilerGenerated]
	private static int <LargeSent>k__BackingField; // 0x10
	private static readonly bool[] largeNamed; // 0x18
	public static int DroppedExcluded; // 0x20
	private static readonly ProfilerMarker[] markers; // 0x28
	private static readonly bool[] markerMade; // 0x30

	// Properties
	public static int MessagesSent { get; set; }
	public static int BytesSent { get; set; }
	public static int LargeSent { get; set; }

	// Methods

	[CompilerGenerated]
	public static void add_Received(Action<NetworkRunner, int, byte, byte[]> value)
	{
		System_Action_NetworkRunner__int__byte__byte____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__int__byte__byte____o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_NetworkRunner__int__byte__byte____o *a;

		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo,method);
		}
		a = Wardraft_Network_FusionMessages.Received;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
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

	[CompilerGenerated]
	public static void remove_Received(Action<NetworkRunner, int, byte, byte[]> value)
	{
		System_Action_NetworkRunner__int__byte__byte____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__int__byte__byte____o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_NetworkRunner__int__byte__byte____o *source;

		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo,method);
		}
		source = Wardraft_Network_FusionMessages.Received;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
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
			pSVar5 =  func_0x025c3720(Wardraft_Network_FusionMessages_TypeInfo.static_fields,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static int get_MessagesSent()
	{
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionMessages._MessagesSent_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_MessagesSent(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo,method);
		}
		Wardraft_Network_FusionMessages._MessagesSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_BytesSent()
	{
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionMessages._BytesSent_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BytesSent(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo,method);
		}
		Wardraft_Network_FusionMessages._BytesSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LargeSent()
	{
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_FusionMessages._LargeSent_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LargeSent(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo,method);
		}
		Wardraft_Network_FusionMessages._LargeSent_k__BackingField = value;
		return;
	}

	public static void Send(NetworkRunner runner, byte code, byte[] payload, bool reliable, PlayerRef target)
	{
		int iVar1;
		ulonglong uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		Fusion_PlayerRef_o FVar5;
		Wardraft_Network_FusionMessages_c *pWVar6;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		MethodInfo *method_00;
		long lVar7;
		System_Boolean_array *pSVar8;
		Fusion_RpcInfo_o FStack_160;
		Fusion_RpcInfo_o FStack_140;
		Fusion_RpcInfo_o FStack_120;
		Fusion_RpcInfo_o FStack_100;
		Fusion_RpcInfo_o FStack_e0;
		Fusion_RpcInfo_o FStack_c0;
		Fusion_RpcInfo_o FStack_a0;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		byte abStack_54 [4];

		method_00 = (ulong)(uint)target.Raw;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(runner,null);
		if (!bVar4) {
			if (runner == null) {
		LAB_02747df0:
				ThrowNullReferenceException();
			}
			bVar4 = Fusion_NetworkRunner.get_IsRunning(runner);
			if ((bVar4) && (bVar4 = Fusion_NetworkRunner.get_IsSinglePlayer(runner), pMVar3 = Method_System_Array_Empty<byte>__, !bVar4)) {
				if (payload == null) {
					lVar7 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
					if (lVar7 == 0) {
						func_0x025e3510(Method_System_Array_Empty<byte>__);
						lVar7 = *(long *)(pMVar3 + 0x38);
					}
					lVar7 = *(long *)(lVar7 + 0x10);
					if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
						lVar7 = func_0x025e34b4();
					}
					if (*(int *)(lVar7 + 0xe0) == 0) {
						func_0x02600b6c();
					}
					lVar7 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
					if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
						lVar7 = func_0x025e34b4();
					}
					payload = **(undefined8 **)(lVar7 + 0xb8);
				}
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Network_FusionMessages._MessagesSent_k__BackingField;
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
					if (reliable) {
						if (target.Raw != FVar5.Raw) {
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
							Wardraft_Network_FusionMessages.RpcReliableTo(runner,target,code,payload,&FStack_100,method);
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
							FStack_120.Channel = FStack_a0.Channel;
							FStack_120._12_4_ = FStack_a0._12_4_;
							FStack_120.Tick.Raw = FStack_a0.Tick.Raw;
							FStack_120.Source.Raw = FStack_a0.Source.Raw;
							FStack_120.IsInvokeLocal = FStack_a0.IsInvokeLocal;
							FStack_120._25_7_ = FStack_a0._25_7_;
							FStack_120._validationResult = FStack_a0._validationResult;
							Wardraft_Network_FusionMessages.RpcReliable(runner,code,payload,&FStack_120,method_00);
						}
					}
					else if (target.Raw != FVar5.Raw) {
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
						FStack_140.Channel = FStack_a0.Channel;
						FStack_140._12_4_ = FStack_a0._12_4_;
						FStack_140.Tick.Raw = FStack_a0.Tick.Raw;
						FStack_140.Source.Raw = FStack_a0.Source.Raw;
						FStack_140.IsInvokeLocal = FStack_a0.IsInvokeLocal;
						FStack_140._25_7_ = FStack_a0._25_7_;
						FStack_140._validationResult = FStack_a0._validationResult;
						Wardraft_Network_FusionMessages.RpcUnreliableTo(runner,target,code,payload,&FStack_140,method);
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
						FStack_160.Channel = FStack_a0.Channel;
						FStack_160._12_4_ = FStack_a0._12_4_;
						FStack_160.Tick.Raw = FStack_a0.Tick.Raw;
						FStack_160.Source.Raw = FStack_a0.Source.Raw;
						FStack_160.IsInvokeLocal = FStack_a0.IsInvokeLocal;
						FStack_160._25_7_ = FStack_a0._25_7_;
						FStack_160._validationResult = FStack_a0._validationResult;
						Wardraft_Network_FusionMessages.RpcUnreliable(runner,code,payload,&FStack_160,method_00);
					}
				}
				else {
					if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_Network_FusionMessages._LargeSent_k__BackingField;
					if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
					pSVar8 = Wardraft_Network_FusionMessages.largeNamed;
					Wardraft_Network_FusionMessages._LargeSent_k__BackingField = iVar1 + 1;
					if (pSVar8 == null) goto LAB_02747df0;
					if ((uint)pSVar8.Length <= (uint)code) {
		LAB_02747df4:
						ThrowIndexOutOfRangeException();
					}
					if (pSVar8[code] == false) {
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pSVar8 = Wardraft_Network_FusionMessages.largeNamed;
							if (pSVar8 == null) goto LAB_02747df0;
						}
						if ((uint)pSVar8.Length <= (uint)code) goto LAB_02747df4;
						pSVar8[code] = true;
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
						Wardraft_Network_FusionMessages.RpcLarge(runner,code,payload,&FStack_e0,method_00);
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
						Wardraft_Network_FusionMessages.RpcLargeTo(runner,target,code,payload,&FStack_c0,method);
					}
				}
			}
		}
		return;
	}

	private static void Deliver(NetworkRunner runner, byte code, byte[] data, RpcInfo info)
	{
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		long lVar5;
		System_Action_NetworkRunner__int__byte__byte____o *pSVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(runner,null);
		if (!bVar1) {
			iVar3 = (info.Source).Raw;
			FVar2 = Fusion_NetworkRunner.get_LocalPlayer(runner);
			pMVar4 = extraout_x1;
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
				pMVar4 = extraout_x1_00;
			}
			if (iVar3 != FVar2.Raw) {
				FVar2.Raw = (info.Source).Raw;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_01;
				}
				iVar3 = Wardraft_Network_FusionSession.ActorOfStatic(FVar2,pMVar4);
				bVar1 = Wardraft_Network_FusionSession.IsExcludedActor(iVar3,method_00);
				pMVar4 = extraout_x1_02;
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo);
					pMVar4 = extraout_x1_03;
				}
				if (bVar1) {
					Wardraft_Network_FusionMessages.DroppedExcluded = Wardraft_Network_FusionMessages.DroppedExcluded + 1;
				}
				else {
					Wardraft_Network_FusionMessages.MarkerOf(code,pMVar4);
					if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar4 = Method_System_Array_Empty<byte>__;
					pSVar6 = Wardraft_Network_FusionMessages.Received;
					if (pSVar6 != null) {
						if (data == null) {
							lVar5 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar5 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar5 = *(long *)(pMVar4 + 0x38);
							}
							lVar5 = *(long *)(lVar5 + 0x10);
							if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
								lVar5 = func_0x025e34b4();
							}
							if (*(int *)(lVar5 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar5 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
							if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
								lVar5 = func_0x025e34b4();
							}
							data = **(undefined8 **)(lVar5 + 0xb8);
						}
						(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,runner,iVar3,code,data,pSVar6.method);
					}
				}
			}
		}
		return;
	}

	private static ProfilerMarker MarkerOf(byte code)
	{
		System_String_o *pSVar1;
		longlong lVar2;
		Wardraft_Network_FusionMessages_c *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Network_FusionMessages_StaticFields *pWVar4;
		System_Boolean_array *pSVar5;
		Unity_Profiling_ProfilerMarker_array *pUVar6;

		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar4 = Wardraft_Network_FusionMessages_TypeInfo.static_fields;
		pSVar5 = pWVar4.markerMade;
		if (pSVar5 == null) goto LAB_0274f8fc;
		if ((uint)pSVar5.Length <= (uint)code) goto LAB_0274f900;
		pWVar3 = Wardraft_Network_FusionMessages_TypeInfo;
		if (pSVar5[code] == false) {
			if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo,method);
				pWVar4 = Wardraft_Network_FusionMessages_TypeInfo.static_fields;
			}
			pUVar6 = pWVar4.markers;
			pSVar1 = System_Byte.ToString(0xdc);
			pSVar1 = System_String.Concat("WD.Msg.",pSVar1);
			lVar2 = Unity_Profiling_LowLevel_Unsafe_ProfilerUnsafeUtility.CreateMarker(pSVar1,1,0,0);
			if (pUVar6 == null) goto LAB_0274f8fc;
			if ((uint)pUVar6.Length <= (uint)code) goto LAB_0274f900;
			pUVar6[code].m_Ptr = lVar2;
			pWVar3 = Wardraft_Network_FusionMessages_TypeInfo;
			pSVar5 = Wardraft_Network_FusionMessages.markerMade;
			if (pSVar5 == null) goto LAB_0274f8fc;
			if ((uint)pSVar5.Length <= (uint)code) goto LAB_0274f900;
			pSVar5[code] = true;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Network_FusionMessages_TypeInfo;
		}
		pUVar6 = pWVar3.static_fields.markers;
		if (pUVar6 != null) {
			if ((uint)code < (uint)pUVar6.Length) {
				return (Unity_Profiling_ProfilerMarker_o)pUVar6[code].m_Ptr;
			}
		LAB_0274f900:
			ThrowIndexOutOfRangeException();
		}
		LAB_0274f8fc:
		ThrowNullReferenceException();
	}

	[Rpc(InvokeLocal = False, TickAligned = False, Channel = 0, Key = 2166885067)]
	private static void RpcReliable(NetworkRunner runner, byte code, byte[] data, RpcInfo info)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Fusion_PlayerRef_o FVar4;
		System_Reflection_MethodBase_o *method_00;
		ulong uVar5;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar6;
		Fusion_RpcInvokeInfo_o FVar7;
		Fusion_RpcInfo_o FStack_200;
		Fusion_Simulation_o *pFStack_1e0;
		Fusion_NetworkRunner_o *pFStack_1d8;
		Fusion_NetworkBehaviour_o *pFStack_1d0;
		System_Reflection_MethodBase_o *pSStack_1c8;
		Fusion_RpcInvokeDelegate_o *pFStack_1c0;
		System_Nullable_PlayerRef__o SStack_1b8;
		System_Nullable_RpcInvokeInfo__o SStack_1b0;
		undefined1 auStack_1a0 [16];
		Fusion_NetworkBehaviour_o *pFStack_190;
		System_Reflection_MethodBase_o *pSStack_188;
		Fusion_RpcInvokeDelegate_o *pFStack_180;
		System_Nullable_PlayerRef__o SStack_178;
		System_Nullable_RpcInvokeInfo__o aSStack_170 [5];
		Fusion_Simulation_o *pFStack_120;
		Fusion_NetworkRunner_o *pFStack_118;
		Fusion_NetworkBehaviour_o *pFStack_110;
		System_Reflection_MethodBase_o *pSStack_108;
		Fusion_RpcDataWriter_o FStack_f8;
		Fusion_RpcBuilder_o FStack_e0;

		FStack_e0._msg = 0x0;
		FStack_f8._data._pointer._value = 0;
		FStack_f8._data._length = 0;
		FStack_f8._data._12_4_ = 0;
		FStack_e0._connections._array = 0x0;
		FStack_e0._connections._pool = 0x0;
		FStack_e0._connections._count = 0;
		FStack_e0._connections._28_4_ = 0;
		FStack_e0._connections._single = 0x0;
		FStack_e0.PayloadNumBytes = 0;
		FStack_e0._60_4_ = 0;
		FStack_e0.RpcMeta.LocalInvoke = 0;
		FStack_e0.RpcMeta._44_4_ = 0;
		FStack_e0._targetPlayer.Raw = 0;
		FStack_e0._localAuthorityMask = 0;
		FStack_e0._targetBehaviour = 0x0;
		FStack_e0.RpcMeta.Sources = 0;
		FStack_e0.RpcMeta.Targets = 0;
		FStack_e0.RpcMeta.DeclaringType = 0x0;
		FStack_e0.RpcMeta.IsTickAligned = false;
		FStack_e0.RpcMeta._33_3_ = 0;
		FStack_e0.RpcMeta.Channel = 0;
		FStack_e0.RpcMeta.Invoke = 0x0;
		FStack_e0.RpcMeta.Key = 0;
		FStack_e0.RpcMeta._4_4_ = 0;
		FStack_e0.Simulation = 0x0;
		FStack_f8._offset = 0;
		FStack_f8._20_4_ = 0;
		bVar1 = Fusion_NetworkBehaviourUtils.CheckInvokeRpc(runner);
		if (bVar1) {
		LAB_0274eae0:
			auStack_1a0._8_8_ = *(undefined8 *)&info.Channel;
			auStack_1a0._0_8_ = *(undefined8 *)info;
			pSStack_188 = *(System_Reflection_MethodBase_o **)&info.IsInvokeLocal;
			pFStack_190 = info._validationResult;
			if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pFStack_118 = auStack_1a0._8_8_;
			pFStack_120 = auStack_1a0._0_8_;
			pSStack_108 = pSStack_188;
			pFStack_110 = pFStack_190;
			Wardraft_Network_FusionMessages.Deliver(runner,code,data,&pFStack_120,method);
			return;
		}
		iVar2 = Fusion_RpcDataWriter.GetBytePayloadSize(1);
		if (data != null) {
			iVar3 = Fusion_RpcDataWriter.GetBytePayloadSize((int)data.Length,1);
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
			}
			FVar4 = Fusion_PlayerRef.get_Invalid();
			method = (ulong)(uint)FVar4.Raw;
			if (runner != null) {
				Fusion_NetworkRunner.CreateRpcBuilder(auStack_1a0,runner,0x81280acb,iVar3 + iVar2, 0x0,FVar4);
				func_0x05699ae0(&FStack_e0,auStack_1a0,0x78);
				FVar7 = Fusion_RpcBuilder.Prepare(&FStack_e0,&FStack_f8);
				uVar5 = FVar7._0_8_ >> 0x20;
				iVar3 = FVar7.SendMessageResult;
				iVar2 = FVar7.LocalInvokeResult;
				if (((iVar3 - 0x20aU < 2) || (iVar3 == 0x206)) || ((iVar3 == 0x20c && ((iVar2 == 1 || (iVar2 == 4)))))) {
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FVar4 = Fusion_PlayerRef.get_None();
					method = (ulong)(uint)FVar4.Raw;
					Fusion_NetworkBehaviourUtils.NotifyRpcError(runner,"System.Void Wardraft.Network.FusionMessages::RpcReliable(Fusion.NetworkRunner,System.Byte,System.Byte[],Fusion.RpcInfo)",FVar7,FVar4);
				}
				if (uVar5 == 0) {
					Fusion_RpcDataWriter.Write<byte>(&FStack_f8,code,1,Method_Fusion_RpcDataWriter_Write<byte>__);
					Fusion_RpcDataWriter.Write<byte>(&FStack_f8,data,1,Method_Fusion_RpcDataWriter_Write<byte>__);
					Fusion_RpcBuilder.Send(&FStack_e0);
				}
				Fusion_RpcBuilder.Dispose(&FStack_e0);
				if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pFVar6 = Fusion_NetworkRunner.DebugRpcEvent;
				if (pFVar6 != null) {
					method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcReliable__);
					uVar5 = FVar7._0_8_ & 0xffffffff | uVar5 << 0x20;
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FVar4 = Fusion_PlayerRef.get_Invalid();
					method = 0x0;
					FVar7.PayloadSize = FVar7.PayloadSize;
					FVar7.LocalInvokeResult = (int)uVar5;
					FVar7.SendMessageResult = (int)(uVar5 >> 0x20);
					Fusion_NetworkRunnerDebugRpcEvent.FromLocalCall(auStack_1a0,runner, method_00,FVar7,0,FVar4);
					SStack_1b8 = SStack_178;
					pFStack_1c0 = pFStack_180;
					SStack_1b0.value.SendMessageResult = aSStack_170[0].value.SendMessageResult;
					SStack_1b0.value.PayloadSize = aSStack_170[0].value.PayloadSize;
					SStack_1b0.hasValue = aSStack_170[0].hasValue;
					SStack_1b0._1_3_ = aSStack_170[0]._1_3_;
					SStack_1b0.value.LocalInvokeResult = aSStack_170[0].value.LocalInvokeResult;
					pFStack_1d8 = auStack_1a0._8_8_;
					pFStack_1e0 = auStack_1a0._0_8_;
					pSStack_1c8 = pSStack_188;
					pFStack_1d0 = pFStack_190;
					(*(code *)pFVar6.invoke_impl)(pFVar6.method_code,auStack_1a0,pFVar6.method);
				}
				if (iVar2 != 0) {
					return;
				}
				Fusion_RpcInfo.FromLocal(&FStack_200,runner,0,0);
				info.Channel = FStack_200.Channel;
				*(undefined4 *)&info.field_0xc = FStack_200._12_4_;
				info.Tick = (Fusion_Tick_o)FStack_200.Tick.Raw;
				info.Source = (Fusion_PlayerRef_o)FStack_200.Source.Raw;
				info.IsInvokeLocal = FStack_200.IsInvokeLocal;
				*(undefined7 *)&info.field_0x19 = FStack_200._25_7_;
				info._validationResult = FStack_200._validationResult;
				goto LAB_0274eae0;
			}
		}
		ThrowNullReferenceException();
	}

	[Rpc(InvokeLocal = False, TickAligned = False, Channel = 0, Key = 3042397850)]
	private static void RpcReliableTo(NetworkRunner runner, PlayerRef target, byte code, byte[] data, RpcInfo info)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Reflection_MethodBase_o *method_00;
		Fusion_RpcInfo_o *pFVar4;
		Fusion_RpcInfo_o *method_01;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar5;
		ulong uVar6;
		Fusion_RpcInvokeInfo_o FVar7;
		Fusion_RpcInfo_o FStack_200;
		Fusion_Simulation_o *pFStack_1e0;
		Fusion_NetworkRunner_o *pFStack_1d8;
		Fusion_NetworkBehaviour_o *pFStack_1d0;
		System_Reflection_MethodBase_o *pSStack_1c8;
		Fusion_RpcInvokeDelegate_o *pFStack_1c0;
		System_Nullable_PlayerRef__o SStack_1b8;
		System_Nullable_RpcInvokeInfo__o SStack_1b0;
		undefined1 auStack_1a0 [16];
		Fusion_NetworkBehaviour_o *pFStack_190;
		System_Reflection_MethodBase_o *pSStack_188;
		Fusion_RpcInvokeDelegate_o *pFStack_180;
		System_Nullable_PlayerRef__o SStack_178;
		System_Nullable_RpcInvokeInfo__o aSStack_170 [5];
		Fusion_Simulation_o *pFStack_120;
		Fusion_NetworkRunner_o *pFStack_118;
		Fusion_NetworkBehaviour_o *pFStack_110;
		System_Reflection_MethodBase_o *pSStack_108;
		Fusion_RpcDataWriter_o FStack_f8;
		Fusion_RpcBuilder_o FStack_e0;

		pFVar4 = (ulong)(uint)target.Raw;
		method_01 = info;
		FStack_e0._msg = 0x0;
		FStack_f8._data._pointer._value = 0;
		FStack_f8._data._length = 0;
		FStack_f8._data._12_4_ = 0;
		FStack_e0._connections._array = 0x0;
		FStack_e0._connections._pool = 0x0;
		FStack_e0._connections._count = 0;
		FStack_e0._connections._28_4_ = 0;
		FStack_e0._connections._single = 0x0;
		FStack_e0.PayloadNumBytes = 0;
		FStack_e0._60_4_ = 0;
		FStack_e0.RpcMeta.LocalInvoke = 0;
		FStack_e0.RpcMeta._44_4_ = 0;
		FStack_e0._targetPlayer.Raw = 0;
		FStack_e0._localAuthorityMask = 0;
		FStack_e0._targetBehaviour = 0x0;
		FStack_e0.RpcMeta.Sources = 0;
		FStack_e0.RpcMeta.Targets = 0;
		FStack_e0.RpcMeta.DeclaringType = 0x0;
		FStack_e0.RpcMeta.IsTickAligned = false;
		FStack_e0.RpcMeta._33_3_ = 0;
		FStack_e0.RpcMeta.Channel = 0;
		FStack_e0.RpcMeta.Invoke = 0x0;
		FStack_e0.RpcMeta.Key = 0;
		FStack_e0.RpcMeta._4_4_ = 0;
		FStack_e0.Simulation = 0x0;
		FStack_f8._offset = 0;
		FStack_f8._20_4_ = 0;
		bVar1 = Fusion_NetworkBehaviourUtils.CheckInvokeRpc(runner);
		if (!bVar1) {
			iVar2 = Fusion_RpcDataWriter.GetBytePayloadSize(1);
			method_01 = pFVar4;
			Fusion_NetworkRunner.CreateRpcBuilder(auStack_1a0,runner,0xb5574e9a,iVar3 + iVar2, 0x0,target);
			func_0x05699ae0(&FStack_e0,auStack_1a0,0x78);
			FVar7 = Fusion_RpcBuilder.Prepare(&FStack_e0,&FStack_f8);
			uVar6 = FVar7._0_8_ >> 0x20;
			iVar3 = FVar7.SendMessageResult;
			iVar2 = FVar7.LocalInvokeResult;
			if (((iVar3 - 0x20aU < 2) || (iVar3 == 0x206)) || ((iVar3 == 0x20c && ((iVar2 == 1 || (iVar2 == 4)))))) {
				Fusion_NetworkBehaviourUtils.NotifyRpcError(runner,"System.Void Wardraft.Network.FusionMessages::RpcReliableTo(Fusion.NetworkRunner,Fusion.PlayerRef,System.Byte,System.Byte[],Fusion.RpcInfo)",FVar7,target);
				method_01 = pFVar4;
			}
			if (uVar6 == 0) {
				Fusion_RpcDataWriter.Write<byte>(&FStack_f8,code,1,Method_Fusion_RpcDataWriter_Write<byte>__);
				Fusion_RpcDataWriter.Write<byte>(&FStack_f8,data,1,Method_Fusion_RpcDataWriter_Write<byte>__);
				Fusion_RpcBuilder.Send(&FStack_e0);
			}
			Fusion_RpcBuilder.Dispose(&FStack_e0);
			if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pFVar5 = Fusion_NetworkRunner.DebugRpcEvent;
			if (pFVar5 != null) {
				method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcReliableTo__);
				uVar6 = FVar7._0_8_ & 0xffffffff | uVar6 << 0x20;
				method_01 = 0x0;
				FVar7.PayloadSize = FVar7.PayloadSize;
				FVar7.LocalInvokeResult = (int)uVar6;
				FVar7.SendMessageResult = (int)(uVar6 >> 0x20);
				Fusion_NetworkRunnerDebugRpcEvent.FromLocalCall(auStack_1a0,runner,method_00,FVar7,0,target);
				SStack_1b8 = SStack_178;
				pFStack_1c0 = pFStack_180;
				SStack_1b0.value.SendMessageResult = aSStack_170[0].value.SendMessageResult;
				SStack_1b0.value.PayloadSize = aSStack_170[0].value.PayloadSize;
				SStack_1b0.hasValue = aSStack_170[0].hasValue;
				SStack_1b0._1_3_ = aSStack_170[0]._1_3_;
				SStack_1b0.value.LocalInvokeResult = aSStack_170[0].value.LocalInvokeResult;
				pFStack_1d8 = auStack_1a0._8_8_;
				pFStack_1e0 = auStack_1a0._0_8_;
				pSStack_1c8 = pSStack_188;
				pFStack_1d0 = pFStack_190;
				(*(code *)pFVar5.invoke_impl)(pFVar5.method_code,auStack_1a0,pFVar5.method);
			}
			if (iVar2 != 0) {
				return;
			}
			Fusion_RpcInfo.FromLocal(&FStack_200,runner,0,0);
			info.Channel = FStack_200.Channel;
			*(undefined4 *)&info.field_0xc = FStack_200._12_4_;
			info.Tick = (Fusion_Tick_o)FStack_200.Tick.Raw;
			info.Source = (Fusion_PlayerRef_o)FStack_200.Source.Raw;
			info.IsInvokeLocal = FStack_200.IsInvokeLocal;
			*(undefined7 *)&info.field_0x19 = FStack_200._25_7_;
			info._validationResult = FStack_200._validationResult;
		}
		auStack_1a0._8_8_ = *(undefined8 *)&info.Channel;
		auStack_1a0._0_8_ = *(undefined8 *)info;
		pSStack_188 = *(System_Reflection_MethodBase_o **)&info.IsInvokeLocal;
		pFStack_190 = info._validationResult;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFStack_118 = auStack_1a0._8_8_;
		pFStack_120 = auStack_1a0._0_8_;
		pSStack_108 = pSStack_188;
		pFStack_110 = pFStack_190;
		Wardraft_Network_FusionMessages.Deliver(runner,code,data,&pFStack_120,method_01);
		return;
	}

	[Rpc(InvokeLocal = False, TickAligned = False, Channel = 1, Key = 4277658308)]
	private static void RpcUnreliable(NetworkRunner runner, byte code, byte[] data, RpcInfo info)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Fusion_PlayerRef_o FVar4;
		System_Reflection_MethodBase_o *method_00;
		ulong uVar5;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar6;
		Fusion_RpcInvokeInfo_o FVar7;
		Fusion_RpcInfo_o FStack_200;
		Fusion_Simulation_o *pFStack_1e0;
		Fusion_NetworkRunner_o *pFStack_1d8;
		Fusion_NetworkBehaviour_o *pFStack_1d0;
		System_Reflection_MethodBase_o *pSStack_1c8;
		Fusion_RpcInvokeDelegate_o *pFStack_1c0;
		System_Nullable_PlayerRef__o SStack_1b8;
		System_Nullable_RpcInvokeInfo__o SStack_1b0;
		undefined1 auStack_1a0 [16];
		Fusion_NetworkBehaviour_o *pFStack_190;
		System_Reflection_MethodBase_o *pSStack_188;
		Fusion_RpcInvokeDelegate_o *pFStack_180;
		System_Nullable_PlayerRef__o SStack_178;
		System_Nullable_RpcInvokeInfo__o aSStack_170 [5];
		Fusion_Simulation_o *pFStack_120;
		Fusion_NetworkRunner_o *pFStack_118;
		Fusion_NetworkBehaviour_o *pFStack_110;
		System_Reflection_MethodBase_o *pSStack_108;
		Fusion_RpcDataWriter_o FStack_f8;
		Fusion_RpcBuilder_o FStack_e0;

		FStack_e0._msg = 0x0;
		FStack_f8._data._pointer._value = 0;
		FStack_f8._data._length = 0;
		FStack_f8._data._12_4_ = 0;
		FStack_e0._connections._array = 0x0;
		FStack_e0._connections._pool = 0x0;
		FStack_e0._connections._count = 0;
		FStack_e0._connections._28_4_ = 0;
		FStack_e0._connections._single = 0x0;
		FStack_e0.PayloadNumBytes = 0;
		FStack_e0._60_4_ = 0;
		FStack_e0.RpcMeta.LocalInvoke = 0;
		FStack_e0.RpcMeta._44_4_ = 0;
		FStack_e0._targetPlayer.Raw = 0;
		FStack_e0._localAuthorityMask = 0;
		FStack_e0._targetBehaviour = 0x0;
		FStack_e0.RpcMeta.Sources = 0;
		FStack_e0.RpcMeta.Targets = 0;
		FStack_e0.RpcMeta.DeclaringType = 0x0;
		FStack_e0.RpcMeta.IsTickAligned = false;
		FStack_e0.RpcMeta._33_3_ = 0;
		FStack_e0.RpcMeta.Channel = 0;
		FStack_e0.RpcMeta.Invoke = 0x0;
		FStack_e0.RpcMeta.Key = 0;
		FStack_e0.RpcMeta._4_4_ = 0;
		FStack_e0.Simulation = 0x0;
		FStack_f8._offset = 0;
		FStack_f8._20_4_ = 0;
		bVar1 = Fusion_NetworkBehaviourUtils.CheckInvokeRpc(runner);
		if (bVar1) {
		LAB_0274f24c:
			auStack_1a0._8_8_ = *(undefined8 *)&info.Channel;
			auStack_1a0._0_8_ = *(undefined8 *)info;
			pSStack_188 = *(System_Reflection_MethodBase_o **)&info.IsInvokeLocal;
			pFStack_190 = info._validationResult;
			if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pFStack_118 = auStack_1a0._8_8_;
			pFStack_120 = auStack_1a0._0_8_;
			pSStack_108 = pSStack_188;
			pFStack_110 = pFStack_190;
			Wardraft_Network_FusionMessages.Deliver(runner,code,data,&pFStack_120,method);
			return;
		}
		iVar2 = Fusion_RpcDataWriter.GetBytePayloadSize(1);
		if (data != null) {
			iVar3 = Fusion_RpcDataWriter.GetBytePayloadSize((int)data.Length,1);
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
			}
			FVar4 = Fusion_PlayerRef.get_Invalid();
			method = (ulong)(uint)FVar4.Raw;
			if (runner != null) {
				Fusion_NetworkRunner.CreateRpcBuilder(auStack_1a0,runner,0xfef7e2c4,iVar3 + iVar2, 0x0,FVar4);
				func_0x05699ae0(&FStack_e0,auStack_1a0,0x78);
				FVar7 = Fusion_RpcBuilder.Prepare(&FStack_e0,&FStack_f8);
				uVar5 = FVar7._0_8_ >> 0x20;
				iVar3 = FVar7.SendMessageResult;
				iVar2 = FVar7.LocalInvokeResult;
				if (((iVar3 - 0x20aU < 2) || (iVar3 == 0x206)) || ((iVar3 == 0x20c && ((iVar2 == 1 || (iVar2 == 4)))))) {
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FVar4 = Fusion_PlayerRef.get_None();
					method = (ulong)(uint)FVar4.Raw;
					Fusion_NetworkBehaviourUtils.NotifyRpcError(runner,"System.Void Wardraft.Network.FusionMessages::RpcUnreliable(Fusion.NetworkRunner,System.Byte,System.Byte[],Fusion.RpcInfo)",FVar7,FVar4);
				}
				if (uVar5 == 0) {
					Fusion_RpcDataWriter.Write<byte>(&FStack_f8,code,1,Method_Fusion_RpcDataWriter_Write<byte>__);
					Fusion_RpcDataWriter.Write<byte>(&FStack_f8,data,1,Method_Fusion_RpcDataWriter_Write<byte>__);
					Fusion_RpcBuilder.Send(&FStack_e0);
				}
				Fusion_RpcBuilder.Dispose(&FStack_e0);
				if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pFVar6 = Fusion_NetworkRunner.DebugRpcEvent;
				if (pFVar6 != null) {
					method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcUnreliable__);
					uVar5 = FVar7._0_8_ & 0xffffffff | uVar5 << 0x20;
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FVar4 = Fusion_PlayerRef.get_Invalid();
					method = 0x0;
					FVar7.PayloadSize = FVar7.PayloadSize;
					FVar7.LocalInvokeResult = (int)uVar5;
					FVar7.SendMessageResult = (int)(uVar5 >> 0x20);
					Fusion_NetworkRunnerDebugRpcEvent.FromLocalCall(auStack_1a0,runner, method_00,FVar7,0,FVar4);
					SStack_1b8 = SStack_178;
					pFStack_1c0 = pFStack_180;
					SStack_1b0.value.SendMessageResult = aSStack_170[0].value.SendMessageResult;
					SStack_1b0.value.PayloadSize = aSStack_170[0].value.PayloadSize;
					SStack_1b0.hasValue = aSStack_170[0].hasValue;
					SStack_1b0._1_3_ = aSStack_170[0]._1_3_;
					SStack_1b0.value.LocalInvokeResult = aSStack_170[0].value.LocalInvokeResult;
					pFStack_1d8 = auStack_1a0._8_8_;
					pFStack_1e0 = auStack_1a0._0_8_;
					pSStack_1c8 = pSStack_188;
					pFStack_1d0 = pFStack_190;
					(*(code *)pFVar6.invoke_impl)(pFVar6.method_code,auStack_1a0,pFVar6.method);
				}
				if (iVar2 != 0) {
					return;
				}
				Fusion_RpcInfo.FromLocal(&FStack_200,runner,1,0);
				info.Channel = FStack_200.Channel;
				*(undefined4 *)&info.field_0xc = FStack_200._12_4_;
				info.Tick = (Fusion_Tick_o)FStack_200.Tick.Raw;
				info.Source = (Fusion_PlayerRef_o)FStack_200.Source.Raw;
				info.IsInvokeLocal = FStack_200.IsInvokeLocal;
				*(undefined7 *)&info.field_0x19 = FStack_200._25_7_;
				info._validationResult = FStack_200._validationResult;
				goto LAB_0274f24c;
			}
		}
		ThrowNullReferenceException();
	}

	[Rpc(InvokeLocal = False, TickAligned = False, Channel = 1, Key = 3506277231)]
	private static void RpcUnreliableTo(NetworkRunner runner, PlayerRef target, byte code, byte[] data, RpcInfo info)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Reflection_MethodBase_o *method_00;
		Fusion_RpcInfo_o *pFVar4;
		Fusion_RpcInfo_o *method_01;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar5;
		ulong uVar6;
		Fusion_RpcInvokeInfo_o FVar7;
		Fusion_RpcInfo_o FStack_200;
		Fusion_Simulation_o *pFStack_1e0;
		Fusion_NetworkRunner_o *pFStack_1d8;
		Fusion_NetworkBehaviour_o *pFStack_1d0;
		System_Reflection_MethodBase_o *pSStack_1c8;
		Fusion_RpcInvokeDelegate_o *pFStack_1c0;
		System_Nullable_PlayerRef__o SStack_1b8;
		System_Nullable_RpcInvokeInfo__o SStack_1b0;
		undefined1 auStack_1a0 [16];
		Fusion_NetworkBehaviour_o *pFStack_190;
		System_Reflection_MethodBase_o *pSStack_188;
		Fusion_RpcInvokeDelegate_o *pFStack_180;
		System_Nullable_PlayerRef__o SStack_178;
		System_Nullable_RpcInvokeInfo__o aSStack_170 [5];
		Fusion_Simulation_o *pFStack_120;
		Fusion_NetworkRunner_o *pFStack_118;
		Fusion_NetworkBehaviour_o *pFStack_110;
		System_Reflection_MethodBase_o *pSStack_108;
		Fusion_RpcDataWriter_o FStack_f8;
		Fusion_RpcBuilder_o FStack_e0;

		pFVar4 = (ulong)(uint)target.Raw;
		method_01 = info;
		FStack_e0._msg = 0x0;
		FStack_f8._data._pointer._value = 0;
		FStack_f8._data._length = 0;
		FStack_f8._data._12_4_ = 0;
		FStack_e0._connections._array = 0x0;
		FStack_e0._connections._pool = 0x0;
		FStack_e0._connections._count = 0;
		FStack_e0._connections._28_4_ = 0;
		FStack_e0._connections._single = 0x0;
		FStack_e0.PayloadNumBytes = 0;
		FStack_e0._60_4_ = 0;
		FStack_e0.RpcMeta.LocalInvoke = 0;
		FStack_e0.RpcMeta._44_4_ = 0;
		FStack_e0._targetPlayer.Raw = 0;
		FStack_e0._localAuthorityMask = 0;
		FStack_e0._targetBehaviour = 0x0;
		FStack_e0.RpcMeta.Sources = 0;
		FStack_e0.RpcMeta.Targets = 0;
		FStack_e0.RpcMeta.DeclaringType = 0x0;
		FStack_e0.RpcMeta.IsTickAligned = false;
		FStack_e0.RpcMeta._33_3_ = 0;
		FStack_e0.RpcMeta.Channel = 0;
		FStack_e0.RpcMeta.Invoke = 0x0;
		FStack_e0.RpcMeta.Key = 0;
		FStack_e0.RpcMeta._4_4_ = 0;
		FStack_e0.Simulation = 0x0;
		FStack_f8._offset = 0;
		FStack_f8._20_4_ = 0;
		bVar1 = Fusion_NetworkBehaviourUtils.CheckInvokeRpc(runner);
		if (!bVar1) {
			iVar2 = Fusion_RpcDataWriter.GetBytePayloadSize(1);
			method_01 = pFVar4;
			Fusion_NetworkRunner.CreateRpcBuilder(auStack_1a0,runner,0xd0fd8b6f,iVar3 + iVar2, 0x0,target);
			func_0x05699ae0(&FStack_e0,auStack_1a0,0x78);
			FVar7 = Fusion_RpcBuilder.Prepare(&FStack_e0,&FStack_f8);
			uVar6 = FVar7._0_8_ >> 0x20;
			iVar3 = FVar7.SendMessageResult;
			iVar2 = FVar7.LocalInvokeResult;
			if (((iVar3 - 0x20aU < 2) || (iVar3 == 0x206)) || ((iVar3 == 0x20c && ((iVar2 == 1 || (iVar2 == 4)))))) {
				Fusion_NetworkBehaviourUtils.NotifyRpcError(runner,"System.Void Wardraft.Network.FusionMessages::RpcUnreliableTo(Fusion.NetworkRunner,Fusion.PlayerRef,System.Byte,System.Byte[],Fusion.RpcInfo)",FVar7,target);
				method_01 = pFVar4;
			}
			if (uVar6 == 0) {
				Fusion_RpcDataWriter.Write<byte>(&FStack_f8,code,1,Method_Fusion_RpcDataWriter_Write<byte>__);
				Fusion_RpcDataWriter.Write<byte>(&FStack_f8,data,1,Method_Fusion_RpcDataWriter_Write<byte>__);
				Fusion_RpcBuilder.Send(&FStack_e0);
			}
			Fusion_RpcBuilder.Dispose(&FStack_e0);
			if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pFVar5 = Fusion_NetworkRunner.DebugRpcEvent;
			if (pFVar5 != null) {
				method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcUnreliableTo__);
				uVar6 = FVar7._0_8_ & 0xffffffff | uVar6 << 0x20;
				method_01 = 0x0;
				FVar7.PayloadSize = FVar7.PayloadSize;
				FVar7.LocalInvokeResult = (int)uVar6;
				FVar7.SendMessageResult = (int)(uVar6 >> 0x20);
				Fusion_NetworkRunnerDebugRpcEvent.FromLocalCall(auStack_1a0,runner,method_00,FVar7,0,target);
				SStack_1b8 = SStack_178;
				pFStack_1c0 = pFStack_180;
				SStack_1b0.value.SendMessageResult = aSStack_170[0].value.SendMessageResult;
				SStack_1b0.value.PayloadSize = aSStack_170[0].value.PayloadSize;
				SStack_1b0.hasValue = aSStack_170[0].hasValue;
				SStack_1b0._1_3_ = aSStack_170[0]._1_3_;
				SStack_1b0.value.LocalInvokeResult = aSStack_170[0].value.LocalInvokeResult;
				pFStack_1d8 = auStack_1a0._8_8_;
				pFStack_1e0 = auStack_1a0._0_8_;
				pSStack_1c8 = pSStack_188;
				pFStack_1d0 = pFStack_190;
				(*(code *)pFVar5.invoke_impl)(pFVar5.method_code,auStack_1a0,pFVar5.method);
			}
			if (iVar2 != 0) {
				return;
			}
			Fusion_RpcInfo.FromLocal(&FStack_200,runner,1,0);
			info.Channel = FStack_200.Channel;
			*(undefined4 *)&info.field_0xc = FStack_200._12_4_;
			info.Tick = (Fusion_Tick_o)FStack_200.Tick.Raw;
			info.Source = (Fusion_PlayerRef_o)FStack_200.Source.Raw;
			info.IsInvokeLocal = FStack_200.IsInvokeLocal;
			*(undefined7 *)&info.field_0x19 = FStack_200._25_7_;
			info._validationResult = FStack_200._validationResult;
		}
		auStack_1a0._8_8_ = *(undefined8 *)&info.Channel;
		auStack_1a0._0_8_ = *(undefined8 *)info;
		pSStack_188 = *(System_Reflection_MethodBase_o **)&info.IsInvokeLocal;
		pFStack_190 = info._validationResult;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFStack_118 = auStack_1a0._8_8_;
		pFStack_120 = auStack_1a0._0_8_;
		pSStack_108 = pSStack_188;
		pFStack_110 = pFStack_190;
		Wardraft_Network_FusionMessages.Deliver(runner,code,data,&pFStack_120,method_01);
		return;
	}

	[Rpc(InvokeLocal = False, TickAligned = False, Channel = 2, Key = 2957568580)]
	private static void RpcLarge(NetworkRunner runner, byte code, byte[] data, RpcInfo info)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Fusion_PlayerRef_o FVar4;
		System_Reflection_MethodBase_o *method_00;
		ulong uVar5;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar6;
		Fusion_RpcInvokeInfo_o FVar7;
		Fusion_RpcInfo_o FStack_200;
		Fusion_Simulation_o *pFStack_1e0;
		Fusion_NetworkRunner_o *pFStack_1d8;
		Fusion_NetworkBehaviour_o *pFStack_1d0;
		System_Reflection_MethodBase_o *pSStack_1c8;
		Fusion_RpcInvokeDelegate_o *pFStack_1c0;
		System_Nullable_PlayerRef__o SStack_1b8;
		System_Nullable_RpcInvokeInfo__o SStack_1b0;
		undefined1 auStack_1a0 [16];
		Fusion_NetworkBehaviour_o *pFStack_190;
		System_Reflection_MethodBase_o *pSStack_188;
		Fusion_RpcInvokeDelegate_o *pFStack_180;
		System_Nullable_PlayerRef__o SStack_178;
		System_Nullable_RpcInvokeInfo__o aSStack_170 [5];
		Fusion_Simulation_o *pFStack_120;
		Fusion_NetworkRunner_o *pFStack_118;
		Fusion_NetworkBehaviour_o *pFStack_110;
		System_Reflection_MethodBase_o *pSStack_108;
		Fusion_RpcDataWriter_o FStack_f8;
		Fusion_RpcBuilder_o FStack_e0;

		FStack_e0._msg = 0x0;
		FStack_f8._data._pointer._value = 0;
		FStack_f8._data._length = 0;
		FStack_f8._data._12_4_ = 0;
		FStack_e0._connections._array = 0x0;
		FStack_e0._connections._pool = 0x0;
		FStack_e0._connections._count = 0;
		FStack_e0._connections._28_4_ = 0;
		FStack_e0._connections._single = 0x0;
		FStack_e0.PayloadNumBytes = 0;
		FStack_e0._60_4_ = 0;
		FStack_e0.RpcMeta.LocalInvoke = 0;
		FStack_e0.RpcMeta._44_4_ = 0;
		FStack_e0._targetPlayer.Raw = 0;
		FStack_e0._localAuthorityMask = 0;
		FStack_e0._targetBehaviour = 0x0;
		FStack_e0.RpcMeta.Sources = 0;
		FStack_e0.RpcMeta.Targets = 0;
		FStack_e0.RpcMeta.DeclaringType = 0x0;
		FStack_e0.RpcMeta.IsTickAligned = false;
		FStack_e0.RpcMeta._33_3_ = 0;
		FStack_e0.RpcMeta.Channel = 0;
		FStack_e0.RpcMeta.Invoke = 0x0;
		FStack_e0.RpcMeta.Key = 0;
		FStack_e0.RpcMeta._4_4_ = 0;
		FStack_e0.Simulation = 0x0;
		FStack_f8._offset = 0;
		FStack_f8._20_4_ = 0;
		bVar1 = Fusion_NetworkBehaviourUtils.CheckInvokeRpc(runner);
		if (bVar1) {
		LAB_0274e374:
			auStack_1a0._8_8_ = *(undefined8 *)&info.Channel;
			auStack_1a0._0_8_ = *(undefined8 *)info;
			pSStack_188 = *(System_Reflection_MethodBase_o **)&info.IsInvokeLocal;
			pFStack_190 = info._validationResult;
			if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pFStack_118 = auStack_1a0._8_8_;
			pFStack_120 = auStack_1a0._0_8_;
			pSStack_108 = pSStack_188;
			pFStack_110 = pFStack_190;
			Wardraft_Network_FusionMessages.Deliver(runner,code,data,&pFStack_120,method);
			return;
		}
		iVar2 = Fusion_RpcDataWriter.GetBytePayloadSize(1);
		if (data != null) {
			iVar3 = Fusion_RpcDataWriter.GetBytePayloadSize((int)data.Length,1);
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
			}
			FVar4 = Fusion_PlayerRef.get_Invalid();
			method = (ulong)(uint)FVar4.Raw;
			if (runner != null) {
				Fusion_NetworkRunner.CreateRpcBuilder(auStack_1a0,runner,0xb048ea44,iVar3 + iVar2, 0x0,FVar4);
				func_0x05699ae0(&FStack_e0,auStack_1a0,0x78);
				FVar7 = Fusion_RpcBuilder.Prepare(&FStack_e0,&FStack_f8);
				uVar5 = FVar7._0_8_ >> 0x20;
				iVar3 = FVar7.SendMessageResult;
				iVar2 = FVar7.LocalInvokeResult;
				if (((iVar3 - 0x20aU < 2) || (iVar3 == 0x206)) || ((iVar3 == 0x20c && ((iVar2 == 1 || (iVar2 == 4)))))) {
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FVar4 = Fusion_PlayerRef.get_None();
					method = (ulong)(uint)FVar4.Raw;
					Fusion_NetworkBehaviourUtils.NotifyRpcError(runner,"System.Void Wardraft.Network.FusionMessages::RpcLarge(Fusion.NetworkRunner,System.Byte,System.Byte[],Fusion.RpcInfo)",FVar7,FVar4);
				}
				if (uVar5 == 0) {
					Fusion_RpcDataWriter.Write<byte>(&FStack_f8,code,1,Method_Fusion_RpcDataWriter_Write<byte>__);
					Fusion_RpcDataWriter.Write<byte>(&FStack_f8,data,1,Method_Fusion_RpcDataWriter_Write<byte>__);
					Fusion_RpcBuilder.Send(&FStack_e0);
				}
				Fusion_RpcBuilder.Dispose(&FStack_e0);
				if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pFVar6 = Fusion_NetworkRunner.DebugRpcEvent;
				if (pFVar6 != null) {
					method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcLarge__);
					uVar5 = FVar7._0_8_ & 0xffffffff | uVar5 << 0x20;
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FVar4 = Fusion_PlayerRef.get_Invalid();
					method = 0x0;
					FVar7.PayloadSize = FVar7.PayloadSize;
					FVar7.LocalInvokeResult = (int)uVar5;
					FVar7.SendMessageResult = (int)(uVar5 >> 0x20);
					Fusion_NetworkRunnerDebugRpcEvent.FromLocalCall(auStack_1a0,runner, method_00,FVar7,0,FVar4);
					SStack_1b8 = SStack_178;
					pFStack_1c0 = pFStack_180;
					SStack_1b0.value.SendMessageResult = aSStack_170[0].value.SendMessageResult;
					SStack_1b0.value.PayloadSize = aSStack_170[0].value.PayloadSize;
					SStack_1b0.hasValue = aSStack_170[0].hasValue;
					SStack_1b0._1_3_ = aSStack_170[0]._1_3_;
					SStack_1b0.value.LocalInvokeResult = aSStack_170[0].value.LocalInvokeResult;
					pFStack_1d8 = auStack_1a0._8_8_;
					pFStack_1e0 = auStack_1a0._0_8_;
					pSStack_1c8 = pSStack_188;
					pFStack_1d0 = pFStack_190;
					(*(code *)pFVar6.invoke_impl)(pFVar6.method_code,auStack_1a0,pFVar6.method);
				}
				if (iVar2 != 0) {
					return;
				}
				Fusion_RpcInfo.FromLocal(&FStack_200,runner,2,0);
				info.Channel = FStack_200.Channel;
				*(undefined4 *)&info.field_0xc = FStack_200._12_4_;
				info.Tick = (Fusion_Tick_o)FStack_200.Tick.Raw;
				info.Source = (Fusion_PlayerRef_o)FStack_200.Source.Raw;
				info.IsInvokeLocal = FStack_200.IsInvokeLocal;
				*(undefined7 *)&info.field_0x19 = FStack_200._25_7_;
				info._validationResult = FStack_200._validationResult;
				goto LAB_0274e374;
			}
		}
		ThrowNullReferenceException();
	}

	[Rpc(InvokeLocal = False, TickAligned = False, Channel = 2, Key = 273390245)]
	private static void RpcLargeTo(NetworkRunner runner, PlayerRef target, byte code, byte[] data, RpcInfo info)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Reflection_MethodBase_o *method_00;
		Fusion_RpcInfo_o *pFVar4;
		Fusion_RpcInfo_o *method_01;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar5;
		ulong uVar6;
		Fusion_RpcInvokeInfo_o FVar7;
		Fusion_RpcInfo_o FStack_200;
		Fusion_Simulation_o *pFStack_1e0;
		Fusion_NetworkRunner_o *pFStack_1d8;
		Fusion_NetworkBehaviour_o *pFStack_1d0;
		System_Reflection_MethodBase_o *pSStack_1c8;
		Fusion_RpcInvokeDelegate_o *pFStack_1c0;
		System_Nullable_PlayerRef__o SStack_1b8;
		System_Nullable_RpcInvokeInfo__o SStack_1b0;
		undefined1 auStack_1a0 [16];
		Fusion_NetworkBehaviour_o *pFStack_190;
		System_Reflection_MethodBase_o *pSStack_188;
		Fusion_RpcInvokeDelegate_o *pFStack_180;
		System_Nullable_PlayerRef__o SStack_178;
		System_Nullable_RpcInvokeInfo__o aSStack_170 [5];
		Fusion_Simulation_o *pFStack_120;
		Fusion_NetworkRunner_o *pFStack_118;
		Fusion_NetworkBehaviour_o *pFStack_110;
		System_Reflection_MethodBase_o *pSStack_108;
		Fusion_RpcDataWriter_o FStack_f8;
		Fusion_RpcBuilder_o FStack_e0;

		pFVar4 = (ulong)(uint)target.Raw;
		method_01 = info;
		FStack_e0._msg = 0x0;
		FStack_f8._data._pointer._value = 0;
		FStack_f8._data._length = 0;
		FStack_f8._data._12_4_ = 0;
		FStack_e0._connections._array = 0x0;
		FStack_e0._connections._pool = 0x0;
		FStack_e0._connections._count = 0;
		FStack_e0._connections._28_4_ = 0;
		FStack_e0._connections._single = 0x0;
		FStack_e0.PayloadNumBytes = 0;
		FStack_e0._60_4_ = 0;
		FStack_e0.RpcMeta.LocalInvoke = 0;
		FStack_e0.RpcMeta._44_4_ = 0;
		FStack_e0._targetPlayer.Raw = 0;
		FStack_e0._localAuthorityMask = 0;
		FStack_e0._targetBehaviour = 0x0;
		FStack_e0.RpcMeta.Sources = 0;
		FStack_e0.RpcMeta.Targets = 0;
		FStack_e0.RpcMeta.DeclaringType = 0x0;
		FStack_e0.RpcMeta.IsTickAligned = false;
		FStack_e0.RpcMeta._33_3_ = 0;
		FStack_e0.RpcMeta.Channel = 0;
		FStack_e0.RpcMeta.Invoke = 0x0;
		FStack_e0.RpcMeta.Key = 0;
		FStack_e0.RpcMeta._4_4_ = 0;
		FStack_e0.Simulation = 0x0;
		FStack_f8._offset = 0;
		FStack_f8._20_4_ = 0;
		bVar1 = Fusion_NetworkBehaviourUtils.CheckInvokeRpc(runner);
		if (!bVar1) {
			iVar2 = Fusion_RpcDataWriter.GetBytePayloadSize(1);
			method_01 = pFVar4;
			Fusion_NetworkRunner.CreateRpcBuilder(auStack_1a0,runner,0x104b9aa5,iVar3 + iVar2, 0x0,target);
			func_0x05699ae0(&FStack_e0,auStack_1a0,0x78);
			FVar7 = Fusion_RpcBuilder.Prepare(&FStack_e0,&FStack_f8);
			uVar6 = FVar7._0_8_ >> 0x20;
			iVar3 = FVar7.SendMessageResult;
			iVar2 = FVar7.LocalInvokeResult;
			if (((iVar3 - 0x20aU < 2) || (iVar3 == 0x206)) || ((iVar3 == 0x20c && ((iVar2 == 1 || (iVar2 == 4)))))) {
				Fusion_NetworkBehaviourUtils.NotifyRpcError(runner,"System.Void Wardraft.Network.FusionMessages::RpcLargeTo(Fusion.NetworkRunner,Fusion.PlayerRef,System.Byte,System.Byte[],Fusion.RpcInfo)",FVar7,target);
				method_01 = pFVar4;
			}
			if (uVar6 == 0) {
				Fusion_RpcDataWriter.Write<byte>(&FStack_f8,code,1,Method_Fusion_RpcDataWriter_Write<byte>__);
				Fusion_RpcDataWriter.Write<byte>(&FStack_f8,data,1,Method_Fusion_RpcDataWriter_Write<byte>__);
				Fusion_RpcBuilder.Send(&FStack_e0);
			}
			Fusion_RpcBuilder.Dispose(&FStack_e0);
			if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pFVar5 = Fusion_NetworkRunner.DebugRpcEvent;
			if (pFVar5 != null) {
				method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcLargeTo__);
				uVar6 = FVar7._0_8_ & 0xffffffff | uVar6 << 0x20;
				method_01 = 0x0;
				FVar7.PayloadSize = FVar7.PayloadSize;
				FVar7.LocalInvokeResult = (int)uVar6;
				FVar7.SendMessageResult = (int)(uVar6 >> 0x20);
				Fusion_NetworkRunnerDebugRpcEvent.FromLocalCall(auStack_1a0,runner,method_00,FVar7,0,target);
				SStack_1b8 = SStack_178;
				pFStack_1c0 = pFStack_180;
				SStack_1b0.value.SendMessageResult = aSStack_170[0].value.SendMessageResult;
				SStack_1b0.value.PayloadSize = aSStack_170[0].value.PayloadSize;
				SStack_1b0.hasValue = aSStack_170[0].hasValue;
				SStack_1b0._1_3_ = aSStack_170[0]._1_3_;
				SStack_1b0.value.LocalInvokeResult = aSStack_170[0].value.LocalInvokeResult;
				pFStack_1d8 = auStack_1a0._8_8_;
				pFStack_1e0 = auStack_1a0._0_8_;
				pSStack_1c8 = pSStack_188;
				pFStack_1d0 = pFStack_190;
				(*(code *)pFVar5.invoke_impl)(pFVar5.method_code,auStack_1a0,pFVar5.method);
			}
			if (iVar2 != 0) {
				return;
			}
			Fusion_RpcInfo.FromLocal(&FStack_200,runner,2,0);
			info.Channel = FStack_200.Channel;
			*(undefined4 *)&info.field_0xc = FStack_200._12_4_;
			info.Tick = (Fusion_Tick_o)FStack_200.Tick.Raw;
			info.Source = (Fusion_PlayerRef_o)FStack_200.Source.Raw;
			info.IsInvokeLocal = FStack_200.IsInvokeLocal;
			*(undefined7 *)&info.field_0x19 = FStack_200._25_7_;
			info._validationResult = FStack_200._validationResult;
		}
		auStack_1a0._8_8_ = *(undefined8 *)&info.Channel;
		auStack_1a0._0_8_ = *(undefined8 *)info;
		pSStack_188 = *(System_Reflection_MethodBase_o **)&info.IsInvokeLocal;
		pFStack_190 = info._validationResult;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFStack_118 = auStack_1a0._8_8_;
		pFStack_120 = auStack_1a0._0_8_;
		pSStack_108 = pSStack_188;
		pFStack_110 = pFStack_190;
		Wardraft_Network_FusionMessages.Deliver(runner,code,data,&pFStack_120,method_01);
		return;
	}

	public void .ctor()
	{
		this.Flags = 0x10;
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
		System_Boolean_array *pSVar4;
		System_Boolean_array **ppSVar5;

		pSVar4 = func_0x02600adc(bool___TypeInfo,0x100);
		ppSVar5 = &Wardraft_Network_FusionMessages.largeNamed;
		*ppSVar5 = pSVar4;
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

	[WeaverGenerated]
	[Preserve]
	[NetworkRpcWeavedInvoker(2166885067)]
	protected static void RpcReliable@Invoker2166885067(in RpcInvokeContext context)
	{
		System_Byte_array *data;
		byte code;
		System_Reflection_MethodBase_o *method_00;
		MethodInfo *in_x4;
		Fusion_NetworkRunner_o *runner;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar1;
		undefined1 auStack_130 [16];
		Fusion_NetworkBehaviour_o *pFStack_120;
		System_Reflection_MethodBase_o *pSStack_118;
		longlong lStack_110;
		Fusion_NetworkRunner_o *pFStack_108;
		Fusion_NetworkBehaviour_o *pFStack_100;
		System_Reflection_MethodBase_o *pSStack_f8;
		int iStack_f0;
		Fusion_PlayerRef_o FStack_ec;
		System_Nullable_PlayerRef__o SStack_e8;
		System_Nullable_RpcInvokeInfo__o SStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Fusion_NetworkBehaviour_o *pFStack_c0;
		longlong lStack_b0;
		Fusion_NetworkRunner_o *pFStack_a8;
		Fusion_NetworkBehaviour_o *pFStack_a0;
		System_Reflection_MethodBase_o *pSStack_98;
		System_Byte_array *pSStack_88;
		Fusion_NetworkRunnerDebugRpcEvent_o FStack_80;
		byte abStack_34 [4];

		abStack_34[0] = 0;
		pSStack_88 = 0x0;
		auStack_d0 = (undefined1  [8])0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		pFStack_c0 = 0x0;
		runner = context.Runner;
		Fusion_RpcInvokeContext.get_PayloadReader(&FStack_80,context);
		uStack_c8 = FStack_80.Runner;
		auStack_d0._0_4_ = FStack_80.EventType;
		auStack_d0._4_4_ = FStack_80.Tick.Raw;
		pFStack_c0 = FStack_80.Behaviour;
		Fusion_RpcDataReader.Read<byte>(auStack_d0,abStack_34,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcDataReader.Read<byte>(auStack_d0,&pSStack_88,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcInfo.FromRemote(&FStack_80,context,0,0);
		pFStack_a8 = FStack_80.Runner;
		lStack_b0._0_4_ = FStack_80.EventType;
		lStack_b0._4_4_ = FStack_80.Tick.Raw;
		pSStack_98 = FStack_80.MethodBase;
		pFStack_a0 = FStack_80.Behaviour;
		if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar1 = Fusion_NetworkRunner.DebugRpcEvent;
		if (pFVar1 != null) {
			method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcReliable__);
			Fusion_NetworkRunnerDebugRpcEvent.FromRemoteCall(&FStack_80,context,method_00,0);
			SStack_e8 = FStack_80.TargetPlayer;
			iStack_f0 = FStack_80.SentBytes;
			FStack_ec.Raw = FStack_80.SourcePlayer.Raw;
			SStack_e0.value.SendMessageResult = FStack_80.LocalInvokeInfo.value.SendMessageResult;
			SStack_e0.value.PayloadSize = FStack_80.LocalInvokeInfo.value.PayloadSize;
			SStack_e0.hasValue = FStack_80.LocalInvokeInfo.hasValue;
			SStack_e0._1_3_ = FStack_80.LocalInvokeInfo._1_3_;
			SStack_e0.value.LocalInvokeResult = FStack_80.LocalInvokeInfo.value.LocalInvokeResult;
			pFStack_108 = FStack_80.Runner;
			lStack_110._0_4_ = FStack_80.EventType;
			lStack_110._4_4_ = FStack_80.Tick.Raw;
			pSStack_f8 = FStack_80.MethodBase;
			pFStack_100 = FStack_80.Behaviour;
			(*(code *)pFVar1.invoke_impl)(pFVar1.method_code,&FStack_80,pFVar1.method);
		}
		code = abStack_34[0];
		data = pSStack_88;
		Fusion_NetworkBehaviourUtils.InvokeRpc = true;
		FStack_80.Runner = pFStack_a8;
		FStack_80.EventType = (undefined4)lStack_b0;
		FStack_80.Tick.Raw = lStack_b0._4_4_;
		FStack_80.MethodBase = pSStack_98;
		FStack_80.Behaviour = pFStack_a0;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_130._8_8_ = FStack_80.Runner;
		auStack_130._0_4_ = FStack_80.EventType;
		auStack_130._4_4_ = FStack_80.Tick.Raw;
		pSStack_118 = FStack_80.MethodBase;
		pFStack_120 = FStack_80.Behaviour;
		Wardraft_Network_FusionMessages.RpcReliable(runner,code,data,auStack_130,in_x4);
		return;
	}

	[WeaverGenerated]
	[NetworkRpcWeavedInvoker(3042397850)]
	[Preserve]
	protected static void RpcReliableTo@Invoker3042397850(in RpcInvokeContext context)
	{
		Fusion_PlayerRef_o target;
		System_Byte_array *data;
		byte code;
		System_Reflection_MethodBase_o *method_00;
		MethodInfo *in_x5;
		Fusion_NetworkRunner_o *runner;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar1;
		undefined1 auStack_130 [16];
		Fusion_NetworkBehaviour_o *pFStack_120;
		System_Reflection_MethodBase_o *pSStack_118;
		longlong lStack_110;
		Fusion_NetworkRunner_o *pFStack_108;
		Fusion_NetworkBehaviour_o *pFStack_100;
		System_Reflection_MethodBase_o *pSStack_f8;
		int iStack_f0;
		Fusion_PlayerRef_o FStack_ec;
		System_Nullable_PlayerRef__o SStack_e8;
		System_Nullable_RpcInvokeInfo__o SStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Fusion_NetworkBehaviour_o *pFStack_c0;
		longlong lStack_b0;
		Fusion_NetworkRunner_o *pFStack_a8;
		Fusion_NetworkBehaviour_o *pFStack_a0;
		System_Reflection_MethodBase_o *pSStack_98;
		System_Byte_array *pSStack_90;
		byte abStack_84 [4];
		Fusion_NetworkRunnerDebugRpcEvent_o FStack_80;

		abStack_84[0] = 0;
		pSStack_90 = 0x0;
		auStack_d0 = (undefined1  [8])0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		pFStack_c0 = 0x0;
		runner = context.Runner;
		target.Raw = (context.TargetPlayer).Raw;
		Fusion_RpcInvokeContext.get_PayloadReader(&FStack_80,context);
		uStack_c8 = FStack_80.Runner;
		auStack_d0._0_4_ = FStack_80.EventType;
		auStack_d0._4_4_ = FStack_80.Tick.Raw;
		pFStack_c0 = FStack_80.Behaviour;
		Fusion_RpcDataReader.Read<byte>(auStack_d0,abStack_84,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcDataReader.Read<byte>(auStack_d0,&pSStack_90,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcInfo.FromRemote(&FStack_80,context,0,0);
		pFStack_a8 = FStack_80.Runner;
		lStack_b0._0_4_ = FStack_80.EventType;
		lStack_b0._4_4_ = FStack_80.Tick.Raw;
		pSStack_98 = FStack_80.MethodBase;
		pFStack_a0 = FStack_80.Behaviour;
		if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar1 = Fusion_NetworkRunner.DebugRpcEvent;
		if (pFVar1 != null) {
			method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcReliableTo__);
			Fusion_NetworkRunnerDebugRpcEvent.FromRemoteCall(&FStack_80,context,method_00,0);
			SStack_e8 = FStack_80.TargetPlayer;
			iStack_f0 = FStack_80.SentBytes;
			FStack_ec.Raw = FStack_80.SourcePlayer.Raw;
			SStack_e0.value.SendMessageResult = FStack_80.LocalInvokeInfo.value.SendMessageResult;
			SStack_e0.value.PayloadSize = FStack_80.LocalInvokeInfo.value.PayloadSize;
			SStack_e0.hasValue = FStack_80.LocalInvokeInfo.hasValue;
			SStack_e0._1_3_ = FStack_80.LocalInvokeInfo._1_3_;
			SStack_e0.value.LocalInvokeResult = FStack_80.LocalInvokeInfo.value.LocalInvokeResult;
			pFStack_108 = FStack_80.Runner;
			lStack_110._0_4_ = FStack_80.EventType;
			lStack_110._4_4_ = FStack_80.Tick.Raw;
			pSStack_f8 = FStack_80.MethodBase;
			pFStack_100 = FStack_80.Behaviour;
			(*(code *)pFVar1.invoke_impl)(pFVar1.method_code,&FStack_80,pFVar1.method);
		}
		code = abStack_84[0];
		data = pSStack_90;
		Fusion_NetworkBehaviourUtils.InvokeRpc = true;
		FStack_80.Runner = pFStack_a8;
		FStack_80.EventType = (undefined4)lStack_b0;
		FStack_80.Tick.Raw = lStack_b0._4_4_;
		FStack_80.MethodBase = pSStack_98;
		FStack_80.Behaviour = pFStack_a0;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_130._8_8_ = FStack_80.Runner;
		auStack_130._0_4_ = FStack_80.EventType;
		auStack_130._4_4_ = FStack_80.Tick.Raw;
		pSStack_118 = FStack_80.MethodBase;
		pFStack_120 = FStack_80.Behaviour;
		Wardraft_Network_FusionMessages.RpcReliableTo(runner,target,code,data,auStack_130,in_x5);
		return;
	}

	[Preserve]
	[NetworkRpcWeavedInvoker(4277658308)]
	[WeaverGenerated]
	protected static void RpcUnreliable@Invoker4277658308(in RpcInvokeContext context)
	{
		System_Byte_array *data;
		byte code;
		System_Reflection_MethodBase_o *method_00;
		MethodInfo *in_x4;
		Fusion_NetworkRunner_o *runner;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar1;
		undefined1 auStack_130 [16];
		Fusion_NetworkBehaviour_o *pFStack_120;
		System_Reflection_MethodBase_o *pSStack_118;
		longlong lStack_110;
		Fusion_NetworkRunner_o *pFStack_108;
		Fusion_NetworkBehaviour_o *pFStack_100;
		System_Reflection_MethodBase_o *pSStack_f8;
		int iStack_f0;
		Fusion_PlayerRef_o FStack_ec;
		System_Nullable_PlayerRef__o SStack_e8;
		System_Nullable_RpcInvokeInfo__o SStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Fusion_NetworkBehaviour_o *pFStack_c0;
		longlong lStack_b0;
		Fusion_NetworkRunner_o *pFStack_a8;
		Fusion_NetworkBehaviour_o *pFStack_a0;
		System_Reflection_MethodBase_o *pSStack_98;
		System_Byte_array *pSStack_88;
		Fusion_NetworkRunnerDebugRpcEvent_o FStack_80;
		byte abStack_34 [4];

		abStack_34[0] = 0;
		pSStack_88 = 0x0;
		auStack_d0 = (undefined1  [8])0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		pFStack_c0 = 0x0;
		runner = context.Runner;
		Fusion_RpcInvokeContext.get_PayloadReader(&FStack_80,context);
		uStack_c8 = FStack_80.Runner;
		auStack_d0._0_4_ = FStack_80.EventType;
		auStack_d0._4_4_ = FStack_80.Tick.Raw;
		pFStack_c0 = FStack_80.Behaviour;
		Fusion_RpcDataReader.Read<byte>(auStack_d0,abStack_34,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcDataReader.Read<byte>(auStack_d0,&pSStack_88,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcInfo.FromRemote(&FStack_80,context,0,1);
		pFStack_a8 = FStack_80.Runner;
		lStack_b0._0_4_ = FStack_80.EventType;
		lStack_b0._4_4_ = FStack_80.Tick.Raw;
		pSStack_98 = FStack_80.MethodBase;
		pFStack_a0 = FStack_80.Behaviour;
		if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar1 = Fusion_NetworkRunner.DebugRpcEvent;
		if (pFVar1 != null) {
			method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcUnreliable__);
			Fusion_NetworkRunnerDebugRpcEvent.FromRemoteCall(&FStack_80,context,method_00,0);
			SStack_e8 = FStack_80.TargetPlayer;
			iStack_f0 = FStack_80.SentBytes;
			FStack_ec.Raw = FStack_80.SourcePlayer.Raw;
			SStack_e0.value.SendMessageResult = FStack_80.LocalInvokeInfo.value.SendMessageResult;
			SStack_e0.value.PayloadSize = FStack_80.LocalInvokeInfo.value.PayloadSize;
			SStack_e0.hasValue = FStack_80.LocalInvokeInfo.hasValue;
			SStack_e0._1_3_ = FStack_80.LocalInvokeInfo._1_3_;
			SStack_e0.value.LocalInvokeResult = FStack_80.LocalInvokeInfo.value.LocalInvokeResult;
			pFStack_108 = FStack_80.Runner;
			lStack_110._0_4_ = FStack_80.EventType;
			lStack_110._4_4_ = FStack_80.Tick.Raw;
			pSStack_f8 = FStack_80.MethodBase;
			pFStack_100 = FStack_80.Behaviour;
			(*(code *)pFVar1.invoke_impl)(pFVar1.method_code,&FStack_80,pFVar1.method);
		}
		code = abStack_34[0];
		data = pSStack_88;
		Fusion_NetworkBehaviourUtils.InvokeRpc = true;
		FStack_80.Runner = pFStack_a8;
		FStack_80.EventType = (undefined4)lStack_b0;
		FStack_80.Tick.Raw = lStack_b0._4_4_;
		FStack_80.MethodBase = pSStack_98;
		FStack_80.Behaviour = pFStack_a0;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_130._8_8_ = FStack_80.Runner;
		auStack_130._0_4_ = FStack_80.EventType;
		auStack_130._4_4_ = FStack_80.Tick.Raw;
		pSStack_118 = FStack_80.MethodBase;
		pFStack_120 = FStack_80.Behaviour;
		Wardraft_Network_FusionMessages.RpcUnreliable(runner,code,data,auStack_130,in_x4);
		return;
	}

	[Preserve]
	[WeaverGenerated]
	[NetworkRpcWeavedInvoker(3506277231)]
	protected static void RpcUnreliableTo@Invoker3506277231(in RpcInvokeContext context)
	{
		Fusion_PlayerRef_o target;
		System_Byte_array *data;
		byte code;
		System_Reflection_MethodBase_o *method_00;
		MethodInfo *in_x5;
		Fusion_NetworkRunner_o *runner;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar1;
		undefined1 auStack_130 [16];
		Fusion_NetworkBehaviour_o *pFStack_120;
		System_Reflection_MethodBase_o *pSStack_118;
		longlong lStack_110;
		Fusion_NetworkRunner_o *pFStack_108;
		Fusion_NetworkBehaviour_o *pFStack_100;
		System_Reflection_MethodBase_o *pSStack_f8;
		int iStack_f0;
		Fusion_PlayerRef_o FStack_ec;
		System_Nullable_PlayerRef__o SStack_e8;
		System_Nullable_RpcInvokeInfo__o SStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Fusion_NetworkBehaviour_o *pFStack_c0;
		longlong lStack_b0;
		Fusion_NetworkRunner_o *pFStack_a8;
		Fusion_NetworkBehaviour_o *pFStack_a0;
		System_Reflection_MethodBase_o *pSStack_98;
		System_Byte_array *pSStack_90;
		byte abStack_84 [4];
		Fusion_NetworkRunnerDebugRpcEvent_o FStack_80;

		abStack_84[0] = 0;
		pSStack_90 = 0x0;
		auStack_d0 = (undefined1  [8])0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		pFStack_c0 = 0x0;
		runner = context.Runner;
		target.Raw = (context.TargetPlayer).Raw;
		Fusion_RpcInvokeContext.get_PayloadReader(&FStack_80,context);
		uStack_c8 = FStack_80.Runner;
		auStack_d0._0_4_ = FStack_80.EventType;
		auStack_d0._4_4_ = FStack_80.Tick.Raw;
		pFStack_c0 = FStack_80.Behaviour;
		Fusion_RpcDataReader.Read<byte>(auStack_d0,abStack_84,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcDataReader.Read<byte>(auStack_d0,&pSStack_90,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcInfo.FromRemote(&FStack_80,context,0,1);
		pFStack_a8 = FStack_80.Runner;
		lStack_b0._0_4_ = FStack_80.EventType;
		lStack_b0._4_4_ = FStack_80.Tick.Raw;
		pSStack_98 = FStack_80.MethodBase;
		pFStack_a0 = FStack_80.Behaviour;
		if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar1 = Fusion_NetworkRunner.DebugRpcEvent;
		if (pFVar1 != null) {
			method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcUnreliableTo__);
			Fusion_NetworkRunnerDebugRpcEvent.FromRemoteCall(&FStack_80,context,method_00,0);
			SStack_e8 = FStack_80.TargetPlayer;
			iStack_f0 = FStack_80.SentBytes;
			FStack_ec.Raw = FStack_80.SourcePlayer.Raw;
			SStack_e0.value.SendMessageResult = FStack_80.LocalInvokeInfo.value.SendMessageResult;
			SStack_e0.value.PayloadSize = FStack_80.LocalInvokeInfo.value.PayloadSize;
			SStack_e0.hasValue = FStack_80.LocalInvokeInfo.hasValue;
			SStack_e0._1_3_ = FStack_80.LocalInvokeInfo._1_3_;
			SStack_e0.value.LocalInvokeResult = FStack_80.LocalInvokeInfo.value.LocalInvokeResult;
			pFStack_108 = FStack_80.Runner;
			lStack_110._0_4_ = FStack_80.EventType;
			lStack_110._4_4_ = FStack_80.Tick.Raw;
			pSStack_f8 = FStack_80.MethodBase;
			pFStack_100 = FStack_80.Behaviour;
			(*(code *)pFVar1.invoke_impl)(pFVar1.method_code,&FStack_80,pFVar1.method);
		}
		code = abStack_84[0];
		data = pSStack_90;
		Fusion_NetworkBehaviourUtils.InvokeRpc = true;
		FStack_80.Runner = pFStack_a8;
		FStack_80.EventType = (undefined4)lStack_b0;
		FStack_80.Tick.Raw = lStack_b0._4_4_;
		FStack_80.MethodBase = pSStack_98;
		FStack_80.Behaviour = pFStack_a0;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_130._8_8_ = FStack_80.Runner;
		auStack_130._0_4_ = FStack_80.EventType;
		auStack_130._4_4_ = FStack_80.Tick.Raw;
		pSStack_118 = FStack_80.MethodBase;
		pFStack_120 = FStack_80.Behaviour;
		Wardraft_Network_FusionMessages.RpcUnreliableTo(runner,target,code,data,auStack_130,in_x5);
		return;
	}

	[WeaverGenerated]
	[Preserve]
	[NetworkRpcWeavedInvoker(2957568580)]
	protected static void RpcLarge@Invoker2957568580(in RpcInvokeContext context)
	{
		System_Byte_array *data;
		byte code;
		System_Reflection_MethodBase_o *method_00;
		MethodInfo *in_x4;
		Fusion_NetworkRunner_o *runner;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar1;
		undefined1 auStack_130 [16];
		Fusion_NetworkBehaviour_o *pFStack_120;
		System_Reflection_MethodBase_o *pSStack_118;
		longlong lStack_110;
		Fusion_NetworkRunner_o *pFStack_108;
		Fusion_NetworkBehaviour_o *pFStack_100;
		System_Reflection_MethodBase_o *pSStack_f8;
		int iStack_f0;
		Fusion_PlayerRef_o FStack_ec;
		System_Nullable_PlayerRef__o SStack_e8;
		System_Nullable_RpcInvokeInfo__o SStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Fusion_NetworkBehaviour_o *pFStack_c0;
		longlong lStack_b0;
		Fusion_NetworkRunner_o *pFStack_a8;
		Fusion_NetworkBehaviour_o *pFStack_a0;
		System_Reflection_MethodBase_o *pSStack_98;
		System_Byte_array *pSStack_88;
		Fusion_NetworkRunnerDebugRpcEvent_o FStack_80;
		byte abStack_34 [4];

		abStack_34[0] = 0;
		pSStack_88 = 0x0;
		auStack_d0 = (undefined1  [8])0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		pFStack_c0 = 0x0;
		runner = context.Runner;
		Fusion_RpcInvokeContext.get_PayloadReader(&FStack_80,context);
		uStack_c8 = FStack_80.Runner;
		auStack_d0._0_4_ = FStack_80.EventType;
		auStack_d0._4_4_ = FStack_80.Tick.Raw;
		pFStack_c0 = FStack_80.Behaviour;
		Fusion_RpcDataReader.Read<byte>(auStack_d0,abStack_34,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcDataReader.Read<byte>(auStack_d0,&pSStack_88,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcInfo.FromRemote(&FStack_80,context,0,2);
		pFStack_a8 = FStack_80.Runner;
		lStack_b0._0_4_ = FStack_80.EventType;
		lStack_b0._4_4_ = FStack_80.Tick.Raw;
		pSStack_98 = FStack_80.MethodBase;
		pFStack_a0 = FStack_80.Behaviour;
		if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar1 = Fusion_NetworkRunner.DebugRpcEvent;
		if (pFVar1 != null) {
			method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcLarge__);
			Fusion_NetworkRunnerDebugRpcEvent.FromRemoteCall(&FStack_80,context,method_00,0);
			SStack_e8 = FStack_80.TargetPlayer;
			iStack_f0 = FStack_80.SentBytes;
			FStack_ec.Raw = FStack_80.SourcePlayer.Raw;
			SStack_e0.value.SendMessageResult = FStack_80.LocalInvokeInfo.value.SendMessageResult;
			SStack_e0.value.PayloadSize = FStack_80.LocalInvokeInfo.value.PayloadSize;
			SStack_e0.hasValue = FStack_80.LocalInvokeInfo.hasValue;
			SStack_e0._1_3_ = FStack_80.LocalInvokeInfo._1_3_;
			SStack_e0.value.LocalInvokeResult = FStack_80.LocalInvokeInfo.value.LocalInvokeResult;
			pFStack_108 = FStack_80.Runner;
			lStack_110._0_4_ = FStack_80.EventType;
			lStack_110._4_4_ = FStack_80.Tick.Raw;
			pSStack_f8 = FStack_80.MethodBase;
			pFStack_100 = FStack_80.Behaviour;
			(*(code *)pFVar1.invoke_impl)(pFVar1.method_code,&FStack_80,pFVar1.method);
		}
		code = abStack_34[0];
		data = pSStack_88;
		Fusion_NetworkBehaviourUtils.InvokeRpc = true;
		FStack_80.Runner = pFStack_a8;
		FStack_80.EventType = (undefined4)lStack_b0;
		FStack_80.Tick.Raw = lStack_b0._4_4_;
		FStack_80.MethodBase = pSStack_98;
		FStack_80.Behaviour = pFStack_a0;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_130._8_8_ = FStack_80.Runner;
		auStack_130._0_4_ = FStack_80.EventType;
		auStack_130._4_4_ = FStack_80.Tick.Raw;
		pSStack_118 = FStack_80.MethodBase;
		pFStack_120 = FStack_80.Behaviour;
		Wardraft_Network_FusionMessages.RpcLarge(runner,code,data,auStack_130,in_x4);
		return;
	}

	[Preserve]
	[WeaverGenerated]
	[NetworkRpcWeavedInvoker(273390245)]
	protected static void RpcLargeTo@Invoker273390245(in RpcInvokeContext context)
	{
		Fusion_PlayerRef_o target;
		System_Byte_array *data;
		byte code;
		System_Reflection_MethodBase_o *method_00;
		MethodInfo *in_x5;
		Fusion_NetworkRunner_o *runner;
		Fusion_NetworkRunnerRpcEventDelegate_o *pFVar1;
		undefined1 auStack_130 [16];
		Fusion_NetworkBehaviour_o *pFStack_120;
		System_Reflection_MethodBase_o *pSStack_118;
		longlong lStack_110;
		Fusion_NetworkRunner_o *pFStack_108;
		Fusion_NetworkBehaviour_o *pFStack_100;
		System_Reflection_MethodBase_o *pSStack_f8;
		int iStack_f0;
		Fusion_PlayerRef_o FStack_ec;
		System_Nullable_PlayerRef__o SStack_e8;
		System_Nullable_RpcInvokeInfo__o SStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Fusion_NetworkBehaviour_o *pFStack_c0;
		longlong lStack_b0;
		Fusion_NetworkRunner_o *pFStack_a8;
		Fusion_NetworkBehaviour_o *pFStack_a0;
		System_Reflection_MethodBase_o *pSStack_98;
		System_Byte_array *pSStack_90;
		byte abStack_84 [4];
		Fusion_NetworkRunnerDebugRpcEvent_o FStack_80;

		abStack_84[0] = 0;
		pSStack_90 = 0x0;
		auStack_d0 = (undefined1  [8])0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		pFStack_c0 = 0x0;
		runner = context.Runner;
		target.Raw = (context.TargetPlayer).Raw;
		Fusion_RpcInvokeContext.get_PayloadReader(&FStack_80,context);
		uStack_c8 = FStack_80.Runner;
		auStack_d0._0_4_ = FStack_80.EventType;
		auStack_d0._4_4_ = FStack_80.Tick.Raw;
		pFStack_c0 = FStack_80.Behaviour;
		Fusion_RpcDataReader.Read<byte>(auStack_d0,abStack_84,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcDataReader.Read<byte>(auStack_d0,&pSStack_90,1, Method_Fusion_RpcDataReader_Read<byte>__);
		Fusion_RpcInfo.FromRemote(&FStack_80,context,0,2);
		pFStack_a8 = FStack_80.Runner;
		lStack_b0._0_4_ = FStack_80.EventType;
		lStack_b0._4_4_ = FStack_80.Tick.Raw;
		pSStack_98 = FStack_80.MethodBase;
		pFStack_a0 = FStack_80.Behaviour;
		if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar1 = Fusion_NetworkRunner.DebugRpcEvent;
		if (pFVar1 != null) {
			method_00 = System_Reflection_MethodBase.GetMethodFromHandle((System_RuntimeMethodHandle_o) Method_Wardraft_Network_FusionMessages_RpcLargeTo__);
			Fusion_NetworkRunnerDebugRpcEvent.FromRemoteCall(&FStack_80,context,method_00,0);
			SStack_e8 = FStack_80.TargetPlayer;
			iStack_f0 = FStack_80.SentBytes;
			FStack_ec.Raw = FStack_80.SourcePlayer.Raw;
			SStack_e0.value.SendMessageResult = FStack_80.LocalInvokeInfo.value.SendMessageResult;
			SStack_e0.value.PayloadSize = FStack_80.LocalInvokeInfo.value.PayloadSize;
			SStack_e0.hasValue = FStack_80.LocalInvokeInfo.hasValue;
			SStack_e0._1_3_ = FStack_80.LocalInvokeInfo._1_3_;
			SStack_e0.value.LocalInvokeResult = FStack_80.LocalInvokeInfo.value.LocalInvokeResult;
			pFStack_108 = FStack_80.Runner;
			lStack_110._0_4_ = FStack_80.EventType;
			lStack_110._4_4_ = FStack_80.Tick.Raw;
			pSStack_f8 = FStack_80.MethodBase;
			pFStack_100 = FStack_80.Behaviour;
			(*(code *)pFVar1.invoke_impl)(pFVar1.method_code,&FStack_80,pFVar1.method);
		}
		code = abStack_84[0];
		data = pSStack_90;
		Fusion_NetworkBehaviourUtils.InvokeRpc = true;
		FStack_80.Runner = pFStack_a8;
		FStack_80.EventType = (undefined4)lStack_b0;
		FStack_80.Tick.Raw = lStack_b0._4_4_;
		FStack_80.MethodBase = pSStack_98;
		FStack_80.Behaviour = pFStack_a0;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_130._8_8_ = FStack_80.Runner;
		auStack_130._0_4_ = FStack_80.EventType;
		auStack_130._4_4_ = FStack_80.Tick.Raw;
		pSStack_118 = FStack_80.MethodBase;
		pFStack_120 = FStack_80.Behaviour;
		Wardraft_Network_FusionMessages.RpcLargeTo(runner,target,code,data,auStack_130,in_x5);
		return;
	}
}

