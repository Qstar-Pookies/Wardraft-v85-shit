// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Photon.VR.Player
public class PhotonVRPlayerName : MonoBehaviour // TypeDefIndex: 1978
{
	// Fields
	[Tooltip("How high the text should be above the players head")]
	public float Offset; // 0x20
	public Transform Head; // 0x28

	// Methods

	private void Update()
	{
		undefined1 auVar1 [16];
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Network_FusionSession_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar9;
		UnityEngine_Quaternion_o UVar10;
		UnityEngine_Quaternion_o a;

		pUVar3 = UnityEngine_Component.get_transform(this);
		if (this.Head != null) {
			UVar7 = UnityEngine_Transform.get_position(this.Head);
			if (pUVar3 != null) {
				UVar8.z = UVar7.z + 0.0;
				UVar8.y = UVar7.y + this.Offset;
				UVar8.x = UVar7.x + 0.0;
				UnityEngine_Transform.set_position(pUVar3,UVar8);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (bVar2) {
					return;
				}
				if (x != null) {
					pUVar3 = x.Head;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
					if (bVar2) {
						return;
					}
					if (x.Head != null) {
						UVar7 = UnityEngine_Transform.get_position(x.Head);
						pUVar3 = UnityEngine_Component.get_transform(this);
						if (pUVar3 != null) {
							UVar8 = UnityEngine_Transform.get_position(pUVar3);
							fVar6 = UVar7.x - UVar8.x;
							fVar4 = UVar7.y - UVar8.y;
							fVar5 = UVar7.z - UVar8.z;
							UVar7.y = fVar4;
							UVar7.x = fVar6;
							UVar7.z = fVar5;
							UVar9 = UnityEngine_Quaternion.LookRotation(UVar7);
							forward.y = fVar4;
							forward.x = fVar6;
							forward.z = fVar5;
							UVar10 = UnityEngine_Quaternion.LookRotation(forward);
							pUVar3 = UnityEngine_Component.get_transform(this);
							__this_00 = UnityEngine_Component.get_transform(this);
							if (__this_00 != null) {
								a = UnityEngine_Transform.get_rotation(__this_00);
								fVar4 = UnityEngine_Time.get_deltaTime();
								auVar1._4_8_ = (ulong)(uint)UVar10.w << 0x20;
								auVar1._0_4_ = UVar9.y;
								auVar1._12_4_ = 0;
								UnityEngine_Quaternion.Slerp(a,(UnityEngine_Quaternion_o)(auVar1 << 0x20),fVar4 * 10.0);
								if (pUVar3 != null) {
									if (pcRam0000000005e1b348 == (code *)0x0) {
										pcRam0000000005e1b348 = (code *)func_0x026009d0(&UNK_0118d6df /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
									}
									(*pcRam0000000005e1b348)(pUVar3,&stack0xffffffffffffffd0);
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
		this.Offset = 0.17;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

