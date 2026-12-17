// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
public static class AudioEnvironment // TypeDefIndex: 1910
{
	// Fields
	public static Func<Vector3, bool> IndoorTest; // 0x0

	// Methods

	public static bool IsIndoors(Vector3 world)
	{
		undefined1 uVar1;
		System_Func_Vector3__bool__o *pSVar2;

		pSVar2 = Wardraft_Audio_AudioEnvironment.IndoorTest;
		if (pSVar2 != null) {
			uVar1 = (*(code *)pSVar2.invoke_impl) (world.x,world.y,world.z,pSVar2.method_code,pSVar2.method);
			return (bool)uVar1;
		}
		return false;
	}

	public static bool TryListener(out Vector3 pos)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UVar7 = UnityEngine_Transform.get_position(this);
			fVar6 = UVar7.z;
			fVar5 = UVar7.y;
			fVar4 = UVar7.x;
		}
		else {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar3.zeroVector).x;
			fVar5 = (pUVar3.zeroVector).y;
			fVar6 = (pUVar3.zeroVector).z;
		}
		pos.x = fVar4;
		pos.y = fVar5;
		pos.z = fVar6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = FUN_0546718c(x,0);
		return (bool)(~bVar2 & 1);
	}
}

