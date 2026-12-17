// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct WeaponSpawnPlanner.Spot // TypeDefIndex: 553
{
	// Fields
	public Vector3 position; // 0x0
	public int building; // 0xC
	public bool sniper; // 0x10
}

// Namespace: 
public sealed class WeaponSpawnPlanner.Spawner // TypeDefIndex: 554
{
	// Fields
	public bool sniper; // 0x10
	public bool active; // 0x11
	public int spot; // 0x14
	public int respawnAtMs; // 0x18
	public int gun; // 0x1C

	// Methods

	public void .ctor()
	{
		this.spot = -1;
		this.gun = -1;
		return;
	}
}

// Namespace: Wardraft.Match
public sealed class WeaponSpawnPlanner // TypeDefIndex: 555
{
	// Fields
	public readonly List<WeaponSpawnPlanner.Spot> spots; // 0x10
	public readonly List<string> buildings; // 0x18
	public readonly List<WeaponSpawnPlanner.Spawner> spawners; // 0x20
	private int[] gunsIn; // 0x28
	private bool[] spotUsed; // 0x30
	private int[] cand; // 0x38
	private float[] bWeight; // 0x40
	private static readonly int[] RuleSets; // 0x0
	public const int R1 = 1;
	public const int R2 = 2;
	public const int R3 = 4;
	public const int R4 = 8;
	public const int PerMessage = 20;

	// Methods

	public static string RulesText(int set)
	{
		int iVar1;
		System_String_o *str0;
		System_String_o *pSVar2;
		bool bVar3;
		System_String_o *pSVar4;

		str0 = "all rules";
		if (set != 0xf) {
			str0 = "relaxed:";
			if (((uint)set >> 3 & 1) == 0) {
				str0 = System_String.Concat("relaxed:"," 4(just left)");
			}
			if (((uint)set >> 2 & 1) == 0) {
				str0 = System_String.Concat(str0," 3(players)");
			}
			if (((uint)set >> 1 & 1) == 0) {
				str0 = System_String.Concat(str0," 2(same building)");
			}
			pSVar4 = " 1(empty buildings first)";
			if ((set & 1U) == 0) {
				if ((str0 == null) || (str0._stringLength == 0)) {
					bVar3 = true;
				}
				else {
					bVar3 = false;
				}
				if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
					pSVar4 = str0;
					if (bVar3) {
						pSVar4 = string.Empty;
					}
				}
				else if (!bVar3) {
					iVar1 = str0._stringLength;
					pSVar2 = func_0x026167fc(pSVar4._stringLength + iVar1);
					FUN_049b0c54(pSVar2,0,str0);
					FUN_049b0c54(pSVar2,iVar1,pSVar4);
					pSVar4 = pSVar2;
				}
				return pSVar4;
			}
		}
		return str0;
	}

	public void Setup(List<WeaponSpawnPlanner.Spot> pool, List<string> buildingNames, int regular, int sniper)
	{
		ulong *puVar1;
		int iVar2;
		uint uVar3;
		char cVar4;
		bool bVar5;
		MethodInfo *pMVar6;
		System_Int32_array **ppSVar7;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *__this_00;
		System_Collections_Generic_List_string__o *__this_01;
		System_Int32_array *pSVar8;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar9;
		Wardraft_Match_WeaponSpawnPlanner_Spawner_array *pWVar10;

		__this_00 = this.spots;
		if (__this_00 != null) {
			__this_00._size = 0;
			__this_00._version = __this_00._version + 1;
			System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.AddRange(__this_00,pool,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_AddRange__);
			__this_01 = this.buildings;
			if (__this_01 != null) {
				iVar2 = __this_01._size;
				__this_01._size = 0;
				__this_01._version = __this_01._version + 1;
				if (0 < iVar2) {
					System_Array.Clear(__this_01._items,0,iVar2);
					__this_01 = this.buildings;
					if (__this_01 == null) goto LAB_028179e0;
				}
				System_Collections_Generic_List<object>.AddRange(__this_01, buildingNames, Method_System_Collections_Generic_List<string>_AddRange__);
				pSVar9 = this.spawners;
				if (pSVar9 != null) {
					iVar2 = pSVar9._size;
					pSVar9._size = 0;
					pSVar9._version = pSVar9._version + 1;
					if (0 < iVar2) {
						System_Array.Clear(pSVar9._items,0,iVar2);
					}
					if (0 < regular) {
						do {
							pSVar9 = this.spawners;
							pSVar8 =  func_0x02600c80(Wardraft_Match_WeaponSpawnPlanner_Spawner_TypeInfo);
							*(int *)((long)&pSVar8.bounds + 4) = -1;
							*(int *)((long)&pSVar8.Length + 4) = -1;
							System_Object.ctor(pSVar8);
							*(bool *)&pSVar8.bounds = false;
							pMVar6 = Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_Add__;
							if (pSVar9 == null) goto LAB_028179e0;
							pWVar10 = pSVar9._items;
							pSVar9._version = pSVar9._version + 1;
							if (pWVar10 == null) goto LAB_028179e0;
							uVar3 = pSVar9._size;
							if (uVar3 < (uint)pWVar10.Length) {
								pSVar9._size = uVar3 + 1;
								ppSVar7 = (System_Int32_array **)(pWVar10.m_Items + (int)uVar3);
								*ppSVar7 = pSVar8;
								goto code_r0x026009b8;
							}
							System_Collections_Generic_List<object>.AddWithResize(pSVar9,pSVar8, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
							regular = regular + -1;
						} while (regular != 0);
					}
					if (0 < sniper) {
						do {
							pSVar9 = this.spawners;
							pSVar8 =  func_0x02600c80(Wardraft_Match_WeaponSpawnPlanner_Spawner_TypeInfo);
							*(int *)((long)&pSVar8.bounds + 4) = -1;
							*(int *)((long)&pSVar8.Length + 4) = -1;
							System_Object.ctor(pSVar8);
							*(bool *)&pSVar8.bounds = true;
							pMVar6 = Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_Add__;
							if (pSVar9 == null) goto LAB_028179e0;
							pWVar10 = pSVar9._items;
							pSVar9._version = pSVar9._version + 1;
							if (pWVar10 == null) goto LAB_028179e0;
							uVar3 = pSVar9._size;
							if (uVar3 < (uint)pWVar10.Length) {
								pSVar9._size = uVar3 + 1;
								ppSVar7 = (System_Int32_array **)(pWVar10.m_Items + (int)uVar3);
								*ppSVar7 = pSVar8;
								goto code_r0x026009b8;
							}
							System_Collections_Generic_List<object>.AddWithResize(pSVar9,pSVar8, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
							sniper = sniper + -1;
						} while (sniper != 0);
					}
					if (this.buildings != null) {
						pSVar8 = func_0x02600adc(int___TypeInfo,this.buildings._size);
						ppSVar7 = &this.gunsIn;
						*ppSVar7 = pSVar8;
		code_r0x026009b8:
						if (iRam0000000006032b30 != 0) {
							puVar1 = (ulong *)(((ulong)ppSVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
							do {
								cVar4 = '\x01';
								bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
								if (bVar5) {
									*puVar1 = *puVar1 | 1L << ((ulong)ppSVar7 >> 0xc & 0x3f);
									cVar4 = ExclusiveMonitorsStatus();
								}
							} while (cVar4 != '\0');
						}
						return;
					}
				}
			}
		}
		LAB_028179e0:
		ThrowNullReferenceException();
	}

	public void ResetSpawners()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.spawners != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.spawners,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_Dispose__);
					return;
				}
				if (SStack_48._current == null) break;
				*(undefined1 *)((long)&SStack_48._current[1].klass + 1) = 0;
				*(undefined8 *)((long)&SStack_48._current[1].klass + 4) = 0xffffffff;
				*(undefined4 *)((long)&SStack_48._current[1].monitor + 4) = 0xffffffff;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	public int GunsIn(int building)
	{
		int index;
		bool bVar1;
		int iVar2;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_70;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.spawners,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_GetEnumerator__);
		iVar2 = 0;
		while( true ) {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_MoveNext__);
			if (!bVar1) {
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_Dispose__);
				return iVar2;
			}
			if (SStack_58._current == null) break;
			if ((*(char *)((long)&SStack_58._current[1].klass + 1) != '\0') && (index = *(int *)((long)&SStack_58._current[1].klass + 4), -1 < index)) {
				System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_70,this.spots,index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
				if (WStack_70.building == building) {
					iVar2 = iVar2 + 1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool SpotTaken(int spot)
	{
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.spawners,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_MoveNext__);
			if (!bVar1) {
				iVar2 = 5;
				goto LAB_0281a238;
			}
		} while ((*(char *)((long)&SStack_48._current[1].klass + 1) == '\0') || (*(int *)((long)&SStack_48._current[1].klass + 4) != spot));
		iVar2 = 4;
		LAB_0281a238:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_Dispose__);
		return bVar1 && iVar2 == 4;
	}

	public int Choose(int spawner, List<Vector3> players, float minPlayerDistance, Random rng, out int rulesUsed)
	{
		long lVar1;
		uint index;
		uint uVar2;
		UnityEngine_Vector3_o p;
		bool bVar3;
		int iVar4;
		Il2CppObject *pIVar5;
		System_Int32_array *pSVar6;
		System_Boolean_array *pSVar7;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *__this_00;
		Il2CppObject *pIVar8;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *pSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar10;
		System_Int32_array *pSVar11;
		uint uVar12;
		ulong uVar13;
		uint uVar14;
		uint uVar15;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_98;

		*rulesUsed = 0;
		if ((this.spawners != null) && (pIVar5 = System_Collections_Generic_List<object>.get_Item(this.spawners,spawner,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__), pIVar5 != null)) {
			index = *(uint *)((long)&pIVar5[1].klass + 4);
			if ((int)index < 0) {
				uVar15 = 0xffffffff;
			}
			else {
				if (this.spots == null) goto LAB_02819834;
				System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_98,this.spots,index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
				uVar15 = WStack_98.building;
			}
			pSVar6 = this.gunsIn;
			if (pSVar6 != null) {
				System_Array.Clear(pSVar6,0,(int)pSVar6.Length);
				pSVar7 = this.spotUsed;
				if (pSVar7 != null) {
					method_01 = 0x0;
					System_Array.Clear(pSVar7,0,(int)pSVar7.Length);
					__this_00 = this.spawners;
					if (__this_00 != null) {
						iVar4 = 0;
						do {
							if (__this_00._size <= iVar4) {
								pSVar9 = this.spots;
								if (pSVar9 != null) {
									uVar12 = 0;
									iVar4 = 0;
									goto LAB_028195a8;
								}
								break;
							}
							pIVar8 = System_Collections_Generic_List<object>.get_Item(__this_00,iVar4,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
							if (pIVar8 == null) break;
							if (*(char *)((long)&pIVar8[1].klass + 1) != '\0') {
								uVar12 = *(uint *)((long)&pIVar8[1].klass + 4);
								if (-1 < (int)uVar12) {
									pSVar7 = this.spotUsed;
									if (pSVar7 == null) break;
									if ((uint)pSVar7.Length <= uVar12) goto LAB_02819838;
									pSVar7[uVar12] = true;
									if (*(char *)&pIVar8[1].klass == *(char *)&pIVar5[1].klass) {
										if (this.spots == null) break;
										pSVar6 = this.gunsIn;
										System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_98,this.spots,uVar12,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
										if (pSVar6 == null) break;
										if ((uint)pSVar6.Length <= (uint)WStack_98.building) goto LAB_02819838;
										pSVar6[WStack_98.building] = pSVar6[WStack_98.building] + 1;
									}
								}
							}
							__this_00 = this.spawners;
							iVar4 = iVar4 + 1;
						} while (__this_00 != null);
					}
				}
			}
		}
		goto LAB_02819834;
		LAB_02819674:
		if (uVar10 <= uVar13) {
		LAB_02819838:
			ThrowIndexOutOfRangeException();
		}
		pSVar9 = this.spots;
		if (pSVar9 == null) goto LAB_02819834;
		uVar2 = pSVar6[uVar13];
		uVar10 = 0;
		uVar14 = 0;
		while ((long)uVar10 < (long)pSVar9._size) {
			System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_98,pSVar9,(int)uVar10,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
			p = WStack_98.position;
			if ((WStack_98._16_4_ & 1) == (uint)*(byte *)&pIVar5[1].klass) {
				pSVar7 = this.spotUsed;
				if (pSVar7 == null) goto LAB_02819834;
				if ((uint)pSVar7.Length <= uVar10) goto LAB_02819838;
				if (pSVar7[uVar10] == false) {
					if ((uVar2 & uVar12) != 0) {
						pSVar11 = this.gunsIn;
						if (pSVar11 == null) goto LAB_02819834;
						if ((uint)pSVar11.Length <= (uint)WStack_98.building) goto LAB_02819838;
						if (pSVar11[WStack_98.building] != 0) goto LAB_028196ec;
					}
					if ((((uint)(WStack_98.building == uVar15) & uVar2 >> 1) == 0) && (((uint)(index == uVar10) & uVar2 >> 3) == 0)) {
						if ((uVar2 >> 2 & 1) != 0) {
							method_00 = extraout_x1;
							if ((Wardraft_Match_WeaponSpawnPlanner_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_00;
							}
							bVar3 = Wardraft_Match_WeaponSpawnPlanner.NearPlayer(p,players,minPlayerDistance * minPlayerDistance,method_00);
							if (bVar3) goto LAB_028196ec;
						}
						pSVar11 = this.cand;
						if (pSVar11 == null) goto LAB_02819834;
						if ((uint)pSVar11.Length <= uVar14) goto LAB_02819838;
						lVar1 = (long)(int)uVar14;
						uVar14 = uVar14 + 1;
						pSVar11[lVar1] = (int)uVar10;
					}
				}
			}
		LAB_028196ec:
			pSVar9 = this.spots;
			uVar10 = uVar10 + 1;
			if (pSVar9 == null) goto LAB_02819834;
		}
		if (uVar14 != 0) {
			*rulesUsed = uVar2;
			if (((players != null) && ((uVar2 >> 2 & 1) == 0)) && (0 < players._size)) {
				iVar4 = Wardraft_Match_WeaponSpawnPlanner.Farthest(this,uVar14,players,method_01);
				return iVar4;
			}
			iVar4 = Wardraft_Match_WeaponSpawnPlanner.PickWeighted(this,uVar14,rng,method_01);
			return iVar4;
		}
		uVar14 = (uint)pSVar6.Length;
		uVar10 = (ulong)uVar14;
		uVar13 = uVar13 + 1;
		if ((long)(int)uVar14 <= (long)uVar13) {
			return -1;
		}
		goto LAB_02819674;
		while( true ) {
			System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_98,pSVar9,iVar4,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
			if ((WStack_98._16_4_ & 1) == (uint)*(byte *)&pIVar5[1].klass) {
				if (this.spots == null) break;
				pSVar6 = this.gunsIn;
				System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_98,this.spots,iVar4,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
				if (pSVar6 == null) break;
				if ((uint)pSVar6.Length <= (uint)WStack_98.building) goto LAB_02819838;
				uVar12 = (uint)(pSVar6[WStack_98.building] == 0);
			}
			else {
				uVar12 = 0;
			}
			pSVar9 = this.spots;
			iVar4 = iVar4 + 1;
			if (pSVar9 == null) break;
		LAB_028195a8:
			if ((uVar12 != 0) || (pSVar9._size <= iVar4)) {
				if ((Wardraft_Match_WeaponSpawnPlanner_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = Wardraft_Match_WeaponSpawnPlanner.RuleSets;
				if (pSVar6 != null) {
					if ((int)pSVar6.Length < 1) {
						return -1;
					}
					uVar13 = 0;
					uVar10 = pSVar6.Length & 0xffffffff;
					goto LAB_02819674;
				}
				break;
			}
		}
		LAB_02819834:
		ThrowNullReferenceException();
	}

	private int Farthest(int n, List<Vector3> players)
	{
		float fVar1;
		System_Int32_array *pSVar2;
		int iVar3;
		int index;
		ulong uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_88;

		pSVar2 = this.cand;
		if (pSVar2 != null) {
			if ((int)pSVar2.Length == 0) {
		LAB_0281a56c:
				ThrowIndexOutOfRangeException();
			}
			iVar3 = pSVar2[0];
			if (0 < n) {
				if (players == null) goto LAB_0281a568;
				uVar4 = 0;
				fVar8 = -1.0;
				do {
					if (players._size < 1) {
						fVar1 = 3.4028235e+38;
					}
					else {
						index = 0;
						fVar1 = 3.4028235e+38;
						do {
							UVar9 = System_Collections_Generic_List<Vector3>.get_Item(players,index,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
							pSVar2 = this.cand;
							if (pSVar2 == null) goto LAB_0281a568;
							if ((uint)pSVar2.Length <= uVar4) goto LAB_0281a56c;
							if (this.spots == null) goto LAB_0281a568;
							System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_88,this.spots,pSVar2[uVar4],  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
							index = index + 1;
							fVar5 = UVar9.x - WStack_88.position.x;
							fVar6 = UVar9.y - WStack_88.position.y;
							fVar7 = UVar9.z - WStack_88.position.z;
							fVar5 = fVar5 * fVar5 + fVar6 * fVar6 + fVar7 * fVar7;
							if (fVar5 <= fVar1) {
								fVar1 = fVar5;
							}
						} while (index < players._size);
					}
					if (fVar8 < fVar1) {
						pSVar2 = this.cand;
						if (pSVar2 == null) goto LAB_0281a568;
						if ((uint)pSVar2.Length <= uVar4) goto LAB_0281a56c;
						iVar3 = pSVar2[uVar4];
						fVar8 = fVar1;
					}
					uVar4 = uVar4 + 1;
				} while (uVar4 != (uint)n);
			}
			return iVar3;
		}
		LAB_0281a568:
		ThrowNullReferenceException();
	}

	private static bool NearPlayer(Vector3 p, List<Vector3> players, float minSq)
	{
		bool bVar1;
		int index;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		if ((players == null) || (players._size < 1)) {
			bVar1 = false;
		}
		else {
			index = 0;
			do {
				UVar5 = System_Collections_Generic_List<Vector3>.get_Item(players,index,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
				fVar2 = UVar5.x - p.x;
				fVar3 = UVar5.y - p.y;
				fVar4 = UVar5.z - p.z;
				fVar2 = fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3;
				if (fVar2 < minSq) break;
				index = index + 1;
			} while (index < players._size);
			bVar1 = fVar2 < minSq;
		}
		return bVar1;
	}

	private int PickWeighted(int n, Random rng)
	{
		uint uVar1;
		float *pfVar2;
		int iVar3;
		System_Single_array *pSVar4;
		System_Int32_array *pSVar5;
		int *piVar6;
		long lVar7;
		ulong uVar8;
		uint uVar9;
		ulong uVar10;
		float fVar11;
		double dVar12;
		double dVar13;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_68;

		pSVar4 = this.bWeight;
		if (pSVar4 != null) {
			System_Array.Clear(pSVar4,0,(int)pSVar4.Length);
			if (n < 1) {
				pSVar4 = this.bWeight;
				if (pSVar4 == null) goto LAB_0281a890;
			}
			else {
				uVar8 = 0;
				do {
					pSVar5 = this.cand;
					if (pSVar5 == null) goto LAB_0281a890;
					if ((uint)pSVar5.Length <= uVar8) goto LAB_0281a894;
					if (this.spots == null) goto LAB_0281a890;
					System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_68,this.spots,pSVar5[uVar8],  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
					pSVar4 = this.bWeight;
					if (pSVar4 == null) goto LAB_0281a890;
					if ((uint)pSVar4.Length <= (uint)WStack_68.building) goto LAB_0281a894;
					if (pSVar4[WStack_68.building] == 0.0) {
						pSVar5 = this.gunsIn;
						if (pSVar5 == null) goto LAB_0281a890;
						if ((uint)pSVar5.Length <= (uint)WStack_68.building) goto LAB_0281a894;
						fVar11 = (float)pSVar5[WStack_68.building] + 1.0;
						pSVar4[WStack_68.building] = 1.0 / (fVar11 * fVar11);
					}
					uVar8 = uVar8 + 1;
				} while ((uint)n != uVar8);
			}
			uVar1 = (uint)pSVar4.Length;
			if ((long)((ulong)uVar1 << 0x20) < 1) {
				dVar13 = 0.0;
			}
			else {
				uVar8 = 0;
				fVar11 = 0.0;
				do {
					if (uVar1 <= uVar8) goto LAB_0281a894;
					pfVar2 = pSVar4.m_Items + uVar8;
					uVar8 = uVar8 + 1;
					fVar11 = fVar11 + *pfVar2;
				} while ((long)uVar8 < (long)(int)uVar1);
				dVar13 = (double)fVar11;
			}
			if (rng != null) {
				dVar12 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
				pSVar4 = this.bWeight;
				if (pSVar4 != null) {
					uVar1 = (uint)pSVar4.Length;
					if ((long)((ulong)uVar1 << 0x20) < 1) {
						uVar9 = 0xffffffff;
					}
					else {
						uVar8 = 0;
						dVar12 = dVar12 * dVar13;
						uVar10 = 0xffffffff;
						do {
							if (uVar1 <= uVar8) goto LAB_0281a894;
							if (pSVar4[uVar8] != 0.0) {
								dVar12 = dVar12 - (double)pSVar4[uVar8];
								if (dVar12 <= 0.0) {
									uVar9 = (uint)uVar8;
									break;
								}
								uVar10 = uVar8 & 0xffffffff;
							}
							uVar9 = (uint)uVar10;
							uVar8 = uVar8 + 1;
						} while ((long)uVar8 < (long)(int)uVar1);
					}
					if (n < 1) {
						iVar3 = 0;
					}
					else {
						uVar8 = 0;
						iVar3 = 0;
						do {
							pSVar5 = this.cand;
							if (pSVar5 == null) goto LAB_0281a890;
							if ((uint)pSVar5.Length <= uVar8) goto LAB_0281a894;
							if (this.spots == null) goto LAB_0281a890;
							System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_68,this.spots,pSVar5[uVar8],  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
							uVar8 = uVar8 + 1;
							if (WStack_68.building == uVar9) {
								iVar3 = iVar3 + 1;
							}
						} while ((uint)n != uVar8);
					}
					iVar3 = (*(rng.klass.vtable)._7_Next.methodPtr) (rng,iVar3,(rng.klass.vtable)._7_Next.method);
					if (0 < n) {
						uVar8 = 0;
						lVar7 = 0x20;
						do {
							pSVar5 = this.cand;
							if (pSVar5 == null) goto LAB_0281a890;
							if ((uint)pSVar5.Length <= uVar8) goto LAB_0281a894;
							if (this.spots == null) goto LAB_0281a890;
							System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_68,this.spots,*(int *)((long)pSVar5.m_Items + lVar7 + -0x20),  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
							if (WStack_68.building == uVar9) {
								if (iVar3 == 0) {
									pSVar5 = this.cand;
									if (pSVar5 == null) goto LAB_0281a890;
									if ((uint)pSVar5.Length <= (uint)uVar8) goto LAB_0281a894;
									piVar6 = (int *)((long)pSVar5.m_Items + lVar7 + -0x20);
									goto LAB_0281a86c;
								}
								iVar3 = iVar3 + -1;
							}
							uVar8 = uVar8 + 1;
							lVar7 = lVar7 + 4;
						} while ((uint)n != uVar8);
					}
					pSVar5 = this.cand;
					if (pSVar5 != null) {
						if ((int)pSVar5.Length == 0) {
		LAB_0281a894:
							ThrowIndexOutOfRangeException();
						}
						piVar6 = pSVar5.m_Items;
		LAB_0281a86c:
						return *piVar6;
					}
				}
			}
		}
		LAB_0281a890:
		ThrowNullReferenceException();
	}

	public void Write(NetWriter w, int matchId, int first, int count)
	{
		MethodInfo *method_00;
		MethodInfo *pMVar1;

		pMVar1 = (ulong)(uint)first;
		if (w != null) {
			method_00 = pMVar1;
			Wardraft_Network_Items_NetWriter.Int(w,matchId);
			Wardraft_Network_Items_NetWriter.Byte(w,(byte)count);
			if (first < count + first) {
				do {
					Wardraft_Match_WeaponSpawnPlanner.WriteOne(this,w,(int)pMVar1,method_00);
					count = count + -1;
					pMVar1 = (ulong)((int)pMVar1 + 1);
				} while (count != 0);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void WriteList(NetWriter w, int matchId, List<int> indices)
	{
		bool bVar1;
		System_Collections_Generic_List_int__o *method_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		undefined1 auStack_60 [16];
		undefined8 uStack_50;

		method_00 = indices;
		auStack_60._0_8_ = 0x0;
		auStack_60._8_4_ = 0;
		auStack_60._12_4_ = 0;
		uStack_50._0_4_ = 0;
		uStack_50._4_4_ = 0;
		if ((w != null) && (Wardraft_Network_Items_NetWriter.Int(w,matchId), indices != null)) {
			Wardraft_Network_Items_NetWriter.Byte(w,(byte)indices._size);
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_78,indices, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_60._8_4_ = SStack_78._index;
			auStack_60._12_4_ = SStack_78._version;
			auStack_60._0_8_ = SStack_78._list;
			uStack_50 = SStack_78._current;
			while (bVar1 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_60,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar1) {
				Wardraft_Match_WeaponSpawnPlanner.WriteOne(this,w,(int)uStack_50,method_00);
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_60,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
			return;
		}
		ThrowNullReferenceException();
	}

	private void WriteOne(NetWriter w, int i)
	{
		uint uVar1;
		Il2CppObject *pIVar2;
		System_Byte_array *pSVar3;

		Wardraft_Network_Items_NetWriter.Byte(w,*(byte *)((long)&pIVar2[1].klass + 1));
		Wardraft_Network_Items_NetWriter.UShort(w,*(short *)((long)&pIVar2[1].klass + 4) + 1);
		Wardraft_Network_Items_NetWriter.Byte(w,*(char *)((long)&pIVar2[1].monitor + 4) + 1);
		Wardraft_Network_Items_NetWriter.Int(w,*(int *)&pIVar2[1].monitor);
		Wardraft_Network_Items_NetWriter.Ensure(w,2);
		uVar1 = w._Length_k__BackingField;
		pSVar3 = w.buffer;
		w._Length_k__BackingField = uVar1 + 1;
		if (pSVar3 != null) {
			if (uVar1 < (uint)pSVar3.Length) {
				pSVar3[(int)uVar1] = 0;
				uVar1 = w._Length_k__BackingField;
				pSVar3 = w.buffer;
				w._Length_k__BackingField = uVar1 + 1;
				if (pSVar3 == null) goto LAB_0278ccf0;
				if (uVar1 < (uint)pSVar3.Length) {
					pSVar3[(int)uVar1] = 0;
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0278ccf0:
		ThrowNullReferenceException();
	}

	public int Read(ref NetReader r, int currentMatch, out bool newMatch)
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		ushort uVar4;
		int iVar5;
		int iVar7;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *__this_00;
		Il2CppObject *pIVar8;
		MethodInfo *method_00;
		uint uVar6;

		*newMatch = false;
		iVar5 = Wardraft_Network_Items_NetReader.Int(r);
		bVar1 = Wardraft_Network_Items_NetReader.Byte(r);
		uVar6 = (uint)bVar1;
		if (r.failed == false) {
			if (iVar5 != currentMatch) {
				*newMatch = true;
				Wardraft_Match_WeaponSpawnPlanner.ResetSpawners(this,method_00);
			}
			if (bVar1 != 0) {
				do {
					bVar1 = Wardraft_Network_Items_NetReader.Byte(r);
					bVar2 = Wardraft_Network_Items_NetReader.Byte(r);
					uVar4 = Wardraft_Network_Items_NetReader.UShort(r);
					bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
					iVar7 = Wardraft_Network_Items_NetReader.Int(r);
					Wardraft_Network_Items_NetReader.UShort(r);
					if (r.failed != false) goto LAB_02819b6c;
					__this_00 = this.spawners;
					if (__this_00 == null) {
		LAB_02819c80:
						ThrowNullReferenceException();
					}
					if ((int)(uint)bVar1 < __this_00._size) {
						if (this.spots == null) goto LAB_02819c80;
						if ((int)(uint)uVar4 <= this.spots._size) {
							pIVar8 = System_Collections_Generic_List<object>.get_Item(__this_00,(uint)bVar1,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
							if (pIVar8 == null) goto LAB_02819c80;
							*(bool *)((long)&pIVar8[1].klass + 1) = bVar2 != 0;
							*(int *)&pIVar8[1].monitor = iVar7;
							*(uint *)((long)&pIVar8[1].monitor + 4) = bVar3 - 1;
							*(uint *)((long)&pIVar8[1].klass + 4) = uVar4 - 1;
						}
					}
					uVar6 = uVar6 - 1;
				} while (uVar6 != 0);
			}
		}
		else {
		LAB_02819b6c:
			iVar5 = -0x80000000;
		}
		return iVar5;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *__this_00;
		System_Collections_Generic_List_string__o *__this_01;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *__this_02;
		System_Int32_array *pSVar1;
		System_Boolean_array *pSVar2;
		System_Single_array *pSVar3;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_TypeInfo, method);
		System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.ctor(__this_00,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>__ctor__);
		this.spots = __this_00;
		func_0x026009b8(&this.spots,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<string>__ctor__);
		this.buildings = __this_01;
		func_0x026009b8(&this.buildings,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>__ctor__);
		this.spawners = __this_02;
		func_0x026009b8(&this.spawners,__this_02);
		pSVar1 = func_0x02600adc(int___TypeInfo,0);
		this.gunsIn = pSVar1;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(bool___TypeInfo,0);
		this.spotUsed = pSVar2;
		func_0x026009b8();
		pSVar1 = func_0x02600adc(int___TypeInfo,0);
		this.cand = pSVar1;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(float___TypeInfo,0);
		this.bWeight = pSVar3;
		func_0x026009b8();
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array *array;
		Wardraft_Match_WeaponSpawnPlanner_StaticFields *pWVar4;

		array = func_0x02600adc(int___TypeInfo,8);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_FC84C59C947F7A90FF4C746D555F2FD4D8033CEE77F5B29B19EBD476D58E1FF4);
		Wardraft_Match_WeaponSpawnPlanner.RuleSets = array;
		pWVar4 = Wardraft_Match_WeaponSpawnPlanner_TypeInfo.static_fields;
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

