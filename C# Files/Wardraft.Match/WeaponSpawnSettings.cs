// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class WeaponSpawnSettings.Entry // TypeDefIndex: 559
{
	// Fields
	[Tooltip("Item library key of the gun.")]
	public string key; // 0x10
	public WeaponTier tier; // 0x18

	// Methods

	public void .ctor()
	{
		this.tier = 1;
		return;
	}
}

// Namespace: Wardraft.Match
[CreateAssetMenu(menuName = "WARDRAFT/Deathmatch Weapon Spawns", fileName = "DeathmatchWeaponSpawns")]
public class WeaponSpawnSettings : ScriptableObject // TypeDefIndex: 560
{
	// Fields
	[Tooltip("A spawner whose gun was taken reappears this long after (s), on a NEW spot with a new gun (2026-11-15: 45).")]
	public float respawnSeconds; // 0x18
	[Tooltip("(2026-11-15 moving spawns) How many guns lie in the buildings at once (the spot pool is bigger: they move).")]
	public int regularSpawners; // 0x1C
	[Tooltip("How many sniper rifles lie in the sniper towers at once (one spot per tower).")]
	public int sniperSpawners; // 0x20
	[Tooltip("A gun never (re)appears closer than this to a living player (m), unless no spot is left.")]
	public float minPlayerDistance; // 0x24
	[Tooltip("Tier weights for regular points (snipers never spawn there).")]
	public float commonWeight; // 0x28
	[Tooltip("Tier weights for regular points (snipers never spawn there).")]
	public float midWeight; // 0x2C
	[Tooltip("Tier weights for regular points (snipers never spawn there).")]
	public float strongWeight; // 0x30
	[Tooltip("A point's gun counts as TAKEN once it is held / on a back / moved this far (m).")]
	public float takenDistance; // 0x34
	[Tooltip("Never spawned at weapon points (the OG pistol everyone already has, the ammo crate item, ...).")]
	public string[] excluded; // 0x38
	public WeaponSpawnSettings.Entry[] guns; // 0x40
	[TupleElementNames(new[] { "key", "tier" })]
	private readonly List<ValueTuple<string, WeaponTier>> resolved; // 0x48
	private bool built; // 0x50
	private static WeaponSpawnSettings cached; // 0x0

	// Methods

	public float WeightOf(WeaponTier t)
	{
		float fVar1;

		if (t == 0) {
			fVar1 = this.commonWeight;
		}
		else {
			if (t == 1) {
				return this.midWeight;
			}
			fVar1 = 0.0;
			if (t == 2) {
				return this.strongWeight;
			}
		}
		return fVar1;
	}

	public List<ValueTuple<string, WeaponTier>> Candidates()
	{
		uint uVar1;
		System_ValueTuple_object__Int32Enum__o item;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_ValueTuple_string__WeaponTier___o *pSVar5;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar6;
		Wardraft_Match_WeaponSpawnSettings_Entry_array *pWVar7;
		System_ValueTuple_string__WeaponTier__array *pSVar8;
		UnityEngine_Object_o *pUVar9;
		long lVar10;
		ulong uVar11;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar12;
		ulong uVar13;
		System_ValueTuple_object__Int32Enum__o SStack_70;

		pSVar5 = this.resolved;
		if (this.built == false) {
			if (pSVar5 == null) goto LAB_0281df2c;
			iVar4 = pSVar5._size;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < iVar4) {
				System_Array.Clear(pSVar5._items,0,iVar4);
			}
			x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar3) {
				if (x == null) {
		LAB_0281df2c:
					ThrowNullReferenceException();
				}
				pWVar6 = x.items;
				if (pWVar6 != null) {
					uVar11 = 0;
					while (uVar1 = (uint)pWVar6.Length, (long)uVar11 < (long)(int)uVar1) {
						if (uVar1 <= uVar11) {
		LAB_0281df28:
							ThrowIndexOutOfRangeException();
						}
						pWVar12 = pWVar6[uVar11];
						if (pWVar12 != null) {
							pUVar9 = pWVar12.prefab;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
							if (((!bVar3) && (bVar3 = System_String.IsNullOrEmpty(pWVar12.key), !bVar3)) && (iVar4 = System_Array.IndexOf<object>(this.excluded, pWVar12.key, Method_System_Array_IndexOf<string>__), iVar4 < 0)) {
								if (pWVar12.prefab == null) goto LAB_0281df2c;
								pUVar9 =  UnityEngine_GameObject.GetComponent<object>(pWVar12.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
								if (!bVar3) {
									pWVar7 = this.guns;
									if (pWVar7 != null) {
										lVar10 = 4;
										do {
											uVar1 = (uint)pWVar7.Length;
											uVar13 = lVar10 - 4;
											if ((long)(int)uVar1 <= (long)uVar13) break;
											if (uVar1 <= uVar13) goto LAB_0281df28;
											if (pWVar7[lVar10 + -4] != null) {
												bVar3 = System_String.op_Equality(pWVar7[lVar10 + -4].key,pWVar12.key);
												if (bVar3) {
													if (-1 < (int)(uint)uVar13) {
														pWVar7 = this.guns;
														if (pWVar7 == null) goto LAB_0281df2c;
														if ((uint)pWVar7.Length <= (uint)uVar13) goto LAB_0281df28;
														if (pWVar7[lVar10 + -4] == null) goto LAB_0281df2c;
														iVar4 = pWVar7[lVar10 + -4].tier;
														goto LAB_0281de1c;
													}
													break;
												}
												pWVar7 = this.guns;
											}
											lVar10 = lVar10 + 1;
										} while (pWVar7 != null);
									}
									if (pWVar12.prefab == null) goto LAB_0281df2c;
									pUVar9 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWVar12.prefab,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Inequality(pUVar9,null);
									iVar4 = 3;
									if (!bVar3) {
										iVar4 = 1;
									}
		LAB_0281de1c:
									pSVar5 = this.resolved;
									SStack_70.Item1 = 0x0;
									SStack_70.Item2 = 0;
									SStack_70._12_4_ = 0;
									System_ValueTuple<object,_Int32Enum>.ctor(&SStack_70,pWVar12.key,iVar4,  Method_System_ValueTuple<string,_WeaponTier>__ctor__);
									pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_Add__;
									if (pSVar5 ==  0x0) goto LAB_0281df2c;
									item.Item2 = SStack_70.Item2;
									item._12_4_ = SStack_70._12_4_;
									item.Item1 = SStack_70.Item1;
									pSVar8 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pSVar8 == null) goto LAB_0281df2c;
									uVar1 = pSVar5._size;
									if (uVar1 < (uint)pSVar8.Length) {
										pSVar5._size = uVar1 + 1;
										pSVar8[(int)uVar1].Item1 = SStack_70.Item1;
										pSVar8[(int)uVar1].Item2 = SStack_70.Item2;
										*(undefined4 *)&pSVar8[(int)uVar1].field_0xc = SStack_70._12_4_;
										func_0x026009b8(pSVar8.m_Items + (int)uVar1,0);
									}
									else {
										System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.AddWithResize(pSVar5,item, *(MethodInfo_34575D4 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
						pWVar6 = x.items;
						uVar11 = uVar11 + 1;
						if (pWVar6 == null) goto LAB_0281df2c;
					}
					pSVar5 = this.resolved;
					if (pSVar5 != null) {
						this.built = 0 < pSVar5._size;
						return pSVar5;
					}
					goto LAB_0281df2c;
				}
			}
			pSVar5 = this.resolved;
		}
		return pSVar5;
	}

	public string Pick(bool sniperPoint, string last, Random rng)
	{
		bool bVar1;
		System_Collections_Generic_List_ValueTuple_string__WeaponTier___o *__this_00;
		System_Collections_Generic_List_ValueTuple_string__WeaponTier___o *pSVar2;
		int iVar3;
		int iVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		int iVar5;
		int iVar6;
		float fVar7;
		double extraout_d0;
		float fVar8;
		double dVar9;
		System_ValueTuple_object__Int32Enum__o SVar10;

		method_00 = (ulong)sniperPoint;
		__this_00 = Wardraft_Match_WeaponSpawnSettings.Candidates(this,method_00);
		pSVar2 = __this_00;
		if (__this_00 != null) {
			iVar6 = 0;
			do {
				if (__this_00._size < 1) {
					iVar4 = 0;
					fVar8 = 0.0;
				}
				else {
					iVar5 = 0;
					iVar4 = 0;
					fVar8 = 0.0;
					do {
						SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
						pSVar2 = SVar10.Item1;
						bVar1 = SVar10.Item2 == 3;
						if (!sniperPoint) {
							bVar1 = !bVar1;
						}
						if (bVar1) {
							if (iVar6 == 0) {
								SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
								bVar1 = System_String.op_Equality(SVar10.Item1,last);
								pSVar2 =  (ulong)bVar1;
								if (bVar1) goto LAB_0281c5fc;
							}
							fVar7 = 1.0;
							if (!sniperPoint) {
								SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
								pSVar2 =  SVar10.Item1;
								iVar3 = SVar10.Item2;
								if (iVar3 == 0) {
									fVar7 = this.commonWeight;
								}
								else if (iVar3 == 1) {
									fVar7 = this.midWeight;
								}
								else {
									fVar7 = 0.0;
									if (iVar3 == 2) {
										fVar7 = this.strongWeight;
									}
								}
							}
							fVar8 = fVar8 + fVar7;
							iVar4 = iVar4 + 1;
						}
		LAB_0281c5fc:
						iVar5 = iVar5 + 1;
					} while (iVar5 < __this_00._size);
				}
				if ((0 < iVar4) && (0.0 < fVar8)) {
					if (rng == null) break;
					pSVar2 =  (*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
					iVar4 = __this_00._size;
					if (0 < __this_00._size) {
						iVar5 = 0;
						dVar9 = extraout_d0 * (double)fVar8;
						do {
							SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
							pSVar2 =  SVar10.Item1;
							bVar1 = SVar10.Item2 == 3;
							if (!sniperPoint) {
								bVar1 = !bVar1;
							}
							if (bVar1) {
								if (iVar6 == 0) {
									SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
									bVar1 = System_String.op_Equality(SVar10.Item1,last);
									pSVar2 =  (ulong)bVar1;
									if (bVar1) goto LAB_0281c6fc;
								}
								fVar8 = 1.0;
								if (!sniperPoint) {
									SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
									pSVar2 =  SVar10.Item1;
									iVar4 = SVar10.Item2;
									if (iVar4 == 0) {
										fVar8 = this.commonWeight;
									}
									else if (iVar4 == 1) {
										fVar8 = this.midWeight;
									}
									else {
										fVar8 = 0.0;
										if (iVar4 == 2) {
											fVar8 = this.strongWeight;
										}
									}
								}
								dVar9 = dVar9 - (double)fVar8;
								if (dVar9 <= 0.0) goto LAB_0281c7c8;
							}
		LAB_0281c6fc:
							iVar5 = iVar5 + 1;
							iVar4 = __this_00._size;
						} while (iVar5 < __this_00._size);
					}
					while (iVar5 = iVar4 + -1, -1 < iVar5) {
						SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
						pSVar2 = SVar10.Item1;
						bVar1 = SVar10.Item2 == 3;
						if ((ulong)sniperPoint == null) {
							bVar1 = !bVar1;
						}
						iVar4 = iVar5;
						if (bVar1) {
							if (iVar6 == 1) goto LAB_0281c7c8;
							SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
							bVar1 = System_String.op_Inequality(SVar10.Item1,last);
							pSVar2 =  (ulong)bVar1;
							if (bVar1) {
		LAB_0281c7c8:
								SVar10 = System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.get_Item(__this_00,iVar5,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_get_Item__);
								return SVar10.Item1;
							}
						}
					}
				}
				iVar6 = iVar6 + 1;
				if (iVar6 == 2) {
					return 0x0;
				}
			} while( true );
		}
		ThrowNullReferenceException(pSVar2);
	}

	private static bool Fits(ValueTuple<string, WeaponTier> c, bool sniperPoint)
	{
		bool bVar1;

		bVar1 = c.Item2 == 3;
		if (!sniperPoint) {
			bVar1 = !bVar1;
		}
		return bVar1;
	}

	public static WeaponSpawnSettings Get()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		Wardraft_Match_WeaponSpawnSettings_o *pWVar3;

		pWVar3 = Wardraft_Match_WeaponSpawnSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
			pWVar3 = pWVar2.weaponSpawns;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar1) {
				pWVar3 = pWVar2.weaponSpawns;
			}
			else {
				pWVar3 =  UnityEngine_Resources.Load<object>("DeathmatchWeaponSpawns",  Method_UnityEngine_Resources_Load<WeaponSpawnSettings>__);
			}
			Wardraft_Match_WeaponSpawnSettings.cached = pWVar3;
			func_0x026009b8(Wardraft_Match_WeaponSpawnSettings_TypeInfo.static_fields);
			pWVar3 = Wardraft_Match_WeaponSpawnSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (bVar1) {
				pWVar3 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<WeaponSpawnSettings>__);
				Wardraft_Match_WeaponSpawnSettings.cached = pWVar3;
				func_0x026009b8(Wardraft_Match_WeaponSpawnSettings_TypeInfo.static_fields,pWVar3);
			}
		}
		return Wardraft_Match_WeaponSpawnSettings.cached;
	}

	public void .ctor()
	{
		System_String_array *pSVar1;
		Wardraft_Match_WeaponSpawnSettings_Entry_array *pWVar2;
		Wardraft_Match_WeaponSpawnSettings_Entry_o *pWVar3;
		long lVar4;
		System_Collections_Generic_List_ValueTuple_string__WeaponTier___o *__this_00;
		undefined8 uVar5;

		this.respawnSeconds = 45.0;
		this.regularSpawners = 0x29;
		this.sniperSpawners = 3;
		this.midWeight = 3.0;
		this.strongWeight = 1.0;
		this.minPlayerDistance = 10.0;
		this.commonWeight = 6.0;
		this.takenDistance = 0.8;
		pSVar1 = func_0x02600adc(string___TypeInfo,1);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length == 0) goto LAB_0281e544;
			pSVar1[0] = "AmmoBox";
			func_0x026009b8();
			this.excluded = pSVar1;
			func_0x026009b8(&this.excluded,pSVar1);
			pWVar2 =  func_0x02600adc(Wardraft_Match_WeaponSpawnSettings_Entry___TypeInfo,10);
			pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
			pWVar3.tier = 1;
			System_Object.ctor(pWVar3);
			pWVar3.key = "Glock";
			func_0x026009b8();
			pWVar3.tier = 0;
			if (pWVar2 != null) {
				lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
				if (lVar4 != 0) {
					if ((int)pWVar2.Length != 0) {
						pWVar2[0] = pWVar3;
						func_0x026009b8(pWVar2.m_Items,pWVar3);
						pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
						pWVar3.tier = 1;
						System_Object.ctor(pWVar3);
						pWVar3.key = "TEC9";
						func_0x026009b8();
						pWVar3.tier = 0;
						lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
						if (lVar4 == 0) goto LAB_0281e548;
						if (1 < (uint)pWVar2.Length) {
							pWVar2[1] = pWVar3;
							func_0x026009b8(pWVar2.m_Items + 1,pWVar3);
							pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
							pWVar3.tier = 1;
							System_Object.ctor(pWVar3);
							pWVar3.key = "StoatA2";
							func_0x026009b8();
							pWVar3.tier = 0;
							lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
							if (lVar4 == 0) goto LAB_0281e548;
							if (2 < (uint)pWVar2.Length) {
								pWVar2[2] = pWVar3;
								func_0x026009b8(pWVar2.m_Items + 2,pWVar3);
								pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
								pWVar3.tier = 1;
								System_Object.ctor(pWVar3);
								pWVar3.key = "WrenPDW";
								func_0x026009b8();
								pWVar3.tier = 0;
								lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
								if (lVar4 == 0) goto LAB_0281e548;
								if (3 < (uint)pWVar2.Length) {
									pWVar2[3] = pWVar3;
									func_0x026009b8(pWVar2.m_Items + 3,pWVar3);
									pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
									pWVar3.tier = 1;
									System_Object.ctor(pWVar3);
									pWVar3.key = "MartenC5";
									func_0x026009b8();
									pWVar3.tier = 1;
									lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
									if (lVar4 == 0) goto LAB_0281e548;
									if (4 < (uint)pWVar2.Length) {
										pWVar2[4] = pWVar3;
										func_0x026009b8(pWVar2.m_Items + 4,pWVar3);
										pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
										pWVar3.tier = 1;
										System_Object.ctor(pWVar3);
										pWVar3.key = "Harrow12";
										func_0x026009b8();
										pWVar3.tier = 1;
										lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
										if (lVar4 == 0) goto LAB_0281e548;
										if (5 < (uint)pWVar2.Length) {
											pWVar2[5] = pWVar3;
											func_0x026009b8(pWVar2.m_Items + 5,pWVar3);
											pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
											pWVar3.tier = 1;
											System_Object.ctor(pWVar3);
											pWVar3.key = "Taiga39";
											func_0x026009b8();
											pWVar3.tier = 1;
											lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
											if (lVar4 == 0) goto LAB_0281e548;
											if (6 < (uint)pWVar2.Length) {
												pWVar2[6] = pWVar3;
												func_0x026009b8(pWVar2.m_Items + 6,pWVar3);
												pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
												pWVar3.tier = 1;
												System_Object.ctor(pWVar3);
												pWVar3.key = "Badger";
												func_0x026009b8();
												pWVar3.tier = 1;
												lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
												if (lVar4 == 0) goto LAB_0281e548;
												if (7 < (uint)pWVar2.Length) {
													pWVar2[7] = pWVar3;
													func_0x026009b8(pWVar2.m_Items + 7,pWVar3);
													pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
													pWVar3.tier = 1;
													System_Object.ctor(pWVar3);
													pWVar3.key = "Hornet50";
													func_0x026009b8();
													pWVar3.tier = 2;
													lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
													if (lVar4 == 0) goto LAB_0281e548;
													if (8 < (uint)pWVar2.Length) {
														pWVar2[8] = pWVar3;
														func_0x026009b8(pWVar2.m_Items + 8,pWVar3);
														pWVar3 =  func_0x02600c80(Wardraft_Match_WeaponSpawnSettings_Entry_TypeInfo);
														pWVar3.tier = 1;
														System_Object.ctor(pWVar3);
														pWVar3.key = "Osprey50";
														func_0x026009b8();
														pWVar3.tier = 3;
														lVar4 = func_0x02600b70(pWVar3,(((pWVar2.obj).klass)._1).element_class);
														if (lVar4 == 0) goto LAB_0281e548;
														if (9 < (uint)pWVar2.Length) {
															pWVar2[9] = pWVar3;
															func_0x026009b8(pWVar2.m_Items + 9,pWVar3);
															this.guns = pWVar2;
															func_0x026009b8(&this.guns,pWVar2);
															__this_00 = func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>_TypeInfo);
															System_Collections_Generic_List<ValueTuple<object,_Int32Enum>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<string,_WeaponTier>>__ctor__);
															this.resolved = __this_00;
															func_0x026009b8(&this.resolved,__this_00);
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															System_Object.ctor(this);
															if (pcRam0000000005e1af20 == (code *)0x0) {
																pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
															}
															(*pcRam0000000005e1af20)(this);
															return;
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
		LAB_0281e544:
					ThrowIndexOutOfRangeException();
				}
		LAB_0281e548:
				uVar5 = func_0x02600cac();
				FUN_02600b5c(uVar5,0);
			}
		}
		ThrowNullReferenceException();
	}
}

