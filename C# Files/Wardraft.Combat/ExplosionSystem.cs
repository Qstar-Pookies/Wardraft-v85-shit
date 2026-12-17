// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct ExplosionSystem.Result // TypeDefIndex: 1663
{
	// Fields
	public float distance; // 0x0
	public float exposure; // 0x4
	public int damage; // 0x8
	public Vector3 push; // 0xC
	public bool killZone; // 0x18
	public bool covered; // 0x19
}

// Namespace: 
[CompilerGenerated]
private sealed class ExplosionSystem.<>c__DisplayClass21_0 // TypeDefIndex: 1664
{
	// Fields
	public CombatNetwork core; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Attach>b__0(ExplosionEvent e)
	{
		Wardraft_Combat_CombatNetwork_o *core;
		Wardraft_Combat_ExplosionEvent_o WStack_70;
		UnityEngine_Vector3_o aUStack_50 [2];

		aUStack_50[1].y = e.itemId;
		aUStack_50[1].z._0_1_ = e.fromHere;
		aUStack_50[1].z._1_3_ = *(undefined3 *)&e.field_0x15;
		aUStack_50._8_8_ = *(undefined8 *)&(e.position).z;
		aUStack_50[0].x = (e.position).x;
		aUStack_50[0].y = (e.position).y;
		core = this.core;
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_70.position.z = aUStack_50[0].z;
		WStack_70.thrower = (int)aUStack_50[1].x;
		WStack_70.position.x = aUStack_50[0].x;
		WStack_70.position.y = aUStack_50[0].y;
		WStack_70._16_8_ = aUStack_50[1]._4_8_;
		Wardraft_Combat_ExplosionSystem.Handle(core,&WStack_70,method);
		return;
	}
}

// Namespace: Wardraft.Combat
public static class ExplosionSystem // TypeDefIndex: 1665
{
	// Fields
	private static readonly List<CombatNetwork> attached; // 0x0
	private static readonly Collider[] overlap; // 0x8
	private static readonly HashSet<Grabbable> pushed; // 0x10
	private static readonly Vector3[] samples; // 0x18
	public const int BodySampleCount = 5;
	public static readonly Dictionary<CombatNetwork, ExplosionSystem.Result> LastResult; // 0x20
	[CompilerGenerated]
	private static int <ItemsPushed>k__BackingField; // 0x28
	[CompilerGenerated]
	private static int <DeathDropsNotPushed>k__BackingField; // 0x2C
	public static bool LastFireSpilled; // 0x30
	[CompilerGenerated]
	private static int <CorpsesPushed>k__BackingField; // 0x34
	public static bool Effects; // 0x38
	private static readonly Dictionary<CombatNetwork, Action<ExplosionEvent>> handlers; // 0x40
	public const float JustKilledSeconds = 0.5;
	public const float PredictDistanceMargin = 0.3;
	public const float BlastAnswerMargin = 3;
	private static readonly Vector3[] remoteSamples; // 0x48
	public const float SureKillMargin = 1;
	public const int SureKillVisiblePoints = 3;
	private static readonly RaycastHit[] blastHits; // 0x50
	private static readonly Dictionary<int, bool> structural; // 0x58
	public const float BeamSize = 0.35;
	public const float PlateThickness = 0.12;
	public const float PlateSpan = 0.9;
	public const float SmallSize = 0.6;

	// Properties
	public static int ItemsPushed { get; set; }
	public static int DeathDropsNotPushed { get; set; }
	public static int CorpsesPushed { get; set; }
	private static ExplosiveSettings S { get; }
	private static int World { get; }

	// Methods

	[CompilerGenerated]
	public static int get_ItemsPushed()
	{
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_ExplosionSystem._ItemsPushed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ItemsPushed(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
		}
		Wardraft_Combat_ExplosionSystem._ItemsPushed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_DeathDropsNotPushed()
	{
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_ExplosionSystem. _DeathDropsNotPushed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DeathDropsNotPushed(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
		}
		Wardraft_Combat_ExplosionSystem._DeathDropsNotPushed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_CorpsesPushed()
	{
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_ExplosionSystem._CorpsesPushed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_CorpsesPushed(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
		}
		Wardraft_Combat_ExplosionSystem._CorpsesPushed_k__BackingField = value;
		return;
	}

	public static void Attach(CombatNetwork core)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		Il2CppObject *pIVar5;
		System_Collections_Generic_List_CombatNetwork__o *pSVar6;
		System_Action_ExplosionEvent__o *this;
		System_Collections_Generic_Dictionary_object__object__o *pSVar7;
		undefined8 *puVar8;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar9;
		long lVar10;
		long lVar11;
		uint uVar12;
		Wardraft_Combat_CombatNetwork_array *pWVar13;
		long lVar14;
		void *pvVar15;
		undefined8 uVar16;
		long lVar17;
		ulong uVar18;
		int *piVar19;
		uint uVar20;
		Il2CppObject *pIVar21;
		System_Collections_Generic_Dictionary_CombatNetwork__FireSystem_Burner__o *pSVar22;
		long *plVar23;
		long lVar24;
		int *piVar25;
		int iVar26;

		pIVar5 =  func_0x02600c80(Wardraft_Combat_ExplosionSystem_<>c__DisplayClass21_0_TypeInfo,method);
		System_Object.ctor(pIVar5);
		if (pIVar5 == null) {
		LAB_02bee8e0:
			ThrowNullReferenceException();
		}
		pIVar21 = pIVar5 + 1;
		pIVar21.klass = core;
		func_0x026009b8(pIVar21,core);
		if (pIVar21.klass == null) {
			return;
		}
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Combat_ExplosionSystem.attached;
		if (pSVar6 == null) goto LAB_02bee8e0;
		bVar3 = System_Collections_Generic_List<object>.Contains(pSVar6, pIVar21.klass,  Method_System_Collections_Generic_List<CombatNetwork>_Contains__);
		if (bVar3) {
			return;
		}
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar2 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
		pSVar6 = Wardraft_Combat_ExplosionSystem.attached;
		if (pSVar6 == null) goto LAB_02bee8e0;
		pIVar9 = pIVar21.klass;
		pWVar13 = pSVar6._items;
		pSVar6._version = pSVar6._version + 1;
		if (pWVar13 == null) goto LAB_02bee8e0;
		uVar4 = pSVar6._size;
		if (uVar4 < (uint)pWVar13.Length) {
			pSVar6._size = uVar4 + 1;
			pWVar13[(int)uVar4] = pIVar9;
			func_0x026009b8(pWVar13.m_Items + (int)uVar4);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar6,pIVar9, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
		}
		this =  func_0x02600c80(System_Action<ExplosionEvent>_TypeInfo);
		System_Action<ExplosionEvent>.ctor(this,pIVar5, (longlong)Method_Wardraft_Combat_ExplosionSystem_<>c__DisplayClass21_0_<Attach>b__0__, 0x0);
		pSVar7 =  Wardraft_Combat_ExplosionSystem.handlers;
		if (pSVar7 == null) goto LAB_02bee8e0;
		System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar7,pIVar21.klass,this,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_Action<ExplosionEvent>>_set_Item__);
		if (pIVar21.klass == null) goto LAB_02bee8e0;
		Wardraft_Combat_CombatNetwork.add_Exploded(pIVar21.klass,this);
		pIVar9 = pIVar21.klass;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pIVar9 == null) {
			return;
		}
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 =  Wardraft_Combat_FireSystem.burners;
		if (pSVar7 == null) {
		LAB_02bee9f4:
			ThrowNullReferenceException();
		}
		bVar3 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(pSVar7,pIVar9,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_ContainsKey__);
		if (bVar3) {
			return;
		}
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar22 = Wardraft_Combat_FireSystem.burners;
		pIVar5 = func_0x02600c80(Wardraft_Combat_FireSystem_Burner_TypeInfo);
		*(undefined4 *)&pIVar5[1].klass = 0xbf800000;
		System_Object.ctor(pIVar5);
		if (pSVar22 == null) goto LAB_02bee9f4;
		lVar11 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_set_Item__ + 0x20) + 0xc0) + 0x100);
		if (pIVar9 == null) {
			FUN_04b6142c(5);
		}
		*(int *)(pSVar22 + 0x2c) = *(int *)(pSVar22 + 0x2c) + 1;
		if (*(long *)(pSVar22 + 0x10) == 0) {
			FUN_0432a4a8(pSVar22,0,*(undefined8 *)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 0x10));
		}
		plVar23 = *(long **)(pSVar22 + 0x30);
		lVar24 = *(long *)(pSVar22 + 0x18);
		if (plVar23 == (long *)0x0) {
			if (pIVar9 == null) goto LAB_0432a9fc;
			pvVar15 = (pIVar9._1).image;
			uVar4 = (**(code **)((long)pvVar15 + 0x158))(pIVar9,*(undefined8 *)((long)pvVar15 + 0x160));
		}
		else {
			lVar10 = *(long *)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 8);
			if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
				lVar10 = func_0x025e34b4(lVar10);
			}
			lVar14 = *plVar23;
			uVar18 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar18 != 0) {
				piVar25 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(long *)(piVar25 + -2) == lVar10) {
						puVar8 = (undefined8 *)(lVar14 + (long)(*piVar25 + 1) * 0x10 + 0x138);
						goto LAB_0432a680;
					}
					uVar18 = uVar18 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar18 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar23,lVar10,1);
		LAB_0432a680:
			uVar4 = (*(code *)*puVar8)(plVar23,pIVar9,puVar8[1]);
		}
		lVar10 = *(long *)(pSVar22 + 0x10);
		if (lVar10 == 0) goto LAB_0432a9fc;
		uVar20 = *(uint *)(lVar10 + 0x18);
		uVar4 = uVar4 & 0x7fffffff;
		iVar26 = 0;
		if (uVar20 != 0) {
			iVar26 = (int)uVar4 / (int)uVar20;
		}
		uVar12 = uVar4 - iVar26 * uVar20;
		if (uVar12 < uVar20) {
			piVar25 = (int *)(lVar10 + (ulong)uVar12 * 4 + 0x20);
			uVar20 = *piVar25 - 1;
			if (plVar23 == (long *)0x0) {
				plVar23 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 0x18));
				if (lVar24 == 0) goto LAB_0432a9fc;
				uVar16 = *(undefined8 *)(lVar24 + 0x18);
				uVar12 = (uint)uVar16;
				if (uVar20 < uVar12) {
					iVar26 = 0;
					do {
						uVar12 = (uint)uVar16;
						lVar10 = (long)(int)uVar20;
						if (*(uint *)(lVar24 + (long)(int)uVar20 * 0x18 + 0x20) == uVar4) {
							if (plVar23 == (long *)0x0) goto LAB_0432a9fc;
							uVar18 = (**(code **)(*plVar23 + 0x1b8)) (plVar23,*(undefined8 *)(lVar24 + lVar10 * 0x18 + 0x28),pIVar9, *(undefined8 *)(*plVar23 + 0x1c0));
							if ((uVar18 & 1) != 0) {
								if (*(uint *)(lVar24 + 0x18) <= uVar20) goto LAB_0432a9f8;
								puVar8 = (undefined8 *)(lVar24 + lVar10 * 0x18 + 0x30);
								*puVar8 = pIVar5;
								goto LAB_0432a9dc;
							}
							uVar12 = *(uint *)(lVar24 + 0x18);
						}
						if (uVar12 <= uVar20) goto LAB_0432a9f8;
						uVar20 = *(uint *)(lVar24 + lVar10 * 0x18 + 0x24);
						if ((int)uVar12 <= iVar26) {
							FUN_04b72008(0);
						}
						uVar16 = *(undefined8 *)(lVar24 + 0x18);
						iVar26 = iVar26 + 1;
						uVar12 = (uint)uVar16;
					} while (uVar20 < uVar12);
				}
			}
			else {
				if (lVar24 == 0) goto LAB_0432a9fc;
				uVar16 = *(undefined8 *)(lVar24 + 0x18);
				uVar12 = (uint)uVar16;
				if (uVar20 < uVar12) {
					iVar26 = 0;
					do {
						uVar12 = (uint)uVar16;
						lVar10 = (long)(int)uVar20;
						if (*(uint *)(lVar24 + (long)(int)uVar20 * 0x18 + 0x20) == uVar4) {
							lVar14 = *(long *)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 8);
							uVar16 = *(undefined8 *)(lVar24 + lVar10 * 0x18 + 0x28);
							if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
								lVar14 = func_0x025e34b4(lVar14);
							}
							lVar17 = *plVar23;
							uVar18 = (ulong)*(ushort *)(lVar17 + 0x12e);
							if (uVar18 != 0) {
								piVar19 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
								do {
									if (*(long *)(piVar19 + -2) == lVar14) {
										puVar8 = (undefined8 *)(lVar17 + (long)*piVar19 * 0x10 + 0x138);
										goto LAB_0432a768;
									}
									uVar18 = uVar18 - 1;
									piVar19 = piVar19 + 4;
								} while (uVar18 != 0);
							}
							puVar8 = (undefined8 *)func_0x025e35b8(plVar23,lVar14,0);
		LAB_0432a768:
							uVar18 = (*(code *)*puVar8)(plVar23,uVar16,pIVar9,puVar8[1]);
							if ((uVar18 & 1) != 0) {
								if (uVar20 < *(uint *)(lVar24 + 0x18)) {
									puVar8 = (undefined8 *)(lVar24 + lVar10 * 0x18 + 0x30);
									*puVar8 = pIVar5;
		LAB_0432a9dc:
									func_0x026009b8(puVar8,pIVar5);
									return;
								}
								goto LAB_0432a9f8;
							}
							uVar12 = *(uint *)(lVar24 + 0x18);
						}
						if (uVar12 <= uVar20) goto LAB_0432a9f8;
						uVar20 = *(uint *)(lVar24 + lVar10 * 0x18 + 0x24);
						if ((int)uVar12 <= iVar26) {
							FUN_04b72008(0);
						}
						uVar16 = *(undefined8 *)(lVar24 + 0x18);
						iVar26 = iVar26 + 1;
						uVar12 = (uint)uVar16;
					} while (uVar20 < uVar12);
				}
			}
			if (*(int *)(pSVar22 + 0x28) < 1) {
				uVar20 = *(uint *)(pSVar22 + 0x20);
				if (uVar20 == uVar12) {
					FUN_0432adb4(pSVar22,*(undefined8 *)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 0x1a0));
					lVar11 = *(long *)(pSVar22 + 0x10);
					*(uint *)(pSVar22 + 0x20) = uVar20 + 1;
					if (lVar11 == 0) goto LAB_0432a9fc;
					uVar12 = *(uint *)(lVar11 + 0x18);
					iVar26 = 0;
					if (uVar12 != 0) {
						iVar26 = (int)uVar4 / (int)uVar12;
					}
					uVar1 = uVar4 - iVar26 * uVar12;
					if (uVar12 <= uVar1) goto LAB_0432a9f8;
					lVar24 = *(long *)(pSVar22 + 0x18);
					piVar25 = (int *)(lVar11 + (ulong)uVar1 * 4 + 0x20);
				}
				else {
					lVar24 = *(long *)(pSVar22 + 0x18);
					*(uint *)(pSVar22 + 0x20) = uVar20 + 1;
				}
				if (lVar24 == 0) {
		LAB_0432a9fc:
					ThrowNullReferenceException();
				}
				if (*(uint *)(lVar24 + 0x18) <= uVar20) goto LAB_0432a9f8;
				lVar11 = (long)(int)uVar20;
			}
			else {
				*(int *)(pSVar22 + 0x28) = *(int *)(pSVar22 + 0x28) + -1;
				uVar20 = *(uint *)(pSVar22 + 0x24);
				if (*(uint *)(lVar24 + 0x18) <= uVar20) goto LAB_0432a9f8;
				lVar11 = (long)(int)uVar20;
				*(undefined4 *)(pSVar22 + 0x24) = *(undefined4 *)(lVar24 + lVar11 * 0x18 + 0x24);
			}
			lVar24 = lVar24 + lVar11 * 0x18;
			*(uint *)(lVar24 + 0x20) = uVar4;
			*(int *)(lVar24 + 0x24) = *piVar25 + -1;
			*(undefined8 *)(lVar24 + 0x28) = pIVar9;
			func_0x026009b8((undefined8 *)(lVar24 + 0x28),pIVar9);
			*(undefined8 *)(lVar24 + 0x30) = pIVar5;
			func_0x026009b8((undefined8 *)(lVar24 + 0x30),pIVar5);
			*piVar25 = uVar20 + 1;
			return;
		}
		LAB_0432a9f8:
		ThrowIndexOutOfRangeException();
	}

	public static void Detach(CombatNetwork core)
	{
		bool bVar1;
		System_Collections_Generic_List_CombatNetwork__o *this;
		System_Collections_Generic_Dictionary_object__object__o *pSVar2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		System_Action_ExplosionEvent__o *pSStack_18;

		pSStack_18 = 0x0;
		if (core == null) {
			return;
		}
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
		}
		this = Wardraft_Combat_ExplosionSystem.attached;
		if (this != null) {
			System_Collections_Generic_List<object>.Remove(this,core, Method_System_Collections_Generic_List<CombatNetwork>_Remove__);
			pSVar2 =  Wardraft_Combat_ExplosionSystem.handlers;
			if (pSVar2 != null) {
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar2,core,(Il2CppObject **)&pSStack_18,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_Action<ExplosionEvent>>_TryGetValue__);
				method_00 = extraout_x1_00;
				if (bVar1) {
					Wardraft_Combat_CombatNetwork.remove_Exploded(core,pSStack_18);
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar2 =  Wardraft_Combat_ExplosionSystem.handlers;
					if (pSVar2 == null) goto LAB_02beeb74;
					System_Collections_Generic_Dictionary<object,_object>.Remove(pSVar2,core,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_Action<ExplosionEvent>>_Remove__);
					method_00 = extraout_x1_01;
				}
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_02;
				}
				Wardraft_Combat_FireSystem.Detach(core,method_00);
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 =  Wardraft_Combat_ExplosionSystem.LastResult;
				if (__this_00 != null) {
					System_Collections_Generic_Dictionary<object,_ExplosionSystem_Result>.Remove(__this_00,core,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_Remove__);
					return;
				}
			}
		}
		LAB_02beeb74:
		ThrowNullReferenceException();
	}

	private static ExplosiveSettings get_S()
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ExplosiveSettings", Method_UnityEngine_Resources_Load<ExplosiveSettings>__);
			Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<ExplosiveSettings>__);
				Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_ExplosiveSettings.cached;
	}

	private static int get_World()
	{
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar1;

		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Weapons_MuzzleCheckSettings.Get();
		if (pWVar1 != null) {
			return (pWVar1.worldLayers).m_Mask;
		}
		ThrowNullReferenceException();
	}

	private static void Handle(CombatNetwork core, ExplosionEvent e)
	{
		int iVar1;
		MethodInfo MVar2;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o origin;
		Il2CppObject *x;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		Wardraft_Weapons_ExplosiveSettings_o *this;
		Wardraft_Effects_ExplosionFx_o *__this_00;
		Wardraft_Effects_ScorchMark_o *__this_01;
		UnityEngine_Collider_o *c;
		Wardraft_Combat_PlayerCombatState_o *p_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_02;
		UnityEngine_Transform_o *pUVar9;
		System_Collections_Generic_List_HandGrabber__o *__this_03;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_04;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_01;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_02;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_03;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_04;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_05;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_06;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_07;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_08;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_09;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_10;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_11;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_12;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_13;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_14;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_15;
		Wardraft_Interaction_HandGrabber_o *__;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_16;
		UnityEngine_RaycastHit_o *pUVar10;
		MethodInfo *pMVar11;
		Wardraft_Combat_ExplosionSystem_Result_o *value;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		Wardraft_Combat_CorpseView_o *__this_05;
		UnityEngine_Vector3_array *pUVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		UnityEngine_Object_o *pUVar14;
		Wardraft_Combat_LocalPlayerLife_o *killedHere;
		byte bVar15;
		long lVar16;
		Wardraft_Combat_PlayerHitboxes_o *pWVar17;
		GorillaLocomotion_Player_o *x_00;
		ulong uVar18;
		undefined1 uVar19;
		undefined4 uVar20;
		float distance;
		float fVar21;
		undefined4 uVar24;
		undefined4 uVar25;
		float fVar26;
		double dVar22;
		undefined8 uVar23;
		float fVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		float fVar33;
		undefined8 uVar34;
		float fVar35;
		undefined8 uVar36;
		double dVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		undefined8 uVar41;
		UnityEngine_Vector3_o eye;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Vector3_o UVar46;
		float fStack_24c;
		float fStack_248;
		Wardraft_Combat_ExplosionEvent_o WStack_200;
		undefined1 auStack_1e0 [16];
		undefined8 uStack_1d0;
		uint uStack_1c8;
		float fStack_1c4;
		float fStack_1c0;
		undefined8 uStack_1bc;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_1b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_190;
		Wardraft_Combat_Gore_GoreHit_o WStack_170;
		bool abStack_164 [4];
		UnityEngine_Vector3_o UStack_160;
		UnityEngine_RaycastHit_o UStack_150;
		MethodInfo aMStack_124 [4];
		UnityEngine_RaycastHit_o UStack_120;
		bool abStack_f4 [4];
		UnityEngine_RaycastHit_o UStack_f0;
		Wardraft_Combat_ExplosionSystem_Result_o WStack_c0;

		abStack_f4[0] = false;
		aMStack_124[0] = (MethodInfo)0x0;
		UStack_160.z = 0.0;
		UStack_160.x = 0.0;
		UStack_160.y = 0.0;
		abStack_164[0] = false;
		WStack_170.kind = 0;
		WStack_170.energy = 0;
		WStack_170.px = 0;
		WStack_170.py = 0;
		WStack_170.pz = 0;
		WStack_170.dx = 0;
		WStack_170.dy = 0;
		WStack_170.dz = 0;
		SStack_190._list = 0x0;
		SStack_190._index = 0;
		SStack_190._version = 0;
		SStack_190._current = 0x0;
		SStack_1b0._dictionary = 0x0;
		SStack_1b0._index = 0;
		SStack_1b0._version = 0;
		SStack_1b0._currentValue = 0x0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		UStack_150.m_UV.y = 0.0;
		UStack_150.m_Collider = 0;
		UStack_150.m_UV.x = 0.0;
		UStack_150.m_Point.z = 0.0;
		UStack_150.m_Normal.x = 0.0;
		UStack_150.m_Point.x = 0.0;
		UStack_150.m_Point.y = 0.0;
		UStack_150.m_FaceID = 0;
		UStack_150.m_Distance = 0.0;
		UStack_150.m_Normal.y = 0.0;
		UStack_150.m_Normal.z = 0.0;
		uStack_1bc._0_4_ = 0.0;
		uStack_1bc._4_4_ = 0;
		fStack_1c0 = 0.0;
		auStack_1e0._8_4_ = 0.0;
		auStack_1e0._12_4_ = 0.0;
		auStack_1e0._0_4_ = 0.0;
		auStack_1e0._4_4_ = 0.0;
		uStack_1c8 = 0;
		fStack_1c4 = 0.0;
		uStack_1d0._0_4_ = 0.0;
		uStack_1d0._4_4_ = 0.0;
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Weapons_ExplosiveSettings.Get();
		if (this == null) goto LAB_02bf0350;
		uVar20 = (e.position).x;
		uVar24 = (e.position).y;
		fVar33 = (e.position).z;
		origin = e.position;
		UVar45 = e.position;
		UVar46 = e.position;
		UVar44 = e.position;
		center = e.position;
		p = e.position;
		UVar43 = e.position;
		UVar42 = e.position;
		eye = Wardraft_Combat_ExplosionSystem.Origin(e.position,this.losLift,this);
		pUVar10 = &UStack_120;
		method_00 = aMStack_124;
		bVar3 = Wardraft_Combat_ExplosionSystem.FireSpots(UVar42,this.fireMaxDrop,&UStack_f0,abStack_f4,pUVar10,(bool *)method_00, in_x4);
		if (Wardraft_Combat_ExplosionSystem.Effects == false) {
			bVar15 = abStack_f4[0];
			if (bVar3) goto LAB_02bef134;
		}
		else {
			if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Effects_ExplosivePools.NextExplosion();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar4) {
				if (__this_00 == null) goto LAB_02bf0350;
				Wardraft_Effects_ExplosionFx.Play(__this_00,UVar43);
			}
			if (bVar3) {
				if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Effects_ExplosivePools.NextScorch();
				bVar15 = abStack_f4[0];
				pUVar10 = &UStack_f0;
				if (((byte)aMStack_124[0] & abStack_f4[0]) != 0) {
					pUVar10 = &UStack_120;
				}
				uStack_1bc = *(undefined8 *)&(pUVar10.m_UV).y;
				uVar25 = (pUVar10.m_UV).x;
				auStack_1e0._8_8_ = *(undefined8 *)&(pUVar10.m_Point).z;
				auStack_1e0._0_4_ = (pUVar10.m_Point).x;
				auStack_1e0._4_4_ = (pUVar10.m_Point).y;
				uVar31 = pUVar10.m_FaceID;
				uVar32 = pUVar10.m_Distance;
				uStack_1d0._0_4_ = (pUVar10.m_Normal).y;
				uStack_1d0._4_4_ = (pUVar10.m_Normal).z;
				UStack_150.m_Distance = (float)uVar32;
				UStack_150.m_UV.x = (float)uVar25;
				uStack_1c8 = uVar31;
				fStack_1c4 = (float)uVar32;
				fStack_1c0 = (float)uVar25;
				UStack_150.m_Point._0_8_ = auStack_1e0._0_8_;
				UStack_150._8_8_ = auStack_1e0._8_8_;
				UStack_150.m_Normal._4_8_ = uStack_1d0;
				UStack_150.m_FaceID = uVar31;
				UStack_150._36_8_ = uStack_1bc;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pUVar10 = 0x0;
				bVar3 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar3) {
					UVar42 = UnityEngine_RaycastHit.get_point(&UStack_150);
					UVar43 = UnityEngine_RaycastHit.get_normal(&UStack_150);
					if (__this_01 == null) goto LAB_02bf0350;
					Wardraft_Effects_ScorchMark.Place(__this_01,UVar42,UVar43,this.scorchSize);
				}
		LAB_02bef134:
				MVar2 = aMStack_124[0];
				if (bVar15 == 0) {
					UVar42 = UnityEngine_RaycastHit.get_point(&UStack_f0);
					UVar43 = UnityEngine_RaycastHit.get_normal(&UStack_f0);
					iVar6 = e.thrower;
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_FireSystem.Light(core,UVar42,UVar43,iVar6,pUVar10);
					MVar2 = aMStack_124[0];
				}
				else {
					if (aMStack_124[0] != (MethodInfo)0x0) {
						UVar42 = UnityEngine_RaycastHit.get_point(&UStack_120);
						UVar43 = UnityEngine_RaycastHit.get_normal(&UStack_120);
						iVar6 = e.thrower;
						if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_FireSystem.Light(core,UVar42,UVar43,iVar6,pUVar10);
					}
					c = UnityEngine_RaycastHit.get_collider(&UStack_f0);
					pMVar11 = extraout_x1;
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
						pMVar11 = extraout_x1_00;
					}
					UVar42 = Wardraft_Combat_ExplosionSystem.Sizes(c,pMVar11);
					fVar27 = UVar42.y * 0.5;
					fVar35 = this.fireRadius;
					if (fVar27 <= this.fireRadius) {
						fVar35 = fVar27;
					}
					if (fVar27 < 0.1) {
						fVar35 = 0.1;
					}
					UVar42 = UnityEngine_RaycastHit.get_point(&UStack_f0);
					UVar43 = UnityEngine_RaycastHit.get_normal(&UStack_f0);
					iVar6 = e.thrower;
					fVar35 = fVar35 / this.fireRadius;
					if (this.fireRadius <= 0.0001) {
						fVar35 = 1.0;
					}
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_FireSystem.Light(core,UVar42,UVar43,iVar6,fVar35,pUVar10);
				}
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_ExplosionSystem.LastFireSpilled = (bool)((byte)MVar2 & bVar15);
			}
		}
		if (core == null) goto LAB_02bf0350;
		iVar6 = Wardraft_Combat_CombatNetwork.get_LocalActor(core);
		p_00 = Wardraft_Combat_CombatNetwork.FindPlayer(core,iVar6);
		bVar3 = core._LocalDead_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar11 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(p_00,null);
		fVar27 = 0.0;
		fVar40 = 0.0;
		fVar35 = 0.0;
		if (bVar4) {
			if (p_00 == null) goto LAB_02bf0350;
			if ((p_00._IsLocal_k__BackingField == false) || (p_00._IsDead_k__BackingField != false)) goto LAB_02bef3ac;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_ExplosionSystem.BodySamples(p_00,Wardraft_Combat_ExplosionSystem.samples,pMVar11);
			if (bVar4) {
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				distance = Wardraft_Combat_ExplosionSystem.NearestHitbox(p_00,UVar44,&UStack_160,pMVar11);
				uVar36 = UStack_160._0_8_;
				fVar27 = UStack_160.z;
				if (distance == 3.4028235e+38) {
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar12 = Wardraft_Combat_ExplosionSystem.samples;
					if (pUVar12 == null) goto LAB_02bf0350;
					if ((uint)pUVar12.Length < 2) {
		LAB_02bf0358:
						ThrowIndexOutOfRangeException();
					}
					uVar36._0_4_ = pUVar12[1].x;
					uVar36._4_4_ = pUVar12[1].y;
					fVar27 = pUVar12[1].z;
					lVar16 = 0;
					uVar18 = 0;
					distance = 3.4028235e+38;
					while( true ) {
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar12 = Wardraft_Combat_ExplosionSystem.samples;
						if (pUVar12 == null) goto LAB_02bf0350;
						if ((uint)pUVar12.Length <= uVar18) goto LAB_02bf0358;
						uVar41 = *(undefined8 *)((long)&pUVar12[0].x + lVar16);
						fVar40 = *(float *)((long)&pUVar12[0].z + lVar16);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar40 = fVar33 - fVar40;
						fVar21 = (float)uVar20 - (float)uVar41;
						fVar26 = (float)uVar24 - (float)((ulong)uVar41 >> 0x20);
						fVar40 = SQRT(fVar40 * fVar40 + fVar21 * fVar21 + fVar26 * fVar26);
						if (fVar40 < distance) {
							if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar12 = Wardraft_Combat_ExplosionSystem.samples;
							if (pUVar12 == null) goto LAB_02bf0350;
							if ((uint)pUVar12.Length <= uVar18) goto LAB_02bf0358;
							uVar36 = *(undefined8 *)((long)&pUVar12[0].x + lVar16);
							fVar27 = *(float *)((long)&pUVar12[0].z + lVar16);
							distance = fVar40;
						}
						if (uVar18 == 4) break;
						uVar18 = uVar18 + 1;
						lVar16 = lVar16 + 0xc;
					}
				}
				UStack_160.z = fVar27;
				UStack_160._0_8_ = uVar36;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar21 = Wardraft_Combat_ExplosionSystem.Exposure(UVar46,Wardraft_Combat_ExplosionSystem.samples, distance <= this.killRadius,abStack_164,method_00);
				iVar6 = Wardraft_Weapons_ExplosiveSettings.DamageAt(this,distance,fVar21);
				uVar19 = abStack_164[0];
				iVar1 = e.thrower;
				bVar4 = distance <= this.killRadius;
				iVar7 = Wardraft_Combat_CombatNetwork.get_LocalActor(core);
				if (iVar6 < 1) {
					iVar8 = 0;
				}
				else {
					pWVar17 = p_00.hitboxes;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar17,null);
					pUVar9 = 0x0;
					if (bVar5) {
						if (p_00.hitboxes == null) goto LAB_02bf0350;
						pUVar9 = Wardraft_Combat_PlayerHitboxes.Bone(p_00.hitboxes,1);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
					if (bVar5) {
						if (pUVar9 == null) goto LAB_02bf0350;
						UVar42.z = UStack_160.z;
						UVar42.x = UStack_160.x;
						UVar42.y = UStack_160.y;
						UVar42 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar42);
						fStack_248 = UVar42.z;
						fVar40 = UVar42.y;
						fVar27 = UVar42.x;
					}
					else {
						pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_248 = (pUVar13.zeroVector).z;
						fVar27 = (pUVar13.zeroVector).x;
						fVar40 = (pUVar13.zeroVector).y;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
					fVar26 = UStack_160.z;
					uVar36 = UStack_160._0_8_;
					if (bVar5) {
						fVar38 = (float)uVar36 - (float)uVar20;
						fVar39 = SUB84(uVar36,4) - (float)uVar24;
						fVar26 = fVar26 - fVar33;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar28 = SQRT(fVar26 * fVar26 + fVar38 * fVar38 + fVar39 * fVar39);
						if (fVar28 <= 1e-05) {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar41._0_4_ = (pUVar13.zeroVector).x;
							uVar41._4_4_ = (pUVar13.zeroVector).y;
							fVar26 = (pUVar13.zeroVector).z;
						}
						else {
							uVar41 = CONCAT44(fVar39 / fVar28,fVar38 / fVar28);
							fVar26 = fVar26 / fVar28;
						}
						if (pUVar9 == null) goto LAB_02bf0350;
						UVar43.z = fVar26;
						UVar43.x = (float)(int)uVar41;
						UVar43.y = (float)(int)((ulong)uVar41 >> 0x20);
						UVar42 = UnityEngine_Transform.InverseTransformDirection(pUVar9,UVar43);
						fStack_24c = UVar42.z;
						fVar38 = UVar42.y;
						fVar26 = UVar42.x;
					}
					else {
						pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_24c = (pUVar13.upVector).z;
						fVar26 = (pUVar13.upVector).x;
						fVar38 = (pUVar13.upVector).y;
					}
					pWVar17 = p_00.hitboxes;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar17,null);
					pUVar9 = 0x0;
					if (bVar5) {
						if (p_00.hitboxes == null) goto LAB_02bf0350;
						pUVar9 = Wardraft_Combat_PlayerHitboxes.Bone(p_00.hitboxes,0);
					}
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					WStack_170 = Wardraft_Combat_Gore_GoreSystem.BlastHit(pUVar9,UVar45);
					bVar5 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_170);
					if (bVar5) {
						fVar39 = fVar21;
						if (fVar21 < 0.0) {
							fVar39 = 0.0;
						}
						fVar28 = (float)NEON_ucvtf((uint)WStack_170.energy);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar37 = (double)(fVar39 * fVar28);
						dVar22 = (double)func_0x05699b50(dVar37,&WStack_c0);
						if (0.0 <= fVar39 * fVar28) {
							if (dVar22 == 0.5) {
								dVar22 = 1.0;
								goto LAB_02befe80;
							}
							dVar37 = (double)(long)(dVar37 + 0.5);
						}
						else if (dVar22 == -0.5) {
							dVar22 = -1.0;
		LAB_02befe80:
							dVar37 = (double)CONCAT44(WStack_c0.exposure,WStack_c0.distance);
							if (((long)dVar37 & 1U) != 0) {
								dVar37 = dVar37 + dVar22;
							}
						}
						else {
							dVar37 = (double)(long)(dVar37 + -0.5);
						}
						bVar15 = 0;
						if (dVar37 != INFINITY) {
							bVar15 = (byte)(int)dVar37;
						}
						WStack_170.energy = bVar15;
					}
					UVar44.y = fVar40;
					UVar44.x = fVar27;
					UVar44.z = fStack_248;
					UVar46.y = fVar38;
					UVar46.x = fVar26;
					UVar46.z = fStack_24c;
					iVar8 = Wardraft_Combat_CombatNetwork.ApplyLocalDamage(core,iVar6,e.thrower,0,1,UVar44,UVar46,origin,2,iVar1 == iVar7, 0x0,false,0,WStack_170);
				}
				if (((iVar1 != iVar7) && (iVar8 == 0)) && (distance <= this.damageRadius + 3.0)) {
					Wardraft_Combat_CombatNetwork.AnswerRefused(core,e.thrower,0,0,2);
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar27 = 0.0;
				fVar40 = 0.0;
				if (((Wardraft_Combat_CombatNetwork._Main_k__BackingField != core) || (core._LocalDead_k__BackingField != false)) || ((fVar21 <= 0.0 || (this.pushRadius <= distance)))) goto LAB_02bef3c4;
				x_00 = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
				pUVar14 = 0x0;
				if (bVar5) {
					if (x_00 == null) goto LAB_02bf0350;
					bVar5 = UnityEngine_Behaviour.get_enabled(x_00);
					pUVar14 = 0x0;
					if (bVar5) {
						pUVar14 =  UnityEngine_Component.GetComponent<object>(x_00,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
				if (bVar5) {
					if (pUVar14 == null) goto LAB_02bf0350;
					bVar5 = UnityEngine_Rigidbody.get_isKinematic(pUVar14);
					if (!bVar5) {
						if (((x_00 == null) || (x_00.headCollider == null)) || (pUVar9 = UnityEngine_Component.get_transform(x_00.headCollider), pUVar9 == null)) goto LAB_02bf0350;
						UVar42 = UnityEngine_Transform.get_position(pUVar9);
						fVar26 = UVar42.z - fVar33;
						fVar27 = UVar42.x - (float)uVar20;
						fVar40 = UVar42.y - (float)uVar24;
						fVar35 = fVar26 * fVar26 + fVar27 * fVar27 + fVar40 * fVar40;
						if (fVar35 <= 0.0001) {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar34._0_4_ = (pUVar13.upVector).x;
							uVar34._4_4_ = (pUVar13.upVector).y;
							fVar26 = (pUVar13.upVector).z;
						}
						else {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar35 = SQRT(fVar35);
							if (fVar35 <= 1e-05) {
								pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar34._0_4_ = (pUVar13.zeroVector).x;
								uVar34._4_4_ = (pUVar13.zeroVector).y;
								fVar26 = (pUVar13.zeroVector).z;
							}
							else {
								uVar34 = CONCAT44(fVar40 / fVar35,fVar27 / fVar35);
								fVar26 = fVar26 / fVar35;
							}
						}
						fVar35 = this.playerPushUp;
						pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar29 = (pUVar13.upVector).x;
						uVar30 = (pUVar13.upVector).y;
						fVar27 = (pUVar13.upVector).z;
						fVar40 = (float)uVar34 + (float)uVar29 * fVar35;
						fVar38 = (float)((ulong)uVar34 >> 0x20) + (float)uVar30 * fVar35;
						fVar26 = fVar26 + fVar27 * fVar35;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar35 = SQRT(fVar26 * fVar26 + fVar40 * fVar40 + fVar38 * fVar38);
						if (fVar35 <= 1e-05) {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar23._0_4_ = (pUVar13.zeroVector).x;
							uVar23._4_4_ = (pUVar13.zeroVector).y;
							fVar26 = (pUVar13.zeroVector).z;
						}
						else {
							uVar23 = CONCAT44(fVar38 / fVar35,fVar40 / fVar35);
							fVar26 = fVar26 / fVar35;
						}
						fVar35 = this.playerPush;
						fVar38 = 1.0 - distance / this.pushRadius;
						fVar27 = (float)uVar23 * fVar35 * fVar38 * fVar21;
						fVar40 = (float)((ulong)uVar23 >> 0x20) * fVar35 * fVar38 * fVar21;
						fVar35 = fVar21 * fVar26 * fVar35 * fVar38;
						UVar42 = UnityEngine_Rigidbody.get_velocity(pUVar14);
						UVar45.z = UVar42.z + fVar35;
						UVar45.x = UVar42.x + fVar27;
						UVar45.y = UVar42.y + fVar40;
						UnityEngine_Rigidbody.set_velocity(pUVar14,UVar45);
						goto LAB_02bef3c4;
					}
				}
			}
			else {
				uVar19 = 0;
				bVar4 = false;
				iVar6 = 0;
				distance = 3.4028235e+38;
				fVar21 = 0.0;
			}
			fVar27 = 0.0;
			fVar40 = 0.0;
		}
		else {
		LAB_02bef3ac:
			uVar19 = 0;
			bVar4 = false;
			iVar6 = 0;
			distance = 3.4028235e+38;
			fVar21 = 0.0;
			fVar35 = 0.0;
		}
		LAB_02bef3c4:
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 =  Wardraft_Combat_ExplosionSystem.LastResult;
		if (__this_02 != null) {
			value = &WStack_c0;
			WStack_c0._26_2_ = 0;
			WStack_c0.distance = distance;
			WStack_c0.exposure = fVar21;
			WStack_c0.damage = iVar6;
			WStack_c0.push.x = fVar27;
			WStack_c0.push.y = fVar40;
			WStack_c0.push.z = fVar35;
			WStack_c0.killZone = bVar4;
			WStack_c0.covered = (bool)uVar19;
			System_Collections_Generic_Dictionary<object,_ExplosionSystem_Result>.set_Item(__this_02,core,value,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_set_Item__);
			__ = extraout_x1_01;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__ = extraout_x1_02;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__ = extraout_x1_04;
			}
			if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == core) {
				pUVar9 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,value);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				value = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
				if (bVar4) {
					if (pUVar9 == null) goto LAB_02bf0350;
					UVar42 = UnityEngine_Transform.get_position(pUVar9);
					__ = extraout_x1_06;
					fVar33 = UVar42.z - fVar33;
					fVar27 = UVar42.x - (float)uVar20;
					fVar35 = UVar42.y - (float)uVar24;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						__ = extraout_x1_08;
					}
					fVar33 = SQRT(fVar33 * fVar33 + fVar27 * fVar27 + fVar35 * fVar35);
				}
				else {
					fVar33 = 3.4028235e+38;
					__ = extraout_x1_05;
				}
				fVar35 = this.hapticRadius;
				if (fVar33 < fVar35) {
					fVar27 = this.hapticMax;
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_03 = Wardraft_Interaction_HandGrabber.All;
					if (__this_03 == null) goto LAB_02bf0350;
					System_Collections_Generic_List<object>.GetEnumerator(&WStack_c0, __this_03,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
					SStack_190._version = (int)WStack_c0.push.x;
					SStack_190._index = WStack_c0.damage;
					SStack_190._list = CONCAT44(WStack_c0.exposure,WStack_c0.distance);
					SStack_190._current = CONCAT44(WStack_c0.push.z,WStack_c0.push.y);
					while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), bVar4) {
						Wardraft_Interaction_HandGrabber.Haptic(SStack_190._current, (1.0 - fVar33 / fVar35) * fVar27,this.hapticDuration);
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					__ = extraout_x1_09;
				}
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__ = extraout_x1_10;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__ = extraout_x1_12;
			}
			killedHere = 0x0;
			if ((bVar3 == false) && (Wardraft_Combat_CombatNetwork._Main_k__BackingField == core)) {
				if (core._LocalDead_k__BackingField == false) {
					killedHere = 0x0;
				}
				else {
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						__ = extraout_x1_13;
					}
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						__ = extraout_x1_15;
					}
					killedHere = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
				}
			}
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__ = extraout_x1_16;
			}
			Wardraft_Combat_ExplosionSystem.PushItems(p,eye,killedHere,__);
			WStack_200.itemId = e.itemId;
			WStack_200.fromHere = e.fromHere;
			WStack_200._21_3_ = *(undefined3 *)&e.field_0x15;
			WStack_200._8_8_ = *(undefined8 *)&(e.position).z;
			WStack_200.position.x = (e.position).x;
			WStack_200.position.y = (e.position).y;
			Wardraft_Combat_ExplosionSystem.PredictRemoteDeaths(core,&WStack_200,value);
			__this_04 =  Wardraft_Combat_CombatNetwork.get_Players(core);
			if (__this_04 != null) {
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&WStack_c0,__this_04,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
				SStack_1b0._version = (int)WStack_c0.push.x;
				SStack_1b0._index = WStack_c0.damage;
				SStack_1b0._dictionary =  CONCAT44(WStack_c0.exposure,WStack_c0.distance);
				SStack_1b0._currentValue = CONCAT44(WStack_c0.push.z,WStack_c0.push.y);
		LAB_02bef74c:
				do {
					do {
						do {
							bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_1b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__);
							x = SStack_1b0._currentValue;
							if (!bVar3) {
								System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_1b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
								return;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(x,null);
						} while (bVar3);
						pUVar14 = (((long)x + 0xa8)).monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
					} while (bVar3);
					__this_05 = (((long)x + 0xa8)).monitor;
				} while (__this_05.active == false);
				if (*(char *)((long)&(((long)x + 0x180)).monitor + 4) == '\x02') goto code_r0x02bef7cc;
				goto LAB_02bef7e8;
			}
		}
		LAB_02bf0350:
		ThrowNullReferenceException();
		code_r0x02bef7cc:
		fVar33 = Wardraft_Combat_CorpseView.get_Age(__this_05);
		if (0.5 <= fVar33) {
			__this_05 = (((long)x + 0xa8)).monitor;
		LAB_02bef7e8:
			bVar3 = Wardraft_Combat_CorpseView.Blast(__this_05,center,this.itemPushRadius,this.corpsePush,0.6);
			if (bVar3) {
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar6 = Wardraft_Combat_ExplosionSystem. _CorpsesPushed_k__BackingField;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_ExplosionSystem._CorpsesPushed_k__BackingField = iVar6 + 1;
			}
		}
		goto LAB_02bef74c;
	}

	private static void PredictRemoteDeaths(CombatNetwork core, ExplosionEvent e)
	{
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o direction;
		Il2CppObject *this;
		bool bVar1;
		int iVar2;
		int iVar3;
		Wardraft_Weapons_ExplosiveSettings_o *__this_00;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		UnityEngine_Transform_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Combat_PlayerHitboxes_o *x;
		float nearest;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o direction_00;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		float fStack_114;
		float fStack_110;
		float fStack_10c;
		float fStack_100;
		float fStack_fc;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_f0;
		bool abStack_d4 [4];
		UnityEngine_Vector3_o UStack_d0;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_c0;

		SStack_c0._dictionary = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._currentValue = 0x0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		abStack_d4[0] = false;
		if (core != null) {
			bVar1 = Wardraft_Combat_CombatNetwork.get_Online(core);
			if (bVar1) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork.PredictKills != false) && (iVar3 = e.thrower, iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(core), iVar3 == iVar2)) {
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Weapons_ExplosiveSettings.Get();
					fVar10 = (e.position).x;
					fVar11 = (e.position).y;
					fVar12 = (e.position).z;
					p_01 = e.position;
					p_00 = e.position;
					p = e.position;
					__this_01 =  Wardraft_Combat_CombatNetwork.get_Players(core);
					if (__this_01 == null) goto LAB_02bf2ca8;
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_f0,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
					SStack_c0._index = SStack_f0._index;
					SStack_c0._version = SStack_f0._version;
					SStack_c0._dictionary = SStack_f0._dictionary;
					SStack_c0._currentValue = SStack_f0._currentValue;
					while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), this = SStack_c0._currentValue, bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar4 = 0x0;
						bVar1 = UnityEngine_Object.op_Equality(this,null);
						if (!bVar1) {
							if (((*(bool *)((long)this + 0x54) == false) && (*(bool *)((long)this + 0x5c) == false)) && (bVar1 = Wardraft_Combat_PlayerCombatState.get_IsProtected(this), !bVar1)) {
								if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = Wardraft_Combat_ExplosionSystem.BodySamples(this, Wardraft_Combat_ExplosionSystem. remoteSamples,pMVar4);
								if (bVar1) {
									if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									nearest = Wardraft_Combat_ExplosionSystem.NearestHitbox(this,p,&UStack_d0, pMVar4);
									if (nearest != 3.4028235e+38) {
										if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar6 = Wardraft_Combat_ExplosionSystem.Exposure(p_00,Wardraft_Combat_ExplosionSystem. remoteSamples,nearest + 0.3 <= __this_00.killRadius, abStack_d4,in_x3);
										iVar3 = Wardraft_Weapons_ExplosiveSettings.DamageAt(__this_00,nearest + 0.3,fVar6);
										iVar2 = Wardraft_Combat_PlayerCombatState.get_PredictedHealth(this);
										if (iVar2 <= iVar3) {
											x = *(Wardraft_Combat_PlayerHitboxes_o **)((long)this + 0x28);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Inequality(x,null);
											if (bVar1) {
												__this_02 = Wardraft_Combat_PlayerHitboxes.Bone(*(Wardraft_Combat_PlayerHitboxes_o **) ((long)this + 0x28),1);
											}
											else {
												__this_02 = 0x0;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
											if (bVar1) {
												UVar14.y = UStack_d0.y;
												UVar14.x = UStack_d0.x;
												UVar14.z = UStack_d0.z;
												UVar14 = UnityEngine_Transform.InverseTransformPoint(__this_02,UVar14);
												fStack_100 = UVar14.z;
												fStack_fc = UVar14.y;
												fVar6 = UVar14.x;
											}
											else {
												pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar6 = (pUVar5.zeroVector).x;
												fStack_fc = (pUVar5.zeroVector).y;
												fStack_100 = (pUVar5.zeroVector).z;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
											fStack_114 = UStack_d0.z;
											fStack_110 = UStack_d0.y;
											fStack_10c = UStack_d0.x;
											if (bVar1) {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fStack_10c = fStack_10c - fVar10;
												fStack_110 = fStack_110 - fVar11;
												fStack_114 = fStack_114 - fVar12;
												fVar13 = fStack_114 * fStack_114 + fStack_10c * fStack_10c + fStack_110 * fStack_110;
												fVar9 = SQRT(fVar13);
												if (fVar9 <= 1e-05) {
													pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar7 = (pUVar5.zeroVector).x;
													fVar8 = (pUVar5.zeroVector).y;
													fVar9 = (pUVar5.zeroVector).z;
												}
												else {
													fVar7 = fStack_10c / fVar9;
													fVar8 = fStack_110 / fVar9;
													fVar9 = fStack_114 / fVar9;
												}
												direction_00.y = fVar8;
												direction_00.x = fVar7;
												direction_00.z = fVar9;
												UVar14 = UnityEngine_Transform.InverseTransformDirection(__this_02,direction_00);
												fVar8 = UVar14.z;
												fVar7 = UVar14.y;
												fVar9 = UVar14.x;
											}
											else {
												pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
												fStack_10c = UStack_d0.x - fVar10;
												fStack_110 = UStack_d0.y - fVar11;
												fStack_114 = UStack_d0.z - fVar12;
												fVar9 = (pUVar5.upVector).x;
												fVar7 = (pUVar5.upVector).y;
												fVar8 = (pUVar5.upVector).z;
												fVar13 = fStack_10c * fStack_10c + fStack_110 * fStack_110 + fStack_114 * fStack_114;
											}
											iVar3 = e.thrower;
											if (fVar13 <= 0.0001) {
												pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
												fStack_10c = (pUVar5.upVector).x;
												fStack_110 = (pUVar5.upVector).y;
												fStack_114 = (pUVar5.upVector).z;
											}
											else {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar13 = SQRT(fVar13);
												if (fVar13 <= 1e-05) {
													pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
													fStack_10c = (pUVar5.zeroVector).x;
													fStack_110 = (pUVar5.zeroVector).y;
													fStack_114 = (pUVar5.zeroVector).z;
												}
												else {
													fStack_10c = fStack_10c / fVar13;
													fStack_110 = fStack_110 / fVar13;
													fStack_114 = fStack_114 / fVar13;
												}
											}
											in_x3 = 0x0;
											direction.y = fStack_110;
											direction.x = fStack_10c;
											direction.z = fStack_114;
											localPos.y = fStack_fc;
											localPos.x = fVar6;
											localPos.z = fStack_100;
											localNormal.y = fVar7;
											localNormal.x = fVar9;
											localNormal.z = fVar8;
											bVar1 = Wardraft_Combat_CombatNetwork.PredictKill(core,this,iVar3,0,1, localPos,localNormal,direction,0x3fffffff,2, "",false,false,0);
											if ((bVar1) && (iVar3 = e.thrower, iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(core), iVar3 == iVar2)) {
												pMVar4 = extraout_x1;
												if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar4 = extraout_x1_00;
												}
												bVar1 = Wardraft_Combat_ExplosionSystem.SureBlastKill(p_01,nearest, Wardraft_Combat_ExplosionSystem. remoteSamples,pMVar4);
												if (bVar1) {
													Wardraft_Combat_CombatNetwork.ClaimBlastKillFeedback(core,this);
												}
											}
										}
									}
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
				}
			}
			return;
		}
		LAB_02bf2ca8:
		ThrowNullReferenceException();
	}

	public static bool SureBlastKill(Vector3 p, float nearest, Vector3[] body)
	{
		undefined4 uVar1;
		undefined4 uVar2;
		bool bVar3;
		Wardraft_Weapons_ExplosiveSettings_o *method_00;
		Wardraft_Combat_ExplosionSystem_c *method_01;
		MethodInfo *extraout_x1;
		int iVar4;
		ulong uVar5;
		float *pfVar6;
		float fVar7;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o b;

		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
		}
		method_00 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (method_00 != null) {
			if (method_00.killRadius < nearest + 1.0) {
				bVar3 = false;
			}
			else {
				fVar7 = method_00.losLift;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					method_00 =  func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
				}
				a = Wardraft_Combat_ExplosionSystem.Origin(p,fVar7,method_00);
				if (body == null) goto LAB_02bf2f14;
				uVar5 = 0;
				iVar4 = 0;
				pfVar6 = &body[0].z;
				do {
					uVar1 = ((pfVar6 + -2)).x;
					uVar2 = ((pfVar6 + -2)).y;
					b.y = (float)uVar2;
					b.x = (float)uVar1;
					fVar7 = *pfVar6;
					method_01 = Wardraft_Combat_ExplosionSystem_TypeInfo;
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						method_01 = func_0x02600b6c();
					}
					b.z = fVar7;
					bVar3 = Wardraft_Combat_ExplosionSystem.BlastBlocked(a,b,method_01);
					uVar5 = uVar5 + 1;
					iVar4 = iVar4 + (~(uint)bVar3 & 1);
					pfVar6 = pfVar6 + 3;
				} while (uVar5 != 5);
				bVar3 = 2 < iVar4;
			}
			return bVar3;
		}
		LAB_02bf2f14:
		ThrowNullReferenceException();
	}

	public static float Exposure(Vector3 p, Vector3[] body, bool killZone, out bool covered)
	{
		uint uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		bool bVar8;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar9;
		MethodInfo *method_00;
		Wardraft_Combat_ExplosionSystem_c *pWVar10;
		ulong uVar11;
		int iVar12;
		System_Single_array *pSVar13;
		ulong uVar14;
		float *pfVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;

		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Weapons_ExplosiveSettings.Get();
		*covered = false;
		if (pWVar9 != null) {
			if (killZone) {
				pSVar13 = pWVar9.killCoverHeights;
				if ((pSVar13 == null) || (uVar11 = pSVar13.Length, uVar11 == 0)) {
					pSVar13 = func_0x02600adc(float___TypeInfo,1);
					if (pSVar13 == null) goto LAB_02bf1d84;
					uVar1 = (uint)pSVar13.Length;
					uVar11 = (ulong)uVar1;
					if (uVar1 == 0) {
		LAB_02bf1d80:
						ThrowIndexOutOfRangeException();
					}
					pSVar13[0] = pWVar9.losLift;
				}
				if (0 < (int)uVar11) {
					uVar14 = 0;
					do {
						if ((uVar11 & 0xffffffff) <= uVar14) goto LAB_02bf1d80;
						fVar16 = pSVar13[uVar14];
						pWVar10 = Wardraft_Combat_ExplosionSystem_TypeInfo;
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							pWVar10 = func_0x02600b6c();
						}
						UVar18 = Wardraft_Combat_ExplosionSystem.Origin(p,fVar16,pWVar10);
						if (body == null) goto LAB_02bf1d84;
						uVar11 = 0;
						pfVar15 = &body[0].z;
						do {
							if ((uint)body.Length <= uVar11) goto LAB_02bf1d80;
							uVar6 = ((pfVar15 + -2)).x;
							uVar7 = ((pfVar15 + -2)).y;
							UVar17.y = (float)uVar7;
							UVar17.x = (float)uVar6;
							fVar16 = *pfVar15;
							pWVar10 = Wardraft_Combat_ExplosionSystem_TypeInfo;
							if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
								pWVar10 = func_0x02600b6c();
							}
							UVar17.z = fVar16;
							bVar8 = Wardraft_Combat_ExplosionSystem.BlastBlocked(UVar18,UVar17,pWVar10);
							if (!bVar8) {
								return 1.0;
							}
							uVar11 = uVar11 + 1;
							pfVar15 = pfVar15 + 3;
						} while (uVar11 != 5);
						uVar11 = pSVar13.Length;
						uVar14 = uVar14 + 1;
					} while ((long)uVar14 < (long)(int)uVar11);
				}
				*covered = true;
				fVar16 = 0.0;
			}
			else {
				fVar16 = pWVar9.losLift;
				pWVar10 = Wardraft_Combat_ExplosionSystem_TypeInfo;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					pWVar10 = func_0x02600b6c();
				}
				UVar18 = Wardraft_Combat_ExplosionSystem.Origin(p,fVar16,pWVar10);
				UVar17 = Wardraft_Combat_ExplosionSystem.Origin(p,pWVar9.coverLift,method_00);
				if (body == null) goto LAB_02bf1d84;
				uVar11 = 0;
				iVar12 = 0;
				pfVar15 = &body[0].z;
				do {
					if ((uint)body.Length <= uVar11) goto LAB_02bf1d80;
					uVar2 = ((pfVar15 + -2)).x;
					uVar3 = ((pfVar15 + -2)).y;
					b.y = (float)uVar3;
					b.x = (float)uVar2;
					fVar16 = *pfVar15;
					pWVar10 = Wardraft_Combat_ExplosionSystem_TypeInfo;
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						pWVar10 = func_0x02600b6c();
					}
					b.z = fVar16;
					bVar8 = Wardraft_Combat_ExplosionSystem.BlastBlocked(UVar18,b,pWVar10);
					if (bVar8) {
						if ((uint)body.Length <= uVar11) goto LAB_02bf1d80;
						uVar4 = ((pfVar15 + -2)).x;
						uVar5 = ((pfVar15 + -2)).y;
						b_00.y = (float)uVar5;
						b_00.x = (float)uVar4;
						fVar16 = *pfVar15;
						pWVar10 = Wardraft_Combat_ExplosionSystem_TypeInfo;
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							pWVar10 = func_0x02600b6c();
						}
						b_00.z = fVar16;
						bVar8 = Wardraft_Combat_ExplosionSystem.BlastBlocked(UVar17,b_00,pWVar10);
						if (!bVar8) goto LAB_02bf1c10;
					}
					else {
		LAB_02bf1c10:
						iVar12 = iVar12 + 1;
					}
					uVar11 = uVar11 + 1;
					pfVar15 = pfVar15 + 3;
				} while (uVar11 != 5);
				fVar16 = (float)iVar12 / 5.0;
				*covered = iVar12 == 0;
			}
			return fVar16;
		}
		LAB_02bf1d84:
		ThrowNullReferenceException();
	}

	public static bool BlastBlocked(Vector3 a, Vector3 b)
	{
		bool bVar1;
		int layerMask;
		uint uVar2;
		UnityEngine_Collider_o *c;
		MethodInfo *method_00;
		UnityEngine_RaycastHit_array *pUVar3;
		ulong uVar4;
		long lVar5;
		float maxDistance;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o direction;

		fVar6 = b.x - a.x;
		fVar7 = b.y - a.y;
		fVar8 = b.z - a.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		maxDistance = SQRT(fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7);
		if (0.0001 <= maxDistance) {
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar3 = Wardraft_Combat_ExplosionSystem.blastHits;
			layerMask = Wardraft_Combat_ExplosionSystem.get_World(Wardraft_Combat_ExplosionSystem_TypeInfo);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			direction.y = fVar7 / maxDistance;
			direction.x = fVar6 / maxDistance;
			direction.z = fVar8 / maxDistance;
			uVar2 = UnityEngine_Physics.RaycastNonAlloc(a,direction,pUVar3,maxDistance,layerMask,1);
			if (0 < (int)uVar2) {
				uVar4 = 0;
				lVar5 = 0x20;
				while( true ) {
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar3 = Wardraft_Combat_ExplosionSystem.blastHits;
					c = UnityEngine_RaycastHit.get_collider(((long)pUVar3.m_Items + lVar5 + -0x20));
					bVar1 = Wardraft_Combat_ExplosionSystem.IsStructural(c,method_00);
					if (bVar1) break;
					bVar1 = (ulong)uVar2 - 1 == uVar4;
					uVar4 = uVar4 + 1;
					lVar5 = lVar5 + 0x2c;
					if (bVar1) {
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	public static bool IsStructural(Collider c)
	{
		bool bVar1;
		int key;
		int iVar2;
		System_Collections_Generic_Dictionary_int__bool__o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		UnityEngine_Vector3_o UVar4;
		bool abStack_24 [4];

		abStack_24[0] = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		if (bVar1) {
			return false;
		}
		if (c != null) {
			key = UnityEngine_Object.GetInstanceID(c);
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
			}
			pSVar3 = Wardraft_Combat_ExplosionSystem.structural;
			if (pSVar3 != null) {
				bVar1 = System_Collections_Generic_Dictionary<int,_bool>.TryGetValue(pSVar3,key,abStack_24,  Method_System_Collections_Generic_Dictionary<int,_bool>_TryGetValue__);
				if (bVar1) {
					return abStack_24[0] != false;
				}
				method_00 = extraout_x1_00;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				UVar4 = Wardraft_Combat_ExplosionSystem.Sizes(c,method_00);
				if (0.35 <= UVar4.y) {
					bVar1 = 0.6 <= UVar4.z && (0.12 <= UVar4.x || 0.9 <= UVar4.y);
				}
				else {
					bVar1 = false;
				}
				pSVar3 = Wardraft_Combat_ExplosionSystem.structural;
				if (pSVar3 != null) {
					iVar2 = System_Collections_Generic_Dictionary<int,_bool>.get_Count(pSVar3, Method_System_Collections_Generic_Dictionary<int,_bool>_get_Count__);
					if (0x2000 < iVar2) {
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Combat_ExplosionSystem.structural;
						if (pSVar3 == null) goto LAB_02bf3320;
						System_Collections_Generic_Dictionary<int,_bool>.Clear(pSVar3, Method_System_Collections_Generic_Dictionary<int,_bool>_Clear__);
					}
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Combat_ExplosionSystem.structural;
					if (pSVar3 != null) {
						System_Collections_Generic_Dictionary<int,_bool>.set_Item(pSVar3,key,bVar1,  Method_System_Collections_Generic_Dictionary<int,_bool>_set_Item__);
						return bVar1;
					}
				}
			}
		}
		LAB_02bf3320:
		ThrowNullReferenceException();
	}

	public static bool IsMinor(Vector3 sorted)
	{
		if (sorted.y < 0.35) {
			return true;
		}
		return sorted.z < 0.6 || sorted.x < 0.12 && sorted.y < 0.9;
	}

	public static Vector3 Sizes(Collider c)
	{
		byte bVar1;
		byte bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *this;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Collider_c *pUVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Bounds_o UStack_68;

		if (c == null) {
		LAB_02bf0fa8:
			ThrowNullReferenceException();
		}
		if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (c.klass._2).naturalAligment) && ((c.klass._2).typeHierarchy[(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) {
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar10 = (pUVar6.oneVector).x * 1000.0;
			fVar11 = (pUVar6.oneVector).y * 1000.0;
			UStack_68.m_Extents.x = (pUVar6.oneVector).z * 1000.0;
			goto LAB_02bf0f8c;
		}
		this = UnityEngine_Component.get_transform(c);
		if (this == null) goto LAB_02bf0fa8;
		UVar14 = UnityEngine_Transform.get_lossyScale(this);
		pUVar5 = c.klass;
		fVar11 = ABS(UVar14.x);
		fVar10 = ABS(UVar14.y);
		bVar1 = (pUVar5._2).naturalAligment;
		bVar2 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
		fVar9 = ABS(UVar14.z);
		if ((bVar1 < bVar2) || ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_BoxCollider_TypeInfo)) {
			bVar2 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
			if ((bVar1 < bVar2) || ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_SphereCollider_TypeInfo)) {
				bVar2 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
				if ((bVar2 <= bVar1) && ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_CapsuleCollider_TypeInfo)) {
					fVar7 = UnityEngine_CapsuleCollider.get_radius(c);
					fVar7 = fVar7 + fVar7;
					fVar8 = UnityEngine_CapsuleCollider.get_height(c);
					if (fVar8 <= fVar7) {
						fVar8 = fVar7;
					}
					iVar4 = UnityEngine_CapsuleCollider.get_direction(c);
					UStack_68.m_Extents.y = fVar7;
					UStack_68.m_Extents.z = fVar7;
					UStack_68.m_Extents.x = fVar8;
					if ((iVar4 != 0) && (iVar4 = UnityEngine_CapsuleCollider.get_direction(c), UStack_68.m_Extents.y = fVar8, UStack_68.m_Extents.x = fVar7, iVar4 != 1)) {
						UStack_68.m_Extents.y = fVar7;
						UStack_68.m_Extents.z = fVar8;
					}
					goto LAB_02bf0f60;
				}
				bVar2 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
				if ((bVar2 <= bVar1) && ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_MeshCollider_TypeInfo)) {
					x =  UnityEngine_MeshCollider.get_sharedMesh(c);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						__this_00 = UnityEngine_MeshCollider.get_sharedMesh(c);
						if (__this_00 == null) goto LAB_02bf0fa8;
						UnityEngine_Mesh.get_bounds(&UStack_68,__this_00);
						UStack_68.m_Extents.x = UStack_68.m_Extents.x + UStack_68.m_Extents.x;
						UStack_68.m_Extents.y = UStack_68.m_Extents.y + UStack_68.m_Extents.y;
						UStack_68.m_Extents.z = UStack_68.m_Extents.z + UStack_68.m_Extents.z;
						goto LAB_02bf0f60;
					}
				}
				UnityEngine_Collider.get_bounds(&UStack_68,c);
				UStack_68.m_Extents.x = UStack_68.m_Extents.x + UStack_68.m_Extents.x;
				fVar10 = UStack_68.m_Extents.y + UStack_68.m_Extents.y;
				fVar9 = UStack_68.m_Extents.z + UStack_68.m_Extents.z;
			}
			else {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar7 = (pUVar6.oneVector).x;
				fVar12 = (pUVar6.oneVector).y;
				fVar13 = (pUVar6.oneVector).z;
				fVar8 = UnityEngine_SphereCollider.get_radius(c);
				if (fVar10 <= fVar9) {
					fVar10 = fVar9;
				}
				if (fVar11 <= fVar10) {
					fVar11 = fVar10;
				}
				fVar11 = fVar11 * (fVar8 + fVar8);
				UStack_68.m_Extents.x = fVar7 * fVar11;
				fVar10 = fVar12 * fVar11;
				fVar9 = fVar13 * fVar11;
			}
		}
		else {
			UVar14 = UnityEngine_BoxCollider.get_size(c);
			UStack_68.m_Extents.z = UVar14.z;
			UStack_68.m_Extents.y = UVar14.y;
			UStack_68.m_Extents.x = UVar14.x;
		LAB_02bf0f60:
			UStack_68.m_Extents.x = fVar11 * UStack_68.m_Extents.x;
			fVar10 = fVar10 * UStack_68.m_Extents.y;
			fVar9 = fVar9 * UStack_68.m_Extents.z;
		}
		fVar11 = fVar10;
		if (UStack_68.m_Extents.x <= fVar10) {
			fVar11 = UStack_68.m_Extents.x;
			UStack_68.m_Extents.x = fVar10;
		}
		fVar8 = fVar9;
		if (UStack_68.m_Extents.x <= fVar9) {
			fVar8 = UStack_68.m_Extents.x;
			UStack_68.m_Extents.x = fVar9;
		}
		fVar10 = fVar8;
		if (fVar11 <= fVar8) {
			fVar10 = fVar11;
			fVar11 = fVar8;
		}
		LAB_02bf0f8c:
		UVar14.y = fVar11;
		UVar14.x = fVar10;
		UVar14.z = UStack_68.m_Extents.x;
		return UVar14;
	}

	public static void ClearCoverCache()
	{
		int length;
		System_Collections_Generic_Dictionary_int__bool__o *pSVar1;
		System_Int32_array *array;

		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Combat_ExplosionSystem.structural;
		if (pSVar1 != null) {
			length = pSVar1._count;
			if (0 < length) {
				array = pSVar1._buckets;
				if (array == null) {
					ThrowNullReferenceException(0,Method_System_Collections_Generic_Dictionary<int,_bool>_Clear__);
				}
				System_Array.Clear(array,0,(int)array.Length);
				pSVar1._count = 0;
				pSVar1._freeList = -1;
				pSVar1._freeCount = 0;
				System_Array.Clear(pSVar1._entries,0,length);
			}
			pSVar1._version = pSVar1._version + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool FireSpots(Vector3 p, float maxDrop, out RaycastHit top, out bool topMinor, out RaycastHit below, out bool hasBelow)
	{
		undefined8 *puVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		Wardraft_Combat_ExplosionSystem_c *method_00;
		UnityEngine_Collider_o *pUVar6;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *y;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_RaycastHit_array *pUVar9;
		ulong uVar10;
		long lVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o origin;
		UnityEngine_RaycastHit_o UStack_d0;

		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		*topMinor = false;
		*hasBelow = false;
		*(undefined8 *)&(below.m_UV).y = 0;
		below.m_Distance = 0.0;
		(below.m_UV).x = 0.0;
		*(undefined8 *)&(below.m_Point).z = 0;
		(below.m_Point).x = 0.0;
		(below.m_Point).y = 0.0;
		below.m_FaceID = 0;
		below.m_Distance = 0.0;
		(below.m_Normal).y = 0.0;
		(below.m_Normal).z = 0.0;
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar14 = (pUVar8.upVector).x;
		fVar12 = (pUVar8.upVector).y;
		fVar13 = (pUVar8.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar16 = pUVar8.downVector;
		method_00 = Wardraft_Combat_ExplosionSystem_TypeInfo;
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar4 = Wardraft_Combat_ExplosionSystem.get_World(method_00);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		UVar15.y = p.y + fVar12 * 0.3;
		UVar15.x = p.x + fVar14 * 0.3;
		UVar15.z = p.z + fVar13 * 0.3;
		bVar2 = UnityEngine_Physics.Raycast(UVar15,UVar16,top,maxDrop + 0.3,iVar4,1);
		if (bVar2) {
			pUVar6 = UnityEngine_RaycastHit.get_collider(top);
			pMVar7 = extraout_x1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
				pMVar7 = extraout_x1_00;
			}
			bVar3 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar6,pMVar7);
			bVar2 = true;
			if (!bVar3) {
				*topMinor = true;
				UVar16 = UnityEngine_RaycastHit.get_point(top);
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar8.upVector).x;
				fVar13 = (pUVar8.upVector).y;
				fVar14 = (pUVar8.upVector).z;
				if (cRam0000000005e09130 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09130 = '\x01';
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				UVar15 = pUVar8.downVector;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar9 = Wardraft_Combat_ExplosionSystem.blastHits;
				iVar4 = Wardraft_Combat_ExplosionSystem.get_World(Wardraft_Combat_ExplosionSystem_TypeInfo);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				bVar2 = true;
				origin.y = UVar16.y + fVar13 * 0.01;
				origin.x = UVar16.x + fVar12 * 0.01;
				origin.z = UVar16.z + fVar14 * 0.01;
				uVar5 = UnityEngine_Physics.RaycastNonAlloc(origin,UVar15,pUVar9,8.0,iVar4,1);
				if (0 < (int)uVar5) {
					uVar10 = 0;
					lVar11 = 0x20;
					fVar12 = 3.4028235e+38;
					do {
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar9 = Wardraft_Combat_ExplosionSystem.blastHits;
						puVar1 = (undefined8 *)((long)pUVar9.m_Items + lVar11 + -0x20);
						UStack_d0.m_Collider = *(int *)(puVar1 + 5);
						UStack_d0._8_8_ = puVar1[1];
						UStack_d0.m_Point._0_8_ = *puVar1;
						UStack_d0.m_Normal._4_8_ = puVar1[2];
						UStack_d0.m_UV.x = (float)puVar1[4];
						UStack_d0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
						UStack_d0.m_FaceID = (uint)puVar1[3];
						UStack_d0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
						x =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
						y = UnityEngine_RaycastHit.get_collider(top);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(x,y);
						if (!bVar2) {
							pUVar6 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
							pMVar7 = extraout_x1_01;
							if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
								pMVar7 = extraout_x1_02;
							}
							bVar2 = Wardraft_Combat_ExplosionSystem.IsStructural(pUVar6,pMVar7);
							if ((bVar2) && (fVar13 = UnityEngine_RaycastHit.get_distance(&UStack_d0), fVar13 < fVar12)) {
								fVar12 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
								*(undefined8 *)&(below.m_Point).z = UStack_d0._8_8_;
								(below.m_Point).x = UStack_d0.m_Point.x;
								(below.m_Point).y = UStack_d0.m_Point.y;
								below.m_FaceID = UStack_d0.m_FaceID;
								below.m_Distance = UStack_d0.m_Distance;
								(below.m_Normal).y = UStack_d0.m_Normal.y;
								(below.m_Normal).z = UStack_d0.m_Normal.z;
								*(ulong *)&(below.m_UV).y = CONCAT44(UStack_d0.m_Collider,UStack_d0.m_UV.y);
								below.m_Distance = UStack_d0.m_Distance;
								(below.m_UV).x = UStack_d0.m_UV.x;
								*hasBelow = true;
							}
						}
						uVar10 = uVar10 + 1;
						lVar11 = lVar11 + 0x2c;
					} while (uVar5 != uVar10);
					bVar2 = true;
				}
			}
		}
		else {
			bVar2 = false;
		}
		return bVar2;
	}

	private static Vector3 Origin(Vector3 p, float height)
	{
		bool bVar1;
		int layerMask;
		uint uVar2;
		UnityEngine_Collider_o *c;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_RaycastHit_array *pUVar4;
		ulong uVar5;
		long lVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;

		UVar9 = UnityEngine_Vector3.upVector;
		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Combat_ExplosionSystem.blastHits;
		layerMask = Wardraft_Combat_ExplosionSystem.get_World(Wardraft_Combat_ExplosionSystem_TypeInfo);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		uVar2 = UnityEngine_Physics.RaycastNonAlloc(p,UVar9,pUVar4,height + 0.05,layerMask,1);
		if ((int)uVar2 < 1) {
			fVar8 = 3.4028235e+38;
		}
		else {
			uVar5 = 0;
			fVar8 = 3.4028235e+38;
			lVar6 = 0x20;
			do {
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Combat_ExplosionSystem.blastHits;
				if (pUVar4 == null) {
		LAB_02bf0708:
					ThrowNullReferenceException();
				}
				if ((uint)pUVar4.Length <= uVar5) {
		LAB_02bf070c:
					ThrowIndexOutOfRangeException();
				}
				fVar7 = UnityEngine_RaycastHit.get_distance(((long)pUVar4.m_Items + lVar6 + -0x20));
				if (fVar7 < fVar8) {
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Combat_ExplosionSystem.blastHits;
					if (pUVar4 == null) goto LAB_02bf0708;
					if ((uint)pUVar4.Length <= uVar5) goto LAB_02bf070c;
					c = UnityEngine_RaycastHit.get_collider(((long)pUVar4.m_Items + lVar6 + -0x20));
					bVar1 = Wardraft_Combat_ExplosionSystem.IsStructural(c,method_00);
					if (bVar1) {
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar4 = Wardraft_Combat_ExplosionSystem.blastHits;
						if (pUVar4 == null) goto LAB_02bf0708;
						if ((uint)pUVar4.Length <= uVar5) goto LAB_02bf070c;
						fVar8 = UnityEngine_RaycastHit.get_distance(((long)pUVar4.m_Items + lVar6 + -0x20));
					}
				}
				uVar5 = uVar5 + 1;
				lVar6 = lVar6 + 0x2c;
			} while (uVar2 != uVar5);
		}
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		if ((fVar8 < 3.4028235e+38) && (height = fVar8 + -0.05, height <= 0.0)) {
			height = 0.0;
		}
		UVar9.x = p.x + height * (pUVar3.upVector).x;
		UVar9.y = p.y + height * (pUVar3.upVector).y;
		UVar9.z = p.z + height * (pUVar3.upVector).z;
		return UVar9;
	}

	private static void PushItems(Vector3 p, Vector3 eye, LocalPlayerLife killedHere)
	{
		bool bVar1;
		uint uVar2;
		int iVar3;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar4;
		Wardraft_Interaction_Grabbable_o *this;
		Wardraft_Combat_ExplosionSystem_c *pWVar5;
		MethodInfo *extraout_x1;
		System_Collections_Generic_HashSet_object__o *pSVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		UnityEngine_Collider_array *pUVar8;
		UnityEngine_Object_o *x;
		uint uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o start;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o torque;
		float fStack_b8;
		float fStack_b4;

		if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
		}
		pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
		pSVar6 =  Wardraft_Combat_ExplosionSystem.pushed;
		if ((pSVar6 != null) && (System_Collections_Generic_HashSet<object>.Clear(pSVar6, Method_System_Collections_Generic_HashSet<Grabbable>_Clear__), pWVar4 != null)) {
			fVar14 = pWVar4.itemPushRadius;
			pUVar8 = Wardraft_Combat_ExplosionSystem.overlap;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar2 = UnityEngine_Physics.OverlapSphereNonAlloc(p,fVar14,pUVar8,-1,1);
			start = Wardraft_Combat_ExplosionSystem.Origin(p,pWVar4.coverLift,(ulong)uVar2);
			if (0 < (int)uVar2) {
				uVar9 = 0;
				do {
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar8 = Wardraft_Combat_ExplosionSystem.overlap;
					if (pUVar8 == null) goto LAB_02bf25c8;
					if (pUVar8[(int)uVar9] == null) goto LAB_02bf25c8;
					this =  UnityEngine_Component.GetComponentInParent<object>(pUVar8[(int)uVar9],  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(this,null);
					if (!bVar1) {
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 =  Wardraft_Combat_ExplosionSystem.pushed;
						if (pSVar6 == null) goto LAB_02bf25c8;
						bVar1 = System_Collections_Generic_HashSet<object>.Add(pSVar6,this,  Method_System_Collections_Generic_HashSet<Grabbable>_Add__);
						if (bVar1) {
							if (this == null) goto LAB_02bf25c8;
							x = this.body;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar1) {
								if (x == null) goto LAB_02bf25c8;
								bVar1 = UnityEngine_Rigidbody.get_isKinematic(x);
								if ((((!bVar1) && (bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this), !bVar1)) && (this._IsAttached_k__BackingField == false)) && (((this._HeldElsewhere_k__BackingField == false && (this._SimulatePhysics_k__BackingField != false)) && (this.holdStill == false)))) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(killedHere,null);
									if (bVar1) {
										if (killedHere == null) goto LAB_02bf25c8;
										bVar1 = Wardraft_Combat_LocalPlayerLife.DroppedByLastDeath(killedHere,this);
										if (bVar1) {
											if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar3 = Wardraft_Combat_ExplosionSystem. _DeathDropsNotPushed_k__BackingField;
											if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Combat_ExplosionSystem. _DeathDropsNotPushed_k__BackingField = iVar3 + 1;
											goto LAB_02bf2020;
										}
									}
									UVar15 = UnityEngine_Rigidbody.get_worldCenterOfMass(x);
									pWVar5 = Wardraft_Combat_ExplosionSystem_TypeInfo;
									if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
										pWVar5 = func_0x02600b6c();
									}
									iVar3 = Wardraft_Combat_ExplosionSystem.get_World(pWVar5);
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Physics_TypeInfo);
									}
									bVar1 = UnityEngine_Physics.Linecast(eye,UVar15,iVar3,1);
									if (bVar1) {
										pWVar5 = Wardraft_Combat_ExplosionSystem_TypeInfo;
										if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
											pWVar5 = func_0x02600b6c();
										}
										iVar3 = Wardraft_Combat_ExplosionSystem.get_World(pWVar5);
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Physics_TypeInfo);
										}
										bVar1 = UnityEngine_Physics.Linecast(start,UVar15,iVar3,1);
										if (bVar1) goto LAB_02bf2020;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fStack_b4 = UVar15.x - p.x;
									fStack_b8 = UVar15.y - p.y;
									fVar12 = UVar15.z - p.z;
									fVar11 = fVar12 * fVar12 + fStack_b4 * fStack_b4 + fStack_b8 * fStack_b8;
									fVar13 = SQRT(fVar11);
									fVar10 = fVar13 / pWVar4.itemPushRadius;
									fVar14 = fVar10;
									if (1.0 < fVar10) {
										fVar14 = 1.0;
									}
									fVar14 = 1.0 - fVar14;
									if (fVar10 < 0.0) {
										fVar14 = 1.0;
									}
									if (fVar11 <= 0.0001) {
										pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
										fStack_b4 = (pUVar7.upVector).x;
										fStack_b8 = (pUVar7.upVector).y;
										fVar12 = (pUVar7.upVector).z;
									}
									else {
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (fVar13 <= 1e-05) {
											pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
											fStack_b4 = (pUVar7.zeroVector).x;
											fStack_b8 = (pUVar7.zeroVector).y;
											fVar12 = (pUVar7.zeroVector).z;
										}
										else {
											fStack_b4 = fStack_b4 / fVar13;
											fStack_b8 = fStack_b8 / fVar13;
											fVar12 = fVar12 / fVar13;
										}
									}
									pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar10 = (pUVar7.upVector).x;
									fVar11 = (pUVar7.upVector).y;
									fVar13 = (pUVar7.upVector).z;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fStack_b4 = fStack_b4 + fVar10 * 0.5;
									fStack_b8 = fStack_b8 + fVar11 * 0.5;
									fVar12 = fVar12 + fVar13 * 0.5;
									fVar10 = SQRT(fVar12 * fVar12 + fStack_b4 * fStack_b4 + fStack_b8 * fStack_b8);
									if (fVar10 <= 1e-05) {
										pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
										fStack_b4 = (pUVar7.zeroVector).x;
										fStack_b8 = (pUVar7.zeroVector).y;
										fVar12 = (pUVar7.zeroVector).z;
									}
									else {
										fStack_b4 = fStack_b4 / fVar10;
										fStack_b8 = fStack_b8 / fVar10;
										fVar12 = fVar12 / fVar10;
									}
									fVar10 = pWVar4.itemPush;
									UVar15.x = fVar14 * fStack_b4 * fVar10;
									UVar15.y = fVar14 * fStack_b8 * fVar10;
									UVar15.z = fVar14 * fVar12 * fVar10;
									UnityEngine_Rigidbody.AddForce(x,UVar15,2);
									UVar15 = UnityEngine_Random.get_insideUnitSphere();
									torque.x = fVar14 * UVar15.x * 6.0;
									torque.y = fVar14 * UVar15.y * 6.0;
									torque.z = fVar14 * UVar15.z * 6.0;
									UnityEngine_Rigidbody.AddTorque(x,torque,2);
									if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar3 = Wardraft_Combat_ExplosionSystem. _ItemsPushed_k__BackingField;
									if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Combat_ExplosionSystem. _ItemsPushed_k__BackingField = iVar3 + 1;
								}
							}
						}
					}
		LAB_02bf2020:
					uVar9 = uVar9 + 1;
				} while (uVar2 != uVar9);
			}
			return;
		}
		LAB_02bf25c8:
		ThrowNullReferenceException();
	}

	public static float NearestHitbox(PlayerCombatState pl, Vector3 p, out Vector3 point)
	{
		bool bVar1;
		float fVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Combat_PlayerHitboxes_o *this;
		int i;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined8 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fStack_b4;
		UnityEngine_Vector3_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;

		fVar8 = p.z;
		fVar6 = p.y;
		fVar4 = p.x;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		fStack_b4 = 0.0;
		point.x = fVar4;
		point.y = fVar6;
		point.z = fVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pl,null);
		this = 0x0;
		if (bVar1) {
			if (pl == null) goto LAB_02bf1a74;
			this = pl.hitboxes;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (bVar1) {
			fVar2 = 3.4028235e+38;
		}
		else {
			if (this == null) {
		LAB_02bf1a74:
				ThrowNullReferenceException();
			}
			i = 0;
			fVar2 = 3.4028235e+38;
			do {
				bVar1 = Wardraft_Combat_PlayerHitboxes.GetPart(this,i,&UStack_a0,&UStack_b0,&fStack_b4);
				fVar12 = UStack_a0.z;
				if (bVar1) {
					fVar14 = UStack_a0.x;
					fVar13 = UStack_b0.x - fVar14;
					fVar16 = UStack_a0.y;
					fVar15 = UStack_b0.y - fVar16;
					fVar11 = UStack_b0.z - UStack_a0.z;
					fVar5 = fVar13 * fVar13 + fVar15 * fVar15 + fVar11 * fVar11;
					fVar7 = 0.0;
					if (((1e-08 < fVar5) && (fVar5 = ((fVar8 - UStack_a0.z) * fVar11 + (fVar4 - fVar14) * fVar13 + (fVar6 - fVar16) * fVar15) / fVar5, 0.0 <= fVar5)) && (fVar7 = fVar5, 1.0 < fVar5)) {
						fVar7 = 1.0;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar14 = fVar14 + fVar13 * fVar7;
					fVar16 = fVar16 + fVar15 * fVar7;
					uVar9 = CONCAT44(fVar16,fVar14);
					fVar12 = fVar12 + fVar11 * fVar7;
					fVar13 = fVar4 - fVar14;
					fVar10 = fVar6 - fVar16;
					fVar15 = fVar8 - fVar12;
					fVar5 = fVar15 * fVar15 + fVar13 * fVar13 + fVar10 * fVar10;
					fVar11 = SQRT(fVar5);
					fVar7 = fVar11 - fStack_b4;
					if (fVar7 <= 0.0) {
						fVar7 = 0.0;
					}
					if (fVar7 < fVar2) {
						if (1e-08 < fVar5) {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (fVar11 <= 1e-05) {
								pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar9._0_4_ = (pUVar3.zeroVector).x;
								uVar9._4_4_ = (pUVar3.zeroVector).y;
								fVar15 = (pUVar3.zeroVector).z;
							}
							else {
								uVar9 = CONCAT44(fVar10 / fVar11,fVar13 / fVar11);
								fVar15 = fVar15 / fVar11;
							}
							fVar2 = fStack_b4;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (fVar11 <= fVar2) {
								fVar2 = fVar11;
							}
							uVar9 = CONCAT44(fVar16 + (float)((ulong)uVar9 >> 0x20) * fVar2, fVar14 + (float)uVar9 * fVar2);
							fVar12 = fVar12 + fVar15 * fVar2;
						}
						point.x = (float)(int)uVar9;
						point.y = (float)(int)((ulong)uVar9 >> 0x20);
						point.z = fVar12;
						fVar2 = fVar7;
					}
				}
				i = i + 1;
			} while (i != 8);
		}
		return fVar2;
	}

	public static bool BodySamples(PlayerCombatState p, Vector3[] into)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_PlayerHitboxes_o *this;
		UnityEngine_Vector3_o UStack_90;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Vector3_o UStack_70;
		UnityEngine_Vector3_o UStack_60;
		UnityEngine_Vector3_o UStack_50;
		UnityEngine_Vector3_o UStack_40;
		float fStack_24;

		UStack_40.z = 0.0;
		UStack_40.x = 0.0;
		UStack_40.y = 0.0;
		UStack_50.z = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		fStack_24 = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(p,null);
		this = 0x0;
		if (bVar2) {
			if (p == null) goto LAB_02bf1728;
			this = p.hitboxes;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (((into != null) && (!bVar2)) && (4 < (int)into.Length)) {
			if (this == null) {
		LAB_02bf1728:
				ThrowNullReferenceException();
			}
			bVar2 = Wardraft_Combat_PlayerHitboxes.GetPart(this,0,&UStack_40,&UStack_90,&fStack_24);
			if (bVar2) {
				Wardraft_Combat_PlayerHitboxes.GetPart(this,1,&UStack_50,&UStack_60,&fStack_24);
				Wardraft_Combat_PlayerHitboxes.GetPart(this,4,&UStack_70,&UStack_90,&fStack_24);
				bVar2 = Wardraft_Combat_PlayerHitboxes.GetPart(this,7,&UStack_80,&UStack_90,&fStack_24);
				uVar1 = (uint)into.Length;
				if (uVar1 != 0) {
					into[0].x = UStack_40.x;
					into[0].y = UStack_40.y;
					into[0].z = UStack_40.z;
					if (uVar1 != 1) {
						into[1].x = UStack_60.x;
						into[1].y = UStack_60.y;
						into[1].z = UStack_60.z;
						if (2 < uVar1) {
							into[2].x = UStack_50.x;
							into[2].y = UStack_50.y;
							into[2].z = UStack_50.z;
							if (uVar1 != 3) {
								into[3].x = UStack_70.x;
								into[3].y = UStack_70.y;
								into[3].z = UStack_70.z;
								if (4 < uVar1) {
									into[4].x = UStack_80.x;
									into[4].y = UStack_80.y;
									into[4].z = UStack_80.z;
									return true;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException(bVar2);
			}
		}
		return false;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_CombatNetwork__o *this;
		Wardraft_Combat_ExplosionSystem_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<CombatNetwork>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<CombatNetwork>__ctor__);
		Wardraft_Combat_ExplosionSystem.attached = this;
		pWVar4 = Wardraft_Combat_ExplosionSystem_TypeInfo.static_fields;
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

