// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro
[Serializable]
public class TMP_DigitValidator : TMP_InputValidator // TypeDefIndex: 25
{
	// Methods

	public override char Validate(ref string text, ref int pos, char ch)
	{
		System_String_o *str1;
		System_String_o *pSVar1;
		ushort auStack_24 [2];

		auStack_24[0] = ch;
		if ((ushort)(ch - 0x30) < 10) {
			pSVar1 = *text;
			if ((char_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			str1 = System_Char.ToString((ushort)auStack_24);
			pSVar1 = System_String.Concat(pSVar1,str1);
			*text = pSVar1;
			func_0x026009b8(text,pSVar1);
			*pos = *pos + 1;
		}
		else {
			auStack_24[0] = 0;
		}
		return auStack_24[0];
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

