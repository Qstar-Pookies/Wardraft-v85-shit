// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class Casing : MonoBehaviour // TypeDefIndex: 91
{
	// Fields
	[SerializeField]
	[Tooltip("Air drag (same meaning as Rigidbody drag). Matches the old Rigidbody value.")]
	private float drag; // 0x20
	[SerializeField]
	[Tooltip("Spin drag (same meaning as Rigidbody angular drag). Matches the old Rigidbody value.")]
	private float angularDrag; // 0x24
	private Vector3 velocity; // 0x28
	private Vector3 angularVelocity; // 0x34
	private Vector3 baseScale; // 0x40
	private float age; // 0x4C
	private float airTime; // 0x50
	private float shrinkTime; // 0x54
	private float floorY; // 0x58
	private bool shrinking; // 0x5C
	private float shrinkStart; // 0x60

	// Methods

	private void Awake()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar1;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar1 = UnityEngine_Transform.get_localScale(__this_00);
			(this.baseScale).x = UVar1.x;
			(this.baseScale).y = UVar1.y;
			(this.baseScale).z = UVar1.z;
			return;
		}
		ThrowNullReferenceException();
	}

	public void Launch(Vector3 startVelocity, Vector3 startAngularVelocity, float airTime, float shrinkTime, float floorY)
	{
		UnityEngine_Transform_o *pUVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		undefined8 uVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar4 = startAngularVelocity.z;
		fVar7 = startAngularVelocity.y;
		fVar6 = startAngularVelocity.x;
		this.floorY = floorY;
		this.shrinking = false;
		(this.velocity).x = startVelocity.x;
		(this.velocity).y = startVelocity.y;
		(this.velocity).z = startVelocity.z;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		fVar3 = UnityEngine_Physics.get_defaultMaxAngularSpeed();
		fVar8 = fVar4 * fVar4 + fVar6 * fVar6 + fVar7 * fVar7;
		uVar5 = startAngularVelocity._0_8_;
		if (fVar3 * fVar3 < fVar8) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar8);
			if (fVar8 <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar5._0_4_ = (pUVar2.zeroVector).x;
				uVar5._4_4_ = (pUVar2.zeroVector).y;
				fVar4 = (pUVar2.zeroVector).z;
			}
			else {
				uVar5 = CONCAT44(fVar7 / fVar8,fVar6 / fVar8);
				fVar4 = fVar4 / fVar8;
			}
			uVar5 = CONCAT44((float)((ulong)uVar5 >> 0x20) * fVar3,(float)uVar5 * fVar3);
			fVar4 = fVar3 * fVar4;
		}
		(this.angularVelocity).x = (float)(int)uVar5;
		(this.angularVelocity).y = (float)(int)((ulong)uVar5 >> 0x20);
		(this.angularVelocity).z = fVar4;
		this.airTime = airTime;
		this.shrinkTime = shrinkTime;
		this.age = 0.0;
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pcRam0000000005e1b368 == (code *)0x0) {
			pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
		}
		(*pcRam0000000005e1b368)(pUVar1,&stack0xffffffffffffffd0);
		return;
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar7;
		float fVar9;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Quaternion_o UVar24;
		UnityEngine_Vector3_o axis;
		float fVar6;
		float fVar8;
		float fVar10;

		fVar4 = UnityEngine_Time.get_deltaTime();
		if (fVar4 <= 0.0) {
			return;
		}
		this.age = fVar4 + this.age;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar22 = UnityEngine_Physics.get_gravity();
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			UVar23 = UnityEngine_Transform.get_position(pUVar2);
			fVar11 = 1.0 - fVar4 * this.drag;
			fVar12 = 1.0 - fVar4 * this.angularDrag;
			fVar17 = fVar11;
			if (1.0 < fVar11) {
				fVar17 = 1.0;
			}
			fVar18 = (this.velocity).x;
			fVar14 = (this.velocity).y;
			fVar16 = fVar12;
			if (1.0 < fVar12) {
				fVar16 = 1.0;
			}
			if (fVar11 < 0.0) {
				fVar17 = 0.0;
			}
			fVar11 = (this.velocity).z;
			if (fVar12 < 0.0) {
				fVar16 = 0.0;
			}
			fVar12 = (this.angularVelocity).y;
			fVar13 = (this.angularVelocity).z;
			fVar15 = (this.angularVelocity).x * fVar16;
			(this.velocity).x = (fVar4 * UVar22.x + fVar18) * fVar17;
			(this.velocity).y = (fVar4 * UVar22.y + fVar14) * fVar17;
			fVar12 = fVar12 * fVar16;
			fVar13 = fVar13 * fVar16;
			(this.velocity).z = (fVar4 * UVar22.z + fVar11) * fVar17;
			(this.angularVelocity).x = fVar15;
			(this.angularVelocity).y = fVar12;
			(this.angularVelocity).z = fVar13;
			if (cRam0000000005e0912f == '\0') {
				func_0x02600a0c(&System_Math_TypeInfo);
				cRam0000000005e0912f = '\x01';
				fVar15 = (this.angularVelocity).x;
				fVar12 = (this.angularVelocity).y;
				fVar13 = (this.angularVelocity).z;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				fVar15 = SQRT(fVar15 * fVar15 + fVar12 * fVar12 + fVar13 * fVar13);
				UVar24 = UnityEngine_Transform.get_rotation(pUVar2);
				fVar13 = UVar24.w;
				fVar16 = UVar24.z;
				fVar12 = UVar24.y;
				fVar17 = UVar24.x;
				if (0.0001 < fVar15) {
					axis.x = (this.angularVelocity).x / fVar15;
					axis.y = (this.angularVelocity).y / fVar15;
					axis.z = (this.angularVelocity).z / fVar15;
					UVar24 = UnityEngine_Quaternion.AngleAxis(fVar4 * fVar15 * 57.29578,axis);
					fVar10 = UVar24.w;
					fVar8 = UVar24.z;
					fVar6 = UVar24.y;
					fVar15 = UVar24.x;
					fVar20 = fVar12 * fVar15;
					fVar5 = fVar17 * fVar15;
					fVar19 = fVar17 * fVar8;
					fVar21 = fVar17 * fVar6;
					fVar7 = fVar12 * fVar6;
					fVar9 = fVar16 * fVar8;
					fVar17 = (fVar16 * fVar6 + fVar17 * fVar10 + fVar13 * fVar15) - fVar12 * fVar8;
					fVar12 = (fVar19 + fVar12 * fVar10 + fVar13 * fVar6) - fVar16 * fVar15;
					fVar16 = (fVar20 + fVar16 * fVar10 + fVar13 * fVar8) - fVar21;
					fVar13 = ((fVar13 * fVar10 - fVar5) - fVar7) - fVar9;
				}
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					fVar15 = fVar4 * fVar4 * 0.5;
					fVar18 = fVar15 * UVar22.x + UVar23.x + fVar4 * fVar18;
					fVar14 = fVar15 * UVar22.y + UVar23.y + fVar4 * fVar14;
					fVar4 = fVar15 * UVar22.z + UVar23.z + fVar4 * fVar11;
					UVar22.y = fVar14;
					UVar22.x = fVar18;
					UVar22.z = fVar4;
					UVar24.y = fVar12;
					UVar24.x = fVar17;
					UVar24.w = fVar13;
					UVar24.z = fVar16;
					UnityEngine_Transform.SetPositionAndRotation(pUVar2,UVar22,UVar24);
					if (this.shrinking == false) {
						if ((this.age <= this.airTime) && (this.floorY < fVar14)) {
							return;
						}
						this.shrinking = true;
						this.shrinkStart = this.age;
					}
					if ((fVar14 < this.floorY) && ((this.velocity).y < 0.0)) {
						pUVar2 = UnityEngine_Component.get_transform(this);
						if (pUVar2 == null) goto LAB_026c98a4;
						UVar23.y = this.floorY;
						UVar23.x = fVar18;
						UVar23.z = fVar4;
						UnityEngine_Transform.set_position(pUVar2,UVar23);
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar4 = (pUVar3.zeroVector).y;
						fVar17 = (pUVar3.zeroVector).z;
						(this.velocity).x = (pUVar3.zeroVector).x;
						(this.velocity).y = fVar4;
						(this.velocity).z = fVar17;
					}
					fVar4 = this.age;
					fVar17 = this.shrinkStart;
					fVar11 = this.shrinkTime;
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (1.0 - (fVar4 - fVar17) / fVar11 <= 0.0) {
						if (pUVar2 != null) {
							UnityEngine_Transform.set_localScale(pUVar2,this.baseScale);
							if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(this,null);
							if (!bVar1) {
								if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								__this_00 =  Wardraft_Effects_PrefabPool.owners;
							}
							return;
						}
					}
					else if (pUVar2 != null) {
						if (pcRam0000000005e1b368 == (code *)0x0) {
							pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b368)(pUVar2,&stack0xffffffffffffffd0);
						return;
					}
				}
			}
		}
		LAB_026c98a4:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		float fVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;

		this.drag = 0.05;
		this.angularDrag = 0.3;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar2.oneVector).y;
		fVar3 = (pUVar2.oneVector).z;
		(this.baseScale).x = (pUVar2.oneVector).x;
		(this.baseScale).y = fVar1;
		(this.baseScale).z = fVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

