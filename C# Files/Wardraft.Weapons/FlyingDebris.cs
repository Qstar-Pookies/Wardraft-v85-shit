// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class FlyingDebris : MonoBehaviour // TypeDefIndex: 98
{
	// Fields
	public Vector3 velocity; // 0x20
	public Vector3 spin; // 0x2C
	private float age; // 0x38

	// Methods

	private void Update()
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_GameObject_o *pUVar2;
		float fVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o value;

		fVar3 = UnityEngine_Time.get_deltaTime();
		uVar6 = (this.velocity).x;
		uVar7 = (this.velocity).y;
		fVar8 = (this.velocity).z;
		this.age = fVar3 + this.age;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar9 = UnityEngine_Physics.get_gravity();
		(this.velocity).x = (float)uVar6 + UVar9.x * fVar3;
		(this.velocity).y = (float)uVar7 + UVar9.y * fVar3;
		(this.velocity).z = fVar8 + fVar3 * UVar9.z;
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar9 = UnityEngine_Transform.get_position(pUVar1);
			value.x = UVar9.x + fVar3 * (this.velocity).x;
			value.y = UVar9.y + fVar3 * (this.velocity).y;
			value.z = UVar9.z + fVar3 * (this.velocity).z;
			UnityEngine_Transform.set_position(pUVar1,value);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				uVar4 = (this.spin).x;
				uVar5 = (this.spin).y;
				UnityEngine_Transform.Rotate(pUVar1,fVar3 * (float)uVar4 * 57.29578,fVar3 * (float)uVar5 * 57.29578, fVar3 * (this.spin).z * 57.29578,0);
				if (2.5 < this.age) {
					pUVar2 = UnityEngine_Component.get_gameObject(this);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pcRam0000000005e1af70 == (code *)0x0) {
						pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
					}
					(*pcRam0000000005e1af70)(0,pUVar2);
					return;
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

