// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public sealed class FightState : MonoBehaviour // TypeDefIndex: 1667
{
	// Fields
	[CompilerGenerated]
	private static int <FightUntilMs>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <LastAttacker>k__BackingField; // 0x4
	[CompilerGenerated]
	private static int <LastDamageMs>k__BackingField; // 0x8
	[CompilerGenerated]
	private static string <LastWeapon>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x18
	[CompilerGenerated]
	private static int <NearMisses>k__BackingField; // 0x1C
	private static FightState instance; // 0x20
	private CombatNetwork hooked; // 0x20

	// Properties
	public static int FightUntilMs { get; set; }
	public static int LastAttacker { get; set; }
	public static int LastDamageMs { get; set; }
	public static string LastWeapon { get; set; }
	public static int Version { get; set; }
	public static int NearMisses { get; set; }
	private static int Now { get; }
	public static bool InFight { get; }

	// Methods

	[CompilerGenerated]
	public static int get_FightUntilMs()
	{
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_FightState._FightUntilMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FightUntilMs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
		}
		Wardraft_Combat_FightState._FightUntilMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastAttacker()
	{
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_FightState._LastAttacker_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastAttacker(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
		}
		Wardraft_Combat_FightState._LastAttacker_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastDamageMs()
	{
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_FightState._LastDamageMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastDamageMs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
		}
		Wardraft_Combat_FightState._LastDamageMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastWeapon()
	{
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_FightState._LastWeapon_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastWeapon(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Combat_FightState._LastWeapon_k__BackingField;
		*ppSVar4 = value;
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

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_FightState._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
		}
		Wardraft_Combat_FightState._Version_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_NearMisses()
	{
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_FightState._NearMisses_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_NearMisses(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
		}
		Wardraft_Combat_FightState._NearMisses_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		UnityEngine_Object_o *target;
		Wardraft_Combat_FightState_o **ppWVar4;
		System_Action_o *this;
		Wardraft_Combat_FightState_o *pWVar5;
		System_Action_o *a;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Combat_FightState.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FightState]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FightState>__);
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo);
			}
			ppWVar4 = &Wardraft_Combat_FightState.instance;
			*ppWVar4 = pWVar5;
			func_0x026009b8(ppWVar4,pWVar5);
			this = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(this,0x0,(longlong)Method_Wardraft_Combat_FightState_OnNearMiss__);
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			a = Wardraft_Weapons_Bullet.EnemyPassedNear;
			do {
				pSVar2 = System_Delegate.Combine(a,this);
				if (pSVar2 != null) {
					if (pSVar2.klass != System_Action_TypeInfo) {
						ThrowInvalidCastException(pSVar2);
					}
				}
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 =  func_0x025c3720(&Wardraft_Weapons_Bullet.EnemyPassedNear, pSVar2,a);
				bVar1 = a != pSVar3;
				a = pSVar3;
			} while (bVar1);
			return;
		}
		ThrowNullReferenceException();
	}

	private static int get_Now()
	{
		int iVar1;
		System_Func_int__o *pSVar2;
		float fVar3;
		double dVar4;
		double dVar5;
		double dStack_18;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Combat_CombatNetwork.SharedNowMs;
		if (pSVar2 != null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar2 = Wardraft_Combat_CombatNetwork.SharedNowMs;
			}
			iVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return iVar1;
		}
		fVar3 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)(fVar3 * 1000.0);
		dVar4 = (double)func_0x05699b50(dVar5,&dStack_18);
		if (0.0 <= fVar3 * 1000.0) {
			if (dVar4 != 0.5) {
				dStack_18 = (double)(long)(dVar5 + 0.5);
				goto LAB_02bf4a00;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_18 = (double)(long)(dVar5 + -0.5);
				goto LAB_02bf4a00;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar4;
		}
		LAB_02bf4a00:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return iVar1;
	}

	public static bool get_InFight()
	{
		int iVar1;
		bool bVar2;
		int iVar3;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_FightState._FightUntilMs_k__BackingField == 0) {
			bVar2 = false;
		}
		else {
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Combat_FightState._FightUntilMs_k__BackingField;
			iVar3 = Wardraft_Combat_FightState.get_Now(Wardraft_Combat_FightState_TypeInfo);
			bVar2 = 0 < iVar1 - iVar3;
		}
		return bVar2;
	}

	private void Update()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_Action_LocalDamage__o *pSVar3;
		System_Action_o *pSVar4;
		System_Action_int__o *pSVar5;
		Wardraft_Combat_FightState_c *pWVar6;
		System_String_o **ppSVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_CombatNetwork_o **ppWVar8;
		Wardraft_Combat_CombatNetwork_o *pWVar9;
		Wardraft_Combat_CombatNetwork_o *pWVar10;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		pWVar9 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		ppWVar8 = &this.hooked;
		pWVar10 = *ppWVar8;
		if (pWVar9 == pWVar10) {
			return;
		}
		if (pWVar10 != null) {
			pSVar3 = func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
			System_Action<LocalDamage>.ctor(pSVar3,0x0,(longlong)Method_Wardraft_Combat_FightState_OnDamaged__, 0x0);
			Wardraft_Combat_CombatNetwork.remove_LocalDamaged(pWVar10,pSVar3);
			pWVar10 = *ppWVar8;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,0x0,(longlong)Method_Wardraft_Combat_FightState_Clear__);
			if (pWVar10 == null) goto LAB_02bf4dd4;
			Wardraft_Combat_CombatNetwork.remove_LocalRespawned(pWVar10,pSVar4);
			pWVar10 = *ppWVar8;
			pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
			System_Action<int>.ctor(pSVar5,0x0,(longlong)Method_Wardraft_Combat_FightState_OnDied__, 0x0);
			if (pWVar10 == null) goto LAB_02bf4dd4;
			Wardraft_Combat_CombatNetwork.remove_LocalDied(pWVar10,pSVar5);
		}
		*ppWVar8 = pWVar9;
		func_0x026009b8(ppWVar8,pWVar9);
		pWVar9 = *ppWVar8;
		if (pWVar9 == null) {
		LAB_02bf4d9c:
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_FightState._FightUntilMs_k__BackingField == 0) {
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_FightState._LastAttacker_k__BackingField == 0) {
					return;
				}
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Combat_FightState_TypeInfo;
			Wardraft_Combat_FightState._FightUntilMs_k__BackingField = 0;
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_FightState_TypeInfo;
			}
			pWVar6.static_fields._LastAttacker_k__BackingField = 0;
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_FightState_TypeInfo;
			}
			pWVar6.static_fields._LastDamageMs_k__BackingField = 0;
			pSVar2 = "";
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_FightState_TypeInfo;
			}
			ppSVar7 = &pWVar6.static_fields._LastWeapon_k__BackingField;
			*ppSVar7 = pSVar2;
			func_0x026009b8(ppSVar7,pSVar2);
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Combat_FightState._Version_k__BackingField;
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_FightState._Version_k__BackingField = iVar1 + 1;
			return;
		}
		pSVar3 = func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
		System_Action<LocalDamage>.ctor(pSVar3,0x0,(longlong)Method_Wardraft_Combat_FightState_OnDamaged__, 0x0);
		Wardraft_Combat_CombatNetwork.add_LocalDamaged(pWVar9,pSVar3);
		pWVar9 = *ppWVar8;
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,0x0,(longlong)Method_Wardraft_Combat_FightState_Clear__);
		if (pWVar9 != null) {
			Wardraft_Combat_CombatNetwork.add_LocalRespawned(pWVar9,pSVar4);
			pWVar9 = *ppWVar8;
			pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
			System_Action<int>.ctor(pSVar5,0x0,(longlong)Method_Wardraft_Combat_FightState_OnDied__, 0x0);
			if (pWVar9 != null) {
				Wardraft_Combat_CombatNetwork.add_LocalDied(pWVar9,pSVar5);
				goto LAB_02bf4d9c;
			}
		}
		LAB_02bf4dd4:
		ThrowNullReferenceException();
	}

	private static void OnDamaged(LocalDamage d)
	{
		System_String_o *pSVar1;
		int iVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Combat_CombatNetwork_o *this;
		Wardraft_Combat_FightState_c *pWVar5;
		System_String_o **ppSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		uint uVar7;
		double dVar8;
		double dVar9;
		double dStack_38;

		if ((((d.self & 1U) == 0) && (0 < d.attacker)) && (0 < d.damage)) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			this = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if ((this == null) || (bVar3 = Wardraft_Combat_CombatNetwork.IsOwnActor(this,d.attacker), !bVar3)) {
				pWVar5 = Wardraft_Combat_FightState_TypeInfo;
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				iVar4 = Wardraft_Combat_FightState.get_Now(pWVar5);
				iVar2 = d.attacker;
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Combat_FightState_TypeInfo;
				Wardraft_Combat_FightState._LastAttacker_k__BackingField = iVar2;
				uVar7 = (pWVar5._2).cctor_finished;
				if (uVar7 == 0) {
					func_0x02600b6c();
					uVar7 = (Wardraft_Combat_FightState_TypeInfo._2).cctor_finished;
					pWVar5 = Wardraft_Combat_FightState_TypeInfo;
				}
				pWVar5.static_fields._LastDamageMs_k__BackingField = iVar4;
				pSVar1 = "";
				if (d.weapon != null) {
					pSVar1 = d.weapon;
				}
				if (uVar7 == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar6 = &Wardraft_Combat_FightState._LastWeapon_k__BackingField;
				*ppSVar6 = pSVar1;
				func_0x026009b8(ppSVar6,pSVar1);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar8 = (double)func_0x05699b50(0x40c3880000000000,&dStack_38);
				dVar9 = 10000.0;
				if ((dVar8 == 0.5) && (dVar9 = dStack_38, ((long)dStack_38 & 1U) != 0)) {
					dVar9 = dStack_38 + 1.0;
				}
				iVar2 = -0x80000000;
				if (dVar9 != INFINITY) {
					iVar2 = (int)dVar9;
				}
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Combat_FightState_TypeInfo;
				Wardraft_Combat_FightState._FightUntilMs_k__BackingField = iVar2 + iVar4;
				if ((pWVar5._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar5 = Wardraft_Combat_FightState_TypeInfo;
				}
				if (pWVar5.static_fields._FightUntilMs_k__BackingField == 0) {
					if ((pWVar5._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Combat_FightState_TypeInfo;
					Wardraft_Combat_FightState._FightUntilMs_k__BackingField = 1;
				}
				if ((pWVar5._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Combat_FightState._Version_k__BackingField;
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_FightState._Version_k__BackingField = iVar2 + 1;
			}
		}
		return;
	}

	private static void OnNearMiss()
	{
		int iVar1;
		int iVar2;
		Wardraft_Combat_FightState_c *pWVar3;
		Wardraft_Combat_CombatNetwork_o *pWVar4;
		double dVar5;
		double dVar6;
		double dStack_38;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pWVar4 != null) && (pWVar4._LocalDead_k__BackingField == false)) {
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Combat_FightState._NearMisses_k__BackingField;
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
			Wardraft_Combat_FightState._NearMisses_k__BackingField = iVar2 + 1;
			iVar2 = Wardraft_Combat_FightState.get_Now(pWVar3);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar5 = (double)func_0x05699b50(0x40c3880000000000,&dStack_38);
			dVar6 = 10000.0;
			if ((dVar5 == 0.5) && (dVar6 = dStack_38, ((long)dStack_38 & 1U) != 0)) {
				dVar6 = dStack_38 + 1.0;
			}
			iVar1 = -0x80000000;
			if (dVar6 != INFINITY) {
				iVar1 = (int)dVar6;
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
			Wardraft_Combat_FightState._FightUntilMs_k__BackingField = iVar1 + iVar2;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Combat_FightState_TypeInfo;
			}
			if (pWVar3.static_fields._FightUntilMs_k__BackingField == 0) {
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_FightState_TypeInfo;
				Wardraft_Combat_FightState._FightUntilMs_k__BackingField = 1;
			}
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Combat_FightState._Version_k__BackingField;
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_FightState._Version_k__BackingField = iVar2 + 1;
		}
		return;
	}

	private static void OnDied(int killer)
	{
		int iVar1;
		System_String_o *pSVar2;
		Wardraft_Combat_FightState_c *pWVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FightState_TypeInfo,method);
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_FightState._FightUntilMs_k__BackingField == 0) {
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_FightState._LastAttacker_k__BackingField == 0) {
				return;
			}
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		Wardraft_Combat_FightState._FightUntilMs_k__BackingField = 0;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		}
		pWVar3.static_fields._LastAttacker_k__BackingField = 0;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		}
		pWVar3.static_fields._LastDamageMs_k__BackingField = 0;
		pSVar2 = "";
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		}
		ppSVar4 = &pWVar3.static_fields._LastWeapon_k__BackingField;
		*ppSVar4 = pSVar2;
		func_0x026009b8(ppSVar4,pSVar2);
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_FightState._Version_k__BackingField;
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_FightState._Version_k__BackingField = iVar1 + 1;
		return;
	}

	public static void Clear()
	{
		int iVar1;
		System_String_o *pSVar2;
		Wardraft_Combat_FightState_c *pWVar3;
		System_String_o **ppSVar4;

		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_FightState._FightUntilMs_k__BackingField == 0) {
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_FightState._LastAttacker_k__BackingField == 0) {
				return;
			}
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		Wardraft_Combat_FightState._FightUntilMs_k__BackingField = 0;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		}
		pWVar3.static_fields._LastAttacker_k__BackingField = 0;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		}
		pWVar3.static_fields._LastDamageMs_k__BackingField = 0;
		pSVar2 = "";
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_FightState_TypeInfo;
		}
		ppSVar4 = &pWVar3.static_fields._LastWeapon_k__BackingField;
		*ppSVar4 = pSVar2;
		func_0x026009b8(ppSVar4,pSVar2);
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_FightState._Version_k__BackingField;
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_FightState._Version_k__BackingField = iVar1 + 1;
		return;
	}

	public static void TestFight(int attacker, string weapon)
	{
		int iVar1;
		System_String_o *pSVar2;
		int iVar3;
		Wardraft_Combat_FightState_c *pWVar4;
		System_String_o **ppSVar5;
		uint uVar6;
		double dVar7;
		double dVar8;
		double dStack_38;

		pWVar4 = Wardraft_Combat_FightState_TypeInfo;
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_FightState.get_Now(pWVar4);
		if (0 < attacker) {
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Combat_FightState_TypeInfo;
			Wardraft_Combat_FightState._LastAttacker_k__BackingField = attacker;
			uVar6 = (pWVar4._2).cctor_finished;
			if (uVar6 == 0) {
				func_0x02600b6c();
				uVar6 = (Wardraft_Combat_FightState_TypeInfo._2).cctor_finished;
				pWVar4 = Wardraft_Combat_FightState_TypeInfo;
			}
			pWVar4.static_fields._LastDamageMs_k__BackingField = iVar3;
			pSVar2 = "";
			if (weapon != null) {
				pSVar2 = weapon;
			}
			if (uVar6 == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar5 = &Wardraft_Combat_FightState._LastWeapon_k__BackingField;
			*ppSVar5 = pSVar2;
			func_0x026009b8(ppSVar5,pSVar2);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar7 = (double)func_0x05699b50(0x40c3880000000000,&dStack_38);
		dVar8 = 10000.0;
		if ((dVar7 == 0.5) && (dVar8 = dStack_38, ((long)dStack_38 & 1U) != 0)) {
			dVar8 = dStack_38 + 1.0;
		}
		iVar1 = -0x80000000;
		if (dVar8 != INFINITY) {
			iVar1 = (int)dVar8;
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Combat_FightState_TypeInfo;
		Wardraft_Combat_FightState._FightUntilMs_k__BackingField = iVar1 + iVar3;
		if ((pWVar4._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Combat_FightState_TypeInfo;
		}
		iVar3 = pWVar4.static_fields._Version_k__BackingField;
		if ((pWVar4._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Combat_FightState_TypeInfo;
		}
		pWVar4.static_fields._Version_k__BackingField = iVar3 + 1;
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Combat_FightState._LastWeapon_k__BackingField;
		*ppSVar4 = "";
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
}

