// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum NameRules.Result // TypeDefIndex: 238
{
	// Fields
	public int value__; // 0x0
	public const NameRules.Result Ok = 0;
	public const NameRules.Result Empty = 1;
	public const NameRules.Result TooLong = 2;
	public const NameRules.Result BadCharacters = 3;
	public const NameRules.Result NotAllowed = 4;
}

// Namespace: Wardraft.Player
public static class NameRules // TypeDefIndex: 239
{
	// Fields
	public const int MaxLength = 12;

	// Methods

	public static string Clean(string raw)
	{
		bool bVar1;
		ushort uVar2;
		int iVar3;
		int iVar4;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar5;

		bVar1 = System_String.IsNullOrEmpty(raw);
		if (!bVar1) {
			if (raw == null) {
		LAB_02ba8ee0:
				ThrowNullReferenceException();
			}
			iVar4 = raw._stringLength;
			this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(this,iVar4);
			if (raw._stringLength < 1) {
				if (this == null) goto LAB_02ba8ee0;
			}
			else {
				bVar1 = false;
				iVar4 = 0;
				do {
					uVar2 = System_String.get_Chars(raw,iVar4);
					if ((char_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(char_TypeInfo);
					}
					uVar2 = System_Char.ToUpperInvariant(uVar2);
					if (uVar2 == 0x20) {
						if (this == null) goto LAB_02ba8ee0;
						iVar3 = System_Text_StringBuilder.get_Length(this);
						bVar1 = 0 < iVar3;
					}
					else {
						if ((0x19 < (ushort)(uVar2 - 0x41)) && (9 < (ushort)(uVar2 - 0x30))) {
							return 0x0;
						}
						if (bVar1) {
							if (this == null) goto LAB_02ba8ee0;
							System_Text_StringBuilder.Append(this,0x20);
						}
						else if (this == null) goto LAB_02ba8ee0;
						System_Text_StringBuilder.Append(this,uVar2);
						bVar1 = false;
					}
					iVar4 = iVar4 + 1;
				} while (iVar4 < raw._stringLength);
			}
			iVar4 = System_Text_StringBuilder.get_Length(this);
			if (iVar4 != 0) {
				pSVar5 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
				return pSVar5;
			}
		}
		return 0x0;
	}

	public static NameRules.Result Check(string raw, out string clean)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;

		*clean = 0x0;
		func_0x026009b8(clean,0);
		bVar1 = System_String.IsNullOrEmpty(raw);
		if (!bVar1) {
			if (pSVar2._stringLength != 0) {
				pSVar2 = Wardraft_Player_NameRules.Clean(raw,method_00);
				*clean = pSVar2;
				func_0x026009b8(clean,pSVar2);
				pSVar2 = *clean;
				if (pSVar2 == null) {
					return 3;
				}
				if (pSVar2._stringLength < 0xd) {
					bVar1 = Wardraft_Player_NameRules.IsBlocked(pSVar2,method_01);
					if (bVar1) {
						return 4;
					}
					return 0;
				}
				return 2;
			}
		}
		return 1;
	}

	public static string Display(string raw)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		MethodInfo *in_x2;
		System_String_o *pSStack_18;

		pSStack_18 = 0x0;
		bVar1 = System_String.IsNullOrEmpty(raw);
		pSVar3 = 0x0;
		if ((!bVar1) && (iVar2 = Wardraft_Player_NameRules.Check(raw,&pSStack_18,in_x2), pSVar3 = pSStack_18, iVar2 != 0)) {
			pSVar3 = 0x0;
		}
		return pSVar3;
	}

	private static char Leet(char c)
	{
		ushort uVar1;
		System_Globalization_CultureInfo_o *pSVar2;
		long *plVar3;
		MethodInfo *extraout_x1;

		uVar1 = 0x45;
		switch(c) {
		case 0x22:
		case 0x23:
		case 0x25:
		case 0x26:
		case 0x27:
		case 0x28:
		case 0x29:
		case 0x2a:
		case 0x2c:
		case 0x2d:
		case 0x2e:
		case 0x2f:
		case 0x3a:
		case 0x3b:
		case 0x3c:
		case 0x3d:
		case 0x3e:
		case 0x3f:
		LAB_02ba92b4:
			if ((char_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(char_TypeInfo,method);
			}
			if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = System_Globalization_CultureInfo.get_InvariantCulture();
			if ((pSVar2 != null) && (plVar3 = (long *)(**(code **)(*(long *)pSVar2 + 0x1d8)) (pSVar2,*(undefined8 *)(*(long *)pSVar2 + 0x1e0)), plVar3 != (long *)0x0)) {
				uVar1 = (**(code **)(*plVar3 + 0x1d8))(plVar3,c,*(undefined8 *)(*plVar3 + 0x1e0));
				return uVar1;
			}
			ThrowNullReferenceException();
		case 0x24:
		case 0x35:
			uVar1 = 0x53;
			break;
		case 0x2b:
		case 0x37:
			uVar1 = 0x54;
			break;
		case 0x30:
			uVar1 = 0x4f;
			break;
		case 0x32:
			uVar1 = 0x5a;
			break;
		case 0x33:
			break;
		case 0x34:
		case 0x40:
			uVar1 = 0x41;
			break;
		case 0x36:
		case 0x39:
			uVar1 = 0x47;
			break;
		case 0x38:
			uVar1 = 0x42;
			break;
		default:
			if (c != 0x7c) goto LAB_02ba92b4;
		case 0x21:
		case 0x31:
			uVar1 = 0x49;
		}
		return uVar1;
	}

	private static string Letters(string s)
	{
		ushort uVar1;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		int iVar3;

		if (s != null) {
			iVar3 = s._stringLength;
			this =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
			System_Text_StringBuilder.ctor(this,iVar3);
			if (0 < s._stringLength) {
				iVar3 = 0;
				do {
					uVar1 = System_String.get_Chars(s,iVar3);
					uVar1 = Wardraft_Player_NameRules.Leet(uVar1,method_00);
					if ((ushort)(uVar1 - 0x41) < 0x1a) {
						if (this == null) goto LAB_02ba93c8;
						System_Text_StringBuilder.Append(this,uVar1);
					}
					iVar3 = iVar3 + 1;
				} while (iVar3 < s._stringLength);
			}
			if (this != null) {
				pSVar2 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
				return pSVar2;
			}
		}
		LAB_02ba93c8:
		ThrowNullReferenceException();
	}

	private static string Collapse(string s)
	{
		ushort uVar1;
		ushort uVar2;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		int iVar4;

		if (s != null) {
			iVar4 = s._stringLength;
			this =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
			System_Text_StringBuilder.ctor(this,iVar4);
			if (0 < s._stringLength) {
				iVar4 = 0;
				do {
					if (iVar4 == 0) {
		LAB_02ba9464:
						uVar1 = System_String.get_Chars(s,iVar4);
						if (this == null) goto LAB_02ba94b8;
						System_Text_StringBuilder.Append(this,uVar1);
					}
					else {
						uVar1 = System_String.get_Chars(s,iVar4);
						uVar2 = System_String.get_Chars(s,iVar4 + -1);
						if (uVar1 != uVar2) goto LAB_02ba9464;
					}
					iVar4 = iVar4 + 1;
				} while (iVar4 < s._stringLength);
			}
			if (this != null) {
				pSVar3 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
				return pSVar3;
			}
		}
		LAB_02ba94b8:
		ThrowNullReferenceException();
	}

	public static bool IsBlocked(string name)
	{
		uint uVar1;
		bool bVar2;
		System_String_o *s;
		System_String_o *this;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar4;
		ulong uVar5;
		ulong uVar6;
		System_String_o *pSVar7;
		System_String_o *s_00;
		System_String_array *pSVar8;
		ulong uVar9;
		System_String_array *pSVar10;

		bVar2 = System_String.IsNullOrEmpty(name);
		if (bVar2) {
			return false;
		}
		s = Wardraft_Player_NameRules.Letters(name,method_00);
		this = Wardraft_Player_NameRules.Collapse(s,method_01);
		if ((Wardraft_Player_BlockedWords_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_BlockedWords_TypeInfo);
		}
		pSVar8 = Wardraft_Player_BlockedWords.Anywhere;
		if (pSVar8 != null) {
			if (0 < (int)pSVar8.Length) {
				uVar9 = 0;
				uVar5 = pSVar8.Length & 0xffffffff;
				do {
					if (uVar5 <= uVar9) goto LAB_02ba91e0;
					if (s == null) goto LAB_02ba91dc;
					pSVar7 = pSVar8[uVar9];
					bVar2 = System_String.Contains(s,pSVar7);
					if (bVar2) {
						return true;
					}
					pSVar7 = Wardraft_Player_NameRules.Collapse(pSVar7,method_02);
					if (pSVar7 == null) goto LAB_02ba91dc;
					if (3 < pSVar7._stringLength) {
						if (this == null) goto LAB_02ba91dc;
						bVar2 = System_String.Contains(this,pSVar7);
						if (bVar2) {
							return true;
						}
					}
					uVar1 = (uint)pSVar8.Length;
					uVar5 = (ulong)uVar1;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar1);
			}
			if (name != null) {
				pSVar8 = System_String.Split(name,0x20,0);
				pMVar4 = extraout_x1;
				if ((Wardraft_Player_BlockedWords_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Player_BlockedWords_TypeInfo);
					pMVar4 = extraout_x1_00;
				}
				pSVar10 = Wardraft_Player_BlockedWords.WholeWord;
				if (pSVar10 != null) {
					if ((int)pSVar10.Length < 1) {
						return false;
					}
					uVar9 = 0;
					uVar5 = pSVar10.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar9) {
		LAB_02ba91e0:
							ThrowIndexOutOfRangeException();
						}
						s_00 = pSVar10[uVar9];
						pSVar7 = Wardraft_Player_NameRules.Collapse(s_00,pMVar4);
						bVar2 = System_String.op_Equality(s,s_00);
						if ((bVar2) || (bVar2 = System_String.op_Equality(this,pSVar7), bVar2)) {
							return true;
						}
						if (pSVar8 == null) break;
						pMVar4 = extraout_x1_01;
						if (0 < (int)pSVar8.Length) {
							uVar5 = 0;
							uVar6 = pSVar8.Length & 0xffffffff;
							do {
								if (uVar6 <= uVar5) goto LAB_02ba91e0;
								pSVar3 = Wardraft_Player_NameRules.Letters(pSVar8[uVar5],pMVar4);
								bVar2 = System_String.op_Equality(pSVar3,s_00);
								if (bVar2) {
									return true;
								}
								pSVar3 = Wardraft_Player_NameRules.Collapse(pSVar3,method_03);
								bVar2 = System_String.op_Equality(pSVar3,pSVar7);
								if (bVar2) {
									return true;
								}
								uVar1 = (uint)pSVar8.Length;
								uVar6 = (ulong)uVar1;
								uVar5 = uVar5 + 1;
								pMVar4 = extraout_x1_02;
							} while ((long)uVar5 < (long)(int)uVar1);
						}
						uVar1 = (uint)pSVar10.Length;
						uVar5 = (ulong)uVar1;
						uVar9 = uVar9 + 1;
						if ((long)(int)uVar1 <= (long)uVar9) {
							return false;
						}
					} while( true );
				}
			}
		}
		LAB_02ba91dc:
		ThrowNullReferenceException();
	}
}

