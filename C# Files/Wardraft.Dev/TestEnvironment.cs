// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Dev
public static class TestEnvironment // TypeDefIndex: 1496
{
	// Fields
	public const string Key = "WD_TestEnv";
	public const string Winter = "winter";
	public const string Plane = "plane";
	public const string Sandbox = "sandbox";
	[CompilerGenerated]
	private static string <Requested>k__BackingField; // 0x0

	// Properties
	public static string Requested { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_Requested()
	{
		if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_TestEnvironment._Requested_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Requested(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_TestEnvironment_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TestEnvironment_TypeInfo,method);
		}
		Wardraft_Dev_TestEnvironment._Requested_k__BackingField = value;
		pWVar4 = Wardraft_Dev_TestEnvironment_TypeInfo.static_fields;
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

	public static bool Ready(out string why)
	{
		bool bVar1;
		UnityEngine_GameObject_o *this;
		System_String_o *pSVar2;
		Wardraft_Combat_PlayerCombatState_o *pWVar3;
		System_String_o **ppSVar4;
		Wardraft_Maps_MapDefinition_o *x;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		UnityEngine_SceneManagement_Scene_o aUStack_48 [2];

		aUStack_48[0].m_Handle = 0;
		*why = "";
		func_0x026009b8(why,"");
		x = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pSVar2 = "(none)";
		if (bVar1) {
			if ((x == null) || (this = UnityEngine_Component.get_gameObject(x), this == null)) goto LAB_02b3fea8;
			aUStack_48[0] = UnityEngine_GameObject.get_scene(this);
			pSVar2 = UnityEngine_SceneManagement_Scene.get_name(aUStack_48);
		}
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo);
		}
		if (bVar1) {
			pWVar3 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		}
		else {
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_PlayerCombatState._LastLocal_k__BackingField;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TestEnvironment_TypeInfo);
		}
		if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.op_Equality(Wardraft_Dev_TestEnvironment. _Requested_k__BackingField,"winter");
		if (bVar1) {
		LAB_02b3fcf0:
			bVar1 = System_String.op_Inequality(pSVar2,"Map_Winter");
			if (!bVar1) {
				bVar1 = Wardraft_Maps_MapState.get_NoDamage();
				if (bVar1) {
					ppSVar4 = &"damage is off on this map";
				}
				else {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
					if ((pWVar5 == null) || (bVar1)) {
						ppSVar4 = &"no local player / combat core";
					}
					else if (pWVar5._LocalDead_k__BackingField == false) {
						if (pWVar3 == null) {
		LAB_02b3fea8:
							ThrowNullReferenceException();
						}
						bVar1 = Wardraft_Combat_PlayerCombatState.get_IsProtected(pWVar3);
						if (!bVar1) {
							return true;
						}
						ppSVar4 = &"spawn protection still on";
					}
					else {
						ppSVar4 = &"the local player is dead";
					}
				}
		LAB_02b3fe70:
				*why = *ppSVar4;
				pSVar2 = *ppSVar4;
				goto LAB_02b3fe7c;
			}
			ppSVar4 = &"Map_Winter not loaded (map: ";
		}
		else {
			if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(Wardraft_Dev_TestEnvironment. _Requested_k__BackingField,"sandbox");
			if (bVar1) goto LAB_02b3fcf0;
			if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(Wardraft_Dev_TestEnvironment. _Requested_k__BackingField,"plane");
			if (!bVar1) {
				return true;
			}
			bVar1 = System_String.op_Inequality(pSVar2,"Menu_Plane");
			if (!bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
				if (!bVar1) {
					return true;
				}
				ppSVar4 = &"no local player";
				goto LAB_02b3fe70;
			}
			ppSVar4 = &"Menu_Plane not loaded (map: ";
		}
		pSVar2 = System_String.Concat(*ppSVar4,pSVar2,")");
		*why = pSVar2;
		LAB_02b3fe7c:
		func_0x026009b8(why,pSVar2);
		return false;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_TestEnvironment_StaticFields *pWVar4;

		Wardraft_Dev_TestEnvironment._Requested_k__BackingField = "";
		pWVar4 = Wardraft_Dev_TestEnvironment_TypeInfo.static_fields;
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
}

