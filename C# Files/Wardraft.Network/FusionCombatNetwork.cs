// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FusionCombatNetwork.<>c // TypeDefIndex: 402
{
	// Fields
	public static readonly FusionCombatNetwork.<>c <>9; // 0x0
	public static Func<int, string> <>9__5_2; // 0x8
	public static Func<string> <>9__5_3; // 0x10
	public static Func<string, int, bool> <>9__5_4; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_FusionCombatNetwork___c_o *this;
		Wardraft_Network_FusionCombatNetwork___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Network_FusionCombatNetwork_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Network_FusionCombatNetwork_<>c.__9 = this;
		pWVar4 = Wardraft_Network_FusionCombatNetwork_<>c_TypeInfo.static_fields;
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

	internal string <Awake>b__5_2(int a)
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
		__this_00 = Wardraft_Network_NetworkedPlayer.Find(a);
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
		LAB_0277dd70:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277dd70;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetUid(&FStack_d0,__this_00,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	internal string <Awake>b__5_3()
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_Player_PlayerIdentity_StaticFields *pWVar3;
		System_Guid_o SStack_30;

		SStack_30 = (System_Guid_o)ZEXT816(0);
		bVar1 = System_String.IsNullOrEmpty(Wardraft_Player_PlayerIdentity.Override);
		if (bVar1) {
			bVar1 = System_String.IsNullOrEmpty(Wardraft_Player_PlayerIdentity.uid);
			if (bVar1) {
				pSVar2 = UnityEngine_PlayerPrefs.GetString("wd_puid","");
				bVar1 = System_String.IsNullOrEmpty(pSVar2);
				if (bVar1) {
					SStack_30 = System_Guid.NewGuid();
					pSVar2 = System_Guid.ToString(&SStack_30,"N");
					pSVar2 = System_String.Substring(pSVar2,0,0x10);
					UnityEngine_PlayerPrefs.SetString("wd_puid",pSVar2);
					UnityEngine_PlayerPrefs.Save();
				}
				Wardraft_Player_PlayerIdentity.uid = pSVar2;
				func_0x026009b8(Wardraft_Player_PlayerIdentity_TypeInfo.static_fields,pSVar2);
			}
			pWVar3 = Wardraft_Player_PlayerIdentity_TypeInfo.static_fields;
		}
		else {
			pWVar3 = (Wardraft_Player_PlayerIdentity_StaticFields *) &Wardraft_Player_PlayerIdentity.Override;
		}
		return pWVar3.uid;
	}

	internal bool <Awake>b__5_4(string uid, int notActor)
	{
		ushort uVar1;
		byte bVar2;
		bool bVar3;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar4;
		VirtualInvokeData *pVVar5;
		long *plVar6;
		undefined8 *puVar7;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_String_o *a;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;

		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Network_NetworkedPlayer.get_All();
		pSVar8 = pSVar4.klass;
		uVar1._0_1_ = (pSVar8._2).rank;
		uVar1._1_1_ = (pSVar8._2).minimumAlignment;
		uVar10 = (ulong)uVar1;
		if (uVar10 != 0) {
			piVar11 = &((pSVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
					pVVar5 = pSVar8.vtable + *piVar11;
					goto LAB_02748ed8;
				}
				uVar10 = uVar10 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar10 != 0);
		}
		pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar4,System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_02748ed8:
		plVar6 = (long *)(*pVVar5.methodPtr)(pSVar4,pVVar5.method);
		do {
			do {
				lVar9 = *plVar6;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_02748f58;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02748f58:
				bVar2 = (*(code *)*puVar7)(plVar6,puVar7[1]);
				if ((bVar2 & 1) == 0) {
					bVar2 = 0;
					goto joined_r0x0274902c;
				}
				lVar9 = *plVar6;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
							puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_02748fb8;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar7 = (undefined8 *) func_0x025e35b8(plVar6, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_02748fb8:
				__this_00 = (*(code *)*puVar7)(plVar6,puVar7[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
			} while (!bVar3);
			a = Wardraft_Network_NetworkedPlayer.get_Uid(__this_00);
			bVar3 = System_String.op_Equality(a,uid);
		} while ((!bVar3) || (*(int *)&__this_00.writtenPf == notActor));
		joined_r0x0274902c:
		if (plVar6 != (long *)0x0) {
			lVar9 = *plVar6;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
						puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
						goto LAB_0274907c;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_0274907c:
			(*(code *)*puVar7)(plVar6,puVar7[1]);
		}
		return (bool)(bVar2 & 1);
	}
}

// Namespace: Wardraft.Network
[DefaultExecutionOrder(-50)]
public class FusionCombatNetwork : MonoBehaviour, ICombatTransport, ILeaverTransport, ICombatSessionId, ICombatPoseSource // TypeDefIndex: 403
{
	// Fields
	[CompilerGenerated]
	private CombatNetwork <Core>k__BackingField; // 0x20
	private NetworkRunner seenRunner; // 0x28

	// Properties
	public CombatNetwork Core { get; set; }
	private FusionSession Session { get; }
	public bool Online { get; }
	public int LocalActor { get; }
	public string SessionId { get; }

	// Methods

	public bool TryNetworkedHead(int actor, out Vector3 head)
	{
		float fVar1;
		bool bVar2;
		Wardraft_Network_NetworkedPlayer_o *x;
		ulong uVar3;
		Wardraft_Network_PlayerPoseSync_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Vector3_o *extraout_x1_01;
		UnityEngine_Vector3_o *method_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Fusion_NetworkObject_o *pFVar5;
		System_String_o *x_00;
		Fusion_NetworkRunner_o *exists;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar8;

		method_00 = (ulong)(uint)actor;
		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar4.zeroVector).y;
		fVar6 = (pUVar4.zeroVector).z;
		head.x = (pUVar4.zeroVector).x;
		head.y = fVar1;
		head.z = fVar6;
		bVar2 = Wardraft_Network_FusionCombatNetwork.get_Online(this,method_00);
		if (bVar2) {
			if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Network_NetworkedPlayer.Find(actor);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar1 = (pUVar4.zeroVector).y;
				fVar6 = (pUVar4.zeroVector).z;
				head.x = (pUVar4.zeroVector).x;
				head.y = fVar1;
				head.z = fVar6;
				pFVar5 = x._object;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pFVar5,null);
				if (!bVar2) {
					pFVar5 = x._object;
					if (pFVar5 == null) {
		LAB_0277edcc:
						ThrowNullReferenceException();
					}
					exists = pFVar5._runner;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Implicit(exists);
					if (bVar2) {
						if (pFVar5._runner == null) goto LAB_0277edcc;
						uVar3 = func_0x026bdfb8(pFVar5._runner,pFVar5,0);
						if ((uVar3 & 1) != 0) {
							x_00 = x.cachedCode;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(x_00,null);
							if (!bVar2) {
								__this_00 = x.cachedCode;
								if (__this_00 != null) {
									method_01 = head;
									pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar1 = (pUVar4.zeroVector).y;
									fVar6 = (pUVar4.zeroVector).z;
									head.x = (pUVar4.zeroVector).x;
									head.y = fVar1;
									head.z = fVar6;
									bVar2 = Wardraft_Network_PlayerPoseSync.get_Valid(__this_00,method_01);
									if ((bVar2) && (WVar8 = Wardraft_Network_PlayerPoseSync.get_HeadPose(__this_00,method_02), WVar8._8_8_ >> 0x20 != 0)) {
										__this_01 = UnityEngine_Component.get_transform(__this_00);
										UVar7 = UnityEngine_Transform.TransformPoint(__this_01,(float)WVar8.x * 0.00048828125, (float)WVar8.y * 0.00048828125,(float)WVar8.z * 0.00048828125);
										bVar2 = true;
										head.x = UVar7.x;
										head.y = UVar7.y;
										head.z = UVar7.z;
									}
									else {
										bVar2 = false;
									}
									return bVar2;
								}
								goto LAB_0277edcc;
							}
						}
					}
				}
				return false;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public CombatNetwork get_Core()
	{
		return this._Core_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Core(CombatNetwork value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o **ppWVar4;

		ppWVar4 = &this._Core_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		MethodInfo *extraout_x1;
		Wardraft_Combat_CombatNetwork_o **ppWVar4;

		__this_00 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		Wardraft_Combat_CombatNetwork.ctor(__this_00,this,"CombatNetwork");
		ppWVar4 = &this._Core_k__BackingField;
		*ppWVar4 = __this_00;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_NetworkRunner__int__byte__byte____o *value;
		Wardraft_Combat_CombatNetwork_o **ppWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;

		value =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo,method);
		System_Action<object,_int,_byte,_object>.ctor(value,this, (longlong)Method_Wardraft_Network_FusionCombatNetwork_OnReceived__, 0x0);
		method_00 = extraout_x1_00;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		Wardraft_Network_FusionMessages.remove_Received(value,method_00);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_CombatNetwork._Main_k__BackingField != this._Core_k__BackingField) {
			return;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar4 = &Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		*ppWVar4 = 0x0;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void SendLeaver(CombatLeaverMessage kind, byte[] payload)
	{
		int iVar1;
		ulonglong uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		Fusion_PlayerRef_o target;
		Fusion_PlayerRef_o FVar5;
		Wardraft_Network_FusionSession_o *__this_00;
		Wardraft_Network_FusionMessages_c *pWVar7;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		MethodInfo *pMVar8;
		MethodInfo *method_00;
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
		MethodInfo *pMVar6;

		pMVar8 = (ulong)kind;
		pMVar6 = pMVar8;
		__this_00 = Wardraft_Network_FusionCombatNetwork.get_Session(this,pMVar6);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar4) {
			bVar4 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00,method_00);
			if (bVar4) {
				__this_01 = __this_00._Runner_k__BackingField;
				if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				target = Fusion_PlayerRef.get_None();
				pMVar6 = (ulong)(uint)target.Raw;
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo);
				}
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
						pWVar7 = Wardraft_Network_FusionMessages_TypeInfo;
						Wardraft_Network_FusionMessages._MessagesSent_k__BackingField = iVar1 + 1;
						if ((pWVar7._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						if (payload == null) goto LAB_02747df0;
						uVar2 = payload.Length;
						iVar1 = pWVar7.static_fields._BytesSent_k__BackingField;
						if ((pWVar7._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						pWVar7.static_fields._BytesSent_k__BackingField = iVar1 + (int)uVar2;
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
								Wardraft_Network_FusionMessages.RpcReliable(__this_01,kind,payload,&FStack_120,pMVar6);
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
								Wardraft_Network_FusionMessages.RpcReliableTo(__this_01,target,kind,payload,&FStack_100,in_x5);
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
							pWVar7 = Wardraft_Network_FusionMessages_TypeInfo;
							pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
							Wardraft_Network_FusionMessages._LargeSent_k__BackingField = iVar1 + 1;
							if (pSVar10 == null) goto LAB_02747df0;
							if ((uint)pSVar10.Length <= (uint)kind) {
		LAB_02747df4:
								ThrowIndexOutOfRangeException();
							}
							if (pMVar8[(long)pSVar10.m_Items] == (MethodInfo)0x0) {
								if ((pWVar7._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
									if (pSVar10 == null) goto LAB_02747df0;
								}
								if ((uint)pSVar10.Length <= (uint)kind) goto LAB_02747df4;
								pMVar8[(long)pSVar10.m_Items] = (MethodInfo)0x1;
								abStack_54[0] = kind;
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
								Wardraft_Network_FusionMessages.RpcLarge(__this_01,kind,payload,&FStack_e0,pMVar6);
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
								Wardraft_Network_FusionMessages.RpcLargeTo(__this_01,target,kind,payload,&FStack_c0,in_x5);
							}
						}
					}
				}
				return;
			}
		}
		return;
	}

	private void Update()
	{
		uint uVar1;
		UnityEngine_Vector3_array *p;
		float n;
		bool bVar2;
		int iVar3;
		Wardraft_Network_FusionSession_o *pWVar4;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_03;
		UnityEngine_Quaternion_array *payload;
		UnityEngine_Quaternion_array *q;
		MethodInfo *in_x4;
		char cVar6;
		System_Int32_array *pSVar7;
		long lVar8;
		Fusion_NetworkRunner_o *x;
		System_Collections_Generic_List_int__o *__this_02;
		Fusion_NetworkRunner_o *y;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Vector3___o *__this_03;
		Wardraft_Combat_CorpseView_o *x_00;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o item2;
		undefined1 auVar13 [16];
		undefined1 auStack_148 [8];
		void *pvStack_140;
		Il2CppObject *pIStack_138;
		undefined1 auStack_130 [48];
		UnityEngine_Quaternion_o UStack_100;
		undefined1 auStack_f0 [8];
		undefined8 uStack_e8;
		Il2CppObject *apIStack_e0 [2];
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Il2CppObject *pIStack_c0;
		UnityEngine_Vector3_array *pUStack_b8;
		UnityEngine_Quaternion_array *pUStack_b0;
		undefined8 uStack_a8;
		UnityEngine_Quaternion_o UStack_a0;

		auVar13._8_8_ = method;
		auVar13._0_8_ = this;
		pWVar4 = Wardraft_Network_FusionCombatNetwork.get_Session(auVar13._0_8_,auVar13._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
		x = 0x0;
		if (bVar2) {
			pWVar4 = Wardraft_Network_FusionCombatNetwork.get_Session(0x1,method_00);
			if (pWVar4 == null) goto LAB_02747ed8;
			x = pWVar4._Runner_k__BackingField;
		}
		y = this.seenRunner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		payload = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x,y);
		if (bVar2) {
			this.seenRunner = x;
			func_0x026009b8(&this.seenRunner,x);
			if (this._Core_k__BackingField == null) goto LAB_02747ed8;
			Wardraft_Combat_CombatNetwork.ClearLeaverBodies(this._Core_k__BackingField);
		}
		__this_00 = this._Core_k__BackingField;
		if (__this_00 == null) {
		LAB_02747ed8:
			ThrowNullReferenceException();
		}
		pMVar5 = 0x0;
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(__this_00,pMVar5);
		pMVar5 = extraout_x1_01;
		if ((__this_00.wasOnline != bVar2) && (__this_00.wasOnline = bVar2, bVar2)) {
			__this_00._LocalDead_k__BackingField = false;
			__this_00._LocalHealth_k__BackingField = __this_00.maxHealth;
			__this_00._LastDamageTime_k__BackingField = -1000.0;
			if (__this_00.Stats == null) {
		LAB_02bc760c:
				ThrowNullReferenceException();
			}
			Wardraft_Combat_MatchStats.Clear(__this_00.Stats);
			if (__this_00.confirmedShots == null) goto LAB_02bc760c;
			System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>.Clear(__this_00.confirmedShots,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>_Clear__);
			if (__this_00.earlyStates == null) goto LAB_02bc760c;
			System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.Clear(__this_00.earlyStates,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_Clear__);
			if (__this_00.remoteLife == null) goto LAB_02bc760c;
			System_Collections_Generic_Dictionary<int,_int>.Clear(__this_00.remoteLife, Method_System_Collections_Generic_Dictionary<int,_int>_Clear__);
			if (__this_00.Grenades == null) goto LAB_02bc760c;
			Wardraft_Combat_GrenadeLedger.Reset(__this_00.Grenades);
			__this_00._LocalLife_k__BackingField = 1;
			fVar11 = UnityEngine_Time.get_unscaledTime();
			__this_00.nextHeartbeat = fVar11 + 4.0;
			Wardraft_Combat_CombatNetwork.ClearLeaverBodies(__this_00,method_01);
			pMVar5 = Method_System_Array_Empty<byte>__;
			lVar8 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
			if (lVar8 == 0) {
				func_0x025e3510(Method_System_Array_Empty<byte>__);
				lVar8 = *(long *)(pMVar5 + 0x38);
			}
			lVar8 = *(long *)(lVar8 + 0x10);
			if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
				lVar8 = func_0x025e34b4();
			}
			if (*(int *)(lVar8 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar8 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
			if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
				lVar8 = func_0x025e34b4();
			}
			payload = **(undefined8 **)(lVar8 + 0xb8);
			Wardraft_Combat_CombatNetwork.Send(__this_00,0xa5,payload,0,in_x4);
			pMVar5 = extraout_x1_02;
		}
		Wardraft_Combat_CombatNetwork.HookItems(__this_00,pMVar5);
		Wardraft_Combat_CombatNetwork.TickRegen(__this_00,method_02);
		Wardraft_Combat_CombatNetwork.TickHeartbeat(__this_00,method_03);
		Wardraft_Combat_CombatNetwork.TickLeavers(__this_00,method_04);
		Wardraft_Combat_CombatNetwork.TickCorpseStream(__this_00,method_05);
		pMVar5 = extraout_x1_03;
		auStack_f0 = (undefined1  [8])0x0;
		uStack_e8._0_4_ = 0;
		uStack_e8._4_4_ = 0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		pUStack_b0 = 0x0;
		UStack_a0.z = 0.0;
		UStack_a0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		pUStack_b8 = 0x0;
		pIStack_c0 = 0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		auStack_d0 = (undefined1  [8])0x0;
		apIStack_e0[0] = 0x0;
		Wardraft_Combat_CombatNetwork.TickHeadRest(__this_00,pMVar5);
		if (__this_00.pendingLateCorpses != null) {
			iVar3 = System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.get_Count(__this_00.pendingLateCorpses,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_get_Count__);
			if (iVar3 != 0) {
				if (__this_00.pendingLateCorpses == null) goto LAB_02bc4570;
				System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.GetEnumerator(auStack_130, __this_00.pendingLateCorpses,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_GetEnumerator__);
				__this_02 = 0x0;
				uStack_c8 = (void *)auStack_130._8_8_;
				auStack_d0 = (undefined1  [8])auStack_130._0_8_;
				pUStack_b8 = auStack_130._24_8_;
				pIStack_c0 = auStack_130._16_8_;
				uStack_a8._0_4_ = (float)auStack_130._40_4_;
				uStack_a8._4_4_ = (float)auStack_130._44_4_;
				pUStack_b0 = auStack_130._32_8_;
				UStack_a0.z = UStack_100.z;
				UStack_a0.w = UStack_100.w;
				UStack_a0.x = UStack_100.x;
				UStack_a0.y = UStack_100.y;
				while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>_MoveNext__), q = pUStack_b0, p = pUStack_b8, bVar2) {
					fVar11 = pIStack_c0._0_4_;
					n = (float)uStack_a8;
					fVar10 = uStack_a8._4_4_;
					fVar12 = UStack_a0.x;
					fVar9 = UnityEngine_Time.get_time();
					__this_01 = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,(int)fVar11,payload);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					payload = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
					if (bVar2) {
						x_00 = __this_01.corpse;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						payload = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
						if (!bVar2) goto LAB_02bc4280;
						cVar6 = __this_01.corpse.active;
					}
					else {
		LAB_02bc4280:
						cVar6 = '\0';
					}
					fVar9 = fVar9 - fVar12;
					if ((10.0 < fVar9) || (cVar6 != '\0')) {
		LAB_02bc4420:
						if (__this_02 == null) {
							__this_02 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
							System_Collections_Generic_List<int>.ctor(__this_02, Method_System_Collections_Generic_List<int>__ctor__);
						}
						pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar7 = __this_02._items;
						__this_02._version = __this_02._version + 1;
						uVar1 = __this_02._size;
						if (uVar1 < (uint)pSVar7.Length) goto LAB_02bc4474;
						payload = *(UnityEngine_Quaternion_array **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<int>.AddWithResize(__this_02,(int)fVar11,payload);
					}
					else {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						payload = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
						if (bVar2) {
							if ((3.0 < fVar9) && (__this_01._IsDead_k__BackingField == false)) goto LAB_02bc4420;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						payload = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
						if (bVar2) {
							if ((__this_01._IsDead_k__BackingField != false) && (bVar2 = Wardraft_Combat_PlayerCombatState.ShowLateCorpse(__this_01,p,q,(int)n,fVar10 + fVar9), payload = q, bVar2)) {
								__this_00._LateCorpsesShown_k__BackingField = __this_00._LateCorpsesShown_k__BackingField + 1;
								uVar1 = (uint)p.Length;
								fVar10 = p[0].x;
								fVar12 = p[0].y;
								fVar9 = p[0].z;
								__this_03 = __this_00.FinalLocked;
								if (1 < (int)n) {
									fVar10 = p[1].x;
									fVar12 = p[1].y;
									fVar9 = p[1].z;
								}
								auStack_148 = (undefined1  [8])0x0;
								pvStack_140 = (void *)0x0;
								pIStack_138 = 0x0;
								item2.y = fVar12;
								item2.x = fVar10;
								item2.z = fVar9;
								System_ValueTuple<Vector3,_Vector3>.ctor(auStack_148,p[0],item2, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
								if (__this_03 == null)
								{
									ThrowNullReferenceException();
								}
								auStack_130._8_8_ = pvStack_140;
								auStack_130._0_8_ = auStack_148;
								auStack_130._16_8_ = pIStack_138;
								payload = auStack_130;
								System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>.set_Item(__this_03,(int)fVar11,payload,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>_set_Item__);
								if (__this_02 == null) {
									__this_02 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(__this_02, Method_System_Collections_Generic_List<int>__ctor__);
								}
								pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar7 = __this_02._items;
								__this_02._version = __this_02._version + 1;
								uVar1 = __this_02._size;
								if (uVar1 < (uint)pSVar7.Length) {
		LAB_02bc4474:
									__this_02._size = uVar1 + 1;
									pSVar7[(int)uVar1] = (int)fVar11;
								}
								else {
									payload = *(UnityEngine_Quaternion_array **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(__this_02,(int)fVar11,payload);
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>_Dispose__);
				if (__this_02 != null) {
					System_Collections_Generic_List<int>.GetEnumerator(auStack_148,__this_02, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					uStack_e8 = pvStack_140;
					auStack_f0 = auStack_148;
					apIStack_e0[0] = pIStack_138;
					while (bVar2 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar2) {
						if (__this_00.pendingLateCorpses == null)
						{
							ThrowNullReferenceException();
						}
						System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.Remove(__this_00.pendingLateCorpses,(int)apIStack_e0[0]._0_4_,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_Remove__);
					}
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				}
			}
			return;
		}
		LAB_02bc4570:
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

	public bool get_Online()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(auVar3._0_8_,auVar3._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session((ulong)bVar1,method_00);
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
		pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0;
		}
		pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session((ulong)bVar1,method_00);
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

	public string get_SessionId()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		Wardraft_Network_FusionCombatNetwork_o *__this_00;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		undefined1 auVar4 [16];
		int iStack_14;

		auVar4._8_8_ = method;
		auVar4._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(auVar4._0_8_,auVar4._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(0x1,method_00);
			if (pWVar2 != null) {
				bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar2,method_01);
				if (!bVar1) {
					return "";
				}
				pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(0x1,method_02);
				if (pWVar2 != null) {
					__this_00 =  Wardraft_Network_FusionSession.get_SessionName(pWVar2,method_03);
					pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(__this_00,method_04);
					if (pWVar2 != null) {
						iStack_14 = pWVar2._SessionInstance_k__BackingField;
						pSVar3 = System_Int32.ToString((int)&iStack_14);
						pSVar3 = System_String.Concat(__this_00,"#",pSVar3);
						return pSVar3;
					}
				}
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	public bool IsActorInRoom(int actor)
	{
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		Fusion_PlayerRef_o FVar3;
		Wardraft_Network_FusionSession_o *pWVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar5;
		undefined1 auVar6 [16];

		pMVar5 = (ulong)(uint)actor;
		pWVar4 = Wardraft_Network_FusionCombatNetwork.get_Session(this,pMVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar5 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (!bVar1) {
			return false;
		}
		pWVar4 = Wardraft_Network_FusionCombatNetwork.get_Session(0x1,method_00);
		if (pWVar4 != null) {
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar4,method_01);
			if (!bVar1) {
				return false;
			}
			pWVar4 = Wardraft_Network_FusionCombatNetwork.get_Session((ulong)bVar1,method_02);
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
		}
		ThrowNullReferenceException();
	}

	public string GetPlayerName(int actor)
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		undefined1 auVar5 [16];
		int iStack_24;

		pMVar4 = (ulong)(uint)actor;
		iStack_24 = actor;
		pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(this,pMVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar4 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		pSVar3 = "";
		if (bVar1) {
			pWVar2 = Wardraft_Network_FusionCombatNetwork.get_Session(0x1,method_00);
			pSVar3 = Wardraft_Network_FusionSession.NickName(pWVar2,actor,pMVar4);
		}
		bVar1 = System_String.IsNullOrEmpty(pSVar3);
		if ((bVar1) && (pSVar3 = "", 0 < actor)) {
			pSVar3 = System_Int32.ToString((int)&iStack_24);
			pSVar3 = System_String.Concat("Player ",pSVar3);
		}
		return pSVar3;
	}

	public void Send(CombatMessage kind, byte[] payload, int targetActor = 0)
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

		pMVar7 = (ulong)kind;
		pMVar8 = pMVar7;
		__this_00 = Wardraft_Network_FusionCombatNetwork.get_Session(this,pMVar8);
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
								Wardraft_Network_FusionMessages.RpcReliable(__this_01,kind,payload,&FStack_120,pMVar8);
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
								Wardraft_Network_FusionMessages.RpcReliableTo(__this_01,target,kind,payload,&FStack_100,in_x5);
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
							if ((uint)pSVar10.Length <= (uint)kind) {
		LAB_02747df4:
								ThrowIndexOutOfRangeException();
							}
							if (pMVar7[(long)pSVar10.m_Items] == (MethodInfo)0x0) {
								if ((pWVar6._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
									if (pSVar10 == null) goto LAB_02747df0;
								}
								if ((uint)pSVar10.Length <= (uint)kind) goto LAB_02747df4;
								pMVar7[(long)pSVar10.m_Items] = (MethodInfo)0x1;
								abStack_54[0] = kind;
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
								Wardraft_Network_FusionMessages.RpcLarge(__this_01,kind,payload,&FStack_e0,pMVar8);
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
								Wardraft_Network_FusionMessages.RpcLargeTo(__this_01,target,kind,payload,&FStack_c0,in_x5);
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
		bool bVar1;
		byte bVar2;
		bool bVar3;
		ushort uVar4;
		int iVar5;
		Wardraft_Network_FusionSession_o *pWVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		Wardraft_Combat_PlayerCombatState_o *pWVar8;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar9;
		System_Byte_array *method_02;
		MethodInfo *method_03;
		UnityEngine_Vector3_StaticFields *pUVar10;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__bool__int__float__ulong__float___o *__this_00;
		uint uVar11;
		Fusion_NetworkRunner_o *y;
		Wardraft_Combat_GrenadeLedger_o *__this_01;
		float respawnDelay;
		double now;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		undefined1 auVar16 [16];
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_d0;
		bool abStack_a4 [4];
		Wardraft_Network_Items_NetReader_o WStack_a0;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_90;

		auVar16._8_8_ = runner;
		auVar16._0_8_ = this;
		pWVar6 = Wardraft_Network_FusionCombatNetwork.get_Session(auVar16._0_8_,auVar16._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar1) {
			return;
		}
		pWVar6 = Wardraft_Network_FusionCombatNetwork.get_Session(0x0,method_00);
		if (pWVar6 != null) {
			y = pWVar6._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(runner,y);
			if (bVar1) {
				return;
			}
			if ((code & 0xfe) == 0xd2) {
				pWVar7 = this._Core_k__BackingField;
				if (pWVar7 != null) {
					iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar7,(ulong)code);
					if (iVar5 != sender) {
						pMVar9 = 0x0;
						Wardraft_Network_Items_NetReader.ctor(&stack0xffffffffffffffc0,payload);
						if (code == 0xd3) {
							iVar5 = Wardraft_Network_Items_NetReader.Int(&stack0xffffffffffffffc0);
							Wardraft_Combat_CombatNetwork.OnLeaverGone(pWVar7,iVar5,pMVar9);
						}
						else if (code == 0xd2) {
							Wardraft_Combat_CombatNetwork.ReadLeaverDamaged(pWVar7,&stack0xffffffffffffffc0,pMVar9);
						}
					}
					return;
				}
			}
			else {
				uVar11 = (uint)code;
				if (8 < (byte)(code + 0x5f)) {
					if (0x2c < uVar11 - 0xaa) {
						return;
					}
					if ((1L << ((ulong)(uVar11 - 0xaa) & 0x3f) & 0x140000000201U) == 0) {
						return;
					}
				}
				pWVar7 = this._Core_k__BackingField;
				if (pWVar7 != null) {
					pMVar9 = (ulong)uVar11;
					method_03 = 0x0;
					method_02 = payload;
					WStack_a0.data = 0x0;
					WStack_a0.position = 0;
					WStack_a0.failed = false;
					WStack_a0._13_3_ = 0;
					abStack_a4[0] = false;
					bVar1 = Wardraft_Combat_CombatNetwork.get_Online(pWVar7,pMVar9);
					if ((bVar1) && (iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar7,method_01), iVar5 != sender)) {
						pMVar9 = 0x0;
						Wardraft_Network_Items_NetReader.ctor(&WStack_a0,payload);
						switch(uVar11) {
						case 0xa1:
							Wardraft_Combat_CombatNetwork.ReadHit(pWVar7,&WStack_a0,sender,method_02);
							break;
						case 0xa2:
							Wardraft_Combat_CombatNetwork.ReadDamaged(pWVar7,&WStack_a0,sender,method_02);
							break;
						case 0xa3:
							bVar2 = Wardraft_Network_Items_NetReader.Byte(&WStack_a0);
							uVar4 = Wardraft_Network_Items_NetReader.UShort(&WStack_a0);
							bVar1 = Wardraft_Network_Items_NetReader.Bool(&WStack_a0);
							if (bVar1) {
								UVar15 = Wardraft_Network_Items_NetReader.Vector3(&WStack_a0);
								fVar12 = UVar15.x + (pWVar7._WorldOrigin_k__BackingField).x;
								fVar13 = UVar15.y + (pWVar7._WorldOrigin_k__BackingField).y;
								fVar14 = UVar15.z + (pWVar7._WorldOrigin_k__BackingField).z;
							}
							else {
								pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar12 = (pUVar10.zeroVector).x;
								fVar13 = (pUVar10.zeroVector).y;
								fVar14 = (pUVar10.zeroVector).z;
							}
							bVar3 = Wardraft_Network_Items_NetReader.get_HasMore(&WStack_a0);
							if (bVar3) {
								iVar5 = Wardraft_Network_Items_NetReader.Int(&WStack_a0);
								pMVar9 = extraout_x1_01;
							}
							else {
								iVar5 = 0;
								pMVar9 = extraout_x1_00;
							}
							if (WStack_a0.failed == false) {
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar9 = extraout_x1_02;
								}
								if ((Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat != false) || (bVar3 = Wardraft_Combat_CombatNetwork.StaleLife(pWVar7,sender,iVar5,abStack_a4,method_03), pMVar9 = extraout_x1_03, !bVar3)) {
									__this_01 = pWVar7.Grenades;
									now = Wardraft_Combat_CombatNetwork.LedgerNow(pWVar7,pMVar9);
									if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									respawnDelay = Wardraft_Combat_LocalPlayerLife.get_RespawnDelay();
									if (__this_01 == null) {
		code_r0x02bce3a0:
										ThrowNullReferenceException();
									}
									pMVar9 = 0x0;
									Wardraft_Combat_GrenadeLedger.Respawned(__this_01,sender,now,respawnDelay);
									pWVar8 = Wardraft_Combat_CombatNetwork.FindPlayer(pWVar7,sender,pMVar9);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Inequality(pWVar8,null);
									if (bVar3) {
										if (pWVar8 == null) goto code_r0x02bce3a0;
										Wardraft_Combat_PlayerCombatState.SetHealth(pWVar8,(uint)bVar2);
										UVar15.y = fVar13;
										UVar15.x = fVar12;
										UVar15.z = fVar14;
										Wardraft_Combat_PlayerCombatState.Respawn(pWVar8,(float)uVar4 / 1000.0,bVar1,UVar15);
									}
									else {
										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat == false) {
											__this_00 = pWVar7.earlyStates;
											fVar12 = UnityEngine_Time.get_time();
											SStack_d0.Item3 = 0;
											SStack_d0.Item4 = 0.0;
											SStack_d0.Item1 = 0;
											SStack_d0.Item2 = false;
											SStack_d0._5_3_ = 0;
											SStack_d0.Item6 = 0.0;
											SStack_d0._28_4_ = 0;
											SStack_d0.Item5 = 0;
											System_ValueTuple<int,_bool,_int,_float,_ulong,_float>.ctor(&SStack_d0,(uint)bVar2,false,0,(float)uVar4 / 1000.0,0,fVar12,  Method_System_ValueTuple<int,_bool,_int,_float,_ulong,_float>__ctor__);
											if (__this_00 == null) goto code_r0x02bce3a0;
											SStack_90.Item3 = SStack_d0.Item3;
											SStack_90.Item4 = SStack_d0.Item4;
											SStack_90.Item1 = SStack_d0.Item1;
											SStack_90.Item2 = SStack_d0.Item2;
											SStack_90._5_3_ = SStack_d0._5_3_;
											SStack_90.Item6 = SStack_d0.Item6;
											SStack_90._28_4_ = SStack_d0._28_4_;
											SStack_90.Item5 = SStack_d0.Item5;
											System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.set_Item(__this_00,sender,&SStack_90,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_set_Item__);
											if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar5 = Wardraft_Combat_CombatNetwork. _EarlyRespawnsKept_k__BackingField;
											if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Combat_CombatNetwork. _EarlyRespawnsKept_k__BackingField = iVar5 + 1;
										}
									}
								}
							}
							break;
						case 0xa4:
							pWVar8 = Wardraft_Combat_CombatNetwork.FindPlayer(pWVar7,sender,pMVar9);
							if (pWVar8 != null) {
								Wardraft_Combat_PlayerCombatState.EndProtection(pWVar8);
							}
							break;
						case 0xa5:
							Wardraft_Combat_CombatNetwork.SendState(pWVar7,sender,pMVar9);
							Wardraft_Combat_CombatNetwork.SendCorpseToNewcomer(pWVar7,sender,pMVar9);
							break;
						case 0xa6:
							Wardraft_Combat_CombatNetwork.ReadState(pWVar7,&WStack_a0,sender,method_02);
							break;
						case 0xa7:
							Wardraft_Combat_CombatNetwork.ReadExplosion(pWVar7,&WStack_a0,sender,method_02);
							break;
						case 0xa8:
							Wardraft_Combat_CombatNetwork.ReadGrenadeArmed(pWVar7,&WStack_a0,(int)pMVar9,method_02);
							break;
						case 0xa9:
							Wardraft_Combat_CombatNetwork.ReadGrenadeFuse(pWVar7,&WStack_a0,sender,method_02);
							break;
						case 0xaa:
							Wardraft_Combat_CombatNetwork.ReadKillPredicted(pWVar7,&WStack_a0,sender,method_02);
							break;
						case 0xab:
						case 0xac:
						case 0xad:
						case 0xae:
						case 0xaf:
						case 0xb0:
						case 0xb1:
						case 0xb2:
							break;
						case 0xb3:
							bVar2 = Wardraft_Network_Items_NetReader.Byte(&WStack_a0);
							Wardraft_Network_Items_NetReader.Bool(&WStack_a0);
							pWVar8 = Wardraft_Combat_CombatNetwork.FindPlayer(pWVar7,sender,pMVar9);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
							if ((bVar1) && (WStack_a0.failed == false)) {
								if (pWVar8 == null) goto code_r0x02bce3a0;
								if (pWVar8._IsDead_k__BackingField == false) {
									Wardraft_Combat_PlayerCombatState.SetHealth(pWVar8,(uint)bVar2);
								}
							}
							break;
						default:
							if (uVar11 == 0xd4) {
								Wardraft_Combat_CombatNetwork.ReadCorpseHit(pWVar7,&WStack_a0,(int)pMVar9,method_02);
							}
							else if (uVar11 == 0xd6) {
								Wardraft_Combat_CombatNetwork.OnCorpsePose(pWVar7,sender,payload,method_02);
							}
						}
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[CompilerGenerated]
	private int <Awake>b__5_0()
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

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		pWVar3 = Wardraft_Network_FusionCombatNetwork.get_Session(auVar7._0_8_,auVar7._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar2) {
			return -1;
		}
		pWVar3 = Wardraft_Network_FusionCombatNetwork.get_Session((ulong)bVar2,method_00);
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

	[CompilerGenerated]
	private int <Awake>b__5_1()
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
		pWVar3 = Wardraft_Network_FusionCombatNetwork.get_Session(auVar7._0_8_,auVar7._8_8_);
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
					goto LAB_02748c70;
				}
				dVar5 = 1.0;
			}
			else {
				if (dVar5 != -0.5) {
					in_stack_ffffffffffffffe8 = (double)(long)(dVar6 + -0.5);
					goto LAB_02748c70;
				}
				dVar5 = -1.0;
			}
			if (((long)in_stack_ffffffffffffffe8 & 1U) != 0) {
				in_stack_ffffffffffffffe8 = in_stack_ffffffffffffffe8 + dVar5;
			}
		LAB_02748c70:
			iVar1 = -0x80000000;
			if (in_stack_ffffffffffffffe8 != INFINITY) {
				iVar1 = (int)in_stack_ffffffffffffffe8;
			}
			return iVar1;
		}
		pWVar3 = Wardraft_Network_FusionCombatNetwork.get_Session((ulong)bVar2,method_00);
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
}

