// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Environment
[RequireComponent(typeof(ParticleSystem))]
public class SnowFall : MonoBehaviour // TypeDefIndex: 709
{
	// Fields
	[SerializeField]
	private Vector3 offset; // 0x20
	private Transform cam; // 0x30

	// Methods

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o **ppUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o value;

		ppUVar2 = &this.cam;
		pUVar3 = *ppUVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return;
			}
			if (x == null) goto LAB_02888218;
			pUVar3 = UnityEngine_Component.get_transform(x);
			*ppUVar2 = pUVar3;
			func_0x026009b8(ppUVar2,pUVar3);
		}
		pUVar3 = UnityEngine_Component.get_transform(this);
		if (this.cam != null) {
			UVar4 = UnityEngine_Transform.get_position(this.cam);
			if (pUVar3 != null) {
				value.z = UVar4.z + (this.offset).z;
				value.y = UVar4.y + (this.offset).y;
				value.x = UVar4.x + (this.offset).x;
				UnityEngine_Transform.set_position(pUVar3,value);
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 != null) {
					if (pcRam0000000005e1b348 == (code *)0x0) {
						pcRam0000000005e1b348 = (code *)func_0x026009d0(&UNK_0118d6df /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b348)(pUVar3,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02888218:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		(this.offset).z = 0.0;
		(this.offset).x = 0.0;
		(this.offset).y = 4.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

