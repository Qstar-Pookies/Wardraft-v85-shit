// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct WeaponSpawnCore.Respawn // TypeDefIndex: 551
{
	// Fields
	public int spawner; // 0x0
	public int spot; // 0x4
	public int gun; // 0x8
	public int rules; // 0xC
	public bool initial; // 0x10
	public bool sniper; // 0x11
	public int fromSpot; // 0x14
	public float nearestPlayer; // 0x18
}

// Namespace: Wardraft.Match
public sealed class WeaponSpawnCore // TypeDefIndex: 552
{
	// Fields
	public readonly WeaponSpawnPlanner planner; // 0x10
	private readonly List<Quaternion> spotRotations; // 0x18
	private object[] handles; // 0x20
	private bool[] initialDue; // 0x28
	public const int MaxPlacePerTick = 2;
	private readonly IWeaponSpawnWorld world; // 0x30
	private readonly Random rng; // 0x38
	private readonly NetWriter w; // 0x40
	private readonly List<Vector3> players; // 0x48
	private readonly List<int> dirty; // 0x50
	private readonly List<KeyValuePair<object, Vector3>> found; // 0x58
	private bool wasAuthority; // 0x60
	[CompilerGenerated]
	private int <RoundId>k__BackingField; // 0x64
	public float RespawnSeconds; // 0x68
	public float MinPlayerDistance; // 0x6C
	public float TakenDistance; // 0x70
	public Func<bool, int, int> PickGun; // 0x78
	[CompilerGenerated]
	private Action<WeaponSpawnCore.Respawn> Respawned; // 0x80
	[CompilerGenerated]
	private Action<int> GunTaken; // 0x88
	private readonly List<int> slice; // 0x90

	// Properties
	public bool HasDue { get; }
	public int RoundId { get; set; }

	// Methods

	public bool get_HasDue()
	{
		long lVar1;
		uint uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		VirtualInvokeData *pVVar6;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *__this_00;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar7;
		System_Boolean_array *pSVar8;
		ulong uVar9;
		uint uVar10;
		int *piVar11;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar12;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		pWVar12 = this.world;
		if (pWVar12 != null) {
			pWVar7 = pWVar12.klass;
			uVar3._0_1_ = (pWVar7._2).rank;
			uVar3._1_1_ = (pWVar7._2).minimumAlignment;
			uVar9 = (ulong)uVar3;
			if (uVar9 != 0) {
				piVar11 = &((pWVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
						pVVar6 = pWVar7.vtable + *piVar11;
						goto LAB_02816bf8;
					}
					uVar9 = uVar9 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar9 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,0);
		LAB_02816bf8:
			iVar5 = (*pVVar6.methodPtr)(pWVar12,pVVar6.method);
			if ((this.planner != null) && (__this_00 = this.planner.spawners, __this_00 != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,__this_00,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_GetEnumerator__);
				SStack_50._index = SStack_68._index;
				SStack_50._version = SStack_68._version;
				SStack_50._list = SStack_68._list;
				SStack_50._current = SStack_68._current;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_MoveNext__), bVar4) {
					if (((*(char *)((long)&SStack_50._current[1].klass + 1) == '\0') && (*(int *)&SStack_50._current[1].monitor != 0)) && (-1 < iVar5 - *(int *)&SStack_50._current[1].monitor)) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_Dispose__);
						return true;
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spawner>_Dispose__);
				pSVar8 = this.initialDue;
				if (pSVar8 != null) {
					uVar2 = (uint)pSVar8.Length;
					if ((int)uVar2 < 1) {
						return false;
					}
					uVar10 = 0;
					do {
						lVar1 = (long)(int)uVar10;
					} while ((pSVar8[lVar1] == false) && (uVar10 = uVar10 + 1, (int)uVar10 < (int)uVar2));
					return pSVar8[lVar1] != false;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_RoundId()
	{
		return this._RoundId_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RoundId(int value)
	{
		this._RoundId_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public void add_Respawned(Action<WeaponSpawnCore.Respawn> value)
	{
		System_Action_WeaponSpawnCore_Respawn__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_WeaponSpawnCore_Respawn__o *pSVar5;
		System_Action_WeaponSpawnCore_Respawn__o *a;

		a = this.Respawned;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<WeaponSpawnCore_Respawn>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<WeaponSpawnCore_Respawn>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Respawned,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Respawned(Action<WeaponSpawnCore.Respawn> value)
	{
		System_Action_WeaponSpawnCore_Respawn__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_WeaponSpawnCore_Respawn__o *pSVar5;
		System_Action_WeaponSpawnCore_Respawn__o *source;

		source = this.Respawned;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<WeaponSpawnCore_Respawn>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<WeaponSpawnCore_Respawn>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.Respawned,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_GunTaken(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.GunTaken;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.GunTaken,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_GunTaken(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.GunTaken;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.GunTaken,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public void .ctor(IWeaponSpawnWorld world, int seed)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_WeaponSpawnPlanner_o **ppWVar4;
		Wardraft_Match_IWeaponSpawnWorld_o *extraout_x1;
		undefined1 auVar5 [16];

		auVar5 = func_0x02600c80(Wardraft_Match_WeaponSpawnPlanner_TypeInfo,world);
		Wardraft_Match_WeaponSpawnPlanner.ctor(auVar5._0_8_,auVar5._8_8_);
		ppWVar4 = &this.planner;
		*ppWVar4 = auVar5._0_8_;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void Setup(List<WeaponSpawnPlanner.Spot> spots, List<Quaternion> rotations, List<string> buildings, int regular, int sniper)
	{
		System_Collections_Generic_List_Quaternion__o *__this_00;
		System_Object_array *pSVar1;
		System_Boolean_array *pSVar2;
		MethodInfo *method_00;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar3;

		method_00 = (ulong)(uint)sniper;
		if (this.planner != null) {
			Wardraft_Match_WeaponSpawnPlanner.Setup(this.planner,spots,buildings,regular,sniper,method_00);
			__this_00 = this.spotRotations;
			if (__this_00 != null) {
				__this_00._size = 0;
				__this_00._version = __this_00._version + 1;
				System_Collections_Generic_List<Quaternion>.AddRange(__this_00,rotations, Method_System_Collections_Generic_List<Quaternion>_AddRange__);
				if ((this.planner != null) && (pSVar3 = this.planner.spawners, pSVar3 != null)) {
					pSVar1 = func_0x02600adc(object___TypeInfo,pSVar3._size);
					this.handles = pSVar1;
					func_0x026009b8(&this.handles,pSVar1);
					if ((this.planner != null) && (pSVar3 = this.planner.spawners, pSVar3 != null)) {
						pSVar2 = func_0x02600adc(bool___TypeInfo,pSVar3._size);
						this.initialDue = pSVar2;
						func_0x026009b8(&this.initialDue,pSVar2);
						this._RoundId_k__BackingField = -0x80000000;
						this.wasAuthority = false;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public object HandleOf(int spawner)
	{
		uint uVar1;
		System_Object_array *pSVar2;

		if (-1 < spawner) {
			pSVar2 = this.handles;
			uVar1 = (uint)pSVar2.Length;
			if (spawner < (int)uVar1) {
				if ((uint)spawner < uVar1) {
					return pSVar2[(uint)spawner];
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return 0x0;
	}

	public void NotAuthority()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		System_Object_array *__this_00;
		System_IndexOutOfRangeException_o *__this_01;
		System_String_o **ppSVar4;
		System_String_o *message;
		undefined8 uVar5;
		MethodInfo *method_00;

		if (this.wasAuthority == false) {
			return;
		}
		__this_00 = this.handles;
		this.wasAuthority = false;
		if (__this_00 != null) {
			iVar1 = (int)__this_00.Length;
			if (__this_00 == null) {
				func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
				__this_01 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"array");
				FUN_04a9ebd0(__this_01,uVar5,0);
			}
			else {
				if (iVar1 < 0) {
					func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
					__this_01 = func_0x02600c80();
					ppSVar4 = &"length < 0";
				}
				else {
					iVar2 = func_0x025b41e4(__this_00,0);
					if (iVar2 < 1) {
						iVar3 = System_Array.get_Length(__this_00,method_00);
						if (-iVar2 <= iVar3 - iVar1) {
							iVar3 = func_0x0569a350((__this_00.obj).klass);
							memset((Il2CppObject **)((long)__this_00.m_Items + (long)iVar3 * (long)-iVar2),0, (long)(iVar3 * iVar1));
							return;
						}
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
						__this_01 = func_0x02600c80();
						ppSVar4 = &"index + length > size";
					}
					else {
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
						__this_01 = func_0x02600c80();
						ppSVar4 = &"index < lower bound";
					}
				}
				message = func_0x02600a20(ppSVar4);
				System_IndexOutOfRangeException.ctor(__this_01,message);
			}
			uVar5 = func_0x02600a20(&Method_System_Array_Clear__);
			FUN_02600b5c(__this_01,uVar5);
		}
		ThrowNullReferenceException();
	}

	public void AuthorityTick(int matchId)
	{
		bool bVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		uint uVar8;
		int iVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		bool bVar13;
		int iVar14;
		int iVar15;
		VirtualInvokeData *pVVar16;
		Il2CppObject *pIVar17;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *__this_00;
		MethodInfo *pMVar18;
		System_Byte_array *pSVar19;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar20;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar21;
		System_Collections_Generic_List_int__o *pSVar22;
		Wardraft_Match_WeaponSpawnPlanner_o *pWVar23;
		System_Object_array *pSVar24;
		System_Boolean_array *pSVar25;
		System_Int32_array *pSVar26;
		ulong uVar27;
		ulong uVar28;
		int *piVar29;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar30;
		System_Action_int__o *pSVar31;
		Il2CppObject *pIVar32;
		int iVar33;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_98;

		if ((this.planner == null) || (pSVar20 = this.planner.spawners, pSVar20 == null)) goto LAB_028180f0;
		if (pSVar20._size == 0) {
			return;
		}
		pWVar30 = this.world;
		if (pWVar30 == null) goto LAB_028180f0;
		pWVar21 = pWVar30.klass;
		uVar2._0_1_ = (pWVar21._2).rank;
		uVar2._1_1_ = (pWVar21._2).minimumAlignment;
		uVar27 = (ulong)uVar2;
		if (uVar27 != 0) {
			piVar29 = &((pWVar21._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
					pVVar16 = pWVar21.vtable + *piVar29;
					goto LAB_02817b68;
				}
				uVar27 = uVar27 - 1;
				piVar29 = piVar29 + 4;
			} while (uVar27 != 0);
		}
		method = 0x0;
		pVVar16 = (VirtualInvokeData *)func_0x025e35b8(pWVar30);
		LAB_02817b68:
		iVar14 = (*pVVar16.methodPtr)(pWVar30,pVVar16.method);
		bVar1 = this.wasAuthority;
		if (this._RoundId_k__BackingField == matchId) {
		LAB_02817b88:
			if (bVar1 == true) {
		LAB_02817d00:
				pSVar22 = this.dirty;
				if (pSVar22 != null) {
					pSVar22._size = 0;
					pSVar22._version = pSVar22._version + 1;
					pWVar23 = this.planner;
					if (pWVar23 != null) {
						uVar27 = 0;
						iVar33 = 0;
						while (pSVar20 = pWVar23.spawners, pSVar20 != null) {
							if ((long)pSVar20._size <= (long)uVar27) {
								if (this.dirty != null) {
									if (this.dirty._size == 0) {
										return;
									}
									pWVar30 = this.world;
									if (pWVar30 != null) {
										pWVar21 = pWVar30.klass;
										uVar5._0_1_ = (pWVar21._2).rank;
										uVar5._1_1_ = (pWVar21._2).minimumAlignment;
										uVar27 = (ulong)uVar5;
										if (uVar27 == 0) goto LAB_02818008;
										piVar29 = &((pWVar21._1).interfaceOffsets).offset;
										goto LAB_02817ff0;
									}
								}
								break;
							}
							iVar9 = (int)uVar27;
							pIVar17 = System_Collections_Generic_List<object>.get_Item(pSVar20,iVar9,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
							if (pIVar17 == null) break;
							if (*(char *)((long)&pIVar17[1].klass + 1) == '\0') {
								if ((iVar33 < 2) && (-1 < iVar14 - *(int *)&pIVar17[1].monitor)) {
									pSVar25 = this.initialDue;
									if (pSVar25 == null) break;
									if ((uint)pSVar25.Length <= uVar27) goto LAB_02818168;
									in_x3 = (ulong)pSVar25[uVar27];
									Wardraft_Match_WeaponSpawnCore.Place(this,iVar9,iVar14,pSVar25[uVar27],in_x4);
									pSVar25 = this.initialDue;
									if (pSVar25 == null) break;
									if ((uint)pSVar25.Length <= uVar27) goto LAB_02818168;
									pSVar25[uVar27] = false;
									pMVar18 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar22 = this.dirty;
									if (pSVar22 == null) break;
									pSVar26 = pSVar22._items;
									pSVar22._version = pSVar22._version + 1;
									if (pSVar26 == null) break;
									uVar8 = pSVar22._size;
									iVar33 = iVar33 + 1;
									if (uVar8 < (uint)pSVar26.Length) {
										pSVar22._size = uVar8 + 1;
										pSVar26[(int)uVar8] = iVar9;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(pSVar22,iVar9, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
							else {
								pSVar24 = this.handles;
								if (pSVar24 == null) break;
								if ((uint)pSVar24.Length <= uVar27) {
		LAB_02818168:
									ThrowIndexOutOfRangeException();
								}
								pIVar32 = pSVar24[uVar27];
								if (pIVar32 == null) {
									*(undefined1 *)((long)&pIVar17[1].klass + 1) = 0;
								}
								else {
									if ((this.planner == null) || (__this_00 = this.planner.spots, __this_00 == null)) break;
									pWVar30 = this.world;
									System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_98,__this_00,*(int *)((long)&pIVar17[1].klass + 4),  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
									fVar12 = WStack_98.position.z;
									fVar11 = WStack_98.position.y;
									fVar10 = WStack_98.position.x;
									if (pWVar30 == null) break;
									pWVar21 = pWVar30.klass;
									uVar4._0_1_ = (pWVar21._2).rank;
									uVar4._1_1_ = (pWVar21._2).minimumAlignment;
									uVar28 = (ulong)uVar4;
									if (uVar28 != 0) {
										piVar29 = &((pWVar21._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
												pVVar16 = pWVar21.vtable + (*piVar29 + 3);
												goto LAB_02817ebc;
											}
											uVar28 = uVar28 - 1;
											piVar29 = piVar29 + 4;
										} while (uVar28 != 0);
									}
									pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar30,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,3);
		LAB_02817ebc:
									uVar28 = (*pVVar16.methodPtr)(fVar10,fVar11,fVar12,pWVar30,pIVar32,pVVar16.method);
									if ((uVar28 & 1) == 0) goto LAB_02817fb0;
									pSVar24 = this.handles;
									*(undefined1 *)((long)&pIVar17[1].klass + 1) = 0;
									if (pSVar24 == null) break;
								}
								if ((uint)pSVar24.Length <= uVar27) goto LAB_02818168;
								pSVar24[uVar27] = 0x0;
								pMVar18 = func_0x026009b8(pSVar24.m_Items + uVar27,0);
								iVar15 = Wardraft_Match_WeaponSpawnCore.Ms(this.RespawnSeconds,pMVar18);
								*(int *)&pIVar17[1].monitor = iVar15 + iVar14;
								pMVar18 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar22 = this.dirty;
								if (pSVar22 == null) break;
								pSVar26 = pSVar22._items;
								pSVar22._version = pSVar22._version + 1;
								if (pSVar26 == null) break;
								uVar8 = pSVar22._size;
								if (uVar8 < (uint)pSVar26.Length) {
									pSVar22._size = uVar8 + 1;
									pSVar26[(int)uVar8] = iVar9;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(pSVar22,iVar9, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
								}
								pSVar31 = this.GunTaken;
								if (pSVar31 != null) {
									if (pSVar31 == null) break;
									(*(code *)pSVar31.invoke_impl) (pSVar31.method_code,uVar27 & 0xffffffff,pSVar31.method);
								}
							}
		LAB_02817fb0:
							pWVar23 = this.planner;
							uVar27 = uVar27 + 1;
							if (pWVar23 == null) break;
						}
					}
				}
			}
			else {
				this.wasAuthority = true;
				Wardraft_Match_WeaponSpawnCore.Adopt(this,iVar14,method);
				pWVar30 = this.world;
				if (pWVar30 != null) {
					pWVar21 = pWVar30.klass;
					uVar3._0_1_ = (pWVar21._2).rank;
					uVar3._1_1_ = (pWVar21._2).minimumAlignment;
					uVar27 = (ulong)uVar3;
					if (uVar27 != 0) {
						piVar29 = &((pWVar21._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
								pVVar16 = pWVar21.vtable + (*piVar29 + 5);
								goto LAB_0281812c;
							}
							uVar27 = uVar27 - 1;
							piVar29 = piVar29 + 4;
						} while (uVar27 != 0);
					}
					pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar30,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,5);
		LAB_0281812c:
					(*pVVar16.methodPtr)(pWVar30,pVVar16.method);
					if ((this.planner != null) && (pSVar20 = this.planner.spawners, pSVar20 != null)) {
						iVar14 = pSVar20._size;
						if (0 < iVar14) {
							iVar33 = 0;
							do {
								if (this.w == null) goto LAB_028186e0;
								Wardraft_Network_Items_NetWriter.Clear(this.w);
								if (this.planner == null) goto LAB_028186e0;
								iVar9 = iVar14 - iVar33;
								if (0x13 < iVar9) {
									iVar9 = 0x14;
								}
								Wardraft_Match_WeaponSpawnPlanner.Write(this.planner,this.w,this._RoundId_k__BackingField,iVar33,iVar9, in_x5);
								if (this.w == null) goto LAB_028186e0;
								pWVar30 = this.world;
								pSVar19 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
								if (pWVar30 == null) goto LAB_028186e0;
								pWVar21 = pWVar30.klass;
								uVar7._0_1_ = (pWVar21._2).rank;
								uVar7._1_1_ = (pWVar21._2).minimumAlignment;
								uVar27 = (ulong)uVar7;
								if (uVar27 != 0) {
									piVar29 = &((pWVar21._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
											pVVar16 = pWVar21.vtable + (*piVar29 + 6);
											goto LAB_028186a8;
										}
										uVar27 = uVar27 - 1;
										piVar29 = piVar29 + 4;
									} while (uVar27 != 0);
								}
								pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar30,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,6);
		LAB_028186a8:
								(*pVVar16.methodPtr)(pWVar30,pSVar19,0,pVVar16.method);
								iVar33 = iVar33 + 0x14;
							} while (iVar33 < iVar14);
						}
						return;
					}
		LAB_028186e0:
					ThrowNullReferenceException();
				}
			}
		}
		else {
			if (bVar1 == false) {
				bVar13 = Wardraft_Match_WeaponSpawnCore.AnyLooseTaggedOnSpots(this,method_00);
				if (this.planner == null) goto LAB_028180f0;
				Wardraft_Match_WeaponSpawnPlanner.ResetSpawners(this.planner,method_01);
				this._RoundId_k__BackingField = matchId;
				if (bVar13) {
					pSVar25 = this.initialDue;
					if (pSVar25 == null) goto LAB_028180f0;
					uVar8 = (uint)pSVar25.Length;
					if (0 < (long)((ulong)uVar8 << 0x20)) {
						uVar27 = 0;
						do {
							if (uVar8 <= uVar27) goto LAB_02818168;
							pSVar25[uVar27] = false;
							uVar27 = uVar27 + 1;
						} while ((long)uVar27 < (long)(int)uVar8);
					}
					goto LAB_02817b88;
				}
			}
			else {
				if (this.planner == null) goto LAB_028180f0;
				Wardraft_Match_WeaponSpawnPlanner.ResetSpawners(this.planner,method_00);
				this._RoundId_k__BackingField = matchId;
			}
			pSVar24 = this.handles;
			this.wasAuthority = true;
			if (pSVar24 != null) {
				uVar8 = (uint)pSVar24.Length;
				pMVar18 = (ulong)uVar8;
				in_x3 = 0x0;
				System_Array.Clear(pSVar24,0,uVar8);
				pWVar23 = this.planner;
				if (pWVar23 != null) {
					uVar27 = 0;
					do {
						pSVar20 = pWVar23.spawners;
						if (pSVar20 == null) break;
						if ((long)pSVar20._size <= (long)uVar27) {
							Wardraft_Match_WeaponSpawnCore.SendAll(this,0,pMVar18);
							goto LAB_02817d00;
						}
						pMVar18 = Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__;
						pIVar17 = System_Collections_Generic_List<object>.get_Item(pSVar20,(int)uVar27,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
						if (pIVar17 == null) break;
						*(int *)&pIVar17[1].monitor = iVar14;
						pSVar25 = this.initialDue;
						if (pSVar25 == null) break;
						if ((uint)pSVar25.Length <= uVar27) goto LAB_02818168;
						pSVar25[uVar27] = true;
						pWVar23 = this.planner;
						uVar27 = uVar27 + 1;
					} while (pWVar23 != null);
				}
			}
		}
		LAB_028180f0:
		ThrowNullReferenceException();
		while( true ) {
			uVar27 = uVar27 - 1;
			piVar29 = piVar29 + 4;
			if (uVar27 == 0) break;
		LAB_02817ff0:
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
				pVVar16 = pWVar21.vtable + (*piVar29 + 5);
				goto LAB_02818028;
			}
		}
		LAB_02818008:
		pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar30,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,5);
		LAB_02818028:
		(*pVVar16.methodPtr)(pWVar30,pVVar16.method);
		pSVar22 = this.dirty;
		if (pSVar22 != null) {
			iVar14 = 0;
			do {
				iVar33 = pSVar22._size - iVar14;
				if (iVar33 == 0 || pSVar22._size < iVar14) {
					return;
				}
				if (0x13 < iVar33) {
					iVar33 = 0x14;
				}
				Wardraft_Match_WeaponSpawnCore.SliceWrite(this,iVar14,iVar33,in_x3);
				if (this.w == null) break;
				pWVar30 = this.world;
				pSVar19 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
				if (pWVar30 == null) break;
				pWVar21 = pWVar30.klass;
				uVar6._0_1_ = (pWVar21._2).rank;
				uVar6._1_1_ = (pWVar21._2).minimumAlignment;
				uVar27 = (ulong)uVar6;
				if (uVar27 != 0) {
					piVar29 = &((pWVar21._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
							pVVar16 = pWVar21.vtable + (*piVar29 + 6);
							goto LAB_028180d0;
						}
						uVar27 = uVar27 - 1;
						piVar29 = piVar29 + 4;
					} while (uVar27 != 0);
				}
				pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar30,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,6);
		LAB_028180d0:
				in_x3 = pVVar16.method;
				(*pVVar16.methodPtr)(pWVar30,pSVar19,0);
				pSVar22 = this.dirty;
				iVar14 = iVar14 + 0x14;
			} while (pSVar22 != null);
		}
		goto LAB_028180f0;
	}

	private void SliceWrite(int k, int n)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_int__o *pSVar5;
		Wardraft_Match_WeaponSpawnPlanner_o *__this_00;
		Wardraft_Network_Items_NetWriter_o *__this_01;
		System_Int32_array *pSVar6;
		System_Collections_Generic_List_int__o *pSVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		undefined1 auStack_60 [16];
		undefined8 uStack_50;

		pSVar7 = this.slice;
		if (pSVar7 != null) {
			pSVar7._size = 0;
			pSVar7._version = pSVar7._version + 1;
			if (k < n + k) {
				pSVar5 = this.dirty;
				while ((pSVar5 != 0x0 && (iVar4 = System_Collections_Generic_List<int>.get_Item(pSVar5,k, Method_System_Collections_Generic_List<int>_get_Item__), pMVar2 = Method_System_Collections_Generic_List<int>_Add__, pSVar7 != null))) {
					pSVar6 = pSVar7._items;
					pSVar7._version = pSVar7._version + 1;
					if (pSVar6 == null) break;
					uVar1 = pSVar7._size;
					if (uVar1 < (uint)pSVar6.Length) {
						pSVar7._size = uVar1 + 1;
						pSVar6[(int)uVar1] = iVar4;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar7,iVar4, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					n = n + -1;
					if (n == 0) goto LAB_028191e8;
					pSVar5 = this.dirty;
					k = k + 1;
					pSVar7 = this.slice;
				}
			}
			else {
		LAB_028191e8:
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.w);
					__this_00 = this.planner;
					if (__this_00 != null) {
						pSVar5 = this.slice;
						iVar4 = this._RoundId_k__BackingField;
						__this_01 = this.w;
						pSVar7 = pSVar5;
						auStack_60._0_8_ = 0x0;
						auStack_60._8_4_ = 0;
						auStack_60._12_4_ = 0;
						uStack_50._0_4_ = 0;
						uStack_50._4_4_ = 0;
						if ((__this_01 != null) && (Wardraft_Network_Items_NetWriter.Int(__this_01,iVar4), pSVar5 != null)) {
							Wardraft_Network_Items_NetWriter.Byte(__this_01,(byte)pSVar5._size);
							System_Collections_Generic_List<int>.GetEnumerator(&SStack_78,pSVar5,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
							auStack_60._8_4_ = SStack_78._index;
							auStack_60._12_4_ = SStack_78._version;
							auStack_60._0_8_ = SStack_78._list;
							uStack_50 = SStack_78._current;
							while (bVar3 = System_Collections_Generic_List_Enumerator<int>.MoveNext( auStack_60,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar3) {
								Wardraft_Match_WeaponSpawnPlanner.WriteOne(__this_00,__this_01,(int)uStack_50,pSVar7);
							}
							System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_60,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
							return;
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static int Ms(float s)
	{
		int iVar1;
		double dVar2;
		double dVar3;
		double dStack_28;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)(s * 1000.0);
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_28);
		if (0.0 <= s * 1000.0) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar3 + 0.5);
				goto LAB_02818bc4;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_02818bc4;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_02818bc4:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		return iVar1;
	}

	private void Place(int i, int now, bool initial)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		bool bVar9;
		float index;
		float fVar10;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *__this_00;
		Il2CppObject *pIVar11;
		VirtualInvokeData *pVVar12;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *pSVar13;
		Il2CppObject *pIVar14;
		long lVar15;
		undefined8 uVar16;
		MethodInfo *in_x5;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar17;
		System_Func_bool__int__int__o *pSVar18;
		System_Action_WeaponSpawnCore_Respawn__o *pSVar19;
		ulong uVar20;
		int *piVar21;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar22;
		System_Collections_Generic_List_Vector3__o *pSVar23;
		System_Object_array *pSVar24;
		float fVar25;
		undefined8 in_d1;
		undefined4 uVar26;
		undefined8 in_d2;
		undefined4 uVar27;
		undefined8 in_d3;
		undefined4 uVar28;
		float fVar29;
		UnityEngine_Quaternion_o UVar30;
		undefined1 auStack_e0 [8];
		float fStack_d8;
		int iStack_d4;
		bool bStack_d0;
		undefined1 uStack_cf;
		undefined2 uStack_ce;
		float fStack_cc;
		float fStack_c8;
		undefined1 auStack_c0 [16];
		undefined4 uStack_b0;
		float fStack_ac;
		float fStack_a8;
		undefined4 uStack_a4;
		int iStack_94;

		uVar28 = (undefined4)((ulong)in_d3 >> 0x20);
		uVar27 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar26 = (undefined4)((ulong)in_d1 >> 0x20);
		iStack_94 = 0;
		auStack_c0._8_4_ = 0;
		auStack_c0._12_4_ = 0;
		auStack_c0._0_8_ = 0x0;
		fStack_a8 = 0.0;
		uStack_a4 = 0;
		uStack_b0 = 0.0;
		fStack_ac = 0.0;
		if ((((this.planner != null) && (__this_00 = this.planner.spawners, __this_00 != null)) && (pIVar11 = System_Collections_Generic_List<object>.get_Item(__this_00,i,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__), pIVar11 != null)) && (pWVar22 = this.world, pWVar22 != null)) {
			pWVar17 = pWVar22.klass;
			uVar1 = *(undefined4 *)((long)&pIVar11[1].klass + 4);
			pSVar23 = this.players;
			uVar2._0_1_ = (pWVar17._2).rank;
			uVar2._1_1_ = (pWVar17._2).minimumAlignment;
			uVar20 = (ulong)uVar2;
			if (uVar20 != 0) {
				piVar21 = &((pWVar17._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
						pVVar12 = pWVar17.vtable + (*piVar21 + 1);
						goto LAB_02818d3c;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar22,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,1);
		LAB_02818d3c:
			(*pVVar12.methodPtr)(pWVar22,pSVar23,pVVar12.method);
			if (this.planner != null) {
				index = (float)Wardraft_Match_WeaponSpawnPlanner.Choose(this.planner,i,this.players,this.MinPlayerDistance, this.rng,&iStack_94,in_x5);
				if ((int)index < 0) {
		LAB_02818fa8:
					*(int *)&pIVar11[1].monitor = now + 1000;
					return;
				}
				pSVar18 = this.PickGun;
				if (pSVar18 == null) {
					fVar10 = -NAN;
				}
				else {
					fVar10 = (float)(*(code *)pSVar18.invoke_impl) (pSVar18.method_code,*(undefined1 *)&pIVar11[1].klass, *(undefined4 *)((long)&pIVar11[1].monitor + 4),pSVar18.method);
				}
				if ((this.planner != null) && (pSVar13 = this.planner.spots, pSVar13 != null)) {
					pWVar22 = this.world;
					System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(auStack_e0,pSVar13,(int)index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
					fVar29 = fStack_d8;
					uVar5 = auStack_e0._4_4_;
					uVar4 = auStack_e0._0_4_;
					if (this.spotRotations != null) {
						UVar30 = System_Collections_Generic_List<Quaternion>.get_Item(this.spotRotations,(int)index,  Method_System_Collections_Generic_List<Quaternion>_get_Item__);
						if (pWVar22 != null) {
							pWVar17 = pWVar22.klass;
							uVar3._0_1_ = (pWVar17._2).rank;
							uVar3._1_1_ = (pWVar17._2).minimumAlignment;
							uVar20 = (ulong)uVar3;
							if (uVar20 != 0) {
								piVar21 = &((pWVar17._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
										pVVar12 = pWVar17.vtable + (*piVar21 + 2);
										goto LAB_02818e54;
									}
									uVar20 = uVar20 - 1;
									piVar21 = piVar21 + 4;
								} while (uVar20 != 0);
							}
							pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar22,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,2);
		LAB_02818e54:
							pIVar14 =  (*pVVar12.methodPtr) (uVar4,uVar5,fVar29,UVar30.x,CONCAT44(uVar26,UVar30.y), CONCAT44(uVar27,UVar30.z),CONCAT44(uVar28,UVar30.w),pWVar22,i, fVar10,pVVar12.method);
							if (pIVar14 == null) goto LAB_02818fa8;
							pSVar24 = this.handles;
							if (pSVar24 != null) {
								lVar15 = func_0x02600b70(pIVar14,(((pSVar24.obj).klass)._1).element_class);
								if (lVar15 == 0) {
									uVar16 = func_0x02600cac();
									FUN_02600b5c(uVar16,0);
								}
								pSVar24[i] = pIVar14;
								func_0x026009b8(pSVar24.m_Items + i,pIVar14);
								*(undefined4 *)&pIVar11[1].monitor = 0;
								*(float *)((long)&pIVar11[1].monitor + 4) = fVar10;
								*(undefined1 *)((long)&pIVar11[1].klass + 1) = 1;
								*(float *)((long)&pIVar11[1].klass + 4) = index;
								if (this.players != null) {
									System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_e0, this.players,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
									uStack_b0 = (float)CONCAT22(uStack_ce,CONCAT11(uStack_cf,bStack_d0));
									fStack_a8 = fStack_c8;
									fStack_ac = fStack_cc;
									fVar29 = INFINITY;
									while( true ) {
										bVar9 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__);
										fVar8 = fStack_a8;
										fVar7 = fStack_ac;
										fVar25 = uStack_b0;
										if (!bVar9) {
											System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
											pSVar19 = this.Respawned;
											if (pSVar19 == null) {
												return;
											}
											uStack_cf = *(undefined1 *)&pIVar11[1].klass;
											uStack_ce = 0;
											iStack_d4 = iStack_94;
											auStack_e0._0_4_ = i;
											auStack_e0._4_4_ = index;
											fStack_d8 = fVar10;
											bStack_d0 = initial;
											fStack_cc = (float)uVar1;
											fStack_c8 = fVar29;
											(*(code *)pSVar19.invoke_impl)(pSVar19.method_code,auStack_e0,pSVar19.method);
											return;
										}
										pSVar13 = this.planner.spots;
										if (pSVar13 == null) break;
										System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(auStack_e0,pSVar13, (int)index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
										fVar6 = fStack_d8;
										uVar27 = auStack_e0._4_4_;
										uVar26 = auStack_e0._0_4_;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar25 = SQRT((fVar8 - fVar6) * (fVar8 - fVar6) + (fVar25 - (float)uVar26) * (fVar25 - (float)uVar26) + (fVar7 - (float)uVar27) * (fVar7 - (float)uVar27));
										if (fVar25 <= fVar29) {
											fVar29 = fVar25;
										}
									}
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private bool AnyLooseTaggedOnSpots()
	{
		int iVar1;
		ushort uVar2;
		UnityEngine_Vector3_o p;
		bool bVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *__this_00;
		Il2CppObject *pIVar6;
		MethodInfo *method_00;
		Wardraft_Match_WeaponSpawnPlanner_o *pWVar7;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		int index;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar11;
		System_Collections_Generic_List_KeyValuePair_object__Vector3___o *pSVar12;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		undefined8 uStack_88;
		float fStack_80;
		undefined4 uStack_7c;

		fStack_80 = 0.0;
		uStack_7c = 0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._list = 0x0;
		uStack_88 = 0;
		SStack_a0._current = 0x0;
		pWVar7 = this.planner;
		if (pWVar7 != null) {
			index = 0;
			do {
				if (pWVar7.spawners == null) break;
				iVar1 = pWVar7.spawners._size;
				if (iVar1 <= index) {
		LAB_028183d0:
					return index < iVar1;
				}
				pWVar11 = this.world;
				if (pWVar11 == null) break;
				pWVar8 = pWVar11.klass;
				pSVar12 = this.found;
				uVar2._0_1_ = (pWVar8._2).rank;
				uVar2._1_1_ = (pWVar8._2).minimumAlignment;
				uVar9 = (ulong)uVar2;
				if (uVar9 != 0) {
					piVar10 = &((pWVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
							pVVar5 = pWVar8.vtable + (*piVar10 + 4);
							goto LAB_028182b8;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,4);
		LAB_028182b8:
				method_00 = pVVar5.method;
				(*pVVar5.methodPtr)(pWVar11,index,pSVar12);
				if (this.found == null) break;
				System_Collections_Generic_List<KeyValuePair<object,_Vector3>>.GetEnumerator(&SStack_c8,this.found,  Method_System_Collections_Generic_List<KeyValuePair<object,_Vector3>>_GetEnumerator__);
				SStack_a0._index = SStack_c8._index;
				SStack_a0._version = SStack_c8._version;
				SStack_a0._list = SStack_c8._list;
				uStack_88 = uStack_b0;
				SStack_a0._current = SStack_c8._current;
				fStack_80 = (float)uStack_a8;
				uStack_7c = (undefined4)((ulong)uStack_a8 >> 0x20);
				while (bVar3 = System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>_MoveNext__), bVar3) {
					__this_00 = this.planner.spawners;
					p.z = fStack_80;
					p.x = (float)(undefined4)uStack_88;
					p.y = (float)uStack_88._4_4_;
					pIVar6 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
					iVar4 = Wardraft_Match_WeaponSpawnCore.NearestFreeSpot(this,p,*(bool *)&pIVar6[1].klass,-1,method_00);
					if (-1 < iVar4) {
						System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>_Dispose__);
						goto LAB_028183d0;
					}
				}
				System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>_Dispose__);
				pWVar7 = this.planner;
				index = index + 1;
			} while (pWVar7 != null);
		}
		ThrowNullReferenceException();
	}

	private int NearestFreeSpot(Vector3 p, bool sniper, int self)
	{
		float fVar1;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *__this_00;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar2;
		Il2CppObject *pIVar3;
		Wardraft_Match_WeaponSpawnPlanner_o *pWVar4;
		int index;
		int iVar5;
		int iVar6;
		int index_00;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_88;

		pWVar4 = this.planner;
		if (pWVar4 != null) {
			index = 0;
			fVar10 = this.TakenDistance * this.TakenDistance;
			iVar5 = -1;
			do {
				__this_00 = pWVar4.spots;
				if (__this_00 == null) break;
				if (__this_00._size <= index) {
					return iVar5;
				}
				System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_88,__this_00,index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
				fVar1 = fVar10;
				iVar6 = iVar5;
				if ((((WStack_88.sniper & 1U) == 0) != sniper) && (fVar7 = WStack_88.position.x - p.x, fVar8 = WStack_88.position.y - p.y, fVar9 = WStack_88.position.z - p.z, fVar7 = fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9, fVar7 <= fVar10)) {
					pWVar4 = this.planner;
					if (pWVar4 == null) break;
					index_00 = 0;
					while( true ) {
						pSVar2 = pWVar4.spawners;
						if (pSVar2 == null) goto LAB_028199e0;
						fVar1 = fVar7;
						iVar6 = index;
						if (pSVar2._size <= index_00) break;
						if (self != index_00) {
							pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar2,index_00,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
							if (pIVar3 == null) goto LAB_028199e0;
							if (*(char *)((long)&pIVar3[1].klass + 1) != '\0') {
								if (((this.planner == null) || (pSVar2 = this.planner.spawners, pSVar2 == null)) || (pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar2, index_00, Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__), pIVar3 == null)) goto LAB_028199e0;
								fVar1 = fVar10;
								iVar6 = iVar5;
								if (*(int *)((long)&pIVar3[1].klass + 4) == index) break;
							}
						}
						pWVar4 = this.planner;
						index_00 = index_00 + 1;
						if (pWVar4 == null) goto LAB_028199e0;
					}
				}
				fVar10 = fVar1;
				pWVar4 = this.planner;
				index = index + 1;
				iVar5 = iVar6;
			} while (pWVar4 != null);
		}
		LAB_028199e0:
		ThrowNullReferenceException();
	}

	private void Adopt(int now)
	{
		char cVar1;
		ushort uVar2;
		UnityEngine_Vector3_o p;
		bool bVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		System_Object_array *pSVar7;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar8;
		Il2CppObject *pIVar9;
		VirtualInvokeData *pVVar10;
		MethodInfo *method_00;
		long lVar11;
		Il2CppObject *pIVar12;
		Il2CppObject *pIVar13;
		System_String_o *message;
		undefined8 uVar14;
		MethodInfo *method_01;
		Wardraft_Match_WeaponSpawnPlanner_o *pWVar15;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar16;
		ulong uVar17;
		int *piVar18;
		ulong uVar19;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar20;
		Il2CppObject *pIVar21;
		System_Collections_Generic_List_KeyValuePair_object__Vector3___o *pSVar22;
		int iVar23;
		int iStack_c0;
		int iStack_bc;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		undefined8 uStack_78;
		float fStack_70;
		undefined4 uStack_6c;

		fStack_70 = 0.0;
		uStack_6c = 0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._list = 0x0;
		uStack_78 = 0;
		SStack_90._current = 0x0;
		pSVar7 = this.handles;
		if (pSVar7 != null) {
			System_Array.Clear(pSVar7,0,(int)pSVar7.Length);
			pWVar15 = this.planner;
			if (pWVar15 != null) {
				uVar19 = 0;
				iVar23 = 0;
				while (pSVar8 = pWVar15.spawners, pSVar8 != null) {
					if ((long)pSVar8._size <= (long)uVar19) {
						SStack_b8._list._0_4_ = this._RoundId_k__BackingField;
						pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_b8);
						iStack_bc = iVar23;
						pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_bc);
						if ((this.planner != null) && (pSVar8 = this.planner.spawners, pSVar8 != null)) {
							iStack_c0 = pSVar8._size;
							pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_c0);
							message = System_String.Format("[Match] Weapon spawns: authority here now (round {0}): {1}/{2} guns adopted on their spots, the rest keep their timers.",pIVar9,pIVar12,pIVar13);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(message);
							return;
						}
						break;
					}
					pIVar9 = System_Collections_Generic_List<object>.get_Item(pSVar8,(int)uVar19,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
					if (pIVar9 == null) break;
					cVar1 = *(char *)((long)&pIVar9[1].klass + 1);
					*(undefined1 *)((long)&pIVar9[1].klass + 1) = 0;
					pWVar20 = this.world;
					if (pWVar20 == null) break;
					pWVar16 = pWVar20.klass;
					pSVar22 = this.found;
					uVar2._0_1_ = (pWVar16._2).rank;
					uVar2._1_1_ = (pWVar16._2).minimumAlignment;
					uVar17 = (ulong)uVar2;
					if (uVar17 != 0) {
						piVar18 = &((pWVar16._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
								pVVar10 = pWVar16.vtable + (*piVar18 + 4);
								goto LAB_0281888c;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,4);
		LAB_0281888c:
					method_01 = pVVar10.method;
					(*pVVar10.methodPtr)(pWVar20,uVar19 & 0xffffffff,pSVar22);
					if (this.found == null) break;
					System_Collections_Generic_List<KeyValuePair<object,_Vector3>>.GetEnumerator(&SStack_b8,this.found,  Method_System_Collections_Generic_List<KeyValuePair<object,_Vector3>>_GetEnumerator__);
					SStack_90._list =  CONCAT44(SStack_b8._list._4_4_,(int)SStack_b8._list);
					SStack_90._index = SStack_b8._index;
					SStack_90._version = SStack_b8._version;
					uStack_78 = uStack_a0;
					SStack_90._current = SStack_b8._current;
					fStack_70 = (float)uStack_98;
					uStack_6c = (undefined4)((ulong)uStack_98 >> 0x20);
					pIVar12 = 0x0;
					iVar6 = -1;
					while (iVar4 = iVar6, pIVar21 = pIVar12, bVar3 = System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>_MoveNext__), pIVar13 = SStack_90._current, bVar3) {
						p.z = fStack_70;
						p.x = (float)(undefined4)uStack_78;
						p.y = (float)uStack_78._4_4_;
						iVar5 = Wardraft_Match_WeaponSpawnCore.NearestFreeSpot(this,p,*(bool *)&pIVar9[1].klass,(int)uVar19,method_01);
						pIVar12 = pIVar21;
						iVar6 = iVar4;
						if (((-1 < iVar5) && (pIVar12 = pIVar13, iVar6 = iVar5, -1 < iVar4)) && (pIVar12 = pIVar21, iVar6 = iVar4, iVar5 == *(int *)((long)&pIVar9[1].klass + 4))) {
							pIVar12 = pIVar13;
							iVar6 = iVar5;
						}
					}
					System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<KeyValuePair<object,_Vector3>>_Dispose__);
					if (pIVar21 == null) {
						if ((cVar1 != '\0') || (*(int *)&pIVar9[1].monitor == 0)) {
							iVar6 = Wardraft_Match_WeaponSpawnCore.Ms(this.RespawnSeconds,method_00);
							*(int *)&pIVar9[1].monitor = iVar6 + now;
						}
					}
					else {
						*(undefined1 *)((long)&pIVar9[1].klass + 1) = 1;
						*(int *)((long)&pIVar9[1].klass + 4) = iVar4;
						*(undefined4 *)&pIVar9[1].monitor = 0;
						pSVar7 = this.handles;
						if (pSVar7 == null) break;
						lVar11 = func_0x02600b70(pIVar21,(((pSVar7.obj).klass)._1).element_class);
						if (lVar11 == 0) {
							uVar14 = func_0x02600cac();
							FUN_02600b5c(uVar14,0);
						}
						pSVar7[uVar19] = pIVar21;
						func_0x026009b8(pSVar7.m_Items + uVar19,pIVar21);
						iVar23 = iVar23 + 1;
					}
					pWVar15 = this.planner;
					uVar19 = uVar19 + 1;
					if (pWVar15 == null) break;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SendAll(int target)
	{
		int iVar1;
		ushort uVar2;
		int count;
		System_Byte_array *pSVar3;
		VirtualInvokeData *pVVar4;
		MethodInfo *in_x5;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar5;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		int first;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar9;

		if ((this.planner != null) && (pSVar5 = this.planner.spawners, pSVar5 != null)) {
			iVar1 = pSVar5._size;
			if (0 < iVar1) {
				first = 0;
				do {
					if (this.w == null) goto LAB_028186e0;
					Wardraft_Network_Items_NetWriter.Clear(this.w);
					if (this.planner == null) goto LAB_028186e0;
					count = iVar1 - first;
					if (0x13 < count) {
						count = 0x14;
					}
					Wardraft_Match_WeaponSpawnPlanner.Write(this.planner,this.w,this._RoundId_k__BackingField,first,count,in_x5);
					if (this.w == null) goto LAB_028186e0;
					pWVar9 = this.world;
					pSVar3 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
					if (pWVar9 == null) goto LAB_028186e0;
					pWVar6 = pWVar9.klass;
					uVar2._0_1_ = (pWVar6._2).rank;
					uVar2._1_1_ = (pWVar6._2).minimumAlignment;
					uVar7 = (ulong)uVar2;
					if (uVar7 != 0) {
						piVar8 = &((pWVar6._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
								pVVar4 = pWVar6.vtable + (*piVar8 + 6);
								goto LAB_028186a8;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,6);
		LAB_028186a8:
					(*pVVar4.methodPtr)(pWVar9,pSVar3,target,pVVar4.method);
					first = first + 0x14;
				} while (first < iVar1);
			}
			return;
		}
		LAB_028186e0:
		ThrowNullReferenceException();
	}

	public void Receive(byte[] payload)
	{
		int iVar1;
		MethodInfo *in_x4;
		bool abStack_24 [4];
		Wardraft_Network_Items_NetReader_o WStack_20;

		WStack_20.data = 0x0;
		WStack_20.position = 0;
		WStack_20.failed = false;
		WStack_20._13_3_ = 0;
		abStack_24[0] = false;
		Wardraft_Network_Items_NetReader.ctor(&WStack_20,payload);
		if (this.planner != null) {
			iVar1 = Wardraft_Match_WeaponSpawnPlanner.Read(this.planner,&WStack_20,this._RoundId_k__BackingField,abStack_24,in_x4);
			if (iVar1 != -0x80000000) {
				this._RoundId_k__BackingField = iVar1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public bool AtItsSpot(object item, int spawner)
	{
		int index;
		ushort uVar1;
		ushort uVar2;
		byte bVar3;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *__this_00;
		Il2CppObject *pIVar4;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *pSVar5;
		VirtualInvokeData *pVVar6;
		System_Object_array *pSVar7;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_58;

		if (spawner < 0) goto LAB_02819d64;
		if ((this.planner == null) || (__this_00 = this.planner.spawners, __this_00 == null)) goto LAB_02819ea8;
		bVar3 = 0;
		if ((item == null) || (__this_00._size <= spawner)) goto LAB_02819d68;
		pIVar4 = System_Collections_Generic_List<object>.get_Item(__this_00,spawner,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
		if (pIVar4 == null) goto LAB_02819ea8;
		bVar3 = 0;
		if (*(char *)((long)&pIVar4[1].klass + 1) == '\0') goto LAB_02819d68;
		index = *(int *)((long)&pIVar4[1].klass + 4);
		if (index < 0) {
		LAB_02819d64:
			bVar3 = 0;
			goto LAB_02819d68;
		}
		pSVar7 = this.handles;
		if (pSVar7 == null) goto LAB_02819ea8;
		if (pSVar7[(uint)spawner] == null) {
			if ((this.planner == null) || (pSVar5 = this.planner.spots, pSVar5 == null)) {
		LAB_02819ea8:
				ThrowNullReferenceException();
			}
			pWVar11 = this.world;
			System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_58,pSVar5,index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
			if (pWVar11 == null) goto LAB_02819ea8;
			pWVar8 = pWVar11.klass;
			uVar1._0_1_ = (pWVar8._2).rank;
			uVar1._1_1_ = (pWVar8._2).minimumAlignment;
			uVar9 = (ulong)uVar1;
			fVar13 = WStack_58.position.y;
			fVar14 = WStack_58.position.x;
			fVar12 = WStack_58.position.z;
			if (uVar9 != 0) {
				piVar10 = &((pWVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) goto LAB_02819e74;
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
		}
		else {
			if (pSVar7[(uint)spawner] != item) goto LAB_02819d64;
			if ((this.planner == null) || (pSVar5 = this.planner.spots, pSVar5 == null)) goto LAB_02819ea8;
			pWVar11 = this.world;
			System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_58,pSVar5,index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
			if (pWVar11 == null) goto LAB_02819ea8;
			pWVar8 = pWVar11.klass;
			uVar2._0_1_ = (pWVar8._2).rank;
			uVar2._1_1_ = (pWVar8._2).minimumAlignment;
			uVar9 = (ulong)uVar2;
			fVar13 = WStack_58.position.y;
			fVar14 = WStack_58.position.x;
			fVar12 = WStack_58.position.z;
			if (uVar9 != 0) {
				piVar10 = &((pWVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) goto LAB_02819e74;
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
		}
		pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pWVar11,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,3);
		WStack_58.position.y = fVar13;
		WStack_58.position.x = fVar14;
		WStack_58.position.z = fVar12;
		LAB_02819e84:
		bVar3 = (*pVVar6.methodPtr) (WStack_58.position.x,WStack_58.position.y,WStack_58.position.z,pWVar11,item, pVVar6.method);
		bVar3 = bVar3 ^ 1;
		LAB_02819d68:
		return (bool)(bVar3 & 1);
		LAB_02819e74:
		pVVar6 = pWVar8.vtable + (*piVar10 + 3);
		goto LAB_02819e84;
	}
}

