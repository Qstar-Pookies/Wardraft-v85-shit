// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class LightMarker : MonoBehaviour // TypeDefIndex: 603
{
	// Fields
	public LightKind kind; // 0x20
	public Color color; // 0x24
	public float range; // 0x34
	public float intensity; // 0x38
	[Tooltip("Map-local direction the fixture faces (ceiling lamp = down, wall / garage lamp = out of the wall): its glow is only seen from that side (2026-11-09).")]
	public Vector3 mountNormal; // 0x3C

	// Methods

	private void OnDrawGizmos()
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_o center;

		UnityEngine_Gizmos.set_color(this.color);
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			center = UnityEngine_Transform.get_position(pUVar1);
			UnityEngine_Gizmos.DrawWireSphere(center,0.2);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.get_position(pUVar1);
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 != null) {
					UnityEngine_Transform.get_position(pUVar1);
					if (pcRam0000000005e19ea8 == (code *)0x0) {
						pcRam0000000005e19ea8 = (code *)func_0x026009d0(&UNK_0115c2e0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1836738887} */);
					}
					(*pcRam0000000005e19ea8)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		float fVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;

		(this.color).b = 0.52;
		(this.color).a = 1.0;
		(this.color).r = 1.0;
		(this.color).g = 0.78;
		this.range = 7.0;
		this.intensity = 1.2;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar2.downVector).y;
		fVar3 = (pUVar2.downVector).z;
		(this.mountNormal).x = (pUVar2.downVector).x;
		(this.mountNormal).y = fVar1;
		(this.mountNormal).z = fVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

