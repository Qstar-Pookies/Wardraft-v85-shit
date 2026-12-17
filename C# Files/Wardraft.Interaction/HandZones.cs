// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public static class HandZones // TypeDefIndex: 673
{
	// Fields
	private static readonly List<IHandZone> zones; // 0x0

	// Properties
	public static IReadOnlyList<IHandZone> All { get; }

	// Methods

	public static IReadOnlyList<IHandZone> get_All()
	{
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Interaction_HandZones.zones;
	}

	public static void Register(IHandZone zone)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_IHandZone__o *pSVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		undefined8 *puVar8;

		if (zone == null) {
			return;
		}
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandZones_TypeInfo,method);
		}
		this =  Wardraft_Interaction_HandZones.zones;
		if (this != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(this,zone,  Method_System_Collections_Generic_List<IHandZone>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<IHandZone>_Add__;
			pSVar6 = Wardraft_Interaction_HandZones.zones;
			if (pSVar6 != null) {
				lVar7 = *(long *)(pSVar6 + 0x10);
				*(int *)(pSVar6 + 0x1c) = *(int *)(pSVar6 + 0x1c) + 1;
				if (lVar7 != 0) {
					uVar2 = *(uint *)(pSVar6 + 0x18);
					if (uVar2 < *(uint *)(lVar7 + 0x18)) {
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = zone;
					}
					else {
						uVar2 = *(uint *)(pSVar6 + 0x18);
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						lVar7 = *(long *)(pSVar6 + 0x10);
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = zone;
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

	public static void Unregister(IHandZone zone)
	{
		int index;
		System_Collections_Generic_List_object__o *this;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandZones_TypeInfo,method);
		}
		this =  Wardraft_Interaction_HandZones.zones;
		if (this != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(this._items,zone,0,this._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<IHandZone>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(this,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool TryGrab(HandGrabber hand)
	{
		int iVar1;
		ushort uVar2;
		Il2CppObject *pIVar3;
		VirtualInvokeData *pVVar4;
		System_Collections_Generic_List_object__o *pSVar5;
		Il2CppClass *pIVar6;
		ulong uVar7;
		int *piVar8;
		int index;

		index = 0;
		do {
			if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Interaction_HandZones.zones;
			if (pSVar5 == null) {
		LAB_0286a5fc:
				ThrowNullReferenceException();
			}
			iVar1 = pSVar5._size;
			if (iVar1 <= index) {
		LAB_0286a5e0:
				return index < iVar1;
			}
			if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar5 =  Wardraft_Interaction_HandZones.zones;
				if (pSVar5 == null) goto LAB_0286a5fc;
			}
			pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar5,index,  Method_System_Collections_Generic_List<IHandZone>_get_Item__);
			if (pIVar3 != null) {
				if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Interaction_HandZones.zones;
				if ((pSVar5 == null) || (pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar5,index,  Method_System_Collections_Generic_List<IHandZone>_get_Item__), pIVar3 == null)) goto LAB_0286a5fc;
				pIVar6 = pIVar3.klass;
				uVar2._0_1_ = (pIVar6._2).rank;
				uVar2._1_1_ = (pIVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar2;
				if (uVar7 != 0) {
					piVar8 = &((pIVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Interaction_IHandZone_TypeInfo) {
							pVVar4 = pIVar6.vtable + *piVar8;
							goto LAB_0286a5c4;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pIVar3,Wardraft_Interaction_IHandZone_TypeInfo,0);
		LAB_0286a5c4:
				uVar7 = (*pVVar4.methodPtr)(pIVar3,hand,pVVar4.method);
				if ((uVar7 & 1) != 0) goto LAB_0286a5e0;
			}
			index = index + 1;
		} while( true );
	}

	public static bool TryRelease(HandGrabber hand, IHandInteractable item)
	{
		int iVar1;
		ushort uVar2;
		Il2CppObject *pIVar3;
		VirtualInvokeData *pVVar4;
		System_Collections_Generic_List_object__o *pSVar5;
		Il2CppClass *pIVar6;
		ulong uVar7;
		int *piVar8;
		int index;

		index = 0;
		do {
			if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Interaction_HandZones.zones;
			if (pSVar5 == null) {
		LAB_0286b0f0:
				ThrowNullReferenceException();
			}
			iVar1 = pSVar5._size;
			if (iVar1 <= index) {
		LAB_0286b0d0:
				return index < iVar1;
			}
			if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar5 =  Wardraft_Interaction_HandZones.zones;
				if (pSVar5 == null) goto LAB_0286b0f0;
			}
			pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar5,index,  Method_System_Collections_Generic_List<IHandZone>_get_Item__);
			if (pIVar3 != null) {
				if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Interaction_HandZones.zones;
				if ((pSVar5 == null) || (pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar5,index,  Method_System_Collections_Generic_List<IHandZone>_get_Item__), pIVar3 == null)) goto LAB_0286b0f0;
				pIVar6 = pIVar3.klass;
				uVar2._0_1_ = (pIVar6._2).rank;
				uVar2._1_1_ = (pIVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar2;
				if (uVar7 != 0) {
					piVar8 = &((pIVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Interaction_IHandZone_TypeInfo) {
							pVVar4 = pIVar6.vtable + (*piVar8 + 1);
							goto LAB_0286b0b0;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pIVar3,Wardraft_Interaction_IHandZone_TypeInfo,1);
		LAB_0286b0b0:
				uVar7 = (*pVVar4.methodPtr)(pIVar3,hand,item,pVVar4.method);
				if ((uVar7 & 1) != 0) goto LAB_0286b0d0;
			}
			index = index + 1;
		} while( true );
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Interaction_HandZones_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<IHandZone>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<IHandZone>__ctor__);
		Wardraft_Interaction_HandZones.zones = this;
		pWVar4 = Wardraft_Interaction_HandZones_TypeInfo.static_fields;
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

