// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class ClimbOpening : MonoBehaviour // TypeDefIndex: 592
{
	// Fields
	public string floorName; // 0x20
	public Vector2 size; // 0x28
	[Tooltip("Edge gap (climb up the floor's edge) instead of a hole in the floor.")]
	public bool edgeGap; // 0x30

	// Methods

	private void OnDrawGizmos()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Color_o value;
		float afStack_30 [4];
		float fStack_20;
		float fStack_1c;
		float fStack_18;

		value.b = 1.0;
		value.a = 1.0;
		value.r = 0.0;
		value.g = 1.0;
		UnityEngine_Gizmos.set_color(value);
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar1 = UnityEngine_Transform.get_position(__this_00);
			fStack_18 = UVar1.z;
			fStack_1c = UVar1.y;
			fStack_20 = UVar1.x;
			afStack_30[0] = (this.size).x;
			afStack_30[2] = (this.size).y;
			afStack_30[1] = 0.05;
			if (pcRam0000000005e19ec0 == (code *)0x0) {
				pcRam0000000005e19ec0 = (code *)func_0x026009d0(&UNK_01184d7e /* constant table: int[] {1953066581, 1735279993, 778399337, 1836738887} */);
			}
			(*pcRam0000000005e19ec0)(&fStack_20,afStack_30);
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		(this.size).x = 1.6;
		(this.size).y = 1.6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

