// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public static class LocalPlayerHead // TypeDefIndex: 121
{
	// Fields
	public static Transform Override; // 0x0

	// Methods

	public static Transform Get()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		GorillaLocomotion_Player_o *x_00;
		UnityEngine_Object_o *x_01;

		pUVar2 = Wardraft_Weapons_LocalPlayerHead.Override;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,__);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = Wardraft_Weapons_LocalPlayerHead.Override;
		}
		else {
			x_00 = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (x_00 == null) goto LAB_027cb920;
				x_01 = x_00.headCollider;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
				if (bVar1) {
					x = x_00.headCollider;
					if (x == null) goto LAB_027cb920;
					goto LAB_027cb904;
				}
			}
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			pUVar2 = 0x0;
			if (bVar1) {
				if (x != null) {
		LAB_027cb904:
					if (pcRam0000000005e1ad48 == (code *)0x0) {
						pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
					}
					pUVar2 = (*pcRam0000000005e1ad48)(x);
					return pUVar2;
				}
		LAB_027cb920:
				ThrowNullReferenceException();
			}
		}
		return pUVar2;
	}
}

