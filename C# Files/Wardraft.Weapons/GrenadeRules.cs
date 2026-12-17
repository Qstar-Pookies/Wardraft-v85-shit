// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public static class GrenadeRules // TypeDefIndex: 94
{
	// Fields
	public static Func<int> ModePerLife; // 0x0

	// Methods

	public static int PerLife()
	{
		bool bVar1;
		int value;
		MethodInfo *method_00;
		MethodInfo *extraout_x0;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;
		System_Func_int__o *pSVar3;
		System_Nullable_int__o SStack_18;

		bVar1 = Wardraft_Maps_MapState.get_NoGrenades();
		if (bVar1) {
			return 0;
		}
		method_00 = 0x0;
		pSVar3 = Wardraft_Weapons_GrenadeRules.ModePerLife;
		if (pSVar3 != null) {
			value = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			SStack_18.hasValue = false;
			SStack_18._1_3_ = 0;
			SStack_18.value = 0;
			System_Nullable<int>.ctor(&SStack_18,value,Method_System_Nullable<int>__ctor__);
			method_00 = extraout_x0;
			if (SStack_18.hasValue != false) {
				goto LAB_026ca640;
			}
		}
		pWVar2 = Wardraft_Weapons_ExplosiveSettings.Get(method_00);
		SStack_18.value = pWVar2.grenadesPerLife;
		LAB_026ca640:
		return SStack_18.value & (SStack_18.value >> 0x1f ^ 0xffffffffU);
	}

	public static int LifeAllowance()
	{
		int value;
		MethodInfo *extraout_x0;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar1;
		System_Func_int__o *pSVar2;
		System_Nullable_int__o SStack_18;

		pSVar2 = Wardraft_Weapons_GrenadeRules.ModePerLife;
		if (pSVar2 != null) {
			value = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			SStack_18.hasValue = false;
			SStack_18._1_3_ = 0;
			SStack_18.value = 0;
			System_Nullable<int>.ctor(&SStack_18,value,Method_System_Nullable<int>__ctor__);
			method = extraout_x0;
			if (SStack_18.hasValue != false) {
				goto LAB_026ca640;
			}
		}
		pWVar1 = Wardraft_Weapons_ExplosiveSettings.Get(method);
		SStack_18.value = pWVar1.grenadesPerLife;
		LAB_026ca640:
		return SStack_18.value & (SStack_18.value >> 0x1f ^ 0xffffffffU);
	}
}

