// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class PrefabPool.Pool // TypeDefIndex: 730
{
	// Fields
	public Component prefab; // 0x10
	public int maxCount; // 0x18
	public readonly Queue<Component> free; // 0x20
	public readonly List<Component> live; // 0x28
	public Transform root; // 0x30

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Queue_Component__o *__this_00;
		System_Collections_Generic_List_Component__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Queue<Component>_TypeInfo,method);
		System_Collections_Generic_Queue<object>.ctor(__this_00, Method_System_Collections_Generic_Queue<Component>__ctor__);
		this.free = __this_00;
		func_0x026009b8(&this.free,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Component>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<Component>__ctor__);
		this.live = __this_01;
		func_0x026009b8(&this.live,__this_01);
		return;
	}
}

// Namespace: Wardraft.Effects
public static class PrefabPool // TypeDefIndex: 731
{
	// Fields
	private static readonly Dictionary<Component, PrefabPool.Pool> pools; // 0x0
	private static readonly Dictionary<Component, PrefabPool.Pool> owners; // 0x8
	private static Transform poolsRoot; // 0x10

	// Methods

	public static void Prewarm<T>(T prefab, int count, int maxCount)
	{
		// compiled for PrefabPool.Prewarm<object>
		int iVar1;
		Wardraft_Effects_PrefabPool_Pool_o *pool;
		UnityEngine_Component_o *item;
		System_Collections_Generic_Queue_Component__o *this;

		if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pool = Wardraft_Effects_PrefabPool.GetPool(prefab,maxCount);
		if (pool != null) {
			this = pool.free;
			while (this != null) {
				if (pool.live == null) break;
				iVar1 = count;
				if (pool.maxCount <= count) {
					iVar1 = pool.maxCount;
				}
				if (iVar1 <= pool.live._size + this._size) {
					return;
				}
				if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				item = Wardraft_Effects_PrefabPool.Create(pool);
				System_Collections_Generic_Queue<object>.Enqueue(this,item, Method_System_Collections_Generic_Queue<Component>_Enqueue__);
				this = pool.free;
			}
		}
		ThrowNullReferenceException();
	}

	public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, int maxCount)
	{
		// compiled for PrefabPool.Spawn<object>
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		Wardraft_Effects_PrefabPool_Pool_o *pool;
		System_Collections_Generic_Queue_Component__o *this;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *pUVar4;
		System_Collections_Generic_List_Component__o *pSVar5;
		Il2CppObject *pIVar6;
		UnityEngine_Component_array *pUVar7;
		long lVar8;

		if (*(long *)(method + 0x38) == 0) {
			func_0x02600a0c(&Method_System_Collections_Generic_List<Component>_Add__);
			func_0x02600a0c(&Method_System_Collections_Generic_List<Component>_RemoveAt__);
			func_0x02600a0c(&Method_System_Collections_Generic_List<Component>_get_Count__);
			func_0x02600a0c(&Method_System_Collections_Generic_List<Component>_get_Item__);
			func_0x02600a0c(&UnityEngine_Object_TypeInfo);
			func_0x02600a0c(&Wardraft_Effects_PrefabPool_TypeInfo);
			func_0x02600a0c(&Method_System_Collections_Generic_Queue<Component>_Dequeue__);
			func_0x02600a0c(&Method_System_Collections_Generic_Queue<Component>_get_Count__);
			if (*(long *)(method + 0x38) == 0) {
				func_0x025e3510(method);
			}
		}
		if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pool = Wardraft_Effects_PrefabPool.GetPool(prefab,maxCount);
		if ((pool != null) && (this = pool.free, this != null)) {
			if (this._size < 1) {
				pSVar5 = pool.live;
				if (pSVar5 == null) goto LAB_0324ee38;
				if (pSVar5._size < pool.maxCount) {
					if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Effects_PrefabPool.Create(pool);
				}
				else {
					x =  System_Collections_Generic_List<object>.get_Item(pSVar5,0,  Method_System_Collections_Generic_List<Component>_get_Item__);
					if (((pool.live == null) || (System_Collections_Generic_List<object>.RemoveAt(pool.live,0,  Method_System_Collections_Generic_List<Component>_RemoveAt__), x == null)) || (pUVar4 = UnityEngine_Component.get_gameObject(x), pUVar4 == null)) goto LAB_0324ee38;
					UnityEngine_GameObject.SetActive(pUVar4,false);
				}
			}
			else {
				x =  System_Collections_Generic_Queue<object>.Dequeue(this,  Method_System_Collections_Generic_Queue<Component>_Dequeue__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (bVar3) {
				if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Effects_PrefabPool.Create(pool);
			}
			if ((x != null) && (__this_00 = UnityEngine_Component.get_transform(x), __this_00 != null)) {
				UnityEngine_Transform.SetPositionAndRotation(__this_00,position,rotation);
				pUVar4 = UnityEngine_Component.get_gameObject(x);
				if (pUVar4 != null) {
					UnityEngine_GameObject.SetActive(pUVar4,true);
					pMVar2 = Method_System_Collections_Generic_List<Component>_Add__;
					pSVar5 = pool.live;
					if (pSVar5 != null) {
						pUVar7 = pSVar5._items;
						pSVar5._version = pSVar5._version + 1;
						if (pUVar7 != null) {
							uVar1 = pSVar5._size;
							if (uVar1 < (uint)pUVar7.Length) {
								pSVar5._size = uVar1 + 1;
								pUVar7[(int)uVar1] = x;
								func_0x026009b8(pUVar7.m_Items + (int)uVar1,x);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar5,x, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							lVar8 = **(long **)(method + 0x38);
							if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
								lVar8 = func_0x025e34b4(lVar8);
							}
							pIVar6 = func_0x02600b70(x,lVar8);
							if (pIVar6 == null) {
								ThrowInvalidCastException(x,lVar8);
							}
							return pIVar6;
						}
					}
				}
			}
		}
		LAB_0324ee38:
		ThrowNullReferenceException();
	}

	public static void Release(Component item)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *this;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return;
		}
		if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Effects_PrefabPool.owners;
		if (this != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,item,&pIStack_28,  Method_System_Collections_Generic_Dictionary<Component,_PrefabPool_Pool>_TryGetValue__);
			if (!bVar1) {
				return;
			}
			if ((pIStack_28 != null) && (pIStack_28[2].monitor != null)) {
				bVar1 = System_Collections_Generic_List<object>.Remove(pIStack_28[2].monitor,item,  Method_System_Collections_Generic_List<Component>_Remove__);
				if (!bVar1) {
					return;
				}
				if ((item != null) && (__this_00 = UnityEngine_Component.get_gameObject(item), __this_00 != null)) {
					UnityEngine_GameObject.SetActive(__this_00,false);
					__this_01 = UnityEngine_Component.get_transform(item);
					if ((pIStack_28 != null) && (((__this_01 != 0x0 && (UnityEngine_Transform.SetParent(__this_01,pIStack_28[3].klass,false), pIStack_28 != null)) && (pIStack_28[2].klass != null)))) {
						System_Collections_Generic_Queue<object>.Enqueue(pIStack_28[2].klass, item,  Method_System_Collections_Generic_Queue<Component>_Enqueue__);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static PrefabPool.Pool GetPool(Component prefab, int maxCount)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *pSVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Transform_o **ppUVar4;
		Wardraft_Effects_PrefabPool_Pool_o *this;
		System_String_o *name;
		UnityEngine_Transform_o *pUVar5;
		undefined1 auVar6 [16];
		Wardraft_Effects_PrefabPool_Pool_o *pWStack_38;

		pWStack_38 = 0x0;
		if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 =  Wardraft_Effects_PrefabPool.pools;
		if (pSVar2 != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar2,prefab,(Il2CppObject **)&pWStack_38,  Method_System_Collections_Generic_Dictionary<Component,_PrefabPool_Pool>_TryGetValue__);
			if (bVar1) {
				if (pWStack_38 == null) goto LAB_0289469c;
				pUVar5 = pWStack_38.root;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar1) {
					return pWStack_38;
				}
			}
			if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar5 = Wardraft_Effects_PrefabPool.poolsRoot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (bVar1) {
				pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar3,"[Pools]");
				if (pUVar3 == null) goto LAB_0289469c;
				pUVar5 = UnityEngine_GameObject.get_transform(pUVar3);
				if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Effects_PrefabPool_TypeInfo);
				}
				ppUVar4 = &Wardraft_Effects_PrefabPool.poolsRoot;
				*ppUVar4 = pUVar5;
				func_0x026009b8(ppUVar4,pUVar5);
			}
			auVar6 = func_0x02600c80(Wardraft_Effects_PrefabPool_Pool_TypeInfo);
			this = auVar6._0_8_;
			Wardraft_Effects_PrefabPool_Pool.ctor(this,auVar6._8_8_);
			if (this != null) {
				this.prefab = prefab;
				func_0x026009b8(&this.prefab,prefab);
				if (maxCount < 2) {
					maxCount = 1;
				}
				this.maxCount = maxCount;
				if (prefab != null) {
					name = UnityEngine_Object.get_name(prefab);
					pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar3,name);
					if (pUVar3 != null) {
						pUVar5 = UnityEngine_GameObject.get_transform(pUVar3);
						ppUVar4 = &this.root;
						*ppUVar4 = pUVar5;
						func_0x026009b8(ppUVar4,pUVar5);
						pUVar5 = *ppUVar4;
						pWStack_38 = this;
						if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar5 != null) {
							UnityEngine_Transform.SetParent(pUVar5,Wardraft_Effects_PrefabPool.poolsRoot,false);
							pSVar2 =  Wardraft_Effects_PrefabPool.pools;
							if (pSVar2 != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar2,prefab,pWStack_38,  Method_System_Collections_Generic_Dictionary<Component,_PrefabPool_Pool>_set_Item__);
								return pWStack_38;
							}
						}
					}
				}
			}
		}
		LAB_0289469c:
		ThrowNullReferenceException();
	}

	private static Component Create(PrefabPool.Pool pool)
	{
		UnityEngine_GameObject_o *this;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *parent;
		UnityEngine_Component_o *pUVar1;

		if (pool != null) {
			pUVar1 = pool.prefab;
			parent = pool.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			pUVar1 =  UnityEngine_Object.Instantiate<object>(pUVar1,parent, Method_UnityEngine_Object_Instantiate<Component>__);
			if ((pUVar1 != null) && (this = UnityEngine_Component.get_gameObject(pUVar1), this != null)) {
				UnityEngine_GameObject.SetActive(this,false);
				if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 =  Wardraft_Effects_PrefabPool.owners;
				if (__this_00 != null) {
					System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_00,pUVar1,pool,  Method_System_Collections_Generic_Dictionary<Component,_PrefabPool_Pool>_set_Item__);
					return pUVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_object__object__o *this;
		Wardraft_Effects_PrefabPool_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<Component,_PrefabPool_Pool>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(this, Method_System_Collections_Generic_Dictionary<Component,_PrefabPool_Pool>__ctor__);
		Wardraft_Effects_PrefabPool.pools = this;
		pWVar4 = Wardraft_Effects_PrefabPool_TypeInfo.static_fields;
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

