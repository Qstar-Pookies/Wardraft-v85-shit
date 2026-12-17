// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Loading
public static class NetMessages // TypeDefIndex: 662
{
	// Fields
	public const string UpdateNeeded = "UPDATE WARDRAFT TO PLAY ONLINE";
	public const string ServersFull = "SERVERS ARE FULL, TRY AGAIN IN A MINUTE";
	public const string NoInternet = "NO INTERNET CONNECTION";
	public const string ConnectionLost = "CONNECTION LOST";
	public const string CouldNotJoin = "COULD NOT JOIN - TRY AGAIN";
	public const string SignInFailed = "COULDN\'T CONNECT - SIGN-IN FAILED, TRY AGAIN IN A MINUTE";

	// Methods

	public static string ForFailure(string reason, bool internetReachable, bool newerVersionSeen, bool wasConnected)
	{
		System_String_o *a;
		bool bVar1;
		MethodInfo *method_00;
		System_String_o **ppSVar2;
		System_String_o **ppSVar3;

		a = "";
		if (reason != null) {
			a = reason;
		}
		if ((newerVersionSeen) || (bVar1 = System_String.op_Equality(a,"IncompatibleConfiguration"), bVar1)) {
			ppSVar2 = &"UPDATE WARDRAFT TO PLAY ONLINE";
		}
		else {
			bVar1 = System_String.op_Equality(a,"MaxCcuReached");
			if (bVar1) {
				ppSVar2 = &"SERVERS ARE FULL, TRY AGAIN IN A MINUTE";
			}
			else {
				bVar1 = System_String.Contains(a,"Authentication");
				if (bVar1) {
					ppSVar2 = &"COULDN'T CONNECT - SIGN-IN FAILED, TRY AGAIN IN A MINUTE";
				}
				else {
					if ((!internetReachable) || (bVar1 = Wardraft_Loading_NetMessages.IsNetworkReason(a,method_00), bVar1)) {
						ppSVar3 = &"NO INTERNET CONNECTION";
					}
					else {
						ppSVar3 = &"COULD NOT JOIN - TRY AGAIN";
					}
					ppSVar2 = &"CONNECTION LOST";
					if (!wasConnected) {
						ppSVar2 = ppSVar3;
					}
				}
			}
		}
		return *ppSVar2;
	}

	public static bool IsNetworkReason(string reason)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;

		bVar3 = System_String.IsNullOrEmpty(reason);
		if (bVar3) {
			return false;
		}
		bVar3 = System_String.Contains(reason,"Timeout");
		if ((((bVar3) || (bVar3 = System_String.op_Equality(reason,"ConnectionRefused"), bVar3)) || (bVar3 = System_String.op_Equality(reason,"DnsExceptionOnConnect"), bVar3)) || ((bVar3 = System_String.op_Equality(reason,"ExceptionOnConnect"), bVar3 || (bVar3 = System_String.op_Equality(reason,"OperationCanceled"), bVar3))))
		{
			return true;
		}
		if (reason == "ServerAddressInvalid") {
			return true;
		}
		if (reason == null) {
			return false;
		}
		if ("ServerAddressInvalid" == null) {
			return false;
		}
		if (reason._stringLength == "ServerAddressInvalid"._stringLength) {
			puVar1 = &reason._firstChar;
			puVar2 = &"ServerAddressInvalid"._firstChar;
			lVar8 = (long)reason._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar8,0);
				uVar5 = FUN_04b9ca60(lVar8,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar8,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	public static int CompareVersions(string a, string b)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		int iVar5;
		System_String_array *pSVar6;
		System_String_array *pSVar7;
		System_String_o **ppSVar8;
		System_String_o *pSVar9;
		System_String_o *s;
		ulong uVar10;
		System_String_o **ppSVar11;
		System_String_o **ppSVar12;
		undefined8 uStack_58;

		uStack_58 = 0;
		pSVar9 = "";
		if (a != null) {
			pSVar9 = a;
		}
		if (pSVar9 != null) {
			pSVar6 = System_String.Split(pSVar9,0x2e,0);
			pSVar9 = "";
			if (b != null) {
				pSVar9 = b;
			}
			if (((pSVar9 != null) && (pSVar7 = System_String.Split(pSVar9,0x2e,0), pSVar6 != null)) && (pSVar7 != null)) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar4 = System_Math.Max((int)pSVar6.Length,(int)pSVar7.Length);
				if (0 < (int)uVar4) {
					uVar10 = 0;
					ppSVar11 = pSVar6.m_Items;
					ppSVar12 = pSVar7.m_Items;
					do {
						uVar1 = (uint)pSVar6.Length;
						ppSVar8 = &"0";
						if (((long)uVar10 < (long)(int)uVar1) && (ppSVar8 = ppSVar11, uVar1 <= uVar10)) {
		LAB_02863a94:
							ThrowIndexOutOfRangeException();
						}
						uVar1 = (uint)pSVar7.Length;
						pSVar9 = *ppSVar8;
						ppSVar8 = &"0";
						if (((long)uVar10 < (long)(int)uVar1) && (ppSVar8 = ppSVar12, uVar1 <= uVar10)) goto LAB_02863a94;
						s = *ppSVar8;
						bVar2 = System_Int32.TryParse(pSVar9,(int *)((long)&uStack_58 + 4));
						bVar3 = System_Int32.TryParse(s,(int *)&uStack_58);
						if ((bVar2) && (bVar3)) {
							iVar5 = System_Int32.CompareTo((int)&uStack_58 + 4,(int)uStack_58);
						}
						else {
							iVar5 = System_String.CompareOrdinal(pSVar9,s);
						}
						if (iVar5 != 0) {
							if (iVar5 < 0) {
								return -1;
							}
							return 1;
						}
						uVar10 = uVar10 + 1;
						ppSVar11 = ppSVar11 + 1;
						ppSVar12 = ppSVar12 + 1;
					} while (uVar4 != uVar10);
				}
				return 0;
			}
		}
		ThrowNullReferenceException();
	}
}

