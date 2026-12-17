// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public struct HandHold // TypeDefIndex: 677
{
	// Fields
	public HandGrabPoint point; // 0x0
	public Transform reference; // 0x8
	public Vector3 localPosition; // 0x10
	public Quaternion localRotation; // 0x1C
	public HandGrabber anchor; // 0x30

	// Methods

	public static HandHold At(HandGrabPoint point, Transform reference, HandGrabber anchor)
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		UnityEngine_Quaternion_StaticFields *pUVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_68;
		UnityEngine_Transform_o *pUStack_60;
		undefined8 uStack_58;
		float fStack_50;
		undefined4 uStack_4c;
		undefined4 uStack_48;
		undefined4 uStack_44;
		undefined4 uStack_40;
		undefined4 uStack_3c;
		Wardraft_Interaction_HandGrabber_o *pWStack_38;

		uStack_48 = 0;
		uStack_44 = 0;
		fStack_50 = 0.0;
		uStack_4c = 0;
		pWStack_38 = 0x0;
		uStack_40 = 0;
		uStack_3c = 0;
		uStack_58 = 0;
		pUStack_60 = 0x0;
		pWStack_68 = point;
		func_0x026009b8(&pWStack_68,point);
		pUStack_60 = reference;
		func_0x026009b8(&pUStack_60,reference);
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		uStack_58._0_4_ = (pUVar1.zeroVector).x;
		uStack_58._4_4_ = (pUVar1.zeroVector).y;
		fStack_50 = (pUVar1.zeroVector).z;
		pUVar2 = UnityEngine_Quaternion_TypeInfo.static_fields;
		uVar5 = (pUVar2.identityQuaternion).z;
		uVar6 = (pUVar2.identityQuaternion).w;
		uVar3 = (pUVar2.identityQuaternion).x;
		uVar4 = (pUVar2.identityQuaternion).y;
		uStack_4c = uVar3;
		uStack_48 = uVar4;
		uStack_44 = uVar5;
		uStack_40 = uVar6;
		pWStack_38 = anchor;
		func_0x026009b8(&pWStack_38,anchor);
		__return_storage_ptr__.anchor = pWStack_38;
		*(ulong *)&(__return_storage_ptr__.localPosition).z = CONCAT44(uStack_4c,fStack_50);
		(__return_storage_ptr__.localPosition).x = (float)(undefined4)uStack_58;
		(__return_storage_ptr__.localPosition).y = (float)uStack_58._4_4_;
		*(ulong *)&(__return_storage_ptr__.localRotation).w = CONCAT44(uStack_3c,uStack_40);
		(__return_storage_ptr__.localRotation).y = (float)uStack_48;
		(__return_storage_ptr__.localRotation).z = (float)uStack_44;
		__return_storage_ptr__.reference = pUStack_60;
		__return_storage_ptr__.point = pWStack_68;
		return;
	}
}

