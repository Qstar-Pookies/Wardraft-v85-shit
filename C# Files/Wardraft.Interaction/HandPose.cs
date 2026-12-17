// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[CreateAssetMenu(menuName = "WARDRAFT/Hand Pose", fileName = "HandPose")]
public class HandPose : ScriptableObject // TypeDefIndex: 670
{
	// Fields
	[Tooltip("Thumb. Spread + = swings across the palm toward the fingers. Knuckle (X) + = rolls the thumb down toward the palm side.")]
	public FingerPose thumb; // 0x18
	[Tooltip("Index / trigger finger with the trigger released.")]
	public FingerPose index; // 0x2C
	[Tooltip("On = the index finger blends to 'Index Pulled' as you pull the trigger (guns). Off = it stays at 'Index'.")]
	public bool indexFollowsTrigger; // 0x40
	[Tooltip("Index finger with the trigger fully pulled. Only used if 'Index Follows Trigger' is on.")]
	public FingerPose indexPulled; // 0x44
	[Tooltip("Back finger (the rest of the hand). Wraps around grips.")]
	public FingerPose grip; // 0x58

	// Methods

	public FingerPose Index(float trigger)
	{
		bool bVar1;
		undefined8 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		float fVar11;

		if (this.indexFollowsTrigger != false) {
			uVar2 = *(undefined8 *)&(this.index).curl.z;
			uVar3 = (this.index).curl.x;
			uVar4 = (this.index).curl.y;
			fVar7 = (this.index).twist;
			uVar10 = *(undefined8 *)&(this.indexPulled).curl.z;
			uVar8 = (this.indexPulled).curl.x;
			uVar9 = (this.indexPulled).curl.y;
			fVar11 = (this.indexPulled).twist;
			bVar1 = trigger < 0.0;
			if (1.0 < trigger) {
				trigger = 1.0;
			}
			if (bVar1) {
				trigger = 0.0;
			}
			if (trigger <= 0.0) {
				trigger = 0.0;
			}
			fVar5 = (float)uVar2;
			fVar6 = (float)((ulong)uVar2 >> 0x20);
			*(ulong *)&(__return_storage_ptr__.curl).z = CONCAT44(fVar6 + ((float)((ulong)uVar10 >> 0x20) - fVar6) * trigger, fVar5 + ((float)uVar10 - fVar5) * trigger);
			(__return_storage_ptr__.curl).x = (float)uVar3 + ((float)uVar8 - (float)uVar3) * trigger;
			(__return_storage_ptr__.curl).y = (float)uVar4 + ((float)uVar9 - (float)uVar4) * trigger;
			__return_storage_ptr__.twist = fVar7 + trigger * (fVar11 - fVar7);
			return;
		}
		uVar2 = *(undefined8 *)&(this.index).curl.z;
		fVar7 = (this.index).curl.x;
		fVar11 = (this.index).curl.y;
		__return_storage_ptr__.twist = (this.index).twist;
		*(undefined8 *)&(__return_storage_ptr__.curl).z = uVar2;
		(__return_storage_ptr__.curl).x = fVar7;
		(__return_storage_ptr__.curl).y = fVar11;
		return;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

