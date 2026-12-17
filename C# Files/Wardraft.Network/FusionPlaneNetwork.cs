// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FusionPlaneNetwork.<>c // TypeDefIndex: 409
{
	// Fields
	public static readonly FusionPlaneNetwork.<>c <>9; // 0x0
	public static Func<int> <>9__7_1; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_FusionPlaneNetwork___c_o *this;
		Wardraft_Network_FusionPlaneNetwork___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Network_FusionPlaneNetwork_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Network_FusionPlaneNetwork_<>c.__9 = this;
		pWVar4 = Wardraft_Network_FusionPlaneNetwork_<>c_TypeInfo.static_fields;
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

	internal int <Awake>b__7_1()
	{
		bool bVar1;
		Fusion_PlayerRef_o key;
		System_Nullable_int__o SVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar3;
		Fusion_NetworkRunner_o *pFVar4;
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return 0;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return 0;
		}
		if (pWVar3._Runner_k__BackingField == null) {
		LAB_02745390:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar3._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar3._Runner_k__BackingField == null) goto LAB_02745390;
		key = Fusion_NetworkRunner.get_LocalPlayer(pWVar3._Runner_k__BackingField);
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
		if (pWVar3.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar3.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar3._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar3._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar3._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar2 = Fusion_NetworkRunner.GetPlayerActorId(pWVar3._Runner_k__BackingField,FStack_28);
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
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar3._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar3._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar3.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar3.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar3.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar3.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Network
public class FusionPlaneNetwork : MonoBehaviour, IPlaneTransport // TypeDefIndex: 410
{
	// Fields
	private static FusionPlaneNetwork instance; // 0x0
	private const byte FirstCode = 190;
	private const byte LastCode = 199;
	private FusionSession hooked; // 0x20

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
		Wardraft_Network_FusionPlaneNetwork_StaticFields *pWVar4;
		Wardraft_Network_FusionPlaneNetwork_o *pWVar5;

		pWVar5 = Wardraft_Network_FusionPlaneNetwork.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FusionPlaneNetwork]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FusionPlaneNetwork>__);
			Wardraft_Network_FusionPlaneNetwork.instance = pWVar5;
			pWVar4 = Wardraft_Network_FusionPlaneNetwork_TypeInfo.static_fields;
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
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Action_NetworkRunner__int__byte__byte____o *value;
		System_Func_bool__o *__this_00;
		System_Func_bool__o **ppSVar3;
		System_Func_int__o *pSVar4;
		System_Func_int__o **ppSVar5;
		System_Func_int__string__o *__this_01;
		System_Action_object__o *__this_02;
		System_Delegate_o *pSVar6;
		long lVar7;
		System_Action_string__o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Network_FusionPlaneNetwork___c_o *object;
		System_Action_string__o *a;

		Wardraft_CargoPlane_PlaneEvents.Transport = this;
		func_0x026009b8(Wardraft_CargoPlane_PlaneEvents_TypeInfo.static_fields,this);
		value =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
		System_Action<object,_int,_byte,_object>.ctor(value,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnReceived__, 0x0);
		method_00 = extraout_x1;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		Wardraft_Network_FusionMessages.add_Received(value,method_00);
		__this_00 = func_0x02600c80(System_Func<bool>_TypeInfo);
		System_Func<bool>.ctor(__this_00,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_<Awake>b__7_0__, 0x0);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar3 = &Wardraft_CargoPlane_Destinations.Online;
		*ppSVar3 = __this_00;
		func_0x026009b8(ppSVar3,__this_00);
		pSVar4 = func_0x02600c80(System_Func<int>_TypeInfo);
		System_Func<int>.ctor(pSVar4,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_Count__,null);
		ppSVar5 = &Wardraft_CargoPlane_Destinations.PlayerCount;
		*ppSVar5 = pSVar4;
		func_0x026009b8(ppSVar5,pSVar4);
		__this_01 = func_0x02600c80(System_Func<int,_string>_TypeInfo);
		System_Func<int,_object>.ctor(__this_01,0x0, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_NameOf__,null);
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_PlayerNames.Custom = __this_01;
		func_0x026009b8(Wardraft_Combat_PlayerNames_TypeInfo.static_fields,__this_01);
		if ((Wardraft_Network_FusionPlaneNetwork_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Network_FusionPlaneNetwork_<>c.__9__7_1;
		if (pSVar4 == null) {
			if ((Wardraft_Network_FusionPlaneNetwork_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Network_FusionPlaneNetwork_<>c.__9;
			pSVar4 = func_0x02600c80(System_Func<int>_TypeInfo);
			System_Func<int>.ctor(pSVar4,object, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_<>c_<Awake>b__7_1__, 0x0);
			ppSVar5 = &Wardraft_Network_FusionPlaneNetwork_<>c.__9__7_1;
			*ppSVar5 = pSVar4;
			func_0x026009b8(ppSVar5,pSVar4);
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar5 = &Wardraft_Combat_PlayerNames.LocalActor;
		*ppSVar5 = pSVar4;
		func_0x026009b8(ppSVar5,pSVar4);
		__this_02 = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(__this_02,0x0, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnNameChanged__, 0x0);
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = Wardraft_Player_PlayerProfile.Changed;
		do {
			pSVar6 = System_Delegate.Combine(a,__this_02);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar6 == null) {
				lVar7 = 0;
			}
			else {
				lVar7 = func_0x02600b70(pSVar6,System_Action<string>_TypeInfo);
				if (lVar7 == 0) {
					ThrowInvalidCastException(pSVar6,pSVar1);
				}
			}
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 =  func_0x025c3720(&Wardraft_Player_PlayerProfile.Changed,lVar7,a);
			bVar2 = a != pSVar8;
			a = pSVar8;
		} while (bVar2);
		return;
	}

	private static string NameOf(int actor)
	{
		long lVar1;
		bool bVar2;
		Wardraft_Network_NetworkedPlayer_o *this;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o **ppSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Fusion_NetworkObject_o *pFVar6;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar7 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_NetworkedPlayer_TypeInfo,method);
		}
		this = Wardraft_Network_NetworkedPlayer.Find(actor);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar2) {
			if (this == null) goto LAB_02751428;
			bVar2 = Wardraft_Network_NetworkedPlayer.get_IsLocal(this);
			if (bVar2) {
				if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Player_PlayerProfile.get_HasName();
				if (bVar2) {
					if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Player_PlayerProfile.cachedName == null) {
						pSVar3 = UnityEngine_PlayerPrefs.GetString("Username","");
						pSVar4 = Wardraft_Player_NameRules.Display(pSVar3,method_00);
						pSVar3 = "";
						if (pSVar4 != null) {
							pSVar3 = pSVar4;
						}
						if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Player_PlayerProfile_TypeInfo);
						}
						ppSVar5 = &Wardraft_Player_PlayerProfile.cachedName;
						*ppSVar5 = pSVar3;
						func_0x026009b8(ppSVar5,pSVar3);
					}
					if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					return Wardraft_Player_PlayerProfile.cachedName;
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(this,null);
		if (!bVar2) {
			return 0x0;
		}
		if (this == null) {
		LAB_02751428:
			ThrowNullReferenceException();
		}
		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar6 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar6,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar6 = this._object;
			if (pFVar6 == null) {
		LAB_0277d3d4:
				ThrowNullReferenceException();
			}
			exists = pFVar6._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar6._runner == null) goto LAB_0277d3d4;
				auVar7 = func_0x026bdfb8(pFVar6._runner,pFVar6,0);
				pSVar3 = "";
				if ((auVar7._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetName(&FStack_d0,this,auVar7._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	private static void OnNameChanged(string name)
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_Network_FusionSession.SetUsername(name,method);
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_PlayerNames._Version_k__BackingField = iVar1 + 1;
		return;
	}

	private void Update()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Action_int__o *pSVar3;
		System_Action_o *pSVar4;
		System_Delegate_o *pSVar5;
		System_Action_o *pSVar6;
		MethodInfo *pMVar7;
		Wardraft_Network_FusionSession_o **ppWVar8;
		System_Action_o **ppSVar9;
		System_Action_o *a;
		Wardraft_Network_FusionSession_o *pWVar10;
		undefined1 auVar11 [16];

		auVar11._8_8_ = method;
		auVar11._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar11._0_8_,auVar11._8_8_);
		ppWVar8 = &this.hooked;
		pWVar10 = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,pWVar10);
		if (!bVar1) {
			pWVar10 = *ppWVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar1) {
				pWVar10 = this.hooked;
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				pMVar7 = Method_Wardraft_Network_FusionPlaneNetwork_OnJoined__;
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnJoined__, 0x0);
				if (pWVar10 == null) goto LAB_02751924;
				Wardraft_Network_FusionSession.remove_PlayerJoined(pWVar10,pSVar3,pMVar7);
				pWVar10 = this.hooked;
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				pMVar7 = Method_Wardraft_Network_FusionPlaneNetwork_OnLeft__;
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnLeft__, 0x0);
				if (pWVar10 == null) goto LAB_02751924;
				Wardraft_Network_FusionSession.remove_PlayerLeft(pWVar10,pSVar3,pMVar7);
				pWVar10 = *ppWVar8;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				pMVar7 = Method_Wardraft_Network_FusionPlaneNetwork_OnSessionStarted__;
				System_Action.ctor(pSVar4,0x0, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnSessionStarted__);
				if (pWVar10 == null) goto LAB_02751924;
				Wardraft_Network_FusionSession.remove_SessionStarted(pWVar10,pSVar4,pMVar7);
			}
			*ppWVar8 = pWVar2;
			func_0x026009b8(ppWVar8,pWVar2);
			pWVar2 = *ppWVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
			if (bVar1) {
				pWVar2 = this.hooked;
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				pMVar7 = Method_Wardraft_Network_FusionPlaneNetwork_OnJoined__;
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnJoined__, 0x0);
				if (pWVar2 != null) {
					Wardraft_Network_FusionSession.add_PlayerJoined(pWVar2,pSVar3,pMVar7);
					pWVar2 = this.hooked;
					pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
					pMVar7 = Method_Wardraft_Network_FusionPlaneNetwork_OnLeft__;
					System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnLeft__, 0x0);
					if (pWVar2 != null) {
						Wardraft_Network_FusionSession.add_PlayerLeft(pWVar2,pSVar3,pMVar7);
						pWVar2 = *ppWVar8;
						pSVar4 = func_0x02600c80(System_Action_TypeInfo);
						System_Action.ctor(pSVar4,0x0, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnSessionStarted__);
						if (pWVar2 != null) {
							ppSVar9 = &pWVar2.SessionStarted;
							a = *ppSVar9;
							while ((pSVar5 = System_Delegate.Combine(a,pSVar4), pSVar5 == 0x0 || (pSVar5.klass == System_Action_TypeInfo))) {
								pSVar6 = func_0x025c3720(ppSVar9,pSVar5,a);
								bVar1 = a == pSVar6;
								a = pSVar6;
								if (bVar1) {
									return;
								}
							}
							ThrowInvalidCastException(pSVar5);
						}
					}
				}
		LAB_02751924:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static void OnSessionStarted()
	{
		System_Action_o *pSVar1;

		pSVar1 = Wardraft_CargoPlane_PlaneEvents.NewSession;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
		}
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_NetworkRunner__int__byte__byte____o *value;
		System_Action_string__o *value_00;
		System_Action_int__o *pSVar4;
		System_Action_o *__this_00;
		Wardraft_CargoPlane_PlaneEvents_StaticFields *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar6;
		Wardraft_Network_FusionSession_o *pWVar7;
		Wardraft_Network_FusionPlaneNetwork_o *x;

		value =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo,method);
		System_Action<object,_int,_byte,_object>.ctor(value,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnReceived__, 0x0);
		pMVar6 = extraout_x1_00;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar6 = extraout_x1_01;
		}
		Wardraft_Network_FusionMessages.remove_Received(value,pMVar6);
		value_00 = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(value_00,0x0, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnNameChanged__, 0x0);
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_PlayerProfile.remove_Changed(value_00);
		pWVar7 = this.hooked;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar3) {
			pWVar7 = this.hooked;
			pSVar4 = func_0x02600c80(System_Action<int>_TypeInfo);
			pMVar6 = Method_Wardraft_Network_FusionPlaneNetwork_OnJoined__;
			System_Action<int>.ctor(pSVar4,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnJoined__, 0x0);
			if (pWVar7 != null) {
				Wardraft_Network_FusionSession.remove_PlayerJoined(pWVar7,pSVar4,pMVar6);
				pWVar7 = this.hooked;
				pSVar4 = func_0x02600c80(System_Action<int>_TypeInfo);
				pMVar6 = Method_Wardraft_Network_FusionPlaneNetwork_OnLeft__;
				System_Action<int>.ctor(pSVar4,this, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnLeft__, 0x0);
				if (pWVar7 != null) {
					Wardraft_Network_FusionSession.remove_PlayerLeft(pWVar7,pSVar4,pMVar6);
					pWVar7 = this.hooked;
					__this_00 = func_0x02600c80(System_Action_TypeInfo);
					pMVar6 = Method_Wardraft_Network_FusionPlaneNetwork_OnSessionStarted__;
					System_Action.ctor(__this_00,0x0, (longlong)Method_Wardraft_Network_FusionPlaneNetwork_OnSessionStarted__);
					if (pWVar7 != null) {
						Wardraft_Network_FusionSession.remove_SessionStarted(pWVar7,__this_00,pMVar6);
						goto LAB_02751e1c;
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02751e1c:
		if ( Wardraft_CargoPlane_PlaneEvents.Transport == this) {
			Wardraft_CargoPlane_PlaneEvents.Transport = 0x0;
			pWVar5 = Wardraft_CargoPlane_PlaneEvents_TypeInfo.static_fields;
		}
		else {
			x = Wardraft_Network_FusionPlaneNetwork.instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,this);
			if (!bVar3) {
				return;
			}
			Wardraft_Network_FusionPlaneNetwork.instance = 0x0;
			pWVar5 = (Wardraft_CargoPlane_PlaneEvents_StaticFields *) Wardraft_Network_FusionPlaneNetwork_TypeInfo.static_fields;
		}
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

	public bool get_Online()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar3._0_8_,auVar3._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		pWVar2 = Wardraft_Network_FusionPlaneNetwork.get_Session((ulong)bVar1,method_00);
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
		System_Nullable_int__o SVar2;
		Wardraft_Network_FusionSession_o *pWVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *pFVar4;
		undefined1 auVar5 [16];
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		pWVar3 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return 0;
		}
		pWVar3 = Wardraft_Network_FusionPlaneNetwork.get_Session((ulong)bVar1,method_00);
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return 0;
		}
		if (pWVar3._Runner_k__BackingField == null) {
		LAB_02745390:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar3._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar3._Runner_k__BackingField == null) goto LAB_02745390;
		key = Fusion_NetworkRunner.get_LocalPlayer(pWVar3._Runner_k__BackingField);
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
		if (pWVar3.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar3.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar3._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar3._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar3._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar2 = Fusion_NetworkRunner.GetPlayerActorId(pWVar3._Runner_k__BackingField,FStack_28);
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
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar3._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar3._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar3.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar3.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar3.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar3.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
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
		Wardraft_Network_FusionSession_o *pWVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *pFVar4;
		undefined1 auVar5 [16];
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		pWVar3 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return 0;
		}
		pWVar3 = Wardraft_Network_FusionPlaneNetwork.get_Session((ulong)bVar1,method_00);
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar4,null);
		if (bVar1) {
			return 0;
		}
		if (pWVar3._Runner_k__BackingField == null) {
		LAB_027452e8:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar3._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar3._Runner_k__BackingField == null) goto LAB_027452e8;
		bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar3._Runner_k__BackingField);
		if (bVar1) {
			pFVar4 = pWVar3._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
			if (!bVar1) {
				return 0;
			}
			if (pWVar3._Runner_k__BackingField == null) {
		LAB_02745390:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar3._Runner_k__BackingField);
			if (!bVar1) {
				return 0;
			}
			if (pWVar3._Runner_k__BackingField == null) goto LAB_02745390;
			key = Fusion_NetworkRunner.get_LocalPlayer(pWVar3._Runner_k__BackingField);
		}
		else {
			if (pWVar3._Runner_k__BackingField == null) goto LAB_027452e8;
			key = Fusion_NetworkRunner.GetMasterClient(pWVar3._Runner_k__BackingField);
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
		if (pWVar3.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar3.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar3._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar3._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar3._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar2 = Fusion_NetworkRunner.GetPlayerActorId(pWVar3._Runner_k__BackingField,FStack_28);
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
		pFVar4 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar3._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar3._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar3.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar3.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar3.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar3.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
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
		pWVar3 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar7._0_8_,auVar7._8_8_);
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
					goto LAB_02752198;
				}
				dVar5 = 1.0;
			}
			else {
				if (dVar5 != -0.5) {
					in_stack_ffffffffffffffe8 = (double)(long)(dVar6 + -0.5);
					goto LAB_02752198;
				}
				dVar5 = -1.0;
			}
			if (((long)in_stack_ffffffffffffffe8 & 1U) != 0) {
				in_stack_ffffffffffffffe8 = in_stack_ffffffffffffffe8 + dVar5;
			}
		LAB_02752198:
			iVar1 = -0x80000000;
			if (in_stack_ffffffffffffffe8 != INFINITY) {
				iVar1 = (int)in_stack_ffffffffffffffe8;
			}
			return iVar1;
		}
		pWVar3 = Wardraft_Network_FusionPlaneNetwork.get_Session((ulong)bVar2,method_00);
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

	private int Count()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *__this_00;
		MethodInfo *method_00;
		System_Action_NetworkRunner__o *pSVar2;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		__this_00 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar3._0_8_,auVar3._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if (__this_00 == null) {
		LAB_0275228c:
				ThrowNullReferenceException();
			}
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00,method_00);
			if (bVar1) {
				x = __this_00._Runner_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if (__this_00._Runner_k__BackingField == null) goto LAB_0275228c;
					pSVar2 = __this_00._Runner_k__BackingField[1]._onGameStartAction;
					if ((pSVar2 != null) && ((char)pSVar2.delegate_trampoline != '\0')) {
						return (int)pSVar2.method;
					}
				}
			}
		}
		return 0;
	}

	public void GetActors(List<int> into)
	{
		uint uVar1;
		bool bVar2;
		Fusion_PlayerRef_o player;
		int iVar3;
		Wardraft_Network_FusionSession_o *__this_00;
		System_Collections_Generic_IEnumerable_PlayerRef__o *pSVar4;
		undefined8 *puVar5;
		long *plVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		long lVar8;
		System_Int32_array *pSVar9;
		ulong uVar10;
		int *piVar11;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar12 [16];

		auVar12._8_8_ = into;
		auVar12._0_8_ = this;
		__this_00 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar12._0_8_,auVar12._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar2) {
			return;
		}
		if (__this_00 != null) {
			x = __this_00._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				return;
			}
			if (__this_00._Runner_k__BackingField != null) {
				bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00._Runner_k__BackingField);
				if (!bVar2) {
					return;
				}
				if ((__this_00._Runner_k__BackingField != null) && (pSVar4 = Fusion_NetworkRunner.get_ActivePlayers(__this_00._Runner_k__BackingField), pSVar4 != null)) {
					lVar8 = *(long *)pSVar4;
					uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerable_PlayerRef__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerable<PlayerRef>_TypeInfo) {
								puVar5 = (undefined8 *)(lVar8 + (long)*piVar11 * 0x10 + 0x138);
								goto LAB_0275240c;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					method_00 = 0x0;
					puVar5 = (undefined8 *)func_0x025e35b8(pSVar4);
		LAB_0275240c:
					plVar6 = (long *)(*(code *)*puVar5)(pSVar4,puVar5[1]);
					do {
						lVar8 = *plVar6;
						uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
						if (uVar10 != 0) {
							piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar5 = (undefined8 *)(lVar8 + (long)*piVar11 * 0x10 + 0x138);
									goto LAB_02752494;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						method_00 = 0x0;
						puVar5 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_02752494:
						uVar10 = (*(code *)*puVar5)(plVar6,puVar5[1]);
						if ((uVar10 & 1) == 0) {
							if (plVar6 == (long *)0x0) goto LAB_0275260c;
							lVar8 = *plVar6;
							uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
							if (uVar10 == 0) goto LAB_027525e4;
							piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
							goto LAB_027525cc;
						}
						lVar8 = *plVar6;
						uVar10 = (ulong)*(ushort *)(lVar8 + 0x12e);
						if (uVar10 != 0) {
							piVar11 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_PlayerRef__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<PlayerRef>_TypeInfo) {
									puVar5 = (undefined8 *)(lVar8 + (long)*piVar11 * 0x10 + 0x138);
									goto LAB_027524f0;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						method_00 = 0x0;
						puVar5 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_027524f0:
						player.Raw = (*(code *)*puVar5)(plVar6,puVar5[1]);
						iVar3 = Wardraft_Network_FusionSession.ActorOf(__this_00,player,method_00);
						if (0 < iVar3) {
							method_00 = Method_System_Collections_Generic_List<int>_Contains__;
							bVar2 = System_Collections_Generic_List<int>.Contains(into,iVar3,  Method_System_Collections_Generic_List<int>_Contains__);
							if (!bVar2) {
								pMVar7 = extraout_x1;
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar7 = extraout_x1_00;
								}
								bVar2 = Wardraft_Network_FusionSession.IsExcludedActor(iVar3,pMVar7);
								pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
								if (!bVar2) {
									pSVar9 = into._items;
									into._version = into._version + 1;
									uVar1 = into._size;
									if (uVar1 < (uint)pSVar9.Length) {
										into._size = uVar1 + 1;
										pSVar9[(int)uVar1] = iVar3;
									}
									else {
										method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(into,iVar3,method_00);
									}
								}
							}
						}
					} while( true );
				}
			}
		}
		goto LAB_02752664;
		while( true ) {
			uVar10 = uVar10 - 1;
			piVar11 = piVar11 + 4;
			if (uVar10 == 0) break;
		LAB_027525cc:
			if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
				puVar5 = (undefined8 *)(lVar8 + (long)*piVar11 * 0x10 + 0x138);
				goto LAB_02752600;
			}
		}
		LAB_027525e4:
		puVar5 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_02752600:
		(*(code *)*puVar5)(plVar6,puVar5[1]);
		LAB_0275260c:
		if (into != null) {
			iVar3 = into._size;
			lVar8 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<int>_Sort__ + 0x20) + 0xc0) + 0x198);
			if (iVar3 < 0) {
				FUN_04b71a34(0x10,4,0);
			}
			if (into._size < iVar3) {
				FUN_04b71570(0x17,0);
			}
			if (1 < iVar3) {
				FUN_030f1138(into._items,0,iVar3,0, *(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x1a0));
			}
			into._version = into._version + 1;
			return;
		}
		LAB_02752664:
		ThrowNullReferenceException();
	}

	public Transform RemoteHand(int actor, bool left)
	{
		bool bVar1;
		Wardraft_Network_NetworkedPlayer_o *x;
		UnityEngine_Object_c *pUVar2;
		UnityEngine_Object_o *x_00;

		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_NetworkedPlayer.Find(actor);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		pUVar2 = 0x0;
		if (!bVar1) {
			if (x == null) {
		LAB_02752868:
				ThrowNullReferenceException();
			}
			x_00 =  UnityEngine_Component.GetComponentInChildren<object>(x,  Method_UnityEngine_Component_GetComponentInChildren<PlayerModelRig>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			pUVar2 = 0x0;
			if (!bVar1) {
				if (x_00 == null) goto LAB_02752868;
				if (left) {
					pUVar2 = x_00[1].m_CachedPtr;
				}
				else {
					pUVar2 = x_00[2].klass;
				}
			}
		}
		return pUVar2;
	}

	private void OnJoined(int actor)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;
		System_Action_int__o *pSVar3;

		bVar1 = Wardraft_Network_FusionPlaneNetwork.get_Online(this,(ulong)(uint)actor);
		if ((bVar1) && (iVar2 = Wardraft_Network_FusionPlaneNetwork.get_LocalActor(0x1,method_00), iVar2 != actor)) {
			pSVar3 = Wardraft_CargoPlane_PlaneEvents.PlayerJoined;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,actor,pSVar3.method);
			}
			return;
		}
		return;
	}

	private void OnLeft(int actor)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;
		System_Action_int__o *pSVar3;

		bVar1 = Wardraft_Network_FusionPlaneNetwork.get_Online(this,(ulong)(uint)actor);
		if ((bVar1) && (iVar2 = Wardraft_Network_FusionPlaneNetwork.get_LocalActor(0x1,method_00), iVar2 != actor)) {
			pSVar3 = Wardraft_CargoPlane_PlaneEvents.PlayerLeft;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,actor,pSVar3.method);
			}
			return;
		}
		return;
	}

	public void Send(PlaneEventCode code, byte[] payload, int targetActor)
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
		__this_00 = Wardraft_Network_FusionPlaneNetwork.get_Session(this,pMVar8);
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
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		System_Action_int__PlaneEventCode__byte____o *pSVar3;
		Fusion_NetworkRunner_o *y;
		undefined1 auVar4 [16];

		auVar4._8_8_ = runner;
		auVar4._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar4._0_8_,auVar4._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (!bVar1) {
			pWVar2 = Wardraft_Network_FusionPlaneNetwork.get_Session((ulong)bVar1,method_00);
			y = pWVar2._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(runner,y);
			if (((code < 200) && (0xbd < code)) && (!bVar1)) {
				pSVar3 = Wardraft_CargoPlane_PlaneEvents.Received;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,sender,code,payload,pSVar3.method);
				}
				return;
			}
		}
		return;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[CompilerGenerated]
	private bool <Awake>b__7_0()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionPlaneNetwork.get_Session(auVar3._0_8_,auVar3._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		pWVar2 = Wardraft_Network_FusionPlaneNetwork.get_Session((ulong)bVar1,method_00);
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
}

