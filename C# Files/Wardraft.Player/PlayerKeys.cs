// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public static class PlayerKeys // TypeDefIndex: 230
{
	// Fields
	public const string HubBotUserId = "wardraft-hub";

	// Methods

	public static bool IsPlayFabId(string s)
	{
		uint uVar1;
		bool bVar2;
		ushort uVar3;
		int index;

		bVar2 = false;
		if (s != null) {
			if (s._stringLength == 0x10) {
				index = 0;
				do {
					uVar3 = System_String.get_Chars(s,index);
					if (9 < (uVar3 - 0x30 & 0xffff)) {
						uVar1 = uVar3 - 0x41;
						if (0x25 < uVar1) {
							return false;
						}
						if ((1L << ((ulong)uVar1 & 0x3f) & 0x3f0000003fU) == 0) {
							return false;
						}
					}
					index = index + 1;
				} while (index < s._stringLength);
				bVar2 = true;
			}
			else {
				bVar2 = false;
			}
		}
		return bVar2;
	}

	public static string Verified(string photonUserId)
	{
		bool bVar1;
		MethodInfo *method_00;

		bVar1 = System_String.IsNullOrEmpty(photonUserId);
		if (((bVar1) || (bVar1 = System_String.op_Inequality(photonUserId,"wardraft-hub"), !bVar1)) || (bVar1 = Wardraft_Player_PlayerKeys.IsPlayFabId(photonUserId,method_00), !bVar1))
		{
			photonUserId = "";
		}
		return photonUserId;
	}

	public static bool KeyDiffers(string verified, string claimed)
	{
		bool bVar1;
		System_String_o *pSVar2;

		bVar1 = Wardraft_Player_PlayerKeys.IsPlayFabId(verified,claimed);
		if ((bVar1) && (bVar1 = System_String.IsNullOrEmpty(claimed), !bVar1)) {
			if ((claimed == null) || (pSVar2 = System_String.Trim(claimed), pSVar2 == null))
			{
				ThrowNullReferenceException();
			}
			if (0 < pSVar2._stringLength) {
				pSVar2 = System_String.Trim(claimed);
				bVar1 = System_String.Equals(verified,pSVar2,5);
				return !bVar1;
			}
		}
		return false;
	}

	public static string CleanClaim(string claimed)
	{
		uint uVar1;
		bool bVar2;
		ushort value;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		System_String_o **ppSVar6;
		undefined8 uVar7;
		System_String_o *pSVar8;
		int iVar9;

		bVar2 = System_String.IsNullOrEmpty(claimed);
		if (bVar2) {
			return "";
		}
		if (claimed != null) {
			iVar9 = claimed._stringLength;
			this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(this,iVar9);
			pSVar3 = System_String.Trim(claimed);
			if (pSVar3 != null) {
				if (0 < pSVar3._stringLength) {
					iVar9 = 0;
					do {
						value = System_String.get_Chars(pSVar3,iVar9);
						if (this == null) goto LAB_02ba1318;
						if ((0x5d < (value - 0x21 & 0xffff)) || ((uVar1 = value - 0x22, uVar1 < 0x3b && ((1L << ((ulong)uVar1 & 0x3f) & 0x400000008000021U) != 0)))) {
							value = 0x5f;
						}
						System_Text_StringBuilder.Append(this,value);
						iVar9 = iVar9 + 1;
					} while (iVar9 < pSVar3._stringLength);
				}
				if ((this != null) && (pSVar3 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method), pSVar3 != null)) {
					if (pSVar3._stringLength < 0x21) {
						return pSVar3;
					}
					iVar9 = pSVar3._stringLength;
					if (iVar9 < 0) {
						func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
						uVar4 = func_0x02600c80();
						uVar5 = func_0x02600a20(&"startIndex");
						ppSVar6 = &"startIndex cannot be larger than length of string.";
					}
					else {
						if (-1 < iVar9 + -0x20) {
							if (iVar9 == 0x20) {
								return pSVar3;
							}
							pSVar8 = func_0x026167fc(0x20);
							FUN_04b7d82c(&pSVar8._firstChar,&pSVar3._firstChar,0x40,0);
							return pSVar8;
						}
						func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
						uVar4 = func_0x02600c80();
						uVar5 = func_0x02600a20(&"length");
						ppSVar6 = &"Index and length must refer to a location within the string.";
					}
					uVar7 = func_0x02600a20(ppSVar6);
					FUN_04aa2428(uVar4,uVar5,uVar7,0);
					uVar5 = func_0x02600a20(&Method_System_String_Substring__);
					FUN_02600b5c(uVar4,uVar5);
				}
			}
		}
		LAB_02ba1318:
		ThrowNullReferenceException();
	}

	public static string KeyDetails(string verified, string claimed, string match)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		System_Array_o *this;
		System_String_o *pSVar3;
		Il2CppObject *pIVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		MethodInfo *method_00;
		long lVar7;
		ulong uVar8;
		System_Array_o *pSVar9;
		int iVar10;
		ulong uVar11;
		int iVar12;

		this = func_0x02600adc(string___TypeInfo,6);
		if (*(int *)(this + 0x18) != 0) {
			*(System_String_o **)(this + 0x20) = "OFFENDER pf=";
			func_0x026009b8(this + 0x20);
			if (1 < *(uint *)(this + 0x18)) {
				*(System_String_o **)(this + 0x28) = verified;
				func_0x026009b8(this + 0x28,verified);
				if (2 < *(uint *)(this + 0x18)) {
					*(System_String_o **)(this + 0x30) = " claimed=";
					func_0x026009b8(this + 0x30);
					pSVar3 = Wardraft_Player_PlayerKeys.CleanClaim(claimed,method_00);
					if (3 < *(uint *)(this + 0x18)) {
						*(System_String_o **)(this + 0x38) = pSVar3;
						func_0x026009b8(this + 0x38,pSVar3);
						if (4 < *(uint *)(this + 0x18)) {
							*(System_String_o **)(this + 0x40) = " match=";
							func_0x026009b8(this + 0x40);
							if (5 < *(uint *)(this + 0x18)) {
								*(System_String_o **)(this + 0x48) = match;
								func_0x026009b8(this + 0x48,match);
								do {
									if (this == null) {
										func_0x02600a20(&System_ArgumentNullException_TypeInfo);
										uVar5 = func_0x02600c80();
										uVar6 = func_0x02600a20(&"values");
										FUN_04a9ebd0(uVar5,uVar6,0);
		LAB_049b1194:
										uVar6 = func_0x02600a20(&Method_System_String_Concat__);
										FUN_02600b5c(uVar5,uVar6);
									}
									uVar8 = *(ulong *)(this + 0x18);
									if ((int)uVar8 < 2) {
										if (uVar8 != 0) {
											if ((int)uVar8 == 0) {
		LAB_049b1140:
												ThrowIndexOutOfRangeException();
											}
											if (*(System_String_o **)(this + 0x20) != null) {
												return *(System_String_o **)(this + 0x20);
											}
										}
		LAB_049b1114:
										return string.Empty;
									}
									uVar11 = 0;
									uVar8 = uVar8 & 0xffffffff;
									pSVar9 = this + 0x20;
									do {
										if (*(long *)pSVar9 != 0) {
											uVar11 = uVar11 + (long)*(int *)(*(long *)pSVar9 + 0x10);
										}
										uVar8 = uVar8 - 1;
										pSVar9 = pSVar9 + 8;
									} while (uVar8 != 0);
									if (0x7fffffff < (long)uVar11) {
										func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
										uVar5 = func_0x02600c80();
										FUN_04b72e8c(uVar5,0);
										goto LAB_049b1194;
									}
									iVar10 = (int)uVar11;
									if (iVar10 == 0) goto LAB_049b1114;
									pSVar3 = func_0x026167fc(uVar11 & 0xffffffff);
									if ((int)*(ulong *)(this + 0x18) < 1) {
										iVar12 = 0;
									}
									else {
										uVar8 = 0;
										iVar12 = 0;
										uVar11 = *(ulong *)(this + 0x18) & 0xffffffff;
										do {
											if (uVar11 <= uVar8) goto LAB_049b1140;
											lVar7 = *(long *)(this + 0x20 + uVar8 * 8);
											if ((lVar7 != 0) && (iVar1 = *(int *)(lVar7 + 0x10), iVar1 != 0)) {
												if (iVar10 - iVar12 < iVar1) {
													iVar12 = -1;
													break;
												}
												FUN_049b0c54(pSVar3,iVar12);
												uVar11 = (ulong)*(uint *)(this + 0x18);
												iVar12 = iVar1 + iVar12;
											}
											uVar8 = uVar8 + 1;
										} while ((long)uVar8 < (long)(int)uVar11);
									}
									if (iVar12 == iVar10) {
										return pSVar3;
									}
									pIVar4 = System_Array.Clone(this);
									pIVar2 = string___TypeInfo;
									if (pIVar4 == null) {
										this = 0x0;
									}
									else {
										this = func_0x02600b70(pIVar4,string___TypeInfo);
										if (this == null) {
											ThrowInvalidCastException(pIVar4,pIVar2);
										}
									}
								} while( true );
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

