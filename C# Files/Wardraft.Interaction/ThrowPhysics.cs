// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public static class ThrowPhysics // TypeDefIndex: 686
{
	// Fields
	public const float RefSpeed = 12;
	public const float RefMass = 0.9;
	public const float Exponent = 0.4;
	public const float MaxArmSpeed = 13;
	public const float MinArmSpeed = 4;
	public const float MaxInherited = 7.5;
	public const float MaxTotal = 17;
	public const float DeathArmSpeed = 0.8;
	public const float DeathSpin = 2;

	// Methods

	public static float ArmSpeedCap(float mass)
	{
		float fVar1;
		float fVar2;

		if (mass <= 0.02) {
			mass = 0.02;
		}
		fVar1 = (float)func_0x05699ba0(0.9 / mass,0x3ecccccd);
		fVar1 = fVar1 * 12.0;
		fVar2 = fVar1;
		if (13.0 < fVar1) {
			fVar2 = 13.0;
		}
		if (fVar1 < 4.0) {
			fVar2 = 4.0;
		}
		return fVar2;
	}

	public static Vector3 ReleaseVelocity(Vector3 hand, Vector3 body, float mass)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;

		fVar3 = body.z;
		fVar4 = body.y;
		fVar5 = body.x;
		fVar7 = hand.y - fVar4;
		fVar8 = hand.x - fVar5;
		fVar6 = hand.z - fVar3;
		fVar2 = (float)func_0x05699ba0(0.9 / mass,0x3ecccccd);
		fVar2 = fVar2 * 12.0;
		fVar9 = fVar2;
		if (13.0 < fVar2) {
			fVar9 = 13.0;
		}
		if (fVar2 < 4.0) {
			fVar9 = 4.0;
		}
		fVar2 = fVar6 * fVar6 + fVar8 * fVar8 + fVar7 * fVar7;
		if (fVar9 * fVar9 < fVar2) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar1 = cRam0000000005e09a2e == '\0';
			}
			else {
				bVar1 = false;
			}
			fVar2 = SQRT(fVar2);
			fVar8 = (fVar8 / fVar2) * fVar9;
			fVar7 = (fVar7 / fVar2) * fVar9;
			fVar6 = (fVar6 / fVar2) * fVar9;
			if (bVar1) {
				func_0x02600a0c(&System_Math_TypeInfo);
				cRam0000000005e09a2e = '\x01';
			}
		}
		fVar9 = fVar3 * fVar3 + fVar5 * fVar5 + fVar4 * fVar4;
		if (56.25 < fVar9) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar1 = cRam0000000005e09a2e == '\0';
			}
			else {
				bVar1 = false;
			}
			fVar9 = SQRT(fVar9);
			fVar5 = (fVar5 / fVar9) * 7.5;
			fVar4 = (fVar4 / fVar9) * 7.5;
			fVar3 = (fVar3 / fVar9) * 7.5;
			if (bVar1) {
				func_0x02600a0c(&System_Math_TypeInfo);
				cRam0000000005e09a2e = '\x01';
			}
		}
		fVar8 = fVar8 + fVar5;
		fVar7 = fVar7 + fVar4;
		fVar6 = fVar6 + fVar3;
		fVar9 = fVar6 * fVar6 + fVar8 * fVar8 + fVar7 * fVar7;
		if (289.0 < fVar9) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar9);
			fVar8 = (fVar8 / fVar9) * 17.0;
			fVar7 = (fVar7 / fVar9) * 17.0;
			fVar6 = (fVar6 / fVar9) * 17.0;
		}
		UVar10.y = fVar7;
		UVar10.x = fVar8;
		UVar10.z = fVar6;
		return UVar10;
	}

	public static Vector3 DeathDropVelocity(Vector3 released, Vector3 body)
	{
		char cVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;

		fVar2 = body.z;
		fVar3 = body.y;
		fVar4 = body.x;
		fVar7 = fVar2 * fVar2 + fVar4 * fVar4 + fVar3 * fVar3;
		if (fVar7 <= 56.25) {
			cVar1 = '\x01';
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				cVar1 = cRam0000000005e09a2e;
			}
			else {
				cVar1 = '\x01';
			}
			fVar7 = SQRT(fVar7);
			fVar4 = (fVar4 / fVar7) * 7.5;
			fVar3 = (fVar3 / fVar7) * 7.5;
			fVar2 = (fVar2 / fVar7) * 7.5;
		}
		fVar6 = released.x - fVar4;
		fVar5 = released.y - fVar3;
		fVar7 = released.z - fVar2;
		if (cVar1 == '\0') {
			func_0x02600a0c(&System_Math_TypeInfo);
			cRam0000000005e09a2e = '\x01';
		}
		fVar8 = fVar7 * fVar7 + fVar6 * fVar6 + fVar5 * fVar5;
		if (0.64000005 < fVar8) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar8);
			fVar6 = (fVar6 / fVar8) * 0.8;
			fVar5 = (fVar5 / fVar8) * 0.8;
			fVar7 = (fVar7 / fVar8) * 0.8;
		}
		UVar9.x = fVar4 + fVar6;
		UVar9.y = fVar3 + fVar5;
		UVar9.z = fVar2 + fVar7;
		return UVar9;
	}
}

