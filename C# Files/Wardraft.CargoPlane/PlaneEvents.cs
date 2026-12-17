// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public static class PlaneEvents // TypeDefIndex: 285
{
	// Fields
	public static IPlaneTransport Transport; // 0x0
	[CompilerGenerated]
	private static Action<int, PlaneEventCode, byte[]> Received; // 0x8
	[CompilerGenerated]
	private static Action<int> PlayerJoined; // 0x10
	[CompilerGenerated]
	private static Action<int> PlayerLeft; // 0x18
	[CompilerGenerated]
	private static Action NewSession; // 0x20

	// Properties
	public static bool Online { get; }
	public static bool IsMaster { get; }
	public static int LocalActor { get; }
	public static int NowMs { get; }

	// Methods

	public static bool get_Online()
	{
		undefined1 uVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar6;

		pWVar6 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if (pWVar6 == null) {
			return false;
		}
		lVar3 = *(long *)pWVar6;
		uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
		if (uVar4 != 0) {
			piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar5 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
					puVar2 = (undefined8 *)(lVar3 + (long)*piVar5 * 0x10 + 0x138);
					goto LAB_02cbc68c;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,0);
		LAB_02cbc68c:
		uVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
		return (bool)uVar1;
	}

	public static bool get_IsMaster()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		undefined8 *puVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar8;

		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(method);
		if (!bVar1) {
			return true;
		}
		pWVar8 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if (pWVar8 != null) {
			lVar5 = *(long *)pWVar8;
			uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar7 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
						puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 2) * 0x10 + 0x138);
						goto LAB_02cbc754;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,2);
		LAB_02cbc754:
			iVar2 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
			pWVar8 = Wardraft_CargoPlane_PlaneEvents.Transport;
			if (pWVar8 != null) {
				lVar5 = *(long *)pWVar8;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar7 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
							puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 1) * 0x10 + 0x138);
							goto LAB_02cbc7c4;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,1);
		LAB_02cbc7c4:
				iVar3 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
				return iVar2 == iVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public static int get_LocalActor()
	{
		bool bVar1;
		int iVar2;
		undefined8 *puVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar7;

		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(method);
		if (!bVar1) {
			return 1;
		}
		pWVar7 = Wardraft_CargoPlane_PlaneEvents.Transport;
		lVar4 = *(long *)pWVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar6 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
					puVar3 = (undefined8 *)(lVar4 + (long)(*piVar6 + 1) * 0x10 + 0x138);
					goto LAB_02cbc89c;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,1);
		LAB_02cbc89c:
		iVar2 = (*(code *)*puVar3)(pWVar7,puVar3[1]);
		return iVar2;
	}

	public static int get_NowMs()
	{
		int iVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar6;
		float fVar7;
		double dVar8;
		double dVar9;
		double dStack_18;

		pWVar6 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if (pWVar6 != null) {
			lVar3 = *(long *)pWVar6;
			uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
			if (uVar4 != 0) {
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar5 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
						puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 3) * 0x10 + 0x138);
						goto LAB_02cbc9d8;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,3);
		LAB_02cbc9d8:
			iVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
			return iVar1;
		}
		fVar7 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)(fVar7 * 1000.0);
		dVar8 = (double)func_0x05699b50(dVar9,&dStack_18);
		if (0.0 <= fVar7 * 1000.0) {
			if (dVar8 != 0.5) {
				dStack_18 = (double)(long)(dVar9 + 0.5);
				goto LAB_02cbca2c;
			}
			dVar8 = 1.0;
		}
		else {
			if (dVar8 != -0.5) {
				dStack_18 = (double)(long)(dVar9 + -0.5);
				goto LAB_02cbca2c;
			}
			dVar8 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar8;
		}
		LAB_02cbca2c:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return iVar1;
	}

	[CompilerGenerated]
	public static void add_Received(Action<int, PlaneEventCode, byte[]> value)
	{
		System_Action_int__PlaneEventCode__byte____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__PlaneEventCode__byte____o *pSVar5;
		System_Action_int__PlaneEventCode__byte____o *a;

		a = Wardraft_CargoPlane_PlaneEvents.Received;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int,_PlaneEventCode,_byte[]>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_PlaneEventCode,_byte[]>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.Received, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Received(Action<int, PlaneEventCode, byte[]> value)
	{
		System_Action_int__PlaneEventCode__byte____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__PlaneEventCode__byte____o *pSVar5;
		System_Action_int__PlaneEventCode__byte____o *source;

		source = Wardraft_CargoPlane_PlaneEvents.Received;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int,_PlaneEventCode,_byte[]>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_PlaneEventCode,_byte[]>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.Received, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_PlayerJoined(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = Wardraft_CargoPlane_PlaneEvents.PlayerJoined;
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
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.PlayerJoined, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_PlayerJoined(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = Wardraft_CargoPlane_PlaneEvents.PlayerJoined;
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
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.PlayerJoined, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_PlayerLeft(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = Wardraft_CargoPlane_PlaneEvents.PlayerLeft;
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
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.PlayerLeft, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_PlayerLeft(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = Wardraft_CargoPlane_PlaneEvents.PlayerLeft;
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
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.PlayerLeft, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_NewSession(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = Wardraft_CargoPlane_PlaneEvents.NewSession;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.NewSession, pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public static void remove_NewSession(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = Wardraft_CargoPlane_PlaneEvents.NewSession;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(&Wardraft_CargoPlane_PlaneEvents.NewSession, pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public static void SessionStarted()
	{
		System_Action_o *pSVar1;

		pSVar1 = Wardraft_CargoPlane_PlaneEvents.NewSession;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
		}
		return;
	}

	public static void Send(PlaneEventCode code, byte[] payload, int target = 0)
	{
		bool bVar1;
		MethodInfo *pMVar2;
		undefined8 *puVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar7;

		pMVar2 = (ulong)code;
		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar2);
		pMVar2 = Method_System_Array_Empty<byte>__;
		if (!bVar1) {
			return;
		}
		pWVar7 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if (payload == null) {
			lVar4 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
			if (lVar4 == 0) {
				func_0x025e3510(Method_System_Array_Empty<byte>__);
				lVar4 = *(long *)(pMVar2 + 0x38);
			}
			lVar4 = *(long *)(lVar4 + 0x10);
			if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
				lVar4 = func_0x025e34b4();
			}
			if (*(int *)(lVar4 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar4 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x10);
			if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
				lVar4 = func_0x025e34b4();
			}
			payload = **(undefined8 **)(lVar4 + 0xb8);
		}
		lVar4 = *(long *)pWVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar6 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
					puVar3 = (undefined8 *)(lVar4 + (long)(*piVar6 + 4) * 0x10 + 0x138);
					goto LAB_02cbd2d8;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
		(*(code *)*puVar3)(pWVar7,(ulong)code,payload,target,puVar3[1]);
		return;
	}

	public static void Actors(List<int> into)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_int__o *method_00;
		undefined8 *puVar4;
		MethodInfo *pMVar5;
		long lVar6;
		System_Int32_array *pSVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar10;

		method_00 = into;
		if (into != null) {
			into._size = 0;
			into._version = into._version + 1;
			bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(method_00);
			pMVar5 = (ulong)bVar2;
			if (bVar2) {
				pWVar10 = Wardraft_CargoPlane_PlaneEvents.Transport;
				if (pWVar10 == null) goto LAB_02cbd46c;
				lVar6 = *(long *)pWVar10;
				uVar8 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar9 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)(*piVar9 + 5) * 0x10 + 0x138);
							goto LAB_02cbd3e4;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pWVar10,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,5);
		LAB_02cbd3e4:
				pMVar5 = (*(code *)*puVar4)(pWVar10,into,puVar4[1]);
			}
			if (into._size == 0) {
				iVar3 = Wardraft_CargoPlane_PlaneEvents.get_LocalActor(pMVar5);
				pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar7 = into._items;
				into._version = into._version + 1;
				if (pSVar7 == null) goto LAB_02cbd46c;
				uVar1 = into._size;
				if ((uint)pSVar7.Length <= uVar1) {
					uVar1 = into._size;
					FUN_035f38b4(into,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar7 = into._items;
					into._size = uVar1 + 1;
					if (uVar1 < (uint)pSVar7.Length) {
						pSVar7[(int)uVar1] = iVar3;
						return;
					}
					ThrowIndexOutOfRangeException();
				}
				into._size = uVar1 + 1;
				pSVar7[(int)uVar1] = iVar3;
			}
			return;
		}
		LAB_02cbd46c:
		ThrowNullReferenceException();
	}

	public static void Receive(int sender, PlaneEventCode code, byte[] payload)
	{
		System_Action_int__PlaneEventCode__byte____o *pSVar1;

		pSVar1 = Wardraft_CargoPlane_PlaneEvents.Received;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,sender,code,payload,pSVar1.method);
		}
		return;
	}

	public static void Joined(int actor)
	{
		System_Action_int__o *pSVar1;

		pSVar1 = Wardraft_CargoPlane_PlaneEvents.PlayerJoined;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,actor,pSVar1.method);
		}
		return;
	}

	public static void Left(int actor)
	{
		System_Action_int__o *pSVar1;

		pSVar1 = Wardraft_CargoPlane_PlaneEvents.PlayerLeft;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,actor,pSVar1.method);
		}
		return;
	}
}

