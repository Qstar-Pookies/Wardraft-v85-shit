// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public class FusionPlayerSpawner : MonoBehaviour // TypeDefIndex: 411
{
	// Fields
	[Tooltip("The location of the player prefab")]
	public string PrefabLocation; // 0x20
	private FusionSession hooked; // 0x28
	private NetworkObject spawned; // 0x30

	// Methods

	private void Awake()
	{
		UnityEngine_GameObject_o *pUVar1;

		pUVar1 = UnityEngine_Component.get_gameObject(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		if (pcRam0000000005e1afa0 == (code *)0x0) {
			pcRam0000000005e1afa0 = (code *)func_0x026009d0(&UNK_0117ce9b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
		}
		(*pcRam0000000005e1afa0)(pUVar1);
		return;
	}

	private void Update()
	{
		System_Nullable_Vector3__o position;
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		System_Action_NetworkRunner__o *pSVar3;
		ulong uVar4;
		System_String_o *pSVar5;
		undefined8 *puVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 uVar7;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		MethodInfo *pMVar8;
		long lVar9;
		int *piVar10;
		Wardraft_Network_FusionSession_o **ppWVar11;
		Fusion_NetworkObject_o **ppFVar12;
		UnityEngine_ILogger_o *pUVar13;
		Wardraft_Network_FusionSession_o *pWVar14;
		Fusion_NetworkRunner_o *pFVar15;
		Wardraft_Network_NetworkedPlayer_o *x;
		Fusion_NetworkObject_o *pFVar16;
		Wardraft_Network_FusionSession_o *pWVar17;
		Fusion_NetworkRunner_o *exists;
		System_Nullable_Quaternion__o SStack_90;
		System_Nullable_PlayerRef__o SStack_70;
		System_Nullable_Quaternion__o SStack_68;
		System_Nullable_Vector3__o SStack_50;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar14 = Wardraft_Network_FusionSession._Main_k__BackingField;
		ppWVar11 = &this.hooked;
		pWVar17 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar14,pWVar17);
		if (bVar1) {
			return;
		}
		pWVar17 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar17,null);
		if (bVar1) {
			pWVar17 = this.hooked;
			pSVar3 =  func_0x02600c80(System_Action<NetworkRunner>_TypeInfo);
			pMVar8 = Method_Wardraft_Network_FusionPlayerSpawner_OnLocalJoined__;
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionPlayerSpawner_OnLocalJoined__, 0x0);
			if (pWVar17 == null) goto LAB_02752ffc;
			Wardraft_Network_FusionSession.remove_LocalJoined(pWVar17,pSVar3,pMVar8);
		}
		*ppWVar11 = pWVar14;
		func_0x026009b8(ppWVar11,pWVar14);
		pWVar14 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar14,null);
		if (!bVar1) {
			return;
		}
		pWVar14 = this.hooked;
		pSVar3 = func_0x02600c80(System_Action<NetworkRunner>_TypeInfo);
		pMVar8 = Method_Wardraft_Network_FusionPlayerSpawner_OnLocalJoined__;
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionPlayerSpawner_OnLocalJoined__, 0x0);
		if (pWVar14 == null) {
		LAB_02752ffc:
			ThrowNullReferenceException();
		}
		Wardraft_Network_FusionSession.add_LocalJoined(pWVar14,pSVar3,pMVar8);
		if (*ppWVar11 == null) goto LAB_02752ffc;
		pFVar15 = (*ppWVar11)._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar15,null);
		if (!bVar1) {
			return;
		}
		if ((*ppWVar11 == null) || (pFVar15 = (*ppWVar11)._Runner_k__BackingField, pFVar15 == null)) goto LAB_02752ffc;
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pFVar15);
		if (!bVar1) {
			return;
		}
		if (*ppWVar11 == null) goto LAB_02752ffc;
		x = (*ppWVar11).LocalPlayer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			return;
		}
		pFVar16 = this.spawned;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar16,null);
		if (!bVar1) {
			return;
		}
		if ((*ppWVar11 == null) || (pFVar15 = (*ppWVar11)._Runner_k__BackingField, pFVar15 == null)) goto LAB_02752ffc;
		FVar2 = Fusion_NetworkRunner.get_LocalPlayer(pFVar15);
		bVar1 = Fusion_NetworkRunner.IsPlayerValid(pFVar15,FVar2);
		if (!bVar1) {
			return;
		}
		if (*ppWVar11 == null) goto LAB_02752ffc;
		pFVar15 = (*ppWVar11)._Runner_k__BackingField;
		ppFVar12 = &this.spawned;
		pFVar16 = *ppFVar12;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar16,null);
		if (bVar1) {
			pFVar16 = *ppFVar12;
			if (pFVar16 == null) goto LAB_02753458;
			exists = pFVar16._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			if (bVar1) {
				if (pFVar16._runner == null) goto LAB_02753458;
				uVar4 = func_0x026bdfb8(pFVar16._runner,pFVar16,0);
				if ((uVar4 & 1) != 0) {
					return;
				}
			}
		}
		pFVar16 =  UnityEngine_Resources.Load<object>(this.PrefabLocation, Method_UnityEngine_Resources_Load<NetworkObject>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar16,null);
		if (bVar1) {
			pSVar5 = System_String.Concat("[Network] Player prefab '",this.PrefabLocation,"' (with a NetworkObject) not found in Resources.");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			uVar7 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar7 = extraout_x1_04;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar13 = UnityEngine_Debug.s_Logger;
			lVar9 = *(long *)pUVar13;
			uVar4 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar4 != 0) {
				piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar10 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar6 = (undefined8 *)(lVar9 + (long)(*piVar10 + 3) * 0x10 + 0x138);
						goto LAB_054392a0;
					}
					uVar4 = uVar4 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar4 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
			(*(code *)*puVar6)(pUVar13,0,pSVar5,puVar6[1]);
			return;
		}
		SStack_50.hasValue = false;
		SStack_50._1_3_ = 0;
		SStack_50.value.x = 0.0;
		SStack_50.value.y = 0.0;
		SStack_50.value.z = 0.0;
		System_Nullable<Vector3>.ctor(&SStack_50,UnityEngine_Vector3.zeroVector, Method_System_Nullable<Vector3>__ctor__);
		SStack_68.hasValue = false;
		SStack_68._1_3_ = 0;
		SStack_68.value.x = 0.0;
		SStack_68.value.y = 0.0;
		SStack_68.value.z = 0.0;
		SStack_68.value.w = 0.0;
		System_Nullable<Quaternion>.ctor(&SStack_68,UnityEngine_Quaternion.identityQuaternion, Method_System_Nullable<Quaternion>__ctor__);
		if (pFVar15 != null) {
			FVar2 = Fusion_NetworkRunner.get_LocalPlayer(pFVar15);
			SStack_70.hasValue = false;
			SStack_70._1_3_ = 0;
			SStack_70.value.Raw = 0;
			System_Nullable<PlayerRef>.ctor(&SStack_70,FVar2,Method_System_Nullable<PlayerRef>__ctor__);
			position.value.y = SStack_50.value.y;
			position.value.z = SStack_50.value.z;
			position.hasValue = SStack_50.hasValue;
			position._1_3_ = SStack_50._1_3_;
			position.value.x = SStack_50.value.x;
			SStack_90.value.y = SStack_68.value.y;
			SStack_90.value.z = SStack_68.value.z;
			SStack_90.hasValue = SStack_68.hasValue;
			SStack_90._1_3_ = SStack_68._1_3_;
			SStack_90.value.x = SStack_68.value.x;
			SStack_90.value.w = SStack_68.value.w;
			pFVar16 = Fusion_NetworkRunner.Spawn(pFVar15,pFVar16,position,&SStack_90,SStack_70, 0x0,0);
			*ppFVar12 = pFVar16;
			func_0x026009b8(ppFVar12,pFVar16);
			return;
		}
		LAB_02753458:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		System_Action_NetworkRunner__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__o *pSVar5;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_NetworkRunner__o **ppSVar6;
		Wardraft_Network_FusionSession_o *pWVar7;
		System_Action_NetworkRunner__o *source;

		pWVar7 = this.hooked;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar2) {
			pWVar7 = this.hooked;
			__this_00 = func_0x02600c80(System_Action<NetworkRunner>_TypeInfo);
			System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Network_FusionPlayerSpawner_OnLocalJoined__, 0x0);
			ppSVar6 = &pWVar7.LocalJoined;
			source = *ppSVar6;
			do {
				pSVar3 = System_Delegate.Remove(source,__this_00);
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
				pSVar5 = func_0x025c3720(ppSVar6,lVar4,source);
				bVar2 = source != pSVar5;
				source = pSVar5;
			} while (bVar2);
			return;
		}
		return;
	}

	private void OnLocalJoined(NetworkRunner runner)
	{
		System_Nullable_Vector3__o position;
		bool bVar1;
		Fusion_PlayerRef_o value;
		ulong uVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		int *piVar7;
		Fusion_NetworkObject_o **ppFVar8;
		UnityEngine_ILogger_o *pUVar9;
		Fusion_NetworkObject_o *pFVar10;
		Fusion_NetworkRunner_o *exists;
		System_Nullable_Quaternion__o SStack_90;
		System_Nullable_PlayerRef__o SStack_70;
		System_Nullable_Quaternion__o SStack_68;
		System_Nullable_Vector3__o SStack_50;

		ppFVar8 = &this.spawned;
		pFVar10 = *ppFVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar10,null);
		if (bVar1) {
			pFVar10 = *ppFVar8;
			if (pFVar10 == null) goto LAB_02753458;
			exists = pFVar10._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			if (bVar1) {
				if (pFVar10._runner == null) goto LAB_02753458;
				uVar2 = func_0x026bdfb8(pFVar10._runner,pFVar10,0);
				if ((uVar2 & 1) != 0) {
					return;
				}
			}
		}
		pFVar10 =  UnityEngine_Resources.Load<object>(this.PrefabLocation, Method_UnityEngine_Resources_Load<NetworkObject>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar10,null);
		if (bVar1) {
			pSVar3 = System_String.Concat("[Network] Player prefab '",this.PrefabLocation,"' (with a NetworkObject) not found in Resources.");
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
			uVar2 = (ulong)*(ushort *)(lVar6 + 0x12e);
			if (uVar2 != 0) {
				piVar7 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar4 = (undefined8 *)(lVar6 + (long)(*piVar7 + 3) * 0x10 + 0x138);
						goto LAB_054392a0;
					}
					uVar2 = uVar2 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar2 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
			(*(code *)*puVar4)(pUVar9,0,pSVar3,puVar4[1]);
			return;
		}
		SStack_50.hasValue = false;
		SStack_50._1_3_ = 0;
		SStack_50.value.x = 0.0;
		SStack_50.value.y = 0.0;
		SStack_50.value.z = 0.0;
		System_Nullable<Vector3>.ctor(&SStack_50,UnityEngine_Vector3.zeroVector, Method_System_Nullable<Vector3>__ctor__);
		SStack_68.hasValue = false;
		SStack_68._1_3_ = 0;
		SStack_68.value.x = 0.0;
		SStack_68.value.y = 0.0;
		SStack_68.value.z = 0.0;
		SStack_68.value.w = 0.0;
		System_Nullable<Quaternion>.ctor(&SStack_68,UnityEngine_Quaternion.identityQuaternion, Method_System_Nullable<Quaternion>__ctor__);
		if (runner != null) {
			value = Fusion_NetworkRunner.get_LocalPlayer(runner);
			SStack_70.hasValue = false;
			SStack_70._1_3_ = 0;
			SStack_70.value.Raw = 0;
			System_Nullable<PlayerRef>.ctor(&SStack_70,value,Method_System_Nullable<PlayerRef>__ctor__);
			position.value.y = SStack_50.value.y;
			position.value.z = SStack_50.value.z;
			position.hasValue = SStack_50.hasValue;
			position._1_3_ = SStack_50._1_3_;
			position.value.x = SStack_50.value.x;
			SStack_90.value.y = SStack_68.value.y;
			SStack_90.value.z = SStack_68.value.z;
			SStack_90.hasValue = SStack_68.hasValue;
			SStack_90._1_3_ = SStack_68._1_3_;
			SStack_90.value.x = SStack_68.value.x;
			SStack_90.value.w = SStack_68.value.w;
			pFVar10 = Fusion_NetworkRunner.Spawn(runner,pFVar10,position,&SStack_90,SStack_70, 0x0,0);
			*ppFVar8 = pFVar10;
			func_0x026009b8(ppFVar8,pFVar10);
			return;
		}
		LAB_02753458:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.PrefabLocation = "PhotonVR/Player";
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

