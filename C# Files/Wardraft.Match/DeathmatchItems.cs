// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public static class DeathmatchItems // TypeDefIndex: 484
{
	// Fields
	private static readonly List<NetworkedGrabbable> scratch; // 0x0

	// Properties
	private static DeathmatchSettings S { get; }

	// Methods

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	public static void Loadout()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Match_DeathmatchItems_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *pWVar4;
		Wardraft_Combat_LocalPlayerLife_o *this;
		Wardraft_Weapons_Gun_o *gun;
		Wardraft_Network_Items_NetworkedGun_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o *x_00;

		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (bVar2) {
			return;
		}
		if (this != null) {
			Wardraft_Combat_LocalPlayerLife.SpawnGun(this);
			x_00 = this._LastSpawnGun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			gun = 0x0;
			if (bVar2) {
				if (x_00 == null) goto LAB_027a9a58;
				x = x_00._Gun_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				gun = 0x0;
				if (bVar2) {
					if (x_00._Gun_k__BackingField == null) goto LAB_027a9a58;
					gun = x_00._Gun_k__BackingField.gun;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(gun,null);
			if (!bVar2) {
				return;
			}
			method_00 = Wardraft_Match_DeathmatchItems_TypeInfo;
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pWVar4 = Wardraft_Match_DeathmatchSettings.Get(method_00);
			if (pWVar4 != null) {
				uVar1 = pWVar4.pistolSpareMags;
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo);
				}
				iVar3 = Wardraft_Holster_AmmoPouch.RoundsPerMag(gun);
				if (gun != null) {
					gun._SpareRounds_k__BackingField = iVar3 * (uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU));
					return;
				}
			}
		}
		LAB_027a9a58:
		ThrowNullReferenceException();
	}

	public static void DeathDrops(List<NetworkedGrabbable> dropped, Vector3 head)
	{
		return;
	}

	public static float LooseLifetime(NetworkedGrabbable item, int tag)
	{
		bool bVar1;
		System_String_o *a;
		Wardraft_Match_DeathmatchItems_c *pWVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedMagazine_o *x;
		Wardraft_Network_Items_ItemNetwork_o *this;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		float fVar4;

		this = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return -1.0;
		}
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Match_WeaponSpawns.AtItsPoint(item,tag);
		if (bVar1) {
		LAB_027a9ba8:
			fVar4 = INFINITY;
		}
		else {
			if (item == null) goto LAB_027a9ce8;
			x_00 = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar1) {
				x = item._Mag_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar1) {
					if (tag == 0x385) {
						return INFINITY;
					}
					return -1.0;
				}
				pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
				if (pWVar3 != null) {
					return pWVar3.magDespawn;
				}
				goto LAB_027a9ce8;
			}
			if (this == null) {
				a = 0x0;
			}
			else {
				a = Wardraft_Network_Items_ItemNetwork.RuntimeKey(this,item);
			}
			pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
			if (pWVar3 == null) goto LAB_027a9ce8;
			method_00 = 0x0;
			bVar1 = System_String.op_Equality(a,pWVar3.pistolKey);
			if (bVar1) {
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Match_DeathmatchItems.PistolLifeOn(this,item,method_00);
				if (bVar1) goto LAB_027a9ba8;
			}
			pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
			if (pWVar3 == null) {
		LAB_027a9ce8:
				ThrowNullReferenceException();
			}
			fVar4 = pWVar3.gunDespawn;
		}
		return fVar4;
	}

	public static float LooseLifetimeOn(ItemNetwork net, NetworkedGrabbable item, int tag)
	{
		bool bVar1;
		System_String_o *a;
		Wardraft_Match_DeathmatchItems_c *pWVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedMagazine_o *x;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		float fVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return -1.0;
		}
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Match_WeaponSpawns.AtItsPoint(item,tag);
		if (bVar1) {
		LAB_027a9ba8:
			fVar4 = INFINITY;
		}
		else {
			if (item == null) goto LAB_027a9ce8;
			x_00 = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar1) {
				x = item._Mag_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar1) {
					if (tag == 0x385) {
						return INFINITY;
					}
					return -1.0;
				}
				pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
				if (pWVar3 != null) {
					return pWVar3.magDespawn;
				}
				goto LAB_027a9ce8;
			}
			if (net == null) {
				a = 0x0;
			}
			else {
				a = Wardraft_Network_Items_ItemNetwork.RuntimeKey(net,item);
			}
			pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
			if (pWVar3 == null) goto LAB_027a9ce8;
			method_00 = 0x0;
			bVar1 = System_String.op_Equality(a,pWVar3.pistolKey);
			if (bVar1) {
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Match_DeathmatchItems.PistolLifeOn(net,item,method_00);
				if (bVar1) goto LAB_027a9ba8;
			}
			pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
			if (pWVar3 == null) {
		LAB_027a9ce8:
				ThrowNullReferenceException();
			}
			fVar4 = pWVar3.gunDespawn;
		}
		return fVar4;
	}

	private static bool PistolLifeOn(ItemNetwork net, NetworkedGrabbable item)
	{
		char cVar1;
		Il2CppObject *x;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_CombatNetwork_o *this;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Wardraft_Combat_LocalPlayerLife_o *__this_01;
		Wardraft_Network_Items_NetworkedGrabbable_o *x_00;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_58;

		SStack_58._dictionary = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._currentValue = 0x0;
		if (net == null) {
		LAB_027a9f94:
			ThrowNullReferenceException();
		}
		iVar3 = Wardraft_Network_Items_ItemNetwork.RuntimeOwner(net,item);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (this != null) {
			if (iVar3 == 0) {
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar2) {
					if (__this_01 == null) goto LAB_027a9f94;
					bVar2 = Wardraft_Combat_LocalPlayerLife.get_IsDead(__this_01);
					if (!bVar2) {
						x_00 = __this_01._LastSpawnGun_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x_00,item);
						return bVar2;
					}
				}
			}
			else {
				__this_00 =  Wardraft_Combat_CombatNetwork.get_Players(this);
				if (__this_00 == null) goto LAB_027a9f94;
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_58,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
				do {
					do {
						bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__);
						x = SStack_58._currentValue;
						if (!bVar2) {
							System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_58,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
							return false;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
					} while (!bVar2);
				} while (*(int *)&(((long)x + 0x48)).monitor != iVar3);
				cVar1 = *(char *)((long)&(((long)x + 0x48)).m_CachedPtr + 4);
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_58,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
				if (cVar1 == '\0') {
					bVar2 = Wardraft_Network_Items_ItemNetwork.IsNewestOfOwner(net,item);
					return bVar2;
				}
			}
		}
		return false;
	}

	public static void StripLocal()
	{
		uint uVar1;
		byte bVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		System_Collections_Generic_List_HandGrabber__o *this;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar5;
		System_Collections_Generic_List_object__o *pSVar6;
		System_Object_array *pSVar7;
		System_Collections_Generic_List_Grabbable__o *__this_00;
		Wardraft_Interaction_Grabbable_o *__this_01;
		Wardraft_Weapons_GrenadeBelt_o *__this_02;
		Wardraft_Network_Items_ItemNetwork_o *__this_03;
		UnityEngine_Object_o *x;
		Wardraft_Combat_LocalPlayerLife_o *x_00;
		uint uVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		__this_03 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Interaction_HandGrabber.All;
		if (this != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,this,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_80._index = SStack_d8._index;
			SStack_80._version = SStack_d8._version;
			SStack_80._list = SStack_d8._list;
			SStack_80._current = SStack_d8._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), pIVar3 = SStack_80._current, bVar4) {
				x = *(UnityEngine_Object_o **)((long)SStack_80._current + 0x38);
				pWVar5 = 0x0;
				if (x != null) {
					bVar2 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
					if ((bVar2 <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_Component_TypeInfo)) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							pWVar5 =  UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<NetworkedGrabbable>__);
							goto LAB_027aa2b8;
						}
					}
					pWVar5 = 0x0;
				}
		LAB_027aa2b8:
				Wardraft_Interaction_HandGrabber.DropHeld(pIVar3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (((__this_03 != null) && (bVar4)) && (bVar4 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_03,pWVar5), bVar4)) {
					Wardraft_Network_Items_ItemNetwork.Despawn(__this_03,pWVar5);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 =  Wardraft_Holster_GunSlots.Local;
			if ((pSVar6 != null) && (pSVar7 = System_Collections_Generic_List<object>.ToArray(pSVar6, Method_System_Collections_Generic_List<GunSlots>_ToArray__), pSVar7 != null)) {
				uVar1 = (uint)pSVar7.Length;
				if (0 < (int)uVar1) {
					uVar8 = 0;
					do {
						if ((pSVar7[(int)uVar8] == null) || (__this_00 = Wardraft_Holster_GunSlots.DropAll(pSVar7[(int)uVar8]), __this_00 == null)) goto LAB_027aa708;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,__this_00,  Method_System_Collections_Generic_List<Grabbable>_GetEnumerator__);
						SStack_a0._index = SStack_d8._index;
						SStack_a0._version = SStack_d8._version;
						SStack_a0._list = SStack_d8._list;
						SStack_a0._current = SStack_d8._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_MoveNext__), pIVar3 = SStack_a0._current, bVar4) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pIVar3,null);
							if (bVar4) {
								pWVar5 =  UnityEngine_Component.GetComponent<object>(pIVar3,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
							}
							else {
								pWVar5 = 0x0;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar5,null);
							if (((__this_03 != null) && (bVar4)) && (bVar4 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_03,pWVar5), bVar4)) {
								Wardraft_Network_Items_ItemNetwork.Despawn(__this_03,pWVar5);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_Dispose__);
						uVar1 = (uint)pSVar7.Length;
						uVar8 = uVar8 + 1;
					} while ((int)uVar8 < (int)uVar1);
				}
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x_00 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
				pWVar5 = 0x0;
				if (bVar4) {
					if (x_00 == null) goto LAB_027aa708;
					pWVar5 = x_00._LastSpawnGun_k__BackingField;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (((__this_03 != null) && (bVar4)) && (bVar4 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_03,pWVar5), bVar4)) {
					if ((pWVar5 == null) || (__this_01 = pWVar5._Grabbable_k__BackingField, __this_01 == null)) goto LAB_027aa708;
					if ((__this_01.holdStill != false) && (bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_01), !bVar4)) {
						if (pWVar5._Grabbable_k__BackingField == null) goto LAB_027aa708;
						if (pWVar5._Grabbable_k__BackingField._IsStowed_k__BackingField == false) {
							Wardraft_Network_Items_ItemNetwork.Despawn(__this_03,pWVar5);
						}
					}
				}
				if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 =  Wardraft_Holster_KnifeHolster.Local;
				if (pSVar6 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,pSVar6,  Method_System_Collections_Generic_List<KnifeHolster>_GetEnumerator__);
					SStack_c0._index = SStack_d8._index;
					SStack_c0._version = SStack_d8._version;
					SStack_c0._list = SStack_d8._list;
					SStack_c0._current = SStack_d8._current;
					while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<KnifeHolster>_MoveNext__), pIVar3 = SStack_c0._current, bVar4) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pIVar3,null);
						if (bVar4) {
							if (*(bool *)((long)pIVar3 + 0x28) != false) {
								Wardraft_Holster_KnifeHolster.TakeAwayUntilRespawn(pIVar3);
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<KnifeHolster>_Dispose__);
					if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_02 = Wardraft_Weapons_GrenadeBelt.get_Main();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Inequality(__this_02,null);
					if (bVar4) {
						if (__this_02 == null) goto LAB_027aa708;
						Wardraft_Weapons_GrenadeBelt.Empty(__this_02);
					}
					return;
				}
			}
		}
		LAB_027aa708:
		ThrowNullReferenceException();
	}

	public static int ClearWorld()
	{
		Il2CppObject *item;
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_NetworkedGrabbable__o *this;
		System_String_o *a;
		Wardraft_Match_DeathmatchItems_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *method_01;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		int iVar4;
		Wardraft_Interaction_Grabbable_o *__this_01;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if (__this_00 == null) {
			iVar4 = 0;
		}
		else {
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(__this_00,Wardraft_Match_DeathmatchItems.scratch);
			this = Wardraft_Match_DeathmatchItems.scratch;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			iVar4 = 0;
			SStack_70._index = SStack_88._index;
			SStack_70._version = SStack_88._version;
			SStack_70._list = SStack_88._list;
			SStack_70._current = SStack_88._current;
		LAB_027aa984:
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
			item = SStack_70._current;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(item,null);
				if (!bVar1) {
					__this_01 = *(Wardraft_Interaction_Grabbable_o **)((long)item + 0x28);
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_01);
					if ((((!bVar1) && (__this_01._HeldElsewhere_k__BackingField == false)) && (__this_01._IsAttached_k__BackingField == false)) && ((__this_01._IsStowed_k__BackingField == false && (iVar2 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(__this_00,item), iVar2 != 0x385)))) {
						if (__this_01.holdStill != false) {
							x = *(Wardraft_Network_Items_NetworkedGun_o **)((long)item + 0x30);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								a = Wardraft_Network_Items_ItemNetwork.RuntimeKey(__this_00,item);
								method_00 = Wardraft_Match_DeathmatchItems_TypeInfo;
								if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								pWVar3 = Wardraft_Match_DeathmatchSettings.Get(method_00);
								method_01 = 0x0;
								bVar1 = System_String.op_Equality(a,pWVar3.pistolKey);
								if (bVar1) {
									if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = Wardraft_Match_DeathmatchItems.PistolLifeOn(__this_00,item, method_01);
									if (bVar1) goto LAB_027aa984;
								}
							}
						}
						bVar1 = Wardraft_Network_Items_ItemNetwork.Despawn(__this_00,item);
						iVar4 = iVar4 + (uint)bVar1;
					}
				}
				goto LAB_027aa984;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			Wardraft_Network_Items_ItemNetwork.FlushSpawns(__this_00);
		}
		return iVar4;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_NetworkedGrabbable__o *this;
		Wardraft_Match_DeathmatchItems_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
		Wardraft_Match_DeathmatchItems.scratch = this;
		pWVar4 = Wardraft_Match_DeathmatchItems_TypeInfo.static_fields;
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

