// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Loading
public static class DevNote // TypeDefIndex: 650
{
	// Methods

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(string text)
	{
		undefined8 *puVar1;
		MethodInfo *extraout_x1;
		undefined8 uVar2;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		UnityEngine_ILogger_o *pUVar6;

		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo,method);
		}
		uVar2 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = extraout_x1_01;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = UnityEngine_Debug.s_Logger;
		lVar3 = *(long *)pUVar6;
		uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
		if (uVar4 != 0) {
			piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar5 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar1 = (undefined8 *)(lVar3 + (long)(*piVar5 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		puVar1 = (undefined8 *)func_0x025e35b8(pUVar6,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar1)(pUVar6,3,text,puVar1[1]);
		return;
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Warn(string text)
	{
		undefined8 *puVar1;
		MethodInfo *extraout_x1;
		undefined8 uVar2;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		UnityEngine_ILogger_o *pUVar6;

		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo,method);
		}
		uVar2 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = extraout_x1_01;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = UnityEngine_Debug.s_Logger;
		lVar3 = *(long *)pUVar6;
		uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
		if (uVar4 != 0) {
			piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar5 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar1 = (undefined8 *)(lVar3 + (long)(*piVar5 + 3) * 0x10 + 0x138);
					goto LAB_05439808;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		puVar1 = (undefined8 *)func_0x025e35b8(pUVar6,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
		(*(code *)*puVar1)(pUVar6,2,text,puVar1[1]);
		return;
	}
}

