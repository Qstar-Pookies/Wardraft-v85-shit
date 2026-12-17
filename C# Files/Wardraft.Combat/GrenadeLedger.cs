// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct GrenadeLedger.Copy // TypeDefIndex: 1674
{
	// Fields
	public bool found; // 0x0
	public bool live; // 0x1
	public int runner; // 0x4
	public int authority; // 0x8
}

// Namespace: 
private sealed class GrenadeLedger.Spawner // TypeDefIndex: 1675
{
	// Fields
	public int budget; // 0x10
	public bool dead; // 0x14
	public bool sharedRespawn; // 0x15
	public double diedAt; // 0x18
	public double budgetAt; // 0x20

	// Methods

	public void .ctor()
	{
		this.diedAt = -1.0;
		return;
	}
}

// Namespace: 
private sealed class GrenadeLedger.Fact // TypeDefIndex: 1676
{
	// Fields
	public int spawner; // 0x10
	public int budget; // 0x14
	public int allowance; // 0x18
	public bool deadSpawn; // 0x1C
	public bool spent; // 0x1D
	public bool uncounted; // 0x1E

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Combat
public sealed class GrenadeLedger // TypeDefIndex: 1677
{
	// Fields
	public const string OverLife = "over_life";
	public const string FastRespawn = "fast_respawn";
	public const string DeadSpawn = "dead_spawn";
	public const string UnknownItem = "unknown_item";
	public const string NotLive = "not_live";
	public const string NotRunner = "not_runner";
	public const float FreshRespawnShare = 0.6;
	private readonly Dictionary<int, GrenadeLedger.Spawner> spawners; // 0x10
	private readonly Dictionary<int, GrenadeLedger.Fact> facts; // 0x18
	private readonly Dictionary<long, int> used; // 0x20
	private readonly Dictionary<int, int> fuseBy; // 0x28
	public double LastHitchAt; // 0x30
	[CompilerGenerated]
	private int <Accepted>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <Refused>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <FreshBudgets>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <SharedRespawns>k__BackingField; // 0x44

	// Properties
	public int Accepted { get; set; }
	public int Refused { get; set; }
	public int FreshBudgets { get; set; }
	public int SharedRespawns { get; set; }
	public int FactCount { get; }

	// Methods

	[CompilerGenerated]
	public int get_Accepted()
	{
		return this._Accepted_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Accepted(int value)
	{
		this._Accepted_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Refused()
	{
		return this._Refused_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Refused(int value)
	{
		this._Refused_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_FreshBudgets()
	{
		return this._FreshBudgets_k__BackingField;
	}

	[CompilerGenerated]
	private void set_FreshBudgets(int value)
	{
		this._FreshBudgets_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_SharedRespawns()
	{
		return this._SharedRespawns_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SharedRespawns(int value)
	{
		this._SharedRespawns_k__BackingField = value;
		return;
	}

	private GrenadeLedger.Spawner Get(int actor, double now)
	{
		bool bVar1;
		Wardraft_Combat_GrenadeLedger_Spawner_o *__this_00;
		Wardraft_Combat_GrenadeLedger_Spawner_o *pWStack_28;

		pWStack_28 = 0x0;
		if (this.spawners != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.spawners, actor,(Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Spawner>_TryGetValue__);
			if (!bVar1) {
				__this_00 =  func_0x02600c80(Wardraft_Combat_GrenadeLedger_Spawner_TypeInfo);
				__this_00.diedAt = -1.0;
				System_Object.ctor(__this_00);
				__this_00.budgetAt = now;
				pWStack_28 = __this_00;
				if (this.spawners == null) goto LAB_02bf94fc;
				System_Collections_Generic_Dictionary<int,_object>.set_Item(this.spawners,actor, __this_00,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Spawner>_set_Item__);
			}
			return pWStack_28;
		}
		LAB_02bf94fc:
		ThrowNullReferenceException();
	}

	private static long Key(int spawner, int budget)
	{
		return (ulong)(uint)budget | (long)spawner << 0x18;
	}

	public void Spawned(int id, int spawner, int sender, int allowance, bool inJoinWindow, double now)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		int iVar5;
		bool bVar6;
		uint uVar7;
		Wardraft_Combat_GrenadeLedger_Spawner_o *pWVar8;
		Il2CppObject *__this_00;
		VirtualInvokeData *pVVar9;
		long *plVar10;
		Il2CppObject **ppIVar11;
		Il2CppClass *pIVar12;
		MethodInfo *method_00;
		long lVar13;
		uint uVar14;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar15;
		System_Int32_array *pSVar16;
		ulonglong uVar17;
		ulong uVar18;
		int *piVar19;
		int *piVar20;
		System_Collections_Generic_Dictionary_int__GrenadeLedger_Fact__o *pSVar21;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar22;
		uint uVar23;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar24;
		int iVar25;
		int iStack_64;

		if ((id < 1) || (spawner < 1)) {
			return;
		}
		if (this.facts == null) {
		LAB_02bf96b0:
			ThrowNullReferenceException();
		}
		method_00 = Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_ContainsKey__;
		bVar6 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.facts,id,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_ContainsKey__);
		if (bVar6) {
			return;
		}
		if (sender == spawner) {
			pWVar8 = Wardraft_Combat_GrenadeLedger.Get(this,spawner,now,method_00);
			pSVar21 = this.facts;
			__this_00 = func_0x02600c80(Wardraft_Combat_GrenadeLedger_Fact_TypeInfo);
			System_Object.ctor(__this_00);
			if ((__this_00 == null) || (*(int *)&__this_00[1].klass = spawner, pWVar8 == null)) goto LAB_02bf96b0;
			*(int *)((long)&__this_00[1].klass + 4) = pWVar8.budget;
			*(int *)&__this_00[1].monitor = allowance;
			*(bool *)((long)&__this_00[1].monitor + 4) = pWVar8.dead;
		}
		else {
			if (!inJoinWindow) {
				return;
			}
			pSVar21 = this.facts;
			__this_00 = func_0x02600c80(Wardraft_Combat_GrenadeLedger_Fact_TypeInfo);
			System_Object.ctor(__this_00);
			if (__this_00 == null) goto LAB_02bf96b0;
			*(int *)&__this_00[1].klass = spawner;
			*(undefined1 *)((long)&__this_00[1].monitor + 6) = 1;
		}
		if (pSVar21 == null) goto LAB_02bf96b0;
		lVar13 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_set_Item__ + 0x20) + 0xc0) + 0x100);
		pSVar21._version = pSVar21._version + 1;
		iStack_64 = id;
		if (pSVar21._buckets == null) {
			FUN_042590fc(pSVar21,0,*(undefined8 *)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x10));
		}
		pSVar22 = pSVar21._comparer;
		pSVar24 = pSVar21._entries;
		if (pSVar22 == null) {
			uVar7 = FUN_04b4d098(&iStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x178));
		}
		else {
			pIVar12 = *(Il2CppClass **)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 8);
			if (((pIVar12._2).field_0x6d & 1) == 0) {
				pIVar12 = func_0x025e34b4(pIVar12);
			}
			pSVar15 = pSVar22.klass;
			uVar2._0_1_ = (pSVar15._2).rank;
			uVar2._1_1_ = (pSVar15._2).minimumAlignment;
			uVar18 = (ulong)uVar2;
			if (uVar18 != 0) {
				piVar19 = &((pSVar15._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == pIVar12) {
						pVVar9 = pSVar15.vtable + (*piVar19 + 1);
						goto LAB_042592cc;
					}
					uVar18 = uVar18 - 1;
					piVar19 = piVar19 + 4;
				} while (uVar18 != 0);
			}
			pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar22,pIVar12,1);
		LAB_042592cc:
			uVar7 = (*pVVar9.methodPtr)(pSVar22,id,pVVar9.method);
		}
		pSVar16 = pSVar21._buckets;
		if (pSVar16 == null) goto LAB_04259668;
		uVar23 = (uint)pSVar16.Length;
		uVar7 = uVar7 & 0x7fffffff;
		iVar25 = 0;
		if (uVar23 != 0) {
			iVar25 = (int)uVar7 / (int)uVar23;
		}
		uVar14 = uVar7 - iVar25 * uVar23;
		if (uVar23 <= uVar14) {
		LAB_04259664:
			ThrowIndexOutOfRangeException();
		}
		piVar19 = pSVar16.m_Items + uVar14;
		uVar23 = *piVar19 - 1;
		if (pSVar22 == null) {
			if (pSVar24 == null) goto LAB_04259668;
			uVar17 = pSVar24.Length;
			uVar14 = (uint)uVar17;
			if (uVar23 < uVar14) {
				iVar25 = 0;
				do {
					uVar14 = (uint)uVar17;
					if (pSVar24[(int)uVar23].hashCode == uVar7) {
						plVar10 = (long *)func_0x030c64b0(*(undefined8 *) (*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x18));
						if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
						if (plVar10 == (long *)0x0) goto LAB_04259668;
						uVar18 = (**(code **)(*plVar10 + 0x1b8)) (plVar10,*(undefined4 *)&pSVar24[(int)uVar23].key,iStack_64, *(undefined8 *)(*plVar10 + 0x1c0));
						if ((uVar18 & 1) != 0) {
							if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
							ppIVar11 = &pSVar24[(int)uVar23].value;
							*ppIVar11 = __this_00;
							goto LAB_04259620;
						}
						uVar14 = (uint)pSVar24.Length;
					}
					if (uVar14 <= uVar23) goto LAB_04259664;
					uVar23 = pSVar24[(int)uVar23].next;
					if ((int)uVar14 <= iVar25) {
						FUN_04b72008(0);
					}
					uVar17 = pSVar24.Length;
					iVar25 = iVar25 + 1;
					uVar14 = (uint)uVar17;
				} while (uVar23 < uVar14);
			}
		}
		else {
			if (pSVar24 == null) goto LAB_04259668;
			uVar17 = pSVar24.Length;
			uVar14 = (uint)uVar17;
			if (uVar23 < uVar14) {
				iVar25 = 0;
				do {
					iVar5 = iStack_64;
					uVar14 = (uint)uVar17;
					if (pSVar24[(int)uVar23].hashCode == uVar7) {
						pIVar12 = *(Il2CppClass **)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 8);
						uVar1 = *(undefined4 *)&pSVar24[(int)uVar23].key;
						if (((pIVar12._2).field_0x6d & 1) == 0) {
							pIVar12 = func_0x025e34b4(pIVar12);
						}
						pSVar15 = pSVar22.klass;
						uVar3._0_1_ = (pSVar15._2).rank;
						uVar3._1_1_ = (pSVar15._2).minimumAlignment;
						uVar18 = (ulong)uVar3;
						if (uVar18 != 0) {
							piVar20 = &((pSVar15._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == pIVar12) {
									pVVar9 = pSVar15.vtable + *piVar20;
									goto LAB_042593bc;
								}
								uVar18 = uVar18 - 1;
								piVar20 = piVar20 + 4;
							} while (uVar18 != 0);
						}
						pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar22,pIVar12,0);
		LAB_042593bc:
						uVar18 = (*pVVar9.methodPtr)(pSVar22,uVar1,iVar5,pVVar9.method);
						if ((uVar18 & 1) != 0) {
							if (uVar23 < (uint)pSVar24.Length) {
								ppIVar11 = &pSVar24[(int)uVar23].value;
								*ppIVar11 = __this_00;
		LAB_04259620:
								func_0x026009b8(ppIVar11,__this_00);
								return;
							}
							goto LAB_04259664;
						}
						uVar14 = (uint)pSVar24.Length;
					}
					if (uVar14 <= uVar23) goto LAB_04259664;
					uVar23 = pSVar24[(int)uVar23].next;
					if ((int)uVar14 <= iVar25) {
						FUN_04b72008(0);
					}
					uVar17 = pSVar24.Length;
					iVar25 = iVar25 + 1;
					uVar14 = (uint)uVar17;
				} while (uVar23 < uVar14);
			}
		}
		if (pSVar21._freeCount < 1) {
			uVar23 = pSVar21._count;
			if (uVar23 == uVar14) {
				FUN_04259a04(pSVar21,*(undefined8 *)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x1a0));
				pSVar16 = pSVar21._buckets;
				pSVar21._count = uVar23 + 1;
				if (pSVar16 == null) goto LAB_04259668;
				uVar14 = (uint)pSVar16.Length;
				iVar25 = 0;
				if (uVar14 != 0) {
					iVar25 = (int)uVar7 / (int)uVar14;
				}
				uVar4 = uVar7 - iVar25 * uVar14;
				if (uVar14 <= uVar4) goto LAB_04259664;
				pSVar24 = pSVar21._entries;
				piVar19 = pSVar16.m_Items + uVar4;
			}
			else {
				pSVar24 = pSVar21._entries;
				pSVar21._count = uVar23 + 1;
			}
			if (pSVar24 == null) {
		LAB_04259668:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
			lVar13 = (long)(int)uVar23;
		}
		else {
			pSVar21._freeCount = pSVar21._freeCount + -1;
			uVar23 = pSVar21._freeList;
			if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
			lVar13 = (long)(int)uVar23;
			pSVar21._freeList = pSVar24[lVar13].next;
		}
		pSVar24[lVar13].hashCode = uVar7;
		pSVar24[lVar13].next = *piVar19 + -1;
		ppIVar11 = &pSVar24[lVar13].value;
		*ppIVar11 = __this_00;
		*(int *)&pSVar24[lVar13].key = iStack_64;
		func_0x026009b8(ppIVar11,__this_00);
		*piVar19 = uVar23 + 1;
		return;
	}

	public void Died(int actor, double now)
	{
		Wardraft_Combat_GrenadeLedger_Spawner_o *pWVar1;

		if (0 < actor) {
			pWVar1 = Wardraft_Combat_GrenadeLedger.Get(this,actor,now,method);
			pWVar1.dead = true;
			pWVar1.diedAt = now;
		}
		return;
	}

	public void Respawned(int actor, double now, float respawnDelay)
	{
		long lVar1;
		Wardraft_Combat_GrenadeLedger_Spawner_o *pWVar2;
		float fVar3;
		double dVar4;
		double dVar5;

		if (0 < actor) {
			pWVar2 = Wardraft_Combat_GrenadeLedger.Get(this,actor,now,method);
			lVar1 = 0x20;
			if (pWVar2.dead != false) {
				lVar1 = 0x18;
			}
			dVar5 = *(double *)((long)&pWVar2.klass + lVar1);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar3 = System_Math.Max(0.0,respawnDelay);
			if ((double)(fVar3 * 0.6) <= now - dVar5) {
				pWVar2.dead = false;
			}
			else {
				dVar4 = this.LastHitchAt;
				pWVar2.dead = false;
				if (dVar4 < dVar5) {
					pWVar2.sharedRespawn = true;
					this._SharedRespawns_k__BackingField = this._SharedRespawns_k__BackingField + 1;
					return;
				}
			}
			pWVar2.budgetAt = now;
			pWVar2.sharedRespawn = false;
			pWVar2.budget = pWVar2.budget + 1;
			this._FreshBudgets_k__BackingField = this._FreshBudgets_k__BackingField + 1;
		}
		return;
	}

	public void NoteFuse(int id, int sender)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		int iVar5;
		uint uVar6;
		System_Collections_Generic_Dictionary_int__int__o *pSVar7;
		VirtualInvokeData *pVVar8;
		long *plVar9;
		Il2CppClass *pIVar10;
		long lVar11;
		uint uVar12;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar13;
		System_Int32_array *pSVar14;
		ulonglong uVar15;
		ulong uVar16;
		int *piVar17;
		int *piVar18;
		long lVar19;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar20;
		uint uVar21;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar22;
		int iVar23;
		int iStack_64;

		if ((id < 1) || (sender < 1)) {
			return;
		}
		pSVar7 = this.fuseBy;
		lVar11 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__ + 0x20) + 0xc0) + 0x100);
		pSVar7._version = pSVar7._version + 1;
		iStack_64 = id;
		if (pSVar7._buckets == null) {
			FUN_04252f20(pSVar7,0,*(undefined8 *)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 0x10));
		}
		pSVar20 = pSVar7._comparer;
		pSVar22 = pSVar7._entries;
		if (pSVar20 == null) {
			uVar6 = FUN_04b4d098(&iStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 0x178));
		}
		else {
			pIVar10 = *(Il2CppClass **)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 8);
			if (((pIVar10._2).field_0x6d & 1) == 0) {
				pIVar10 = func_0x025e34b4(pIVar10);
			}
			pSVar13 = pSVar20.klass;
			uVar2._0_1_ = (pSVar13._2).rank;
			uVar2._1_1_ = (pSVar13._2).minimumAlignment;
			uVar16 = (ulong)uVar2;
			if (uVar16 != 0) {
				piVar17 = &((pSVar13._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == pIVar10) {
						pVVar8 = pSVar13.vtable + (*piVar17 + 1);
						goto LAB_042530f0;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar20,pIVar10,1);
		LAB_042530f0:
			uVar6 = (*pVVar8.methodPtr)(pSVar20,id,pVVar8.method);
		}
		pSVar14 = pSVar7._buckets;
		if (pSVar14 == null) goto LAB_04253444;
		uVar21 = (uint)pSVar14.Length;
		uVar6 = uVar6 & 0x7fffffff;
		iVar23 = 0;
		if (uVar21 != 0) {
			iVar23 = (int)uVar6 / (int)uVar21;
		}
		uVar12 = uVar6 - iVar23 * uVar21;
		if (uVar12 < uVar21) {
			piVar17 = pSVar14.m_Items + uVar12;
			uVar21 = *piVar17 - 1;
			if (pSVar20 == null) {
				if (pSVar22 == null) goto LAB_04253444;
				uVar15 = pSVar22.Length;
				uVar12 = (uint)uVar15;
				if (uVar21 < uVar12) {
					iVar23 = 0;
					do {
						uVar12 = (uint)uVar15;
						lVar19 = (long)(int)uVar21;
						if ((&pSVar22[0].hashCode)[(long)(int)uVar21 * 4] == uVar6) {
							plVar9 = (long *)func_0x030c64b0(*(undefined8 *) (*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 0x18));
							if ((uint)pSVar22.Length <= uVar21) goto LAB_04253440;
							if (plVar9 == (long *)0x0) goto LAB_04253444;
							uVar16 = (**(code **)(*plVar9 + 0x1b8)) (plVar9,*(undefined4 *)(&pSVar22[0].key + lVar19 * 2), iStack_64,*(undefined8 *)(*plVar9 + 0x1c0));
							if ((uVar16 & 1) != 0) {
								if ((uint)pSVar22.Length <= uVar21) goto LAB_04253440;
								goto LAB_042533fc;
							}
							uVar12 = (uint)pSVar22.Length;
						}
						if (uVar12 <= uVar21) goto LAB_04253440;
						uVar21 = (&pSVar22[0].next)[lVar19 * 4];
						if ((int)uVar12 <= iVar23) {
							FUN_04b72008(0);
						}
						uVar15 = pSVar22.Length;
						iVar23 = iVar23 + 1;
						uVar12 = (uint)uVar15;
					} while (uVar21 < uVar12);
				}
			}
			else {
				if (pSVar22 == null) goto LAB_04253444;
				uVar15 = pSVar22.Length;
				uVar12 = (uint)uVar15;
				if (uVar21 < uVar12) {
					iVar23 = 0;
					do {
						iVar5 = iStack_64;
						uVar12 = (uint)uVar15;
						lVar19 = (long)(int)uVar21;
						if ((&pSVar22[0].hashCode)[(long)(int)uVar21 * 4] == uVar6) {
							pIVar10 = *(Il2CppClass **)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 8);
							uVar1 = *(undefined4 *)(&pSVar22[0].key + lVar19 * 2);
							if (((pIVar10._2).field_0x6d & 1) == 0) {
								pIVar10 = func_0x025e34b4(pIVar10);
							}
							pSVar13 = pSVar20.klass;
							uVar3._0_1_ = (pSVar13._2).rank;
							uVar3._1_1_ = (pSVar13._2).minimumAlignment;
							uVar16 = (ulong)uVar3;
							if (uVar16 != 0) {
								piVar18 = &((pSVar13._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == pIVar10)
									{
										pVVar8 = pSVar13.vtable + *piVar18;
										goto LAB_042531d0;
									}
									uVar16 = uVar16 - 1;
									piVar18 = piVar18 + 4;
								} while (uVar16 != 0);
							}
							pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar20,pIVar10,0);
		LAB_042531d0:
							uVar16 = (*pVVar8.methodPtr)(pSVar20,uVar1,iVar5,pVVar8.method);
							if ((uVar16 & 1) != 0) {
								if (uVar21 < (uint)pSVar22.Length) {
		LAB_042533fc:
									*(int *)((long)&pSVar22[0].key + lVar19 * 0x10 + 4) = sender;
									return;
								}
								goto LAB_04253440;
							}
							uVar12 = (uint)pSVar22.Length;
						}
						if (uVar12 <= uVar21) goto LAB_04253440;
						uVar21 = (&pSVar22[0].next)[lVar19 * 4];
						if ((int)uVar12 <= iVar23) {
							FUN_04b72008(0);
						}
						uVar15 = pSVar22.Length;
						iVar23 = iVar23 + 1;
						uVar12 = (uint)uVar15;
					} while (uVar21 < uVar12);
				}
			}
			if (pSVar7._freeCount < 1) {
				uVar21 = pSVar7._count;
				if (uVar21 == uVar12) {
					FUN_042537e0(pSVar7,*(undefined8 *)(*(long *)(*(long *)(lVar11 + 0x20) + 0xc0) + 0x1a0));
					pSVar14 = pSVar7._buckets;
					pSVar7._count = uVar21 + 1;
					if (pSVar14 == null) goto LAB_04253444;
					uVar12 = (uint)pSVar14.Length;
					iVar23 = 0;
					if (uVar12 != 0) {
						iVar23 = (int)uVar6 / (int)uVar12;
					}
					uVar4 = uVar6 - iVar23 * uVar12;
					if (uVar12 <= uVar4) goto LAB_04253440;
					pSVar22 = pSVar7._entries;
					piVar17 = pSVar14.m_Items + uVar4;
				}
				else {
					pSVar22 = pSVar7._entries;
					pSVar7._count = uVar21 + 1;
				}
				if (pSVar22 == null) {
		LAB_04253444:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar22.Length <= uVar21) goto LAB_04253440;
				lVar11 = (long)(int)uVar21;
			}
			else {
				pSVar7._freeCount = pSVar7._freeCount + -1;
				uVar21 = pSVar7._freeList;
				if ((uint)pSVar22.Length <= uVar21) goto LAB_04253440;
				lVar11 = (long)(int)uVar21;
				pSVar7._freeList = (&pSVar22[0].next)[lVar11 * 4];
			}
			(&pSVar22[0].hashCode)[lVar11 * 4] = uVar6;
			(&pSVar22[0].next)[lVar11 * 4] = *piVar17 + -1;
			*(int *)(&pSVar22[0].key + lVar11 * 2) = iStack_64;
			*(int *)((long)&pSVar22[0].key + lVar11 * 0x10 + 4) = sender;
			*piVar17 = uVar21 + 1;
			return;
		}
		LAB_04253440:
		ThrowIndexOutOfRangeException();
	}

	public void NoteOwn(int id)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		MethodInfo *method_00;
		System_Collections_Generic_Dictionary_long__int__o *__this_00;
		Wardraft_Combat_GrenadeLedger_Fact_o *pWStack_28;

		pWStack_28 = 0x0;
		if (this.facts != null) {
			method_00 = &pWStack_28;
			bVar3 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.facts,id, (Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_TryGetValue__);
			if (bVar3) {
				if (pWStack_28 == null) goto LAB_02bf9968;
				if ((pWStack_28.spent == false) && (pWStack_28.spent = true, pWStack_28.uncounted == false)) {
					__this_00 = this.used;
					iVar1 = pWStack_28.spawner;
					uVar2 = pWStack_28.budget;
					iVar4 = Wardraft_Combat_GrenadeLedger.Used(this,pWStack_28,method_00);
					if (__this_00 == null) goto LAB_02bf9968;
					System_Collections_Generic_Dictionary<long,_int>.set_Item(__this_00,(ulong)uVar2 | (long)iVar1 << 0x18,iVar4 + 1,  Method_System_Collections_Generic_Dictionary<long,_int>_set_Item__);
				}
			}
			return;
		}
		LAB_02bf9968:
		ThrowNullReferenceException();
	}

	private int Used(GrenadeLedger.Fact f)
	{
		bool bVar1;
		int iStack_24;

		iStack_24 = 0;
		if ((f != null) && (this.used != null)) {
			bVar1 = System_Collections_Generic_Dictionary<long,_int>.TryGetValue(this.used,(ulong)(uint)f.budget | (long)f.spawner << 0x18,&iStack_24,  Method_System_Collections_Generic_Dictionary<long,_int>_TryGetValue__);
			if (!bVar1) {
				iStack_24 = 0;
			}
			return iStack_24;
		}
		ThrowNullReferenceException();
	}

	public string Check(int id, int sender, int localActor, GrenadeLedger.Copy copy, Func<int, bool> inRoom, bool inJoinWindow)
	{
		ulong uVar1;
		bool bVar2;
		byte bVar3;
		System_String_o *pSVar4;
		uint uVar5;
		Wardraft_Combat_GrenadeLedger_Copy_o copy_00;
		MethodInfo *in_stack_ffffffffffffff90;
		uint uStack_54;

		copy_00.authority = copy.authority;
		uStack_54 = 0;
		if (this.fuseBy != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.fuseBy,id,(int *)&uStack_54,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
			uVar5 = uStack_54;
			if (!bVar2) {
				uVar5 = copy.runner;
			}
			uVar1 = 0x100;
			if (!bVar2) {
				uVar1 = copy._0_8_ & 0xff00;
			}
			bVar3 = 0;
			if ((0 < (int)uVar5) && (uVar5 != sender)) {
				if (inRoom == null) {
					bVar3 = 1;
				}
				else {
					bVar3 = (*(code *)inRoom.invoke_impl)(inRoom.method_code,uVar5,inRoom.method);
				}
			}
			uVar1 = copy._0_8_ & 0xffff00ff | uVar1 | (ulong)uVar5 << 0x20;
			copy_00.found = (bool)(char)uVar1;
			copy_00.live = (bool)(char)(uVar1 >> 8);
			copy_00._2_2_ = (short)(uVar1 >> 0x10);
			copy_00.runner = (int)(uVar1 >> 0x20);
			pSVar4 = Wardraft_Combat_GrenadeLedger.Decide(this,id,sender,localActor,copy_00,(bool)(bVar3 & 1),inJoinWindow, in_stack_ffffffffffffff90);
			if (pSVar4 == null) {
				this._Accepted_k__BackingField = this._Accepted_k__BackingField + 1;
			}
			else {
				this._Refused_k__BackingField = this._Refused_k__BackingField + 1;
			}
			return pSVar4;
		}
		ThrowNullReferenceException();
	}

	private string Decide(int id, int sender, int localActor, GrenadeLedger.Copy copy, bool runnerInRoom, bool inJoinWindow)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;
		System_String_o **ppSVar3;
		Il2CppObject *pIStack_60;
		Wardraft_Combat_GrenadeLedger_Fact_o *pWStack_58;

		pIStack_60 = 0x0;
		pWStack_58 = 0x0;
		if (id < 1) {
			ppSVar3 = &"unknown_item";
			goto LAB_02bf9c44;
		}
		if (this.facts != null) {
			method_00 = &pWStack_58;
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.facts,id, (Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_TryGetValue__);
			if (!bVar1) {
				if (inJoinWindow) {
					return 0x0;
				}
				return "unknown_item";
			}
			if (pWStack_58 != null) {
				if (pWStack_58.uncounted != false) goto LAB_02bf9c2c;
				if ((copy._0_4_ >> 8 & 1) == 0) {
					ppSVar3 = &"not_live";
				}
				else if (((copy.authority == sender) || (copy.runner == sender)) || (!runnerInRoom)) {
					if (pWStack_58.spent == false) {
						if (pWStack_58.deadSpawn != false) {
							ppSVar3 = &"dead_spawn";
							goto LAB_02bf9c44;
						}
						if (pWStack_58.spawner == localActor) {
		LAB_02bf9c2c:
							pWStack_58.spent = true;
							return 0x0;
						}
						iVar2 = Wardraft_Combat_GrenadeLedger.Used(this,pWStack_58,method_00);
						if (pWStack_58 == null) goto LAB_02bf9d90;
						if (iVar2 < pWStack_58.allowance) {
							if ((this.used != null) && (System_Collections_Generic_Dictionary<long,_int>.set_Item(this.used, (ulong)(uint)pWStack_58.budget | (long)pWStack_58.spawner << 0x18, iVar2 + 1,  Method_System_Collections_Generic_Dictionary<long,_int>_set_Item__), pWStack_58 != null)) goto LAB_02bf9c2c;
							goto LAB_02bf9d90;
						}
						if (this.spawners == null) goto LAB_02bf9d90;
						bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( this.spawners,pWStack_58.spawner,&pIStack_60,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Spawner>_TryGetValue__);
						if ((pIStack_60 != null) && (bVar1)) {
							if (pWStack_58 == null) goto LAB_02bf9d90;
							if ((*(int *)&pIStack_60[1].klass == pWStack_58.budget) && (*(char *)((long)&pIStack_60[1].klass + 5) != '\0')) {
								ppSVar3 = &"fast_respawn";
								goto LAB_02bf9c44;
							}
						}
					}
					ppSVar3 = &"over_life";
				}
				else {
					ppSVar3 = &"not_runner";
				}
		LAB_02bf9c44:
				return *ppSVar3;
			}
		}
		LAB_02bf9d90:
		ThrowNullReferenceException();
	}

	public void Reset()
	{
		if (this.spawners != null) {
			System_Collections_Generic_Dictionary<int,_object>.Clear(this.spawners,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Spawner>_Clear__);
			if (this.facts != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.facts,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_Clear__);
				if (this.used != null) {
					System_Collections_Generic_Dictionary<long,_int>.Clear(this.used,  Method_System_Collections_Generic_Dictionary<long,_int>_Clear__);
					if (this.fuseBy != null) {
						System_Collections_Generic_Dictionary<int,_int>.Clear(this.fuseBy,  Method_System_Collections_Generic_Dictionary<int,_int>_Clear__);
						this.LastHitchAt = -1.79769313486232e+308;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public int get_FactCount()
	{
		System_Collections_Generic_Dictionary_int__GrenadeLedger_Fact__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 = this.facts;
		if (pSVar1 != null) {
			return pSVar1._count - pSVar1._freeCount;
		}
		ThrowNullReferenceException(0,method);
	}

	public int BudgetOf(int actor)
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if (this.spawners != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.spawners, actor,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Spawner>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02bf9f2c;
				iVar2 = *(int *)&pIStack_28[1].klass;
			}
			else {
				iVar2 = -1;
			}
			return iVar2;
		}
		LAB_02bf9f2c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__GrenadeLedger_Spawner__o *__this_00;
		System_Collections_Generic_Dictionary_int__GrenadeLedger_Fact__o *__this_01;
		System_Collections_Generic_Dictionary_long__int__o *__this_02;
		System_Collections_Generic_Dictionary_int__int__o *__this_03;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_GrenadeLedger_Spawner>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Spawner>__ctor__);
		this.spawners = __this_00;
		func_0x026009b8(&this.spawners,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>__ctor__);
		this.facts = __this_01;
		func_0x026009b8(&this.facts,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<long,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<long,_int>.ctor(__this_02, Method_System_Collections_Generic_Dictionary<long,_int>__ctor__);
		this.used = __this_02;
		func_0x026009b8(&this.used,__this_02);
		__this_03 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_int>.ctor(__this_03, Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
		this.fuseBy = __this_03;
		func_0x026009b8(&this.fuseBy,__this_03);
		this.LastHitchAt = -1.79769313486232e+308;
		return;
	}
}

