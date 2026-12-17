// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public class FusionMapNetwork : MonoBehaviour, IMapEventTransport // TypeDefIndex: 405
{
	// Fields
	private static FusionMapNetwork instance; // 0x0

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
		Wardraft_Network_FusionMapNetwork_StaticFields *pWVar4;
		Wardraft_Network_FusionMapNetwork_o *pWVar5;

		pWVar5 = Wardraft_Network_FusionMapNetwork.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FusionMapNetwork]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FusionMapNetwork>__);
			Wardraft_Network_FusionMapNetwork.instance = pWVar5;
			pWVar4 = Wardraft_Network_FusionMapNetwork_TypeInfo.static_fields;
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
		MethodInfo *extraout_x1;
		System_Action_NetworkRunner__int__byte__byte____o *a;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		Wardraft_Maps_MapEvents.Transport = this;
		func_0x026009b8(Wardraft_Maps_MapEvents_TypeInfo.static_fields,this);
		b = func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
		System_Action<object,_int,_byte,_object>.ctor(b,this, (longlong)Method_Wardraft_Network_FusionMapNetwork_OnReceived__, 0x0);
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
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_Maps_MapEvents_StaticFields *pWVar4;
		Wardraft_Network_FusionMapNetwork_o *x;

		value =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo,method);
		System_Action<object,_int,_byte,_object>.ctor(value,this, (longlong)Method_Wardraft_Network_FusionMapNetwork_OnReceived__, 0x0);
		method_00 = extraout_x1_00;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		Wardraft_Network_FusionMessages.remove_Received(value,method_00);
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Maps_MapEvents_TypeInfo.static_fields;
		if (pWVar4.Transport == this) {
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Maps_MapEvents_TypeInfo.static_fields;
			}
			pWVar4.Transport = 0x0;
			pWVar4 = Wardraft_Maps_MapEvents_TypeInfo.static_fields;
		}
		else {
			x = Wardraft_Network_FusionMapNetwork.instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,this);
			if (!bVar3) {
				return;
			}
			Wardraft_Network_FusionMapNetwork.instance = 0x0;
			pWVar4 = (Wardraft_Maps_MapEvents_StaticFields *) Wardraft_Network_FusionMapNetwork_TypeInfo.static_fields;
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

	public bool get_Online()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionMapNetwork.get_Session(auVar3._0_8_,auVar3._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		pWVar2 = Wardraft_Network_FusionMapNetwork.get_Session((ulong)bVar1,method_00);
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
		pWVar2 = Wardraft_Network_FusionMapNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0;
		}
		pWVar2 = Wardraft_Network_FusionMapNetwork.get_Session((ulong)bVar1,method_00);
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
		pWVar2 = Wardraft_Network_FusionMapNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0;
		}
		pWVar2 = Wardraft_Network_FusionMapNetwork.get_Session((ulong)bVar1,method_00);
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
		pWVar3 = Wardraft_Network_FusionMapNetwork.get_Session(auVar7._0_8_,auVar7._8_8_);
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
					goto LAB_0274af88;
				}
				dVar5 = 1.0;
			}
			else {
				if (dVar5 != -0.5) {
					in_stack_ffffffffffffffe8 = (double)(long)(dVar6 + -0.5);
					goto LAB_0274af88;
				}
				dVar5 = -1.0;
			}
			if (((long)in_stack_ffffffffffffffe8 & 1U) != 0) {
				in_stack_ffffffffffffffe8 = in_stack_ffffffffffffffe8 + dVar5;
			}
		LAB_0274af88:
			iVar1 = -0x80000000;
			if (in_stack_ffffffffffffffe8 != INFINITY) {
				iVar1 = (int)in_stack_ffffffffffffffe8;
			}
			return iVar1;
		}
		pWVar3 = Wardraft_Network_FusionMapNetwork.get_Session((ulong)bVar2,method_00);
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

	public void Send(MapEventCode code, byte[] payload, int targetActor)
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
		__this_00 = Wardraft_Network_FusionMapNetwork.get_Session(this,pMVar8);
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
		int iVar1;
		uint uVar2;
		Wardraft_Maps_MapEvents_Pending_o item;
		MethodInfo *pMVar3;
		bool bVar4;
		Wardraft_Network_FusionSession_o *pWVar5;
		undefined8 *puVar6;
		MethodInfo *method_00;
		System_Byte_array *method_01;
		long lVar7;
		Fusion_NetworkRunner_o *y;
		Wardraft_Maps_MapDoors_o *__this_00;
		Wardraft_Maps_MapBreakables_o *__this_01;
		System_Collections_Generic_List_MapEvents_Pending__o *__this_02;
		undefined1 auVar8 [16];
		System_Byte_array *pSStack_48;

		auVar8._8_8_ = runner;
		auVar8._0_8_ = this;
		method_01 = payload;
		pWVar5 = Wardraft_Network_FusionMapNetwork.get_Session(auVar8._0_8_,auVar8._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar4) {
			return;
		}
		pWVar5 = Wardraft_Network_FusionMapNetwork.get_Session(0x0,method_00);
		y = pWVar5._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(runner,y);
		if (0xb2 < code) {
			return;
		}
		if (code < 0xab) {
			return;
		}
		if (bVar4) {
			return;
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSStack_48 = 0x0;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Maps_MapEvents._ReceivedCount_k__BackingField;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Maps_MapEvents._ReceivedCount_k__BackingField = iVar1 + 1;
		if ((byte)(code + 0x51) < 4) {
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Maps_MapDoors._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar4) {
				if (__this_00 == null) goto LAB_02832578;
				if (__this_00._Ready_k__BackingField != false) {
					Wardraft_Maps_MapDoors.OnMessage(__this_00,sender,code,payload);
					return;
				}
			}
		}
		else {
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
			if (!bVar4) {
				if (__this_01 == null) goto LAB_02832578;
				if (__this_01._Ready_k__BackingField != false) {
					Wardraft_Maps_MapBreakables.OnMessage(__this_01,sender,code,payload,method_01);
					return;
				}
			}
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Maps_MapEvents.pending;
		if (__this_02 != null) {
			if (0xff < *(int *)(__this_02 + 0x18)) {
				return;
			}
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__this_02 = Wardraft_Maps_MapEvents.pending;
			}
			pSStack_48 = payload;
			func_0x026009b8(&pSStack_48,payload);
			pMVar3 = Method_System_Collections_Generic_List<MapEvents_Pending>_Add__;
			if (__this_02 != null) {
				item.code = code;
				item.sender = sender;
				item._5_3_ = 0;
				item.payload = pSStack_48;
				lVar7 = *(long *)(__this_02 + 0x10);
				*(int *)(__this_02 + 0x1c) = *(int *)(__this_02 + 0x1c) + 1;
				if (lVar7 != 0) {
					uVar2 = *(uint *)(__this_02 + 0x18);
					if (uVar2 < *(uint *)(lVar7 + 0x18)) {
						lVar7 = lVar7 + (long)(int)uVar2 * 0x10;
						*(uint *)(__this_02 + 0x18) = uVar2 + 1;
						puVar6 = (undefined8 *)(lVar7 + 0x28);
						*puVar6 = pSStack_48;
						*(ulong *)(lVar7 + 0x20) = (ulong)CONCAT14(code,sender);
						func_0x026009b8(puVar6,0);
						return;
					}
					System_Collections_Generic_List<MapEvents_Pending>.AddWithResize(__this_02,item, *(MethodInfo_36257F8 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					return;
				}
			}
		}
		LAB_02832578:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

