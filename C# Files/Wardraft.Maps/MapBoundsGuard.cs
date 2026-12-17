// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class MapBoundsGuard : MonoBehaviour // TypeDefIndex: 606
{
	// Fields
	public MapDefinition map; // 0x20
	[CompilerGenerated]
	private int <Rescues>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <LastReason>k__BackingField; // 0x30
	private float cooldownUntil; // 0x38
	public static Func<bool> ModeSuppressed; // 0x0

	// Properties
	public int Rescues { get; set; }
	public string LastReason { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_Rescues()
	{
		return this._Rescues_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Rescues(int value)
	{
		this._Rescues_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public string get_LastReason()
	{
		return this._LastReason_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this._LastReason_k__BackingField;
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

	private void Reset()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_MapDefinition_o *pWVar4;
		Wardraft_Maps_MapDefinition_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MapDefinition>__);
		ppWVar5 = &this.map;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void LateUpdate()
	{
		int variety;
		bool bVar1;
		ulong uVar2;
		UnityEngine_Transform_o *pUVar3;
		System_String_o *pSVar4;
		MethodInfo *method_00;
		System_Collections_Generic_List_Vector3__o *others;
		Wardraft_Combat_SpawnPoint_o *x;
		UnityEngine_Object_o *x_00;
		Il2CppObject *arg0;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		GorillaLocomotion_Player_o *extraout_x1_00;
		GorillaLocomotion_Player_o *method_02;
		System_Func_bool__o *pSVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		System_String_o *arg1;
		Wardraft_Maps_MapDefinition_o **ppWVar7;
		Wardraft_Maps_MapDefinition_o *pWVar8;
		GorillaLocomotion_Player_o *player;
		Wardraft_Maps_MapDefinition_o *x_01;
		Wardraft_Combat_LocalPlayerLife_o *__this_00;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o head;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o headPosition;
		float fStack_80;
		float fStack_7c;
		float fStack_78;

		ppWVar7 = &this.map;
		pWVar8 = *ppWVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar1) {
			pWVar8 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MapDefinition>__);
			this.map = pWVar8;
			func_0x026009b8(ppWVar7,pWVar8);
		}
		pWVar8 = *ppWVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar1) {
			return;
		}
		pWVar8 = *ppWVar7;
		x_01 = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_01,pWVar8);
		if (bVar1) {
			return;
		}
		fVar9 = UnityEngine_Time.get_time();
		if (fVar9 < this.cooldownUntil) {
			return;
		}
		pSVar5 = Wardraft_Maps_MapBoundsGuard.ModeSuppressed;
		if ((pSVar5 != null) && (uVar2 = (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method), (uVar2 & 1) != 0))
		{
			return;
		}
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(player,null);
		if (bVar1) {
			return;
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_0283bf08;
			bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(__this_00);
			if (bVar1) {
				return;
			}
			if (__this_00._Spectating_k__BackingField != false) {
				return;
			}
		}
		if (((player != null) && (player.headCollider != null)) && (pUVar3 = UnityEngine_Component.get_transform(player.headCollider), pUVar3 != null)) {
			head = UnityEngine_Transform.get_position(pUVar3);
			if (*ppWVar7 != null) {
				bVar1 = Wardraft_Maps_PlayableArea.IsEscaped(&(*ppWVar7).area,head,method_01);
				if (!bVar1) {
					return;
				}
				method_02 = player;
				if (this.map != null) {
					pSVar4 = Wardraft_Maps_PlayableArea.Why(&this.map.area,head,method_02);
					this._LastReason_k__BackingField = pSVar4;
					method_00 = func_0x026009b8(&this._LastReason_k__BackingField,pSVar4);
					others = Wardraft_Maps_MapBoundsGuard.OtherPlayers(method_00);
					if (this.map != null) {
						variety = this.map.spawnVariety;
						if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						x = Wardraft_Combat_SpawnPoint.PickFarthest(others,variety);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(x,null);
						if (bVar1) {
							return;
						}
						if ((player != null) && (pUVar3 = UnityEngine_Component.get_transform(player), pUVar3 != null)) {
							UVar16 = UnityEngine_Transform.get_position(pUVar3);
							x_00 =  UnityEngine_Component.GetComponent<object>(player,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
							if (bVar1) {
								if (x_00 == null) goto LAB_0283c364;
								bVar1 = UnityEngine_Rigidbody.get_isKinematic(x_00);
								if (!bVar1) {
									UnityEngine_Rigidbody.set_velocity(x_00, UnityEngine_Vector3.zeroVector);
								}
							}
							if ((x != null) && (pUVar3 = UnityEngine_Component.get_transform(x), pUVar3 != null)) {
								fVar15 = head.y - UVar16.y;
								fVar9 = fVar15;
								if (2.2 < fVar15) {
									fVar9 = 2.2;
								}
								UVar16 = UnityEngine_Transform.get_position(pUVar3);
								pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar13 = (pUVar6.upVector).x;
								fVar14 = (pUVar6.upVector).y;
								fVar12 = (pUVar6.upVector).z;
								fVar9 = fVar9 + 0.05;
								if (fVar15 < 0.3) {
									fVar9 = 0.35000002;
								}
								pUVar3 = UnityEngine_Component.get_transform(x);
								if (pUVar3 != null) {
									uVar10 = 0;
									uVar11 = 0;
									UVar17 = UnityEngine_Transform.get_eulerAngles(pUVar3);
									if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UVar17.x,CONCAT44(uVar10,UVar17.y),CONCAT44(uVar11,UVar17.z));
									}
									headPosition.y = UVar16.y + fVar9 * fVar14;
									headPosition.x = UVar16.x + fVar9 * fVar13;
									headPosition.z = UVar16.z + fVar9 * fVar12;
									Wardraft_Player_LocomotionTeleport.TeleportHead(player,headPosition,UVar17.y);
									this._Rescues_k__BackingField = this._Rescues_k__BackingField + 1;
									fVar9 = UnityEngine_Time.get_time();
									this.cooldownUntil = fVar9 + 0.5;
									fStack_80 = head.x;
									fStack_7c = head.y;
									fStack_78 = head.z;
									arg0 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_80);
									arg1 = this._LastReason_k__BackingField;
									pSVar4 = UnityEngine_Object.get_name(x);
									pSVar4 = System_String.Format("[Map] Escape: head at {0} was {1}; teleported to {2}.",arg0,arg1, pSVar4);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.LogWarning(pSVar4);
									return;
								}
							}
						}
					}
				}
		LAB_0283c364:
				ThrowNullReferenceException();
			}
		}
		LAB_0283bf08:
		ThrowNullReferenceException();
	}

	private void Rescue(Player loco, Vector3 head)
	{
		int variety;
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *method_00;
		System_Collections_Generic_List_Vector3__o *others;
		Wardraft_Combat_SpawnPoint_o *x;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Object_o *x_00;
		Il2CppObject *arg0;
		GorillaLocomotion_Player_o *extraout_x1;
		GorillaLocomotion_Player_o *method_01;
		UnityEngine_Vector3_StaticFields *pUVar4;
		System_String_o *arg1;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o headPosition;
		float fStack_80;
		float fStack_7c;
		float fStack_78;

		method_01 = loco;
		if (this.map != null) {
			pSVar2 = Wardraft_Maps_PlayableArea.Why(&this.map.area,head,method_01);
			this._LastReason_k__BackingField = pSVar2;
			method_00 = func_0x026009b8(&this._LastReason_k__BackingField,pSVar2);
			others = Wardraft_Maps_MapBoundsGuard.OtherPlayers(method_00);
			if (this.map != null) {
				variety = this.map.spawnVariety;
				if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Combat_SpawnPoint.PickFarthest(others,variety);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) {
					return;
				}
				if ((loco != null) && (pUVar3 = UnityEngine_Component.get_transform(loco), pUVar3 != null)) {
					UVar12 = UnityEngine_Transform.get_position(pUVar3);
					x_00 =  UnityEngine_Component.GetComponent<object>(loco,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar1) {
						if (x_00 == null) goto LAB_0283c364;
						bVar1 = UnityEngine_Rigidbody.get_isKinematic(x_00);
						if (!bVar1) {
							UnityEngine_Rigidbody.set_velocity(x_00, UnityEngine_Vector3.zeroVector);
						}
					}
					if ((x != null) && (pUVar3 = UnityEngine_Component.get_transform(x), pUVar3 != null)) {
						fVar11 = head.y - UVar12.y;
						fVar5 = fVar11;
						if (2.2 < fVar11) {
							fVar5 = 2.2;
						}
						UVar12 = UnityEngine_Transform.get_position(pUVar3);
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar9 = (pUVar4.upVector).x;
						fVar10 = (pUVar4.upVector).y;
						fVar8 = (pUVar4.upVector).z;
						fVar5 = fVar5 + 0.05;
						if (fVar11 < 0.3) {
							fVar5 = 0.35000002;
						}
						pUVar3 = UnityEngine_Component.get_transform(x);
						if (pUVar3 != null) {
							uVar6 = 0;
							uVar7 = 0;
							UVar13 = UnityEngine_Transform.get_eulerAngles(pUVar3);
							if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UVar13.x,CONCAT44(uVar6,UVar13.y),CONCAT44(uVar7,UVar13.z));
							}
							headPosition.y = UVar12.y + fVar5 * fVar10;
							headPosition.x = UVar12.x + fVar5 * fVar9;
							headPosition.z = UVar12.z + fVar5 * fVar8;
							Wardraft_Player_LocomotionTeleport.TeleportHead(loco,headPosition,UVar13.y);
							this._Rescues_k__BackingField = this._Rescues_k__BackingField + 1;
							fVar5 = UnityEngine_Time.get_time();
							this.cooldownUntil = fVar5 + 0.5;
							fStack_80 = head.x;
							fStack_7c = head.y;
							fStack_78 = head.z;
							arg0 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_80);
							arg1 = this._LastReason_k__BackingField;
							pSVar2 = UnityEngine_Object.get_name(x);
							pSVar2 = System_String.Format("[Map] Escape: head at {0} was {1}; teleported to {2}.",arg0,arg1, pSVar2);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.LogWarning(pSVar2);
							return;
						}
					}
				}
			}
		}
		LAB_0283c364:
		ThrowNullReferenceException();
	}

	private static List<Vector3> OtherPlayers()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *this;
		bool bVar3;
		System_Collections_Generic_List_Vector3__o *__this_00;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Vector3_o item;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_70;

		SStack_70._dictionary = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._currentValue = 0x0;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (__this_01 != null) {
			__this_02 =  Wardraft_Combat_CombatNetwork.get_Players(__this_01);
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_88,__this_02,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
			SStack_70._index = SStack_88._index;
			SStack_70._version = SStack_88._version;
			SStack_70._dictionary = SStack_88._dictionary;
			SStack_70._currentValue = SStack_88._currentValue;
			while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), this = SStack_70._currentValue, bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(this,null);
				if (bVar3) {
					if ((*(bool *)((long)this + 0x54) == false) && (*(bool *)((long)this + 0x5c) == false))
					{
						pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(this);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar3) {
							pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(this);
							item = UnityEngine_Transform.get_position(pUVar4);
							pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
							pUVar5 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pUVar5.Length) {
								__this_00._size = uVar1 + 1;
								pUVar5[(int)uVar1].x = item.x;
								pUVar5[(int)uVar1].y = item.y;
								pUVar5[(int)uVar1].z = item.z;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
		}
		return __this_00;
	}

	public void .ctor()
	{
		this._LastReason_k__BackingField = "";
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

