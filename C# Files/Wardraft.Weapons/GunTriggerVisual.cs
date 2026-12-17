// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class GunTriggerVisual : MonoBehaviour // TypeDefIndex: 120
{
	// Fields
	[SerializeField]
	private Gun gun; // 0x20
	[SerializeField]
	private Transform trigger; // 0x28
	[SerializeField]
	[Tooltip("Rotation at full pull (degrees, local). Positive X swings the bottom of the trigger back.")]
	private Vector3 pulledRotation; // 0x30
	[Tooltip("Movement at full pull (meters, local).")]
	[SerializeField]
	private Vector3 pulledOffset; // 0x3C
	private Quaternion restRotation; // 0x48
	private Vector3 restPosition; // 0x58
	private float shownPull; // 0x64

	// Methods

	private void Awake()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Quaternion_o UVar1;
		UnityEngine_Vector3_o UVar2;

		if (this.trigger != null) {
			UVar1 = UnityEngine_Transform.get_localRotation(this.trigger);
			__this_00 = this.trigger;
			(this.restRotation).x = UVar1.x;
			(this.restRotation).y = UVar1.y;
			(this.restRotation).z = UVar1.z;
			(this.restRotation).w = UVar1.w;
			if (__this_00 != null) {
				UVar2 = UnityEngine_Transform.get_localPosition(__this_00);
				(this.restPosition).x = UVar2.x;
				(this.restPosition).y = UVar2.y;
				(this.restPosition).z = UVar2.z;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		UnityEngine_Transform_o *pUVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		float fVar5;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o UVar12;
		float fVar6;

		if (this.gun != null) {
			fVar7 = this.gun._TriggerPull_k__BackingField;
			fVar8 = this.shownPull;
			fVar5 = ABS(fVar8);
			fVar6 = ABS(fVar7);
			if (ABS(fVar7) <= fVar5) {
				fVar6 = fVar5;
			}
			fVar4 = UnityEngine_Mathf.Epsilon * 8.0;
			fVar5 = fVar6 * 1e-06;
			if (fVar6 * 1e-06 <= fVar4) {
				fVar5 = fVar4;
			}
			if (ABS(fVar8 - fVar7) < fVar5) {
				return;
			}
			uVar2 = (this.pulledRotation).x;
			uVar3 = (this.pulledRotation).y;
			pUVar1 = this.trigger;
			fVar4 = (this.restRotation).x;
			fVar9 = (this.restRotation).y;
			fVar10 = (this.restRotation).z;
			fVar11 = (this.restRotation).w;
			euler.x = (float)uVar2 * fVar7 * 0.017453292;
			euler.z = fVar7 * (this.pulledRotation).z * 0.017453292;
			this.shownPull = fVar7;
			euler.y = (float)uVar3 * fVar7 * 0.017453292;
			UVar12 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			fVar5 = UVar12.w;
			fVar6 = UVar12.z;
			fVar8 = UVar12.y;
			fVar7 = UVar12.x;
			if (pUVar1 != null) {
				UVar12.w = ((fVar11 * fVar5 - fVar4 * fVar7) - fVar9 * fVar8) - fVar10 * fVar6;
				UVar12.z = (fVar4 * fVar8 + fVar11 * fVar6 + fVar10 * fVar5) - fVar9 * fVar7;
				UVar12.y = (fVar10 * fVar7 + fVar11 * fVar8 + fVar9 * fVar5) - fVar4 * fVar6;
				UVar12.x = (fVar9 * fVar6 + fVar11 * fVar7 + fVar4 * fVar5) - fVar10 * fVar8;
				UnityEngine_Transform.set_localRotation(pUVar1,UVar12);
				pUVar1 = this.trigger;
				if (pUVar1 != null) {
					if (pcRam0000000005e1b338 == (code *)0x0) {
						pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b338)(pUVar1,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;

		(this.pulledRotation).z = 0.0;
		(this.pulledRotation).x = 18.0;
		(this.pulledRotation).y = 0.0;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar3.zeroVector).x;
		fVar2 = (pUVar3.zeroVector).y;
		fVar4 = (pUVar3.zeroVector).z;
		this.shownPull = -1.0;
		(this.pulledOffset).x = fVar1;
		(this.pulledOffset).y = fVar2;
		(this.pulledOffset).z = fVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

