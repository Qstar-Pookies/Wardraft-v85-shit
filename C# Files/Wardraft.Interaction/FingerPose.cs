// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[Serializable]
public struct FingerPose // TypeDefIndex: 669
{
	// Fields
	[Tooltip("Bend of each joint toward the palm: X = knuckle (base), Y = middle joint, Z = tip joint. Negative = bends backwards.")]
	public Vector3 curl; // 0x0
	[Tooltip("Sideways swing at the base joint. Fingers: + = toward the thumb. Thumb: + = toward the other fingers (across the palm).")]
	public float spread; // 0xC
	[Tooltip("Rolls the whole finger around its own base bone (mostly for the thumb: changes which way its joints bend).")]
	public float twist; // 0x10

	// Methods

	public void .ctor(float knuckle, float middle, float tip, float spread = 0, float twist = 0)
	{
		(this.curl).x = knuckle;
		(this.curl).y = middle;
		(this.curl).z = tip;
		this.spread = spread;
		this.twist = twist;
		return;
	}

	public static FingerPose Lerp(FingerPose a, FingerPose b, float t)
	{
		bool bVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined8 uVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined8 uVar9;
		float fVar10;
		float fVar11;

		uVar5 = *(undefined8 *)&(a.curl).z;
		uVar2 = (a.curl).x;
		uVar3 = (a.curl).y;
		uVar9 = *(undefined8 *)&(b.curl).z;
		uVar7 = (b.curl).x;
		uVar8 = (b.curl).y;
		fVar10 = a.twist;
		fVar11 = b.twist;
		bVar1 = t < 0.0;
		if (1.0 < t) {
			t = 1.0;
		}
		if (bVar1) {
			t = 0.0;
		}
		fVar4 = (float)uVar5;
		fVar6 = (float)((ulong)uVar5 >> 0x20);
		*(ulong *)&(__return_storage_ptr__.curl).z = CONCAT44(fVar6 + ((float)((ulong)uVar9 >> 0x20) - fVar6) * t, fVar4 + ((float)uVar9 - fVar4) * t);
		(__return_storage_ptr__.curl).x = (float)uVar2 + ((float)uVar7 - (float)uVar2) * t;
		(__return_storage_ptr__.curl).y = (float)uVar3 + ((float)uVar8 - (float)uVar3) * t;
		__return_storage_ptr__.twist = fVar10 + t * (fVar11 - fVar10);
		return;
	}
}

