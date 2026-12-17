// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public class PhotonVRPlayerBody : MonoBehaviour // TypeDefIndex: 1
{
	// Fields
	public Transform Head; // 0x20
	public float Offset; // 0x28

	// Methods

	private void Update()
	{
		undefined1 auVar1 [16];
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Quaternion_o UVar3;
		UnityEngine_Quaternion_o UVar4;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (this.Head != null) {
			UVar3 = UnityEngine_Transform.get_rotation(this.Head);
			if (this.Head != null) {
				UVar4 = UnityEngine_Transform.get_rotation(this.Head);
				if (pUVar2 != null) {
					auVar1._4_8_ = (ulong)(uint)UVar4.w << 0x20;
					auVar1._0_4_ = UVar3.y;
					auVar1._12_4_ = 0;
					UnityEngine_Transform.set_rotation(pUVar2,(UnityEngine_Quaternion_o)(auVar1 << 0x20));
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (this.Head != null) {
						UnityEngine_Transform.get_position(this.Head);
						if (this.Head != null) {
							UnityEngine_Transform.get_position(this.Head);
							if (this.Head != null) {
								UnityEngine_Transform.get_position(this.Head);
								if (pUVar2 != null) {
									if (pcRam0000000005e1b328 == (code *)0x0) {
										pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
									}
									(*pcRam0000000005e1b328)(pUVar2,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
					}
				}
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

