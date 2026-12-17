// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public static class ExplosivePools // TypeDefIndex: 719
{
	// Fields
	private static Transform root; // 0x0
	private static readonly List<ExplosionFx> explosions; // 0x8
	private static readonly List<FirePatchFx> fires; // 0x10
	private static readonly List<ScorchMark> scorches; // 0x18
	private static int nextScorch; // 0x20

	// Properties
	public static IReadOnlyList<ExplosionFx> Explosions { get; }
	public static IReadOnlyList<FirePatchFx> Fires { get; }
	public static IReadOnlyList<ScorchMark> Scorches { get; }

	// Methods

	public static IReadOnlyList<ExplosionFx> get_Explosions()
	{
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Effects_ExplosivePools.explosions;
	}

	public static IReadOnlyList<FirePatchFx> get_Fires()
	{
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Effects_ExplosivePools.fires;
	}

	public static IReadOnlyList<ScorchMark> get_Scorches()
	{
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Effects_ExplosivePools.scorches;
	}

	public static void Prewarm()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		UnityEngine_GameObject_o *this;
		Wardraft_Effects_ExplosionFx_o *item;
		Wardraft_Effects_FirePatchFx_o *item_00;
		Wardraft_Effects_ScorchMark_o *item_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar4;
		System_Object_array *pSVar5;
		UnityEngine_Transform_o *pUVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		UnityEngine_Object_o *pUVar8;
		int iVar9;

		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = Wardraft_Effects_ExplosivePools.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			return;
		}
		pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar3 != null) {
			pUVar8 = pWVar3.flameMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (bVar2) {
				return;
			}
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,"[ExplosivePools]");
			if (this != null) {
				pUVar6 = UnityEngine_GameObject.get_transform(this);
				if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo);
				}
				Wardraft_Effects_ExplosivePools.root = pUVar6;
				func_0x026009b8(Wardraft_Effects_ExplosivePools_TypeInfo.static_fields,pUVar6);
				pUVar6 = Wardraft_Effects_ExplosivePools.root;
				if (pUVar6 != null) {
					pUVar8 =  UnityEngine_Component.get_gameObject(pUVar6);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.DontDestroyOnLoad(pUVar8);
					iVar9 = pWVar3.poolSize;
					pMVar4 = extraout_x1;
					if (iVar9 < 2) {
						iVar9 = 1;
					}
					while( true ) {
						if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_00;
						}
						pSVar7 =  Wardraft_Effects_ExplosivePools.explosions;
						item = Wardraft_Effects_ExplosionFx.Create(Wardraft_Effects_ExplosivePools.root,pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<ExplosionFx>_Add__;
						if (pSVar7 == null) break;
						pSVar5 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar5 == null) break;
						uVar1 = pSVar7._size;
						if (uVar1 < (uint)pSVar5.Length) {
							pSVar7._size = uVar1 + 1;
							pSVar5[(int)uVar1] = item;
							func_0x026009b8();
							pMVar4 = extraout_x1_01;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar7,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							pMVar4 = extraout_x1_02;
						}
						pSVar7 =  Wardraft_Effects_ExplosivePools.fires;
						item_00 = Wardraft_Effects_FirePatchFx.Create(Wardraft_Effects_ExplosivePools.root,pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<FirePatchFx>_Add__;
						if (pSVar7 == null) break;
						pSVar5 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar5 == null) break;
						uVar1 = pSVar7._size;
						if (uVar1 < (uint)pSVar5.Length) {
							pSVar7._size = uVar1 + 1;
							pSVar5[(int)uVar1] = item_00;
							func_0x026009b8();
							pMVar4 = extraout_x1_03;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar7,item_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							pMVar4 = extraout_x1_04;
						}
						pSVar7 =  Wardraft_Effects_ExplosivePools.scorches;
						pUVar6 = Wardraft_Effects_ExplosivePools.root;
						if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_05;
						}
						item_01 = Wardraft_Effects_ScorchMark.Create(pUVar6,pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<ScorchMark>_Add__;
						if (pSVar7 == null) break;
						pSVar5 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar5 == null) break;
						uVar1 = pSVar7._size;
						if (uVar1 < (uint)pSVar5.Length) {
							pSVar7._size = uVar1 + 1;
							pSVar5[(int)uVar1] = item_01;
							func_0x026009b8();
							pMVar4 = extraout_x1_06;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar7,item_01, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							pMVar4 = extraout_x1_07;
						}
						iVar9 = iVar9 + -1;
						if (iVar9 == 0) {
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static ExplosionFx NextExplosion()
	{
		Il2CppObject *x;
		bool bVar1;
		Wardraft_Effects_ExplosivePools_c *method_00;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Effects_ExplosionFx_o *pWVar2;
		Wardraft_Effects_ExplosionFx_o *x_00;
		float fVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		method_00 = Wardraft_Effects_ExplosivePools_TypeInfo;
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Effects_ExplosivePools.Prewarm(method_00);
		this =  Wardraft_Effects_ExplosivePools.explosions;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this,  Method_System_Collections_Generic_List<ExplosionFx>_GetEnumerator__);
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._list = SStack_78._list;
		SStack_60._current = SStack_78._current;
		pWVar2 = 0x0;
		while (x_00 = pWVar2, bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<ExplosionFx>_MoveNext__), x = SStack_60._current, pWVar2 = x_00, bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				fVar3 = UnityEngine_Time.get_time();
				pWVar2 = x;
				if (7.0 <= fVar3 - *(float *)((long)x + 0x60)) break;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar1) {
					pWVar2 = x_00;
					if (*(float *)((long)x + 0x60) < x_00.startedAt) {
						pWVar2 = x;
					}
				}
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<ExplosionFx>_Dispose__);
		return pWVar2;
	}

	public static FirePatchFx NextFire(Func<FirePatchFx, float> age)
	{
		Il2CppObject *x;
		bool bVar1;
		Wardraft_Effects_ExplosivePools_c *method_00;
		System_Collections_Generic_List_object__o *this;
		MethodInfo *extraout_x1;
		Wardraft_Effects_FirePatchFx_o *pWVar2;
		Wardraft_Effects_FirePatchFx_o *pWVar3;
		float fVar4;
		float fVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		method_00 = Wardraft_Effects_ExplosivePools_TypeInfo;
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo,method);
		}
		Wardraft_Effects_ExplosivePools.Prewarm(method_00);
		this =  Wardraft_Effects_ExplosivePools.fires;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this,  Method_System_Collections_Generic_List<FirePatchFx>_GetEnumerator__);
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._list = SStack_78._list;
		SStack_60._current = SStack_78._current;
		pWVar2 = 0x0;
		fVar5 = -1.0;
		while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<FirePatchFx>_MoveNext__), x = SStack_60._current, pWVar3 = pWVar2, bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				pWVar3 = x;
				if (*(bool *)((long)x + 0x44) == false) break;
				fVar4 = (float)(*(code *)age.invoke_impl)(age.method_code,x,age.method);
				if (fVar5 < fVar4) {
					pWVar2 = x;
					fVar5 = fVar4;
				}
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<FirePatchFx>_Dispose__);
		return pWVar3;
	}

	public static ScorchMark NextScorch()
	{
		int iVar1;
		int iVar2;
		Wardraft_Effects_ExplosivePools_c *method_00;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Effects_ScorchMark_o *pWVar3;
		Wardraft_Effects_ExplosivePools_StaticFields *pWVar4;

		method_00 = Wardraft_Effects_ExplosivePools_TypeInfo;
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Effects_ExplosivePools.Prewarm(method_00);
		pWVar4 = Wardraft_Effects_ExplosivePools_TypeInfo.static_fields;
		this = pWVar4.scorches;
		if (this != null) {
			if (this._size == 0) {
				pWVar3 = 0x0;
			}
			else {
				if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo);
					pWVar4 = Wardraft_Effects_ExplosivePools_TypeInfo.static_fields;
					this = pWVar4.scorches;
					if (this == null) goto LAB_0288fafc;
				}
				iVar1 = this._size;
				iVar2 = 0;
				if (iVar1 != 0) {
					iVar2 = pWVar4.nextScorch / iVar1;
				}
				pWVar3 =  System_Collections_Generic_List<object>.get_Item(this,pWVar4.nextScorch - iVar2 * iVar1,  Method_System_Collections_Generic_List<ScorchMark>_get_Item__);
				Wardraft_Effects_ExplosivePools.nextScorch = Wardraft_Effects_ExplosivePools.nextScorch + 1;
			}
			return pWVar3;
		}
		LAB_0288fafc:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_ExplosionFx__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<ExplosionFx>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<ExplosionFx>__ctor__);
		ppSVar4 = &Wardraft_Effects_ExplosivePools.explosions;
		*ppSVar4 = this;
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

