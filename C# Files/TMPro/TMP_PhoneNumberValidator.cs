// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro
[Serializable]
public class TMP_PhoneNumberValidator : TMP_InputValidator // TypeDefIndex: 26
{
	// Methods

	public override char Validate(ref string text, ref int pos, char ch)
	{
		int iVar1;
		System_String_o *str2;
		System_String_o *pSVar2;
		int iVar3;
		System_String_o *pSVar4;
		int iVar5;
		ushort auStack_64 [2];

		auStack_64[0] = ch;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log("Trying to validate...");
		iVar1 = (*text)._stringLength;
		if (0 < iVar1 + 1) {
			iVar5 = 0;
			do {
				switch(iVar5) {
				case 0:
					if (iVar1 == 0) {
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = "(";
		code_r0x026b2b04:
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					goto code_r0x026b2b1c;
				case 1:
					if (iVar1 == 1) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						goto code_r0x026b2b04;
					}
		code_r0x026b2b1c:
					iVar3 = 2;
					break;
				case 2:
					if (iVar1 == 2) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					iVar3 = 3;
					break;
				case 3:
					if (iVar1 == 3) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2,") ");
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					iVar3 = 6;
					break;
				case 4:
					if (iVar1 == 4) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						str2 = System_Char.ToString((ushort)auStack_64);
						pSVar2 = ") ";
		code_r0x026b2c24:
						pSVar4 = System_String.Concat(pSVar4,pSVar2,str2);
		code_r0x026b2c70:
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					goto code_r0x026b2c80;
				case 5:
					if (iVar1 == 5) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						str2 = System_Char.ToString((ushort)auStack_64);
						pSVar2 = " ";
						goto code_r0x026b2c24;
					}
					goto code_r0x026b2c80;
				case 6:
					if (iVar1 == 6) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						goto code_r0x026b2c70;
					}
		code_r0x026b2c80:
					iVar3 = 7;
					break;
				case 7:
					if (iVar1 == 7) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					iVar3 = 8;
					break;
				case 8:
					if (iVar1 == 8) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2,"-");
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					iVar3 = 10;
					break;
				case 9:
					if (iVar1 == 9) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,"-",pSVar2);
		code_r0x026b2da4:
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					goto code_r0x026b2db4;
				case 10:
					if (iVar1 == 10) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						goto code_r0x026b2da4;
					}
		code_r0x026b2db4:
					iVar3 = 0xb;
					break;
				case 0xb:
					if (iVar1 == 0xb) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					iVar3 = 0xc;
					break;
				case 0xc:
					if (iVar1 == 0xc) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					iVar3 = 0xd;
					break;
				case 0xd:
					if (iVar1 == 0xd) {
						pSVar4 = *text;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_Char.ToString((ushort)auStack_64);
						pSVar4 = System_String.Concat(pSVar4,pSVar2);
						*text = pSVar4;
						func_0x026009b8(text,pSVar4);
					}
					iVar3 = 0xe;
					break;
				default:
					goto LAB_026b2eac;
				}
				*pos = iVar3;
		LAB_026b2eac:
				iVar5 = iVar5 + 1;
				ch = auStack_64[0];
			} while (iVar1 + 1 != iVar5);
		}
		return ch;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

