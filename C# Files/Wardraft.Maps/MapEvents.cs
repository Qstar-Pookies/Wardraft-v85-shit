// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct MapEvents.Pending // TypeDefIndex: 589
{
	// Fields
	public int sender; // 0x0
	public MapEventCode code; // 0x4
	public byte[] payload; // 0x8
}

// Namespace: Wardraft.Maps
public static class MapEvents // TypeDefIndex: 590
{
	// Fields
	public static IMapEventTransport Transport; // 0x0
	[CompilerGenerated]
	private static int <Sent>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <ReceivedCount>k__BackingField; // 0xC
	private static readonly List<MapEvents.Pending> pending; // 0x10

	// Properties
	public static bool Online { get; }
	public static int LocalActor { get; }
	public static bool IsMaster { get; }
	public static int NowMs { get; }
	public static int Sent { get; set; }
	public static int ReceivedCount { get; set; }

	// Methods

	public static bool get_Online()
	{
		ushort uVar1;
		undefined1 uVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Maps_IMapEventTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Maps_IMapEventTransport_o *pWVar7;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Maps_MapEvents.Transport;
		if (pWVar7 == null) {
			return false;
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar7 = Wardraft_Maps_MapEvents.Transport;
		}
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
					pVVar3 = pWVar4.vtable + *piVar6;
					goto LAB_0282c5d4;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Maps_IMapEventTransport_TypeInfo,0);
		LAB_0282c5d4:
		uVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
		return (bool)uVar2;
	}

	public static int get_LocalActor()
	{
		ushort uVar1;
		int iVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Maps_IMapEventTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Maps_IMapEventTransport_o *pWVar7;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Maps_MapEvents.Transport;
		if (pWVar7 == null) {
			return 0;
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar7 = Wardraft_Maps_MapEvents.Transport;
		}
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
					pVVar3 = pWVar4.vtable + (*piVar6 + 1);
					goto LAB_0282cbb0;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Maps_IMapEventTransport_TypeInfo,1);
		LAB_0282cbb0:
		iVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
		return iVar2;
	}

	public static bool get_IsMaster()
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_Maps_MapEvents_c *method_00;
		VirtualInvokeData *pVVar6;
		Wardraft_Maps_IMapEventTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Maps_IMapEventTransport_o *pWVar10;

		method_00 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Maps_MapEvents.get_Online(method_00);
		if (!bVar3) {
			return true;
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Maps_MapEvents.Transport;
		if (pWVar10 != null) {
			pWVar7 = pWVar10.klass;
			uVar1._0_1_ = (pWVar7._2).rank;
			uVar1._1_1_ = (pWVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pWVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
						pVVar6 = pWVar7.vtable + (*piVar9 + 2);
						goto LAB_0282c6c0;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Maps_IMapEventTransport_TypeInfo,2);
		LAB_0282c6c0:
			iVar4 = (*pVVar6.methodPtr)(pWVar10,pVVar6.method);
			pWVar10 = Wardraft_Maps_MapEvents.Transport;
			if (pWVar10 != null) {
				pWVar7 = pWVar10.klass;
				uVar2._0_1_ = (pWVar7._2).rank;
				uVar2._1_1_ = (pWVar7._2).minimumAlignment;
				uVar8 = (ulong)uVar2;
				if (uVar8 != 0) {
					piVar9 = &((pWVar7._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
							pVVar6 = pWVar7.vtable + (*piVar9 + 1);
							goto LAB_0282c730;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Maps_IMapEventTransport_TypeInfo,1);
		LAB_0282c730:
				iVar5 = (*pVVar6.methodPtr)(pWVar10,pVVar6.method);
				return iVar4 == iVar5;
			}
		}
		ThrowNullReferenceException();
	}

	public static int get_NowMs()
	{
		ushort uVar1;
		int iVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Maps_IMapEventTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Maps_IMapEventTransport_o *pWVar7;
		float fVar8;
		double dVar9;
		double dVar10;
		double dStack_18;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Maps_MapEvents.Transport;
		if (pWVar7 != null) {
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar7 = Wardraft_Maps_MapEvents.Transport;
			}
			pWVar4 = pWVar7.klass;
			uVar1._0_1_ = (pWVar4._2).rank;
			uVar1._1_1_ = (pWVar4._2).minimumAlignment;
			uVar5 = (ulong)uVar1;
			if (uVar5 != 0) {
				piVar6 = &((pWVar4._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
						pVVar3 = pWVar4.vtable + (*piVar6 + 3);
						goto LAB_0282ca50;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Maps_IMapEventTransport_TypeInfo,3);
		LAB_0282ca50:
			iVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
			return iVar2;
		}
		fVar8 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar10 = (double)(fVar8 * 1000.0);
		dVar9 = (double)func_0x05699b50(dVar10,&dStack_18);
		if (0.0 <= fVar8 * 1000.0) {
			if (dVar9 != 0.5) {
				dStack_18 = (double)(long)(dVar10 + 0.5);
				goto LAB_0282caa4;
			}
			dVar9 = 1.0;
		}
		else {
			if (dVar9 != -0.5) {
				dStack_18 = (double)(long)(dVar10 + -0.5);
				goto LAB_0282caa4;
			}
			dVar9 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar9;
		}
		LAB_0282caa4:
		iVar2 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar2 = (int)dStack_18;
		}
		return iVar2;
	}

	[CompilerGenerated]
	public static int get_Sent()
	{
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Maps_MapEvents._Sent_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Sent(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		Wardraft_Maps_MapEvents._Sent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ReceivedCount()
	{
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Maps_MapEvents._ReceivedCount_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ReceivedCount(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		Wardraft_Maps_MapEvents._ReceivedCount_k__BackingField = value;
		return;
	}

	public static void Send(MapEventCode code, byte[] payload, int target = 0)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		Wardraft_Maps_MapEvents_c *method_00;
		VirtualInvokeData *pVVar4;
		Wardraft_Maps_IMapEventTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Maps_IMapEventTransport_o *pWVar8;

		method_00 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Maps_MapEvents.get_Online(method_00);
		if (!bVar3) {
			return;
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_Maps_MapEvents.Transport;
		Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar1 + 1;
		pWVar5 = pWVar8.klass;
		uVar2._0_1_ = (pWVar5._2).rank;
		uVar2._1_1_ = (pWVar5._2).minimumAlignment;
		uVar6 = (ulong)uVar2;
		if (uVar6 != 0) {
			piVar7 = &((pWVar5._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
					pVVar4 = pWVar5.vtable + (*piVar7 + 4);
					goto LAB_0282c8b8;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		pVVar4 = (VirtualInvokeData *)func_0x025e35b8(pWVar8,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
		(*pVVar4.methodPtr)(pWVar8,code,payload,target,pVVar4.method);
		return;
	}

	public static void Receive(int sender, MapEventCode code, byte[] payload)
	{
		int iVar1;
		uint uVar2;
		Wardraft_Maps_MapEvents_Pending_o item;
		MethodInfo *pMVar3;
		bool bVar4;
		undefined8 *puVar5;
		MethodInfo *in_x4;
		long lVar6;
		Wardraft_Maps_MapDoors_o *this;
		Wardraft_Maps_MapBreakables_o *__this_00;
		System_Collections_Generic_List_MapEvents_Pending__o *__this_01;
		System_Byte_array *pSStack_48;

		pSStack_48 = 0x0;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Maps_MapEvents._ReceivedCount_k__BackingField;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Maps_MapEvents._ReceivedCount_k__BackingField = iVar1 + 1;
		if ((byte)(code + 0x51) < 4) {
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Maps_MapDoors._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(this,null);
			if (!bVar4) {
				if (this == null) goto LAB_02832578;
				if (this._Ready_k__BackingField != false) {
					Wardraft_Maps_MapDoors.OnMessage(this,sender,code,payload);
					return;
				}
			}
		}
		else {
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar4) {
				if (__this_00 == null) goto LAB_02832578;
				if (__this_00._Ready_k__BackingField != false) {
					Wardraft_Maps_MapBreakables.OnMessage(__this_00,sender,code,payload,in_x4);
					return;
				}
			}
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Maps_MapEvents.pending;
		if (__this_01 != null) {
			if (0xff < *(int *)(__this_01 + 0x18)) {
				return;
			}
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__this_01 = Wardraft_Maps_MapEvents.pending;
			}
			pSStack_48 = payload;
			func_0x026009b8(&pSStack_48,payload);
			pMVar3 = Method_System_Collections_Generic_List<MapEvents_Pending>_Add__;
			if (__this_01 != null) {
				item.code = code;
				item.sender = sender;
				item._5_3_ = 0;
				item.payload = pSStack_48;
				lVar6 = *(long *)(__this_01 + 0x10);
				*(int *)(__this_01 + 0x1c) = *(int *)(__this_01 + 0x1c) + 1;
				if (lVar6 != 0) {
					uVar2 = *(uint *)(__this_01 + 0x18);
					if (uVar2 < *(uint *)(lVar6 + 0x18)) {
						lVar6 = lVar6 + (long)(int)uVar2 * 0x10;
						*(uint *)(__this_01 + 0x18) = uVar2 + 1;
						puVar5 = (undefined8 *)(lVar6 + 0x28);
						*puVar5 = pSStack_48;
						*(ulong *)(lVar6 + 0x20) = (ulong)CONCAT14(code,sender);
						func_0x026009b8(puVar5,0);
						return;
					}
					System_Collections_Generic_List<MapEvents_Pending>.AddWithResize(__this_01,item, *(MethodInfo_36257F8 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					return;
				}
			}
		}
		LAB_02832578:
		ThrowNullReferenceException();
	}

	public static bool IsDoorCode(MapEventCode code)
	{
		return (byte)(code + 0x51) < 4;
	}

	internal static void Flush(MapBreakables map)
	{
		int length;
		undefined8 uVar1;
		System_Byte_array *payload;
		uint uVar2;
		MethodInfo *pMVar3;
		Wardraft_Maps_MapEvents_Pending_array *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x4;
		System_Collections_Generic_List_MapEvents_Pending__o *pSVar5;
		ulong uVar6;
		long lVar7;
		undefined8 *puVar8;
		ulong uVar9;
		Wardraft_Maps_MapEvents_Pending_array *pWVar10;
		Wardraft_Maps_MapEvents_Pending_o item;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar5 = Wardraft_Maps_MapEvents.pending;
		if (pSVar5 != null) {
			if (*(int *)(pSVar5 + 0x18) == 0) {
				return;
			}
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
				pSVar5 = Wardraft_Maps_MapEvents.pending;
				if (pSVar5 == null) goto LAB_02832070;
			}
			pWVar4 = System_Collections_Generic_List<MapEvents_Pending>.ToArray(pSVar5, Method_System_Collections_Generic_List<MapEvents_Pending>_ToArray__);
			pSVar5 = Wardraft_Maps_MapEvents.pending;
			if (pSVar5 != null) {
				length = *(int *)(pSVar5 + 0x18);
				*(undefined4 *)(pSVar5 + 0x18) = 0;
				*(int *)(pSVar5 + 0x1c) = *(int *)(pSVar5 + 0x1c) + 1;
				if (0 < length) {
					System_Array.Clear(*(System_Array_o **)(pSVar5 + 0x10),0,length);
				}
				if (pWVar4 != null) {
					if ((int)*(ulong *)(pWVar4 + 0x18) < 1) {
						return;
					}
					uVar9 = 0;
					uVar6 = *(ulong *)(pWVar4 + 0x18) & 0xffffffff;
					pWVar10 = pWVar4 + 0x28;
					do {
						uVar1 = *(undefined8 *)(pWVar10 + -8);
						payload = *(System_Byte_array **)pWVar10;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (((int)((ulong)uVar1 >> 0x20) + 0x51U & 0xff) < 4) {
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar3 = Method_System_Collections_Generic_List<MapEvents_Pending>_Add__;
							pSVar5 = Wardraft_Maps_MapEvents.pending;
							if (pSVar5 == null) break;
							lVar7 = *(long *)(pSVar5 + 0x10);
							*(int *)(pSVar5 + 0x1c) = *(int *)(pSVar5 + 0x1c) + 1;
							if (lVar7 == 0) break;
							uVar2 = *(uint *)(pSVar5 + 0x18);
							if (uVar2 < *(uint *)(lVar7 + 0x18)) {
								lVar7 = lVar7 + (long)(int)uVar2 * 0x10;
								*(uint *)(pSVar5 + 0x18) = uVar2 + 1;
								puVar8 = (undefined8 *)(lVar7 + 0x28);
								*puVar8 = payload;
								*(undefined8 *)(lVar7 + 0x20) = uVar1;
								func_0x026009b8(puVar8,0);
							}
							else {
								item.payload = payload;
								item.sender = (int)uVar1;
								item.code = (char)((ulong)uVar1 >> 0x20);
								item._5_3_ = (int3)((ulong)uVar1 >> 0x28);
								System_Collections_Generic_List<MapEvents_Pending>.AddWithResize(pSVar5,item, *(MethodInfo_36257F8 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
							}
						}
						else {
							if (map == null) break;
							Wardraft_Maps_MapBreakables.OnMessage(map,(int)uVar1,(byte)((ulong)uVar1 >> 0x20),payload,in_x4);
						}
						uVar6 = (ulong)*(uint *)(pWVar4 + 0x18);
						uVar9 = uVar9 + 1;
						pWVar10 = pWVar10 + 0x10;
						if ((long)(int)*(uint *)(pWVar4 + 0x18) <= (long)uVar9) {
							return;
						}
					} while( true );
				}
			}
		}
		LAB_02832070:
		ThrowNullReferenceException();
	}

	internal static void FlushDoors(MapDoors doors)
	{
		int length;
		undefined8 uVar1;
		System_Byte_array *payload;
		uint uVar2;
		MethodInfo *pMVar3;
		Wardraft_Maps_MapEvents_Pending_array *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Collections_Generic_List_MapEvents_Pending__o *pSVar5;
		ulong uVar6;
		long lVar7;
		undefined8 *puVar8;
		ulong uVar9;
		Wardraft_Maps_MapEvents_Pending_array *pWVar10;
		Wardraft_Maps_MapEvents_Pending_o item;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar5 = Wardraft_Maps_MapEvents.pending;
		if (pSVar5 != null) {
			if (*(int *)(pSVar5 + 0x18) == 0) {
				return;
			}
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
				pSVar5 = Wardraft_Maps_MapEvents.pending;
				if (pSVar5 == null) goto LAB_028327b0;
			}
			pWVar4 = System_Collections_Generic_List<MapEvents_Pending>.ToArray(pSVar5, Method_System_Collections_Generic_List<MapEvents_Pending>_ToArray__);
			pSVar5 = Wardraft_Maps_MapEvents.pending;
			if (pSVar5 != null) {
				length = *(int *)(pSVar5 + 0x18);
				*(undefined4 *)(pSVar5 + 0x18) = 0;
				*(int *)(pSVar5 + 0x1c) = *(int *)(pSVar5 + 0x1c) + 1;
				if (0 < length) {
					System_Array.Clear(*(System_Array_o **)(pSVar5 + 0x10),0,length);
				}
				if (pWVar4 != null) {
					if ((int)*(ulong *)(pWVar4 + 0x18) < 1) {
						return;
					}
					uVar9 = 0;
					uVar6 = *(ulong *)(pWVar4 + 0x18) & 0xffffffff;
					pWVar10 = pWVar4 + 0x28;
					do {
						uVar1 = *(undefined8 *)(pWVar10 + -8);
						payload = *(System_Byte_array **)pWVar10;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (((int)((ulong)uVar1 >> 0x20) + 0x51U & 0xff) < 4) {
							if (doors == null) break;
							Wardraft_Maps_MapDoors.OnMessage(doors,(int)uVar1,(byte)((ulong)uVar1 >> 0x20),payload);
						}
						else {
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar3 = Method_System_Collections_Generic_List<MapEvents_Pending>_Add__;
							pSVar5 = Wardraft_Maps_MapEvents.pending;
							if (pSVar5 == null) break;
							lVar7 = *(long *)(pSVar5 + 0x10);
							*(int *)(pSVar5 + 0x1c) = *(int *)(pSVar5 + 0x1c) + 1;
							if (lVar7 == 0) break;
							uVar2 = *(uint *)(pSVar5 + 0x18);
							if (uVar2 < *(uint *)(lVar7 + 0x18)) {
								lVar7 = lVar7 + (long)(int)uVar2 * 0x10;
								*(uint *)(pSVar5 + 0x18) = uVar2 + 1;
								puVar8 = (undefined8 *)(lVar7 + 0x28);
								*puVar8 = payload;
								*(undefined8 *)(lVar7 + 0x20) = uVar1;
								func_0x026009b8(puVar8,0);
							}
							else {
								item.payload = payload;
								item.sender = (int)uVar1;
								item.code = (char)((ulong)uVar1 >> 0x20);
								item._5_3_ = (int3)((ulong)uVar1 >> 0x28);
								System_Collections_Generic_List<MapEvents_Pending>.AddWithResize(pSVar5,item, *(MethodInfo_36257F8 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar6 = (ulong)*(uint *)(pWVar4 + 0x18);
						uVar9 = uVar9 + 1;
						pWVar10 = pWVar10 + 0x10;
						if ((long)(int)*(uint *)(pWVar4 + 0x18) <= (long)uVar9) {
							return;
						}
					} while( true );
				}
			}
		}
		LAB_028327b0:
		ThrowNullReferenceException();
	}

	public static void ClearPending()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		System_Array_o *this;
		System_IndexOutOfRangeException_o *__this_00;
		System_String_o **ppSVar4;
		System_String_o *message;
		undefined8 uVar5;
		MethodInfo *method_00;
		System_Collections_Generic_List_MapEvents_Pending__o *pSVar6;

		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Maps_MapEvents.pending;
		if (pSVar6 != null) {
			iVar1 = *(int *)(pSVar6 + 0x18);
			*(undefined4 *)(pSVar6 + 0x18) = 0;
			*(int *)(pSVar6 + 0x1c) = *(int *)(pSVar6 + 0x1c) + 1;
			if (iVar1 < 1) {
				return;
			}
			this = *(System_Array_o **)(pSVar6 + 0x10);
			if (this == null) {
				func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
				__this_00 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"array");
				FUN_04a9ebd0(__this_00,uVar5,0);
			}
			else {
				if (iVar1 < 0) {
					func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
					__this_00 = func_0x02600c80();
					ppSVar4 = &"length < 0";
				}
				else {
					iVar2 = func_0x025b41e4(this,0);
					if (iVar2 < 1) {
						iVar3 = System_Array.get_Length(this,method_00);
						if (-iVar2 <= iVar3 - iVar1) {
							iVar3 = func_0x0569a350(*(undefined8 *)this);
							memset(this + (long)iVar3 * (long)-iVar2 + 0x20,0,(long)(iVar3 * iVar1));
							return;
						}
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
						__this_00 = func_0x02600c80();
						ppSVar4 = &"index + length > size";
					}
					else {
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
						__this_00 = func_0x02600c80();
						ppSVar4 = &"index < lower bound";
					}
				}
				message = func_0x02600a20(ppSVar4);
				System_IndexOutOfRangeException.ctor(__this_00,message);
			}
			uVar5 = func_0x02600a20(&Method_System_Array_Clear__);
			FUN_02600b5c(__this_00,uVar5);
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_MapEvents_Pending__o *this;
		System_Collections_Generic_List_MapEvents_Pending__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<MapEvents_Pending>_TypeInfo);
		System_Collections_Generic_List<MapEvents_Pending>.ctor(this, Method_System_Collections_Generic_List<MapEvents_Pending>__ctor__);
		ppSVar4 = &Wardraft_Maps_MapEvents.pending;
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

