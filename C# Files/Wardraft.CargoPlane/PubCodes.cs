// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public static class PubCodes // TypeDefIndex: 313
{
	// Fields
	public const string Letters = "ABCDEFGHJKLMNPQRSTUVWXYZ";
	public const string Digits = "23456789";
	public const int Length = 4;
	private static readonly Random rng; // 0x0

	// Methods

	public static bool IsPubFormat(string c)
	{
		bool bVar1;
		ushort uVar2;
		int iVar3;

		bVar1 = System_String.IsNullOrEmpty(c);
		if (bVar1) {
			return false;
		}
		if (c != null) {
			if (c._stringLength != 4) {
				return false;
			}
			uVar2 = System_String.get_Chars(c,0);
			if ("ABCDEFGHJKLMNPQRSTUVWXYZ" != null) {
				iVar3 = System_String.IndexOf("ABCDEFGHJKLMNPQRSTUVWXYZ",uVar2);
				if (iVar3 < 0) {
					return false;
				}
				uVar2 = System_String.get_Chars(c,1);
				if ("23456789" != null) {
					iVar3 = System_String.IndexOf("23456789",uVar2);
					if (iVar3 < 0) {
						return false;
					}
					uVar2 = System_String.get_Chars(c,2);
					if ("ABCDEFGHJKLMNPQRSTUVWXYZ" != null) {
						iVar3 = System_String.IndexOf("ABCDEFGHJKLMNPQRSTUVWXYZ",uVar2);
						if (iVar3 < 0) {
							return false;
						}
						uVar2 = System_String.get_Chars(c,3);
						if ("ABCDEFGHJKLMNPQRSTUVWXYZ" != null) {
							iVar3 = System_String.IndexOf("ABCDEFGHJKLMNPQRSTUVWXYZ",uVar2);
							return (bool)((byte)~(byte)((uint)iVar3 >> 0x18) >> 7);
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static bool IsPrivateFormat(string c)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_Destinations.IsValidCode(c);
		if (bVar1) {
			method_00 = extraout_x1_00;
			if ((Wardraft_CargoPlane_PubCodes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			bVar1 = Wardraft_CargoPlane_PubCodes.IsPubFormat(c,method_00);
			bVar1 = !bVar1;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static string New(ICollection<string> taken)
	{
		ushort uVar1;
		int iVar2;
		System_Char_array *val;
		System_Random_o *pSVar3;
		System_String_o *pSVar4;
		VirtualInvokeData *pVVar5;
		System_Collections_Generic_ICollection_string__c *pSVar6;
		ulong uVar7;
		int *piVar8;
		System_Random_o *obj;
		int iVar9;
		bool abStack_54 [4];

		iVar9 = 0;
		abStack_54[0] = false;
		do {
			val = func_0x02600adc(char___TypeInfo,4);
			if ((Wardraft_CargoPlane_PubCodes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PubCodes_TypeInfo);
			}
			obj = Wardraft_CargoPlane_PubCodes.rng;
			abStack_54[0] = false;
			System_Threading_Monitor.Enter(obj,abStack_54);
			if ((Wardraft_CargoPlane_PubCodes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_CargoPlane_PubCodes.rng;
			iVar2 = (*(pSVar3.klass.vtable)._7_Next.methodPtr) (pSVar3,"ABCDEFGHJKLMNPQRSTUVWXYZ"._stringLength, (pSVar3.klass.vtable)._7_Next.method);
			uVar1 = System_String.get_Chars("ABCDEFGHJKLMNPQRSTUVWXYZ",iVar2);
			val[0] = uVar1;
			pSVar3 = Wardraft_CargoPlane_PubCodes.rng;
			iVar2 = (*(pSVar3.klass.vtable)._7_Next.methodPtr) (pSVar3,"23456789"._stringLength, (pSVar3.klass.vtable)._7_Next.method);
			uVar1 = System_String.get_Chars("23456789",iVar2);
			val[1] = uVar1;
			pSVar3 = Wardraft_CargoPlane_PubCodes.rng;
			iVar2 = (*(pSVar3.klass.vtable)._7_Next.methodPtr) (pSVar3,"ABCDEFGHJKLMNPQRSTUVWXYZ"._stringLength, (pSVar3.klass.vtable)._7_Next.method);
			uVar1 = System_String.get_Chars("ABCDEFGHJKLMNPQRSTUVWXYZ",iVar2);
			val[2] = uVar1;
			pSVar3 = Wardraft_CargoPlane_PubCodes.rng;
			iVar2 = (*(pSVar3.klass.vtable)._7_Next.methodPtr) (pSVar3,"ABCDEFGHJKLMNPQRSTUVWXYZ"._stringLength, (pSVar3.klass.vtable)._7_Next.method);
			uVar1 = System_String.get_Chars("ABCDEFGHJKLMNPQRSTUVWXYZ",iVar2);
			val[3] = uVar1;
			if (abStack_54[0] != false) {
				System_Threading_Monitor.Exit(obj);
			}
			pSVar4 = System_String.CreateString(0x0,val);
			if (taken == null) {
				return pSVar4;
			}
			pSVar6 = taken.klass;
			uVar1._0_1_ = (pSVar6._2).rank;
			uVar1._1_1_ = (pSVar6._2).minimumAlignment;
			uVar7 = (ulong)uVar1;
			if (uVar7 != 0) {
				piVar8 = &((pSVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_Generic_ICollection<string>_TypeInfo) {
						pVVar5 = pSVar6.vtable + (*piVar8 + 4);
						goto LAB_02cd2520;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(taken,System_Collections_Generic_ICollection<string>_TypeInfo,4);
		LAB_02cd2520:
			uVar7 = (*pVVar5.methodPtr)(taken,pSVar4,pVVar5.method);
			if ((uVar7 & 1) == 0) {
				return pSVar4;
			}
			iVar9 = iVar9 + 1;
			if (iVar9 == 0x40) {
				return "Z9ZZ";
			}
		} while( true );
	}

	public static string Refusal(PubStatus s, PartyMode mode)
	{
		System_String_o **ppSVar1;

		ppSVar1 = &"GAME ENDED";
		switch(s) {
		case 0:
			ppSVar1 = &"COULD NOT CHECK - TRY AGAIN";
			break;
		default:
			ppSVar1 = &"";
			break;
		case 2:
			break;
		case 3:
			ppSVar1 = &"PUB FULL";
			break;
		case 4:
			ppSVar1 = &"TOO LATE TO JOIN - ROUND STARTED";
			if (mode != 2) {
				ppSVar1 = &"TOO LATE TO JOIN - LAST 5 MINUTES";
			}
		}
		return *ppSVar1;
	}

	private static void .cctor()
	{
		uint uVar1;
		uint uVar2;
		System_Random_o *this;
		System_Guid_o SStack_40;

		uVar1 = System_Environment.get_TickCount();
		SStack_40 = System_Guid.NewGuid();
		uVar2 = System_Guid.GetHashCode(&SStack_40);
		this = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(this,uVar2 ^ uVar1);
		Wardraft_CargoPlane_PubCodes.rng = this;
		func_0x026009b8(Wardraft_CargoPlane_PubCodes_TypeInfo.static_fields,this);
		return;
	}
}

