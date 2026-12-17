// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public static class MatchNet // TypeDefIndex: 527
{
	// Fields
	public static IMatchTransport Transport; // 0x0
	public static Action<int, MatchMessage, byte[]> Receiver; // 0x8
	[CompilerGenerated]
	private static int <Sent>k__BackingField; // 0x10
	public const float AwaySeconds = 20;

	// Properties
	public static bool Online { get; }
	public static int LocalActor { get; }
	public static bool IsAuthority { get; }
	public static int AuthorityActor { get; }
	public static int NowMs { get; }
	public static int Sent { get; set; }

	// Methods

	public static bool get_Online()
	{
		undefined1 uVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_Match_IMatchTransport_o *pWVar6;

		pWVar6 = Wardraft_Match_MatchNet.Transport;
		if (pWVar6 == null) {
			return false;
		}
		lVar3 = *(long *)pWVar6;
		uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
		if (uVar4 != 0) {
			piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar5 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar2 = (undefined8 *)(lVar3 + (long)*piVar5 * 0x10 + 0x138);
					goto LAB_027f3404;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_Match_IMatchTransport_TypeInfo,0);
		LAB_027f3404:
		uVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
		return (bool)uVar1;
	}

	public static int get_LocalActor()
	{
		int iVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_Match_IMatchTransport_o *pWVar6;

		pWVar6 = Wardraft_Match_MatchNet.Transport;
		if (pWVar6 != null) {
			lVar3 = *(long *)pWVar6;
			uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
			if (uVar4 != 0) {
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar5 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar2 = (undefined8 *)(lVar3 + (long)*piVar5 * 0x10 + 0x138);
						goto LAB_027fd3d8;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_Match_IMatchTransport_TypeInfo,0);
		LAB_027fd3d8:
			uVar4 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
			if ((uVar4 & 1) != 0) {
				pWVar6 = Wardraft_Match_MatchNet.Transport;
				lVar3 = *(long *)pWVar6;
				uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
				if (uVar4 != 0) {
					piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar5 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 1) * 0x10 + 0x138);
							goto LAB_027fd458;
						}
						uVar4 = uVar4 - 1;
						piVar5 = piVar5 + 4;
					} while (uVar4 != 0);
				}
				puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_Match_IMatchTransport_TypeInfo,1);
		LAB_027fd458:
				iVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
				return iVar1;
			}
		}
		return 1;
	}

	public static bool get_IsAuthority()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		undefined8 *puVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Match_IMatchTransport_o *pWVar8;

		bVar1 = Wardraft_Match_MatchNet.get_Online(method);
		if (!bVar1) {
			return true;
		}
		pWVar8 = Wardraft_Match_MatchNet.Transport;
		if (pWVar8 != null) {
			lVar5 = *(long *)pWVar8;
			uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 2) * 0x10 + 0x138);
						goto LAB_027f3704;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027f3704:
			iVar2 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
			pWVar8 = Wardraft_Match_MatchNet.Transport;
			if (pWVar8 != null) {
				lVar5 = *(long *)pWVar8;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 1) * 0x10 + 0x138);
							goto LAB_027f3774;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,1);
		LAB_027f3774:
				iVar3 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
				return iVar2 == iVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public static int get_AuthorityActor()
	{
		bool bVar1;
		int iVar2;
		undefined8 *puVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Match_IMatchTransport_o *pWVar7;

		bVar1 = Wardraft_Match_MatchNet.get_Online(method);
		if (!bVar1) {
			pWVar7 = Wardraft_Match_MatchNet.Transport;
			if (pWVar7 != null) {
				lVar4 = *(long *)pWVar7;
				uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar6 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar3 = (undefined8 *)(lVar4 + (long)*piVar6 * 0x10 + 0x138);
							goto LAB_027fd3d8;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				puVar3 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_Match_IMatchTransport_TypeInfo,0);
		LAB_027fd3d8:
				uVar5 = (*(code *)*puVar3)(pWVar7,puVar3[1]);
				if ((uVar5 & 1) != 0) {
					pWVar7 = Wardraft_Match_MatchNet.Transport;
					lVar4 = *(long *)pWVar7;
					uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
					if (uVar5 != 0) {
						piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
						do {
							if (*(Wardraft_Match_IMatchTransport_c **)(piVar6 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
								puVar3 = (undefined8 *)(lVar4 + (long)(*piVar6 + 1) * 0x10 + 0x138);
								goto LAB_027fd458;
							}
							uVar5 = uVar5 - 1;
							piVar6 = piVar6 + 4;
						} while (uVar5 != 0);
					}
					puVar3 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_Match_IMatchTransport_TypeInfo,1);
		LAB_027fd458:
					iVar2 = (*(code *)*puVar3)(pWVar7,puVar3[1]);
					return iVar2;
				}
			}
			return 1;
		}
		pWVar7 = Wardraft_Match_MatchNet.Transport;
		lVar4 = *(long *)pWVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar6 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar3 = (undefined8 *)(lVar4 + (long)(*piVar6 + 2) * 0x10 + 0x138);
					goto LAB_027fd520;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd520:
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
		Wardraft_Match_IMatchTransport_o *pWVar6;
		float fVar7;
		double dVar8;
		double dVar9;
		double dStack_18;

		pWVar6 = Wardraft_Match_MatchNet.Transport;
		if (pWVar6 != null) {
			lVar3 = *(long *)pWVar6;
			uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
			if (uVar4 != 0) {
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar5 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 3) * 0x10 + 0x138);
						goto LAB_027fd65c;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_Match_IMatchTransport_TypeInfo,3);
		LAB_027fd65c:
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
				goto LAB_027fd6b0;
			}
			dVar8 = 1.0;
		}
		else {
			if (dVar8 != -0.5) {
				dStack_18 = (double)(long)(dVar9 + -0.5);
				goto LAB_027fd6b0;
			}
			dVar8 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar8;
		}
		LAB_027fd6b0:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return iVar1;
	}

	[CompilerGenerated]
	public static int get_Sent()
	{
		return Wardraft_Match_MatchNet._Sent_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Sent(int value)
	{
		Wardraft_Match_MatchNet._Sent_k__BackingField = value;
		return;
	}

	public static void Send(MatchMessage code, byte[] payload, int target = 0)
	{
		int iVar1;
		bool bVar2;
		MethodInfo *method_00;
		undefined8 *puVar3;
		Wardraft_Match_MatchNet_StaticFields *pWVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Match_IMatchTransport_o *pWVar8;

		method_00 = (ulong)code;
		bVar2 = Wardraft_Match_MatchNet.get_Online(method_00);
		if (!bVar2) {
			return;
		}
		pWVar4 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar1 = pWVar4._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar4 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar8 = pWVar4.Transport;
		pWVar4._Sent_k__BackingField = iVar1 + 1;
		lVar5 = *(long *)pWVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar3)(pWVar8,(ulong)code,payload,target,puVar3[1]);
		return;
	}

	public static void SendToAuthority(MatchMessage code, byte[] payload)
	{
		bool bVar1;
		int iVar2;
		undefined4 uVar3;
		MethodInfo *pMVar4;
		MethodInfo *pMVar5;
		undefined8 *puVar6;
		Wardraft_Match_MatchNet_StaticFields *pWVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		System_Action_int__MatchMessage__byte____o *pSVar11;
		Wardraft_Match_IMatchTransport_o *pWVar12;

		pMVar4 = (ulong)code;
		pMVar5 = pMVar4;
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar5);
		if (bVar1) {
			pSVar11 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar11 != null) {
				iVar2 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
				(**(code **)(pSVar11 + 0x18)) (*(undefined8 *)(pSVar11 + 0x40),iVar2,pMVar4,payload, *(undefined8 *)(pSVar11 + 0x28));
				return;
			}
			return;
		}
		pWVar12 = Wardraft_Match_MatchNet.Transport;
		lVar8 = *(long *)pWVar12;
		uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
		if (uVar9 != 0) {
			piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar10 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar8 + (long)(*piVar10 + 2) * 0x10 + 0x138);
					goto Wardraft_Match_MatchNet__Send;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar12,Wardraft_Match_IMatchTransport_TypeInfo,2);
		Wardraft_Match_MatchNet__Send:
		uVar3 = (*(code *)*puVar6)(pWVar12,puVar6[1]);
		pMVar5 = pMVar4;
		bVar1 = Wardraft_Match_MatchNet.get_Online(pMVar5);
		if (!bVar1) {
			return;
		}
		pWVar7 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar2 = pWVar7._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar7 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar12 = pWVar7.Transport;
		pWVar7._Sent_k__BackingField = iVar2 + 1;
		lVar8 = *(long *)pWVar12;
		uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
		if (uVar9 != 0) {
			piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar10 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar8 + (long)(*piVar10 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar12,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar6)(pWVar12,pMVar4,payload,uVar3,puVar6[1]);
		return;
	}

	public static bool IsActive(int actor)
	{
		bool bVar1;
		undefined1 uVar2;
		int iVar3;
		MethodInfo *method_00;
		long *plVar4;
		undefined8 *puVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;

		method_00 = (ulong)(uint)actor;
		bVar1 = Wardraft_Match_MatchNet.get_Online(method_00);
		if ((bVar1) && (iVar3 = Wardraft_Match_MatchNet.get_LocalActor(0x1), iVar3 != actor)) {
			plVar4 = (long *)func_0x02600b70(Wardraft_Match_MatchNet.Transport, Wardraft_Match_IMatchPresence_TypeInfo);
			if (plVar4 != (long *)0x0) {
				lVar6 = *plVar4;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchPresence_c **)(piVar8 + -2) == Wardraft_Match_IMatchPresence_TypeInfo) {
							puVar5 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
							goto LAB_027fdabc;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(plVar4,Wardraft_Match_IMatchPresence_TypeInfo,0);
		LAB_027fdabc:
				uVar2 = (*(code *)*puVar5)(0x41a00000,plVar4,actor,puVar5[1]);
				return (bool)uVar2;
			}
		}
		return true;
	}

	public static bool RequestAuthority(string why)
	{
		bool bVar1;
		undefined1 uVar2;
		System_String_o *method_00;
		long *plVar3;
		undefined8 *puVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;

		method_00 = why;
		bVar1 = Wardraft_Match_MatchNet.get_Online(method_00);
		if ((bVar1) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(0x1), !bVar1)) {
			plVar3 = (long *)func_0x02600b70(Wardraft_Match_MatchNet.Transport, Wardraft_Match_IMatchAuthorityRequest_TypeInfo);
			if (plVar3 != (long *)0x0) {
				lVar5 = *plVar3;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchAuthorityRequest_c **)(piVar7 + -2) == Wardraft_Match_IMatchAuthorityRequest_TypeInfo) {
							puVar4 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
							goto LAB_027fdba8;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar4 = (undefined8 *) func_0x025e35b8(plVar3,Wardraft_Match_IMatchAuthorityRequest_TypeInfo,0);
		LAB_027fdba8:
				uVar2 = (*(code *)*puVar4)(plVar3,why,puVar4[1]);
				return (bool)uVar2;
			}
		}
		return false;
	}

	public static bool HandOffAuthority(string why)
	{
		bool bVar1;
		undefined1 uVar2;
		System_String_o *method_00;
		long *plVar3;
		undefined8 *puVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;

		method_00 = why;
		bVar1 = Wardraft_Match_MatchNet.get_Online(method_00);
		if ((bVar1) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(0x1), bVar1)) {
			plVar3 = (long *)func_0x02600b70(Wardraft_Match_MatchNet.Transport, Wardraft_Match_IMatchAuthorityHandoff_TypeInfo);
			if (plVar3 != (long *)0x0) {
				lVar5 = *plVar3;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchAuthorityHandoff_c **)(piVar7 + -2) == Wardraft_Match_IMatchAuthorityHandoff_TypeInfo) {
							puVar4 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
							goto LAB_027fdc90;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar4 = (undefined8 *) func_0x025e35b8(plVar3,Wardraft_Match_IMatchAuthorityHandoff_TypeInfo,0);
		LAB_027fdc90:
				uVar2 = (*(code *)*puVar4)(plVar3,why,puVar4[1]);
				return (bool)uVar2;
			}
		}
		return false;
	}

	public static void Receive(int sender, MatchMessage code, byte[] payload)
	{
		System_Action_int__MatchMessage__byte____o *pSVar1;

		pSVar1 = Wardraft_Match_MatchNet.Receiver;
		if (pSVar1 != null) {
			(**(code **)(pSVar1 + 0x18)) (*(undefined8 *)(pSVar1 + 0x40),sender,code,payload,*(undefined8 *)(pSVar1 + 0x28));
			return;
		}
		return;
	}

	public static string NameOf(int actor)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Combat_PlayerNames_c *pWVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_Dictionary_int__object__o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_PlayerNames_StaticFields *pWVar6;
		System_Func_int__string__o *pSVar7;
		System_String_o *pSStack_40;
		System_String_o *apSStack_38 [2];
		int iStack_24;

		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo,method);
		}
		method_00 = 0x0;
		iStack_24 = actor;
		pSStack_40 = 0x0;
		apSStack_38[0] = 0x0;
		if (actor < 1) {
			return "PLAYER";
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		bVar2 = Wardraft_Combat_PlayerNames.IsLocal(actor,method_00);
		if (bVar2) {
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
			if (pSVar4 != null) {
				pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
				return pSVar4;
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_PlayerNames.cacheVersion;
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
		pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		if (iVar1 != pWVar6._Version_k__BackingField) {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
			}
			if (pWVar6.cache == null) goto LAB_02c1b568;
			System_Collections_Generic_Dictionary<int,_object>.Clear(pWVar6.cache,  Method_System_Collections_Generic_Dictionary<int,_string>_Clear__);
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			Wardraft_Combat_PlayerNames.cacheVersion = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		}
		pSVar5 = pWVar3.static_fields.cache;
		if (pSVar5 != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,actor,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
			if (bVar2) {
				return apSStack_38[0];
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_PlayerNames.Custom;
			if (pSVar7 == null) {
				pSVar4 = 0x0;
			}
			else {
				pSVar4 =  (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,iStack_24,pSVar7.method);
			}
			apSStack_38[0] = Wardraft_Player_NameRules.Display(pSVar4);
			if (apSStack_38[0] == null) {
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Combat_PlayerNames.departed;
				if (pSVar5 == null) goto LAB_02c1b568;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)&pSStack_40,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
				if (bVar2) {
					apSStack_38[0] = Wardraft_Player_NameRules.Display(pSStack_40);
				}
				if (apSStack_38[0] == null) {
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
					if (pSVar5 == null) goto LAB_02c1b568;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
					if (!bVar2) {
						pSVar4 = System_Int32.ToString((int)&iStack_24);
						apSStack_38[0] = System_String.Concat("PLAYER ",pSVar4);
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
						}
						pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
						if (pSVar5 == null) goto LAB_02c1b568;
						System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
					}
				}
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Combat_PlayerNames.cache;
			if (pSVar5 != null) {
				System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
				return apSStack_38[0];
			}
		}
		LAB_02c1b568:
		ThrowNullReferenceException();
	}
}

