// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public struct BulletHit // TypeDefIndex: 1681
{
	// Fields
	public Hitbox hitbox; // 0x0
	public Vector3 point; // 0x8
	public Vector3 normal; // 0x14
	public Vector3 direction; // 0x20
	public Vector3 origin; // 0x2C
	public GunData gun; // 0x38
	public int gunItemId; // 0x40
	public ushort sequence; // 0x44
	public Gun shooterGun; // 0x48
	public bool graze; // 0x50
	public bool throughLimb; // 0x51

	// Properties
	public HitZone Zone { get; }
	public int Damage { get; }

	// Methods

	public HitZone get_Zone()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Combat_Hitbox_o *x;

		x = this.hitbox;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			bVar2 = 0;
		}
		else {
			bVar2 = this.hitbox.zone;
		}
		return bVar2;
	}

	public int get_Damage()
	{
		bool bVar1;
		byte bVar2;
		int iVar3;
		Wardraft_Combat_DamageProfile_o *__this_00;
		Wardraft_Combat_DamageProfile_GunEntry_o *e;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		int iVar4;
		Wardraft_Combat_Hitbox_o *x;
		Wardraft_Weapons_GunData_o *pWVar5;
		double dVar6;
		float fVar7;
		double dVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		float fVar11;
		double unaff_d10;
		undefined4 uVar12;
		undefined4 uVar13;

		x = this.hitbox;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return 0;
		}
		pWVar5 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar1) {
			return 0;
		}
		pWVar5 = this.gun;
		bVar2 = Wardraft_Combat_BulletHit.get_Zone(this,method_00);
		iVar3 = this.hitbox.boneIndex;
		fVar7 = (this.origin).x;
		uVar9 = (this.origin).y;
		uVar10 = (this.origin).z;
		fVar11 = (this.point).x;
		uVar12 = (this.point).y;
		uVar13 = (this.point).z;
		fVar7 = fVar7 - fVar11;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar7 = SQRT(((float)uVar10 - (float)uVar13) * ((float)uVar10 - (float)uVar13) + fVar7 * fVar7 + ((float)uVar9 - (float)uVar12) * ((float)uVar9 - (float)uVar12));
		method_02 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar1) {
			return 0;
		}
		__this_00 = Wardraft_Combat_DamageProfile.get_Active();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02be6f20;
			e = Wardraft_Combat_DamageProfile.Find(__this_00,pWVar5,method_01);
			if (e == null) goto LAB_02be6dd0;
			iVar4 = 1;
			if (iVar3 - 2U < 6) {
				iVar4 = 2;
			}
			iVar3 = 0;
			if (bVar2 != 1) {
				iVar3 = iVar4;
			}
			iVar3 = Wardraft_Combat_DamageProfile.DamageOf(__this_00,e,iVar3,fVar7,method_02);
			if (pWVar5 == null) goto LAB_02be6f20;
		}
		else {
		LAB_02be6dd0:
			bVar1 = Wardraft_Combat_PlayerHitboxes.IsHand(iVar3);
			if (pWVar5 == null) {
		LAB_02be6f20:
				ThrowNullReferenceException();
			}
			iVar3 = Wardraft_Weapons_GunData.DamageAt(pWVar5,bVar2 == 1,bVar1,fVar7);
		}
		fVar7 = pWVar5.damageMultiplier;
		if (fVar7 <= 0.0) {
			return iVar3;
		}
		if (ABS(fVar7 + -1.0) <= 0.0001) {
			return iVar3;
		}
		if ((bVar2 == 1) && (99 < iVar3)) {
			return iVar3;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar8 = (double)(fVar7 * (float)iVar3);
		dVar6 = (double)func_0x05699b50(dVar8,&stack0xffffffffffffffb8);
		if (0.0 <= fVar7 * (float)iVar3) {
			if (dVar6 != 0.5) {
				unaff_d10 = (double)(long)(dVar8 + 0.5);
				goto LAB_02be6ee8;
			}
			dVar6 = 1.0;
		}
		else {
			if (dVar6 != -0.5) {
				unaff_d10 = (double)(long)(dVar8 + -0.5);
				goto LAB_02be6ee8;
			}
			dVar6 = -1.0;
		}
		if (((long)unaff_d10 & 1U) != 0) {
			unaff_d10 = unaff_d10 + dVar6;
		}
		LAB_02be6ee8:
		iVar3 = -0x80000000;
		if (unaff_d10 != INFINITY) {
			iVar3 = (int)unaff_d10;
		}
		if (iVar3 < 2) {
			iVar3 = 1;
		}
		return iVar3;
	}
}

