// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class HeadFollow // TypeDefIndex: 496
{
	// Fields
	private float yaw; // 0x10
	private float pitch; // 0x14
	private bool init; // 0x18

	// Methods

	public void Place(Transform piece, Transform head, float distance, float rightDeg, float downDeg, float deadZone, float rate, float dt)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined4 in_register_00005044;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(piece,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(head,null);
			if (!bVar1) {
				if (head != null) {
					UVar8 = UnityEngine_Transform.get_forward(head);
					fVar2 = (float)func_0x05699b90(UVar8.x,CONCAT44(in_register_00005044,UVar8.z));
					fVar7 = UVar8.y;
					if (UVar8.y < -1.0) {
						fVar7 = -1.0;
					}
					fVar3 = (float)func_0x05699bc0(fVar7);
					fVar3 = fVar3 * -57.29578;
					fVar7 = fVar3;
					if (60.0 < fVar3) {
						fVar7 = 60.0;
					}
					if (fVar3 < -60.0) {
						fVar7 = -60.0;
					}
					if (this.init == false) {
						this.init = true;
						fVar3 = fVar2 * 57.29578;
						fVar4 = fVar7;
					}
					else {
						fVar3 = this.yaw;
						fVar4 = this.pitch;
					}
					fVar2 = fVar2 * 57.29578 - fVar3;
					fVar2 = fVar2 + (float)(int)(fVar2 / 360.0) * -360.0;
					fVar7 = fVar7 - fVar4;
					if (fVar2 < 0.0) {
						fVar2 = 0.0;
					}
					fVar5 = fVar2 + -360.0;
					if (fVar2 <= 180.0) {
						fVar5 = fVar2;
					}
					fVar2 = (float)func_0x05699b80(-rate * dt);
					fVar2 = 1.0 - fVar2;
					if (ABS(fVar5) <= deadZone) {
						fVar5 = fVar2 * fVar5 * 0.15;
					}
					else {
						fVar6 = deadZone;
						if (fVar5 < 0.0) {
							fVar6 = -deadZone;
						}
						fVar5 = fVar2 * (fVar5 - fVar6);
					}
					this.yaw = fVar3 + fVar5;
					if (ABS(fVar7) <= deadZone) {
						fVar6 = 0.15;
						fVar2 = fVar2 * fVar7;
					}
					else {
						if (fVar7 < 0.0) {
							deadZone = -deadZone;
						}
						fVar6 = fVar7 - deadZone;
					}
					fVar4 = fVar4 + fVar2 * fVar6;
					this.pitch = fVar4;
					UVar8.x = (fVar4 + downDeg) * 0.017453292;
					UVar8.y = (fVar3 + fVar5 + rightDeg) * 0.017453292;
					UVar8.z = 0.0;
					rotation = UnityEngine_Quaternion.Internal_FromEulerRad(UVar8);
					UVar8 = UnityEngine_Transform.get_position(head);
					UVar9 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
					UVar10 = UnityEngine_Transform.get_position(head);
					forward.y = (UVar8.y + UVar9.y * distance) - UVar10.y;
					forward.x = (UVar8.x + UVar9.x * distance) - UVar10.x;
					forward.z = (UVar8.z + UVar9.z * distance) - UVar10.z;
					UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
					if (piece != null) {
						if (pcRam0000000005e1b380 == (code *)0x0) {
							pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b380)(piece,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void Snap()
	{
		this.init = false;
		return;
	}

	public void .ctor()
	{
		return;
	}
}

