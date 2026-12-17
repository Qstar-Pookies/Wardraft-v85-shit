// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public static class WeaponDamage // TypeDefIndex: 1655
{
	// Methods

	public static bool IsLimb(int bone)
	{
		return bone - 2U < 6;
	}

	public static int Compute(GunData data, HitZone zone, int bone, float distance)
	{
		int part;
		bool bVar1;
		int iVar2;
		Wardraft_Combat_DamageProfile_o *this;
		Wardraft_Combat_DamageProfile_GunEntry_o *e;
		MethodInfo *method_00;
		double dVar3;
		float fVar4;
		double dVar5;
		double dStack_48;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(data,null);
		if (bVar1) {
			return 0;
		}
		this = Wardraft_Combat_DamageProfile.get_Active();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			if (this == null) goto LAB_02be6f20;
			e = Wardraft_Combat_DamageProfile.Find(this,data,method_00);
			if (e == null) goto LAB_02be6dd0;
			iVar2 = 1;
			if (bone - 2U < 6) {
				iVar2 = 2;
			}
			part = 0;
			if (zone != 1) {
				part = iVar2;
			}
			iVar2 = Wardraft_Combat_DamageProfile.DamageOf(this,e,part,distance,method);
			if (data == null) goto LAB_02be6f20;
		}
		else {
		LAB_02be6dd0:
			bVar1 = Wardraft_Combat_PlayerHitboxes.IsHand(bone);
			if (data == null) {
		LAB_02be6f20:
				ThrowNullReferenceException();
			}
			iVar2 = Wardraft_Weapons_GunData.DamageAt(data,zone == 1,bVar1,distance);
		}
		fVar4 = data.damageMultiplier;
		if (fVar4 <= 0.0) {
			return iVar2;
		}
		if (ABS(fVar4 + -1.0) <= 0.0001) {
			return iVar2;
		}
		if ((zone == 1) && (99 < iVar2)) {
			return iVar2;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)(fVar4 * (float)iVar2);
		dVar3 = (double)func_0x05699b50(dVar5,&dStack_48);
		if (0.0 <= fVar4 * (float)iVar2) {
			if (dVar3 != 0.5) {
				dStack_48 = (double)(long)(dVar5 + 0.5);
				goto LAB_02be6ee8;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_48 = (double)(long)(dVar5 + -0.5);
				goto LAB_02be6ee8;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_48 & 1U) != 0) {
			dStack_48 = dStack_48 + dVar3;
		}
		LAB_02be6ee8:
		iVar2 = -0x80000000;
		if (dStack_48 != INFINITY) {
			iVar2 = (int)dStack_48;
		}
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		return iVar2;
	}
}

