// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class CatwalkEnd : MonoBehaviour // TypeDefIndex: 591
{
	// Fields
	[Tooltip("Deck width (m).")]
	public float width; // 0x20

	// Methods

	private void OnDrawGizmos()
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o to;

		value.b = 1.0;
		value.a = 1.0;
		value.r = 1.0;
		value.g = 0.0;
		UnityEngine_Gizmos.set_color(value);
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			from = UnityEngine_Transform.get_position(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar2 = UnityEngine_Transform.get_position(pUVar1);
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 != null) {
					UVar3 = UnityEngine_Transform.get_forward(pUVar1);
					to.x = UVar2.x + UVar3.x * 0.8;
					to.y = UVar2.y + UVar3.y * 0.8;
					to.z = UVar2.z + UVar3.z * 0.8;
					UnityEngine_Gizmos.DrawLine(from,to);
					pUVar1 = UnityEngine_Component.get_transform(this);
					if (pUVar1 != null) {
						UnityEngine_Transform.get_position(pUVar1);
						if (pcRam0000000005e19eb0 == (code *)0x0) {
							pcRam0000000005e19eb0 = (code *)func_0x026009d0(&UNK_01176290 /* constant table: int[] {1953066581, 1735279993, 778399337, 1836738887} */);
						}
						(*pcRam0000000005e19eb0)(0x3e19999a,&stack0xffffffffffffffd0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.width = 1.6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

