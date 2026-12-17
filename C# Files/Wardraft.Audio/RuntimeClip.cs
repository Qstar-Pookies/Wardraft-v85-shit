// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
public static class RuntimeClip // TypeDefIndex: 1926
{
	// Fields
	public static int Rebuilds; // 0x0

	// Methods

	public static bool Alive(AudioClip c)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		float fVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		if (bVar1) {
			fVar3 = UnityEngine_AudioClip.get_length(c);
			if (0.0 < fVar3) {
				iVar2 = UnityEngine_AudioClip.get_samples(c);
				return 0 < iVar2;
			}
		}
		return false;
	}

	public static void NoteRebuild(string name)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		UnityEngine_ILogger_o *pUVar7;

		Wardraft_Audio_RuntimeClip.Rebuilds = Wardraft_Audio_RuntimeClip.Rebuilds + 1;
		pSVar1 = System_String.Concat("[Audio] synthesised clip '",name,"' was emptied by an output re-open: rebuilt");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar7 = UnityEngine_Debug.s_Logger;
		lVar4 = *(long *)pUVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar2)(pUVar7,3,pSVar1,puVar2[1]);
		return;
	}
}

