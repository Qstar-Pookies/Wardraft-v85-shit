// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public static class InteractableRegistry // TypeDefIndex: 676
{
	// Fields
	private static readonly List<IHandInteractable> items; // 0x0

	// Properties
	public static IReadOnlyList<IHandInteractable> All { get; }

	// Methods

	public static IReadOnlyList<IHandInteractable> get_All()
	{
		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Interaction_InteractableRegistry.items;
	}

	public static void Register(IHandInteractable item)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_IHandInteractable__o *pSVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		undefined8 *puVar8;

		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
		}
		this =  Wardraft_Interaction_InteractableRegistry.items;
		if (this != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(this,item,  Method_System_Collections_Generic_List<IHandInteractable>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<IHandInteractable>_Add__;
			pSVar6 = Wardraft_Interaction_InteractableRegistry.items;
			if (pSVar6 != null) {
				lVar7 = *(long *)(pSVar6 + 0x10);
				*(int *)(pSVar6 + 0x1c) = *(int *)(pSVar6 + 0x1c) + 1;
				if (lVar7 != 0) {
					uVar2 = *(uint *)(pSVar6 + 0x18);
					if (uVar2 < *(uint *)(lVar7 + 0x18)) {
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = item;
					}
					else {
						uVar2 = *(uint *)(pSVar6 + 0x18);
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						lVar7 = *(long *)(pSVar6 + 0x10);
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = item;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)puVar8 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)puVar8 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void Unregister(IHandInteractable item)
	{
		int index;
		System_Collections_Generic_List_object__o *this;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Interaction_InteractableRegistry_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_InteractableRegistry_TypeInfo,method);
		}
		this =  Wardraft_Interaction_InteractableRegistry.items;
		if (this != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(this._items,item,0,this._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<IHandInteractable>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(this,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Interaction_InteractableRegistry_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<IHandInteractable>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<IHandInteractable>__ctor__);
		Wardraft_Interaction_InteractableRegistry.items = this;
		pWVar4 = Wardraft_Interaction_InteractableRegistry_TypeInfo.static_fields;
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

