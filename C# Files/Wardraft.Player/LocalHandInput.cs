// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum LocalHandInput.HoldAnchor // TypeDefIndex: 222
{
	// Fields
	public byte value__; // 0x0
	public const LocalHandInput.HoldAnchor None = 0;
	public const LocalHandInput.HoldAnchor OwnHand = 1;
	public const LocalHandInput.HoldAnchor OtherHand = 2;
}

// Namespace: 
public struct LocalHandInput.NetworkHold // TypeDefIndex: 223
{
	// Fields
	public LocalHandInput.HoldAnchor anchor; // 0x0
	public Vector3 localPosition; // 0x4
	public Quaternion localRotation; // 0x10
}

// Namespace: 
public sealed class LocalHandInput.CableHoldProvider : MulticastDelegate // TypeDefIndex: 224
{
	// Methods

	public void .ctor(object object, IntPtr method)
	{
		char cVar1;
		ulong uVar2;
		undefined8 uVar3;
		longlong lVar4;

		lVar4 = *(longlong *)(method + 8);
		this.method = method;
		this.method_ptr = lVar4;
		this.m_target = object;
		func_0x026009b8();
		cVar1 = *(char *)(method + 0x52);
		this.method_code = (longlong)this;
		uVar2 = func_0x02600af4(method);
		if ((uVar2 & 1) == 0) {
			if (object == null) {
				uVar3 = func_0x02600ca4(0,&UNK_0118131d /* constant table: int[] {1701602628, 1702125927, 544175136, 1763733089} */);
				FUN_02600b5c(uVar3,0);
			}
		}
		else if (cVar1 == '\x04') {
			this.invoke_impl = (longlong)&UNK_02293088 /* constant table: int[] {-113244154, 301989920, -1442708511, -1442642974} */;
			goto LAB_02b9e570;
		}
		this.invoke_impl = this.method_ptr;
		this.method_code = (longlong)this.m_target;
		LAB_02b9e570:
		this.extra_arg = (longlong)&UNK_0229300c /* constant table: int[] {-132378626, -1459527688, -1459464202, -1459400716} */;
		return;
	}

	public virtual bool Invoke(bool isLeft, out Vector3 worldPos, out Quaternion worldRot, out HandPose pose)
	{
		undefined1 uVar1;

		uVar1 = (*(code *)this.invoke_impl)(this.method_code,isLeft);
		return (bool)uVar1;
	}

	public virtual IAsyncResult BeginInvoke(bool isLeft, out Vector3 worldPos, out Quaternion worldRot, out HandPose pose, AsyncCallback callback, object object)
	{
		System_IAsyncResult_o *pSVar1;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		Wardraft_Interaction_HandPose_o *pWStack_78;
		undefined8 uStack_70;
		undefined1 auStack_54 [4];

		auStack_54[0] = isLeft;
		uStack_70 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		pWStack_78 = 0x0;
		uStack_80 = 0;
		uStack_90 = func_0x02600b74(bool_TypeInfo,auStack_54);
		uStack_88 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,worldPos);
		uStack_80 = func_0x02600b74(UnityEngine_Quaternion_TypeInfo,worldRot);
		pWStack_78 = *pose;
		pSVar1 = func_0x026009c8(this,&uStack_90,callback,object);
		return pSVar1;
	}

	public virtual bool EndInvoke(out Vector3 worldPos, out Quaternion worldRot, out HandPose pose, IAsyncResult result)
	{
		long lVar1;
		undefined1 *puVar2;
		UnityEngine_Vector3_o *pUStack_28;
		UnityEngine_Quaternion_o *pUStack_20;
		Wardraft_Interaction_HandPose_o **ppWStack_18;

		pUStack_28 = worldPos;
		pUStack_20 = worldRot;
		ppWStack_18 = pose;
		lVar1 = func_0x026009cc(result,&pUStack_28);
		if (lVar1 != 0) {
			puVar2 = (undefined1 *)func_0x02600b78();
			return (bool)*puVar2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Player
[DefaultExecutionOrder(900)]
public class LocalHandInput : MonoBehaviour // TypeDefIndex: 225
{
	// Fields
	[SerializeField]
	private PlayerModelRig rig; // 0x20
	[Tooltip("Thumb closes with the grip button this much.")]
	[Header("Empty hand")]
	[Range(0, 1)]
	public float thumbWithGrip; // 0x28
	private HandGrabber left; // 0x30
	private HandGrabber right; // 0x38
	private LocalHandInput.NetworkHold leftHold; // 0x40
	private LocalHandInput.NetworkHold rightHold; // 0x60
	private object leftPinchItem; // 0x80
	private object rightPinchItem; // 0x88
	private Quaternion leftPinchGrabRot; // 0x90
	private Quaternion rightPinchGrabRot; // 0xA0
	public static Func<bool, HandPose> HeldPoseOverride; // 0x0
	public static LocalHandInput.CableHoldProvider CableHold; // 0x8
	private readonly Transform[] recoilRef; // 0xB0
	private readonly GunRecoil[] recoilOf; // 0xB8

	// Properties
	public PlayerModelRig Rig { get; }

	// Methods

	public void Init(HandGrabber leftHand, HandGrabber rightHand)
	{
		this.left = leftHand;
		func_0x026009b8();
		this.right = rightHand;
		func_0x026009b8(&this.right,rightHand);
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(this,1);
		return;
	}

	public LocalHandInput.NetworkHold GetNetworkHold(bool isLeft)
	{
		Wardraft_Player_LocalHandInput_NetworkHold_o *pWVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		byte bVar7;
		undefined3 uVar8;
		float fVar9;

		pWVar1 = &this.leftHold;
		if (!isLeft) {
			pWVar1 = &this.rightHold;
		}
		fVar6 = (pWVar1.localPosition).z;
		bVar7 = pWVar1.anchor;
		uVar8 = *(undefined3 *)&pWVar1.field_0x1;
		fVar9 = (pWVar1.localPosition).x;
		fVar2 = (pWVar1.localRotation).z;
		fVar3 = (pWVar1.localRotation).w;
		fVar4 = (pWVar1.localRotation).x;
		fVar5 = (pWVar1.localRotation).y;
		(__return_storage_ptr__.localPosition).y = (pWVar1.localPosition).y;
		(__return_storage_ptr__.localPosition).z = fVar6;
		__return_storage_ptr__.anchor = bVar7;
		*(undefined3 *)&__return_storage_ptr__.field_0x1 = uVar8;
		(__return_storage_ptr__.localPosition).x = fVar9;
		(__return_storage_ptr__.localRotation).z = fVar2;
		(__return_storage_ptr__.localRotation).w = fVar3;
		(__return_storage_ptr__.localRotation).x = fVar4;
		(__return_storage_ptr__.localRotation).y = fVar5;
		return;
	}

	public PlayerModelRig get_Rig()
	{
		return this.rig;
	}

	private void Reset()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_PlayerModelRig_o *pWVar4;
		Wardraft_Player_PlayerModelRig_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
		ppWVar5 = &this.rig;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *hand;
		Wardraft_Interaction_HandGrabber_o *otherHand;
		MethodInfo *in_x4;
		Wardraft_Player_PlayerModelRig_o *x;
		Wardraft_Player_LocalHandInput_NetworkHold_o WStack_80;
		Wardraft_Player_LocalHandInput_NetworkHold_o WStack_60;
		Wardraft_Player_LocalHandInput_NetworkHold_o WStack_40;

		x = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		otherHand = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			Wardraft_Player_LocalHandInput.Drive(&WStack_60,this,this.left,otherHand,true,in_x4);
			WStack_40.localPosition.y = WStack_60.localPosition.y;
			WStack_40.localPosition.z = WStack_60.localPosition.z;
			WStack_40.anchor = WStack_60.anchor;
			WStack_40._1_3_ = WStack_60._1_3_;
			WStack_40.localPosition.x = WStack_60.localPosition.x;
			WStack_40.localRotation.z = WStack_60.localRotation.z;
			WStack_40.localRotation.w = WStack_60.localRotation.w;
			WStack_40.localRotation.x = WStack_60.localRotation.x;
			WStack_40.localRotation.y = WStack_60.localRotation.y;
			hand = this.right;
			(this.leftHold).localPosition.y = WStack_60.localPosition.y;
			(this.leftHold).localPosition.z = WStack_60.localPosition.z;
			(this.leftHold).anchor = WStack_60.anchor;
			*(undefined3 *)&(this.leftHold).field_0x1 = WStack_60._1_3_;
			(this.leftHold).localPosition.x = WStack_60.localPosition.x;
			(this.leftHold).localRotation.z = WStack_60.localRotation.z;
			(this.leftHold).localRotation.w = WStack_60.localRotation.w;
			(this.leftHold).localRotation.x = WStack_60.localRotation.x;
			(this.leftHold).localRotation.y = WStack_60.localRotation.y;
			Wardraft_Player_LocalHandInput.Drive(&WStack_80,this,hand,otherHand,false,in_x4);
			(this.rightHold).localPosition.y = WStack_80.localPosition.y;
			(this.rightHold).localPosition.z = WStack_80.localPosition.z;
			(this.rightHold).anchor = WStack_80.anchor;
			*(undefined3 *)&(this.rightHold).field_0x1 = WStack_80._1_3_;
			(this.rightHold).localPosition.x = WStack_80.localPosition.x;
			(this.rightHold).localRotation.z = WStack_80.localRotation.z;
			(this.rightHold).localRotation.w = WStack_80.localRotation.w;
			(this.rightHold).localRotation.x = WStack_80.localRotation.x;
			(this.rightHold).localRotation.y = WStack_80.localRotation.y;
		}
		return;
	}

	private LocalHandInput.NetworkHold Drive(HandGrabber hand, HandGrabber otherHand, bool isLeft)
	{
		Il2CppObject **ppIVar1;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o *pWVar3;
		undefined8 uVar4;
		undefined2 uVar5;
		undefined1 uVar6;
		Wardraft_Interaction_HandGrabPoint_o *pWVar7;
		bool bVar8;
		bool bVar9;
		long *plVar10;
		undefined8 *puVar11;
		Wardraft_Interaction_HandPose_o *pWVar12;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Weapons_GunRecoil_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Quaternion_o *pUVar14;
		UnityEngine_Quaternion_o *pUVar15;
		UnityEngine_Quaternion_StaticFields *pUVar16;
		Wardraft_Player_PlayerModelRig_o *pWVar17;
		long lVar18;
		Wardraft_Player_LocalHandInput_CableHoldProvider_o *pWVar19;
		System_Func_bool__HandPose__o *pSVar20;
		Wardraft_Interaction_HandPose_o **ppWVar21;
		ulong uVar22;
		int *piVar23;
		Wardraft_Player_FingerCurl_o *__this_01;
		undefined4 uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		UnityEngine_Quaternion_o UVar51;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Vector3_o pinchWorld;
		UnityEngine_Quaternion_o controllerRotation;
		float fStack_248;
		float fStack_244;
		float fStack_240;
		float fStack_23c;
		float fStack_238;
		UnityEngine_Matrix4x4_o UStack_1b0;
		UnityEngine_Quaternion_o UStack_170;
		UnityEngine_Vector3_o UStack_160;
		undefined8 uStack_150;
		UnityEngine_Transform_o *pUStack_148;
		UnityEngine_Vector3_o UStack_140;
		float fStack_134;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		undefined4 uStack_124;
		Wardraft_Interaction_HandPose_o *pWStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		float fStack_f8;
		undefined2 uStack_f4;
		undefined1 uStack_f2;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_f0;
		UnityEngine_Transform_o *pUStack_e8;
		undefined1 auStack_e0 [8];
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		Wardraft_Interaction_HandGrabber_o *pWStack_c0;
		undefined8 uStack_b0;
		UnityEngine_Transform_o *pUStack_a8;
		byte bStack_54;

		pUVar14 = (ulong)isLeft;
		pUVar15 = pUVar14;
		pUStack_a8 = 0x0;
		uStack_b0 = 0;
		pWStack_c0 = 0x0;
		fStack_f8 = 0.0;
		uStack_108 = 0;
		uStack_100 = 0;
		pWStack_118 = 0x0;
		uStack_110 = 0;
		UStack_160.z = 0.0;
		UStack_170.z = 0.0;
		UStack_170.w = 0.0;
		UStack_160.x = 0.0;
		UStack_160.y = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		uStack_d8 = 0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		uStack_c8 = 0;
		uStack_d0 = 0;
		pUStack_e8 = 0x0;
		pWStack_f0 = 0x0;
		UStack_140.z = 0.0;
		fStack_134 = 0.0;
		UStack_140.x = 0.0;
		UStack_140.y = 0.0;
		fStack_128 = 0.0;
		uStack_124 = 0;
		fStack_130 = 0.0;
		fStack_12c = 0.0;
		pUStack_148 = 0x0;
		uStack_150 = 0;
		UStack_1b0.m22 = 0.0;
		UStack_1b0.m32 = 0.0;
		UStack_1b0.m02 = 0.0;
		UStack_1b0.m12 = 0.0;
		UStack_1b0.m23 = 0.0;
		UStack_1b0.m33 = 0.0;
		UStack_1b0.m03 = 0.0;
		UStack_1b0.m13 = 0.0;
		UStack_1b0.m20 = 0.0;
		UStack_1b0.m30 = 0.0;
		UStack_1b0.m00 = 0.0;
		UStack_1b0.m10 = 0.0;
		UStack_1b0.m21 = 0.0;
		UStack_1b0.m31 = 0.0;
		UStack_1b0.m01 = 0.0;
		UStack_1b0.m11 = 0.0;
		if (this.rig == null) goto LAB_02b9e1b0;
		lVar18 = 0x60;
		if (!isLeft) {
			lVar18 = 0x68;
		}
		__this_01 = *(Wardraft_Player_FingerCurl_o **)((long)&this.rig.klass + lVar18);
		pUStack_a8 = 0x0;
		uStack_b0 = 0;
		uStack_f4 = 0;
		uStack_f2 = 0;
		uVar6 = uStack_f2;
		uVar5 = uStack_f4;
		pUVar16 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar42 = (pUVar16.identityQuaternion).x;
		fVar40 = (pUVar16.identityQuaternion).y;
		fVar38 = (pUVar16.identityQuaternion).z;
		fVar35 = (pUVar16.identityQuaternion).w;
		bStack_54 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar8) {
			pWVar17 = this.rig;
			if (pWVar17 == null) goto LAB_02b9e1b0;
			if (isLeft) {
				(pWVar17.leftOverride).localPosition.x = 0.0;
				(pWVar17.leftOverride).localPosition.y = 0.0;
				(pWVar17.leftOverride).localRotation.y = 0.0;
				(pWVar17.leftOverride).localRotation.z = 0.0;
				(pWVar17.leftOverride).reference = pUStack_a8;
				*(undefined8 *)&pWVar17.leftOverride = uStack_b0;
				*(undefined8 *)&(pWVar17.leftOverride).localPosition.z = 0;
				*(undefined8 *)&(pWVar17.leftOverride).localRotation.w = 0;
				pWVar3 = &pWVar17.leftOverride;
			}
			else {
				pWVar3 = &pWVar17.rightOverride;
				(pWVar17.rightOverride).localPosition.x = 0.0;
				(pWVar17.rightOverride).localPosition.y = 0.0;
				(pWVar17.rightOverride).localRotation.y = 0.0;
				(pWVar17.rightOverride).localRotation.z = 0.0;
				(pWVar17.rightOverride).reference = pUStack_a8;
				*(undefined8 *)&pWVar17.rightOverride = uStack_b0;
				*(undefined8 *)&(pWVar17.rightOverride).localPosition.z = 0;
				*(undefined8 *)&(pWVar17.rightOverride).localRotation.w = 0;
			}
			func_0x026009b8(&pWVar3.reference,0);
		LAB_02b9d4e4:
			__return_storage_ptr__.anchor = 0;
			(__return_storage_ptr__.localPosition).y = 0.0;
			(__return_storage_ptr__.localPosition).z = 0.0;
			(__return_storage_ptr__.localPosition).x = 0.0;
			(__return_storage_ptr__.localRotation).x = fVar42;
			(__return_storage_ptr__.localRotation).y = fVar40;
			__return_storage_ptr__.field_0x3 = uVar6;
			*(undefined2 *)&__return_storage_ptr__.field_0x1 = uVar5;
			(__return_storage_ptr__.localRotation).z = fVar38;
			goto LAB_02b9e17c;
		}
		if (hand == null) goto LAB_02b9e1b0;
		if (hand._Held_k__BackingField == null) {
			lVar18 = 0x80;
			ppIVar1 = &this.leftPinchItem;
			if (!isLeft) {
				lVar18 = 0x88;
				ppIVar1 = &this.rightPinchItem;
			}
			*(undefined8 *)((long)&this.klass + lVar18) = 0;
			func_0x026009b8(ppIVar1,0);
			pWVar19 = Wardraft_Player_LocalHandInput.CableHold;
			if ((pWVar19 != null) && (uVar22 = (*(code *)pWVar19.invoke_impl) (pWVar19.method_code,isLeft,&uStack_100,&uStack_110,&pWStack_118, pWVar19.method), (uVar22 & 1) != 0)) {
				pUVar13 = UnityEngine_Component.get_transform(hand);
				UStack_140.z = 0.0;
				fStack_134 = 0.0;
				UStack_140.x = 0.0;
				UStack_140.y = 0.0;
				fStack_128 = 0.0;
				uStack_124 = 0;
				fStack_130 = 0.0;
				fStack_12c = 0.0;
				uStack_150 = 1;
				pUStack_148 = pUVar13;
				func_0x026009b8((ulong)&uStack_150 | 8,pUVar13);
				if (pUVar13 != null) {
					UVar52.z = fStack_f8;
					UVar52.x = (float)(undefined4)uStack_100;
					UVar52.y = (float)uStack_100._4_4_;
					UVar52 = UnityEngine_Transform.InverseTransformPoint(pUVar13,UVar52);
					UStack_140.z = UVar52.z;
					UStack_140._0_8_ = UVar52._0_8_;
					UVar51 = UnityEngine_Transform.get_rotation(pUVar13);
					UVar51 = UnityEngine_Quaternion.Inverse(UVar51);
					fVar40 = UStack_140.z;
					fVar25 = UVar51.w;
					fVar42 = UVar51.z;
					fVar38 = UVar51.y;
					fVar35 = UVar51.x;
					pUStack_a8 = pUStack_148;
					uStack_b0 = uStack_150;
					fVar36 = (fVar38 * (float)uStack_108 + fVar25 * (float)uStack_110 + fVar35 * uStack_108._4_4_) - fVar42 * uStack_110._4_4_;
					fVar32 = (fVar42 * (float)uStack_110 + fVar25 * uStack_110._4_4_ + fVar38 * uStack_108._4_4_) - fVar35 * (float)uStack_108;
					fVar30 = (fVar35 * uStack_110._4_4_ + fVar25 * (float)uStack_108 + fVar42 * uStack_108._4_4_) - fVar38 * (float)uStack_110;
					fVar42 = ((fVar25 * uStack_108._4_4_ - fVar35 * (float)uStack_110) - fVar38 * uStack_110._4_4_) - fVar42 * (float)uStack_108;
					fVar35 = UStack_140.x;
					fVar38 = UStack_140.y;
					pWVar17 = this.rig;
					fStack_134 = fVar36;
					fStack_130 = fVar32;
					fStack_12c = fVar30;
					fStack_128 = fVar42;
					if (pWVar17 != null) {
						if (isLeft) {
							(pWVar17.leftOverride).localPosition.x = UStack_140.x;
							pWVar3 = &pWVar17.leftOverride;
							(pWVar17.leftOverride).reference = pUStack_148;
							*(undefined8 *)&pWVar17.leftOverride = uStack_150;
							(pWVar17.leftOverride).localPosition.y = UStack_140.y;
							(pWVar17.leftOverride).localPosition.z = UStack_140.z;
							(pWVar17.leftOverride).localRotation.x = fVar36;
							(pWVar17.leftOverride).localRotation.y = fVar32;
							(pWVar17.leftOverride).localRotation.z = fVar30;
							(pWVar17.leftOverride).localRotation.w = fVar42;
							*(undefined4 *)&(pWVar17.leftOverride).field_0x2c = uStack_124;
						}
						else {
							pWVar3 = &pWVar17.rightOverride;
							(pWVar17.rightOverride).localPosition.x = UStack_140.x;
							(pWVar17.rightOverride).reference = pUStack_148;
							*(undefined8 *)&pWVar17.rightOverride = uStack_150;
							(pWVar17.rightOverride).localPosition.y = UStack_140.y;
							(pWVar17.rightOverride).localPosition.z = UStack_140.z;
							(pWVar17.rightOverride).localRotation.x = fVar36;
							(pWVar17.rightOverride).localRotation.y = fVar32;
							(pWVar17.rightOverride).localRotation.z = fVar30;
							(pWVar17.rightOverride).localRotation.w = fVar42;
							*(undefined4 *)&(pWVar17.rightOverride).field_0x2c = uStack_124;
						}
						func_0x026009b8(&pWVar3.reference,0);
						pWVar12 = pWStack_118;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Object.op_Inequality(pWVar12,null);
						if (bVar8) {
							ppWVar21 = &pWStack_118;
						}
						else {
							if (this.rig == null) goto LAB_02b9e1b0;
							ppWVar21 = &this.rig.emptyFistPose;
						}
						if (__this_01 != null) {
							Wardraft_Player_FingerCurl.SetHeld(__this_01,*ppWVar21,0.0);
							(__return_storage_ptr__.localPosition).x = fVar35;
							(__return_storage_ptr__.localPosition).y = fVar38;
							(__return_storage_ptr__.localPosition).z = fVar40;
							(__return_storage_ptr__.localRotation).x = fVar36;
							(__return_storage_ptr__.localRotation).y = fVar32;
							(__return_storage_ptr__.localRotation).z = fVar30;
							__return_storage_ptr__.anchor = 1;
							__return_storage_ptr__.field_0x3 = uVar6;
							*(undefined2 *)&__return_storage_ptr__.field_0x1 = uVar5;
							(__return_storage_ptr__.localRotation).w = fVar42;
							return;
						}
					}
				}
				goto LAB_02b9e1b0;
			}
			pWVar17 = this.rig;
			if (pWVar17 == null) goto LAB_02b9e1b0;
			if (isLeft) {
				(pWVar17.leftOverride).localPosition.x = 0.0;
				(pWVar17.leftOverride).localPosition.y = 0.0;
				(pWVar17.leftOverride).localRotation.y = 0.0;
				(pWVar17.leftOverride).localRotation.z = 0.0;
				(pWVar17.leftOverride).reference = pUStack_a8;
				*(undefined8 *)&pWVar17.leftOverride = uStack_b0;
				*(undefined8 *)&(pWVar17.leftOverride).localPosition.z = 0;
				*(undefined8 *)&(pWVar17.leftOverride).localRotation.w = 0;
				pWVar3 = &pWVar17.leftOverride;
			}
			else {
				pWVar3 = &pWVar17.rightOverride;
				(pWVar17.rightOverride).localPosition.x = 0.0;
				(pWVar17.rightOverride).localPosition.y = 0.0;
				(pWVar17.rightOverride).localRotation.y = 0.0;
				(pWVar17.rightOverride).localRotation.z = 0.0;
				(pWVar17.rightOverride).reference = pUStack_a8;
				*(undefined8 *)&pWVar17.rightOverride = uStack_b0;
				*(undefined8 *)&(pWVar17.rightOverride).localPosition.z = 0;
				*(undefined8 *)&(pWVar17.rightOverride).localRotation.w = 0;
			}
			func_0x026009b8(&pWVar3.reference,0);
			pSVar20 = Wardraft_Player_LocalHandInput.HeldPoseOverride;
			if (pSVar20 == null) {
				pWVar12 = 0x0;
			}
			else {
				pWVar12 =  (*(code *)pSVar20.invoke_impl)(pSVar20.method_code,isLeft,pSVar20.method);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar8) {
				if (__this_01 == null) goto LAB_02b9e1b0;
				Wardraft_Player_FingerCurl.SetHeld(__this_01,pWVar12,0.0);
			}
			else {
				if (__this_01 == null) goto LAB_02b9e1b0;
				Wardraft_Player_FingerCurl.SetEmpty(__this_01,hand._GripValue_k__BackingField * this.thumbWithGrip, hand._RawTriggerValue_k__BackingField,hand._GripValue_k__BackingField);
			}
			goto LAB_02b9d4e4;
		}
		pWStack_c0 = 0x0;
		uStack_d8 = 0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		uStack_c8 = 0;
		uStack_d0 = 0;
		pUStack_e8 = 0x0;
		pWStack_f0 = 0x0;
		plVar10 = (long *)func_0x02600b70(hand._Held_k__BackingField, Wardraft_Interaction_IHandPoseProvider_TypeInfo);
		if (plVar10 == (long *)0x0) {
			bVar8 = false;
			pWVar12 = 0x0;
		}
		else {
			lVar18 = *plVar10;
			uVar22 = (ulong)*(ushort *)(lVar18 + 0x12e);
			if (uVar22 != 0) {
				piVar23 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
				do {
					if (*(Wardraft_Interaction_IHandPoseProvider_c **)(piVar23 + -2) == Wardraft_Interaction_IHandPoseProvider_TypeInfo) {
						puVar11 = (undefined8 *)(lVar18 + (long)*piVar23 * 0x10 + 0x138);
						goto LAB_02b9d77c;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			puVar11 = (undefined8 *) func_0x025e35b8(plVar10,Wardraft_Interaction_IHandPoseProvider_TypeInfo,0);
		LAB_02b9d77c:
			pUVar15 = puVar11[1];
			uVar22 = (*(code *)*puVar11)(plVar10,hand,&pWStack_f0);
			pWVar7 = pWStack_f0;
			if ((uVar22 & 1) == 0) {
				bVar8 = false;
				pWVar12 = 0x0;
			}
			else {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pWVar7,null);
				if (bVar8) {
					if (pWStack_f0 == null) goto LAB_02b9e1b0;
					pWVar12 = Wardraft_Interaction_HandGrabPoint.GetPose(pWStack_f0,isLeft);
				}
				else {
					pWVar12 = 0x0;
				}
				bVar8 = true;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (!bVar9) {
			if (this.rig == null) goto LAB_02b9e1b0;
			pWVar12 = this.rig.emptyFistPose;
		}
		if (__this_01 == null) goto LAB_02b9e1b0;
		Wardraft_Player_FingerCurl.SetHeld(__this_01,pWVar12,hand._TriggerValue_k__BackingField);
		pUVar13 = pUStack_e8;
		fVar25 = 0.0;
		if (bVar8) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar13,null);
			pWVar7 = pWStack_f0;
			if (!bVar8) goto LAB_02b9d944;
			fStack_248 = (float)uStack_d8;
			fStack_244 = (float)((ulong)uStack_d8 >> 0x20);
			fStack_238 = (float)uStack_c8;
			fStack_240 = (float)uStack_d0;
			fStack_23c = (float)((ulong)uStack_d0 >> 0x20);
			UStack_160.x = (float)auStack_e0._0_4_;
			UStack_160.y = (float)auStack_e0._4_4_;
			UStack_160.z = fStack_248;
			UStack_170.z = fStack_23c;
			UStack_170.w = fStack_238;
			UStack_170.x = fStack_244;
			UStack_170.y = fStack_240;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(pWVar7,null);
			pWVar7 = pWStack_f0;
			if (bVar8) {
				if (pWStack_f0 == null) goto LAB_02b9e1b0;
				if (pWStack_f0.keepControllerRotation == false) goto LAB_02b9d9d8;
				if ((this.rig == null) || (pUVar13 = Wardraft_Player_PlayerModelRig.HandController(this.rig,isLeft,method_00), pUStack_e8 == null)) goto LAB_02b9e1b0;
				UVar51 = UnityEngine_Transform.get_rotation(pUStack_e8);
				UVar51 = UnityEngine_Quaternion.Inverse(UVar51);
				fVar42 = UVar51.w;
				fVar40 = UVar51.z;
				fVar38 = UVar51.y;
				fVar35 = UVar51.x;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (!bVar8) {
					pUVar13 = UnityEngine_Component.get_transform(hand);
				}
				if (pUVar13 == null) goto LAB_02b9e1b0;
				UVar51 = UnityEngine_Transform.get_rotation(pUVar13);
				fVar36 = UVar51.w;
				fVar32 = UVar51.z;
				fVar30 = UVar51.y;
				fVar25 = UVar51.x;
				bVar8 = pUVar14 == 0x0;
				lVar18 = 0x80;
				if (bVar8) {
					lVar18 = 0x88;
				}
				ppIVar1 = &this.leftPinchItem;
				if (bVar8) {
					ppIVar1 = &this.rightPinchItem;
				}
				fVar33 = (fVar35 * fVar30 + fVar42 * fVar32 + fVar40 * fVar36) - fVar38 * fVar25;
				pUVar15 = &this.leftPinchGrabRot;
				if (bVar8) {
					pUVar15 = &this.rightPinchGrabRot;
				}
				fVar29 = (fVar38 * fVar32 + fVar42 * fVar25 + fVar35 * fVar36) - fVar40 * fVar30;
				fVar31 = (fVar40 * fVar25 + fVar42 * fVar30 + fVar38 * fVar36) - fVar35 * fVar32;
				fVar35 = ((fVar42 * fVar36 - fVar35 * fVar25) - fVar38 * fVar30) - fVar40 * fVar32;
				if (*(Wardraft_Interaction_IHandInteractable_o **)((long)&this.klass + lVar18) != hand._Held_k__BackingField) {
					*(Wardraft_Interaction_IHandInteractable_o **)((long)&this.klass + lVar18) = hand._Held_k__BackingField;
					func_0x026009b8(ppIVar1);
					pUVar15.x = fVar29;
					pUVar15.y = fVar31;
					pUVar15.z = fVar33;
					pUVar15.w = fVar35;
				}
				fVar38 = UStack_160.z;
				if (pWStack_f0 == null) goto LAB_02b9e1b0;
				fVar42 = UStack_160.y;
				rotation.y = UStack_170.y;
				rotation.x = UStack_170.x;
				rotation.z = UStack_170.z;
				rotation.w = UStack_170.w;
				fVar40 = UStack_160.x;
				UVar52 = Wardraft_Interaction_HandGrabPoint.GetPosition(pWStack_f0,isLeft);
				UVar52 = UnityEngine_Quaternion.op_Multiply(rotation,UVar52);
				pWVar7 = pWStack_f0;
				if (this.rig == null) goto LAB_02b9e1b0;
				UVar51 = *pUVar15;
				pUVar13 = UnityEngine_Component.get_transform(this.rig);
				if (pUVar13 == null) goto LAB_02b9e1b0;
				UVar53 = UnityEngine_Transform.get_lossyScale(pUVar13);
				if (pWVar7 == null) goto LAB_02b9e1b0;
				pinchWorld.y = fVar42 + UVar52.y;
				pinchWorld.z = fVar38 + UVar52.z;
				pUVar15 = &UStack_170;
				pinchWorld.x = fVar40 + UVar52.x;
				controllerRotation.y = fVar31;
				controllerRotation.x = fVar29;
				controllerRotation.w = fVar35;
				controllerRotation.z = fVar33;
				Wardraft_Interaction_HandGrabPoint.PinchPose(pWVar7,isLeft,pinchWorld,controllerRotation,UVar51,UVar53.x,&UStack_160,pUVar15);
			}
			else {
		LAB_02b9d9d8:
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pWVar7,null);
				fVar35 = UStack_160.z;
				uVar4 = UStack_160._0_8_;
				if (bVar8) {
					if (pWStack_f0 == null) goto LAB_02b9e1b0;
					UVar51.y = UStack_170.y;
					UVar51.x = UStack_170.x;
					UVar51.z = UStack_170.z;
					UVar51.w = UStack_170.w;
					UVar52 = Wardraft_Interaction_HandGrabPoint.GetPosition(pWStack_f0,isLeft);
					UVar52 = UnityEngine_Quaternion.op_Multiply(UVar51,UVar52);
					fVar25 = UStack_170.w;
					fVar42 = UStack_170.z;
					fVar40 = UStack_170.y;
					fVar38 = UStack_170.x;
					UStack_160.x = (float)uVar4 + UVar52.x;
					UStack_160.y = SUB84(uVar4,4) + UVar52.y;
					UStack_160.z = fVar35 + UVar52.z;
					if (pWStack_f0 == null) goto LAB_02b9e1b0;
					UVar51 = Wardraft_Interaction_HandGrabPoint.GetRotation(pWStack_f0,isLeft);
					fVar36 = UVar51.w;
					fVar32 = UVar51.z;
					fVar30 = UVar51.y;
					fVar35 = UVar51.x;
					UStack_170.x = (fVar40 * fVar32 + fVar25 * fVar35 + fVar38 * fVar36) - fVar42 * fVar30;
					UStack_170.y = (fVar42 * fVar35 + fVar25 * fVar30 + fVar40 * fVar36) - fVar38 * fVar32;
					UStack_170.z = (fVar38 * fVar30 + fVar25 * fVar32 + fVar42 * fVar36) - fVar40 * fVar35;
					UStack_170.w = ((fVar25 * fVar36 - fVar38 * fVar35) - fVar40 * fVar30) - fVar42 * fVar32;
				}
			}
			uStack_150 = 1;
			UStack_140.z = 0.0;
			fStack_134 = 0.0;
			UStack_140.x = 0.0;
			UStack_140.y = 0.0;
			fStack_128 = 0.0;
			uStack_124 = 0;
			fStack_130 = 0.0;
			fStack_12c = 0.0;
			pUStack_148 = pUStack_e8;
			func_0x026009b8((ulong)&uStack_150 | 8);
			pWVar2 = pWStack_c0;
			uVar24 = uStack_124;
			fVar29 = UStack_160.z;
			fVar33 = UStack_170.w;
			fVar36 = UStack_170.z;
			fVar32 = UStack_170.y;
			fVar30 = UStack_170.x;
			UStack_140.x = UStack_160.x;
			UStack_140.y = UStack_160.y;
			uVar4 = UStack_140._0_8_;
			UStack_140.z = UStack_160.z;
			fStack_12c = UStack_170.z;
			fStack_128 = UStack_170.w;
			fStack_134 = UStack_170.x;
			fStack_130 = UStack_170.y;
			pUStack_a8 = pUStack_148;
			uStack_b0 = uStack_150;
			UStack_140.y = UStack_160.y;
			fVar31 = UStack_140.y;
			UStack_140.x = UStack_160.x;
			fVar25 = UStack_140.x;
			UStack_140._0_8_ = uVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar2,null);
			pWVar2 = pWStack_c0;
			if (!bVar8) {
				pWVar2 = hand;
			}
			if ((pWVar2 == null) || (pUVar13 = UnityEngine_Component.get_transform(pWVar2), pUStack_e8 == null)) goto LAB_02b9e1b0;
			UVar52 = UnityEngine_Transform.TransformPoint(pUStack_e8,UStack_160.x,UStack_160.y,UStack_160.z);
			fVar40 = UVar52.z;
			fVar38 = UVar52.y;
			fVar35 = UVar52.x;
			if (pUStack_e8 == null) goto LAB_02b9e1b0;
			UVar51 = UnityEngine_Transform.get_rotation(pUStack_e8);
			fVar26 = UVar51.w;
			fVar34 = UVar51.z;
			fVar39 = UVar51.y;
			fVar41 = UVar51.x;
			fVar47 = fVar26 * UStack_170.y;
			fVar48 = fVar39 * UStack_170.w;
			fVar43 = fVar26 * UStack_170.x;
			fVar44 = fVar41 * UStack_170.w;
			fVar49 = fVar26 * UStack_170.z;
			fVar26 = fVar26 * UStack_170.w;
			fVar27 = fVar34 * UStack_170.w;
			fVar46 = fVar39 * UStack_170.z;
			fVar37 = fVar34 * UStack_170.y;
			fVar50 = fVar41 * UStack_170.y;
			fVar28 = fVar39 * UStack_170.y;
			fVar39 = fVar39 * UStack_170.x;
			fVar42 = fVar41 * UStack_170.x;
			fVar45 = fVar34 * UStack_170.x;
			fVar41 = fVar41 * UStack_170.z;
			fVar34 = fVar34 * UStack_170.z;
			__this_00 = Wardraft_Player_LocalHandInput.RecoilOf(this,pUStack_e8,isLeft,pUVar15);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			fVar37 = (fVar46 + fVar43 + fVar44) - fVar37;
			fVar41 = (fVar45 + fVar47 + fVar48) - fVar41;
			fVar39 = (fVar50 + fVar49 + fVar27) - fVar39;
			fVar34 = ((fVar26 - fVar42) - fVar28) - fVar34;
			bVar8 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar8) {
				if (__this_00 == null) goto LAB_02b9e1b0;
				bVar8 = Wardraft_Weapons_GunRecoil.RecoilFreeDelta(__this_00,&UStack_1b0);
				if (bVar8) {
					UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_1b0,UVar52);
					fVar40 = UVar52.z;
					fVar38 = UVar52.y;
					fVar35 = UVar52.x;
					UVar51 = UnityEngine_Matrix4x4.get_rotation(&UStack_1b0);
					fVar45 = UVar51.w;
					fVar43 = UVar51.z;
					fVar27 = UVar51.y;
					fVar42 = UVar51.x;
					fVar47 = fVar41 * fVar42;
					fVar26 = fVar37 * fVar42;
					fVar46 = fVar37 * fVar43;
					fVar48 = fVar37 * fVar27;
					fVar28 = fVar41 * fVar27;
					fVar44 = fVar39 * fVar43;
					fVar37 = (fVar39 * fVar27 + fVar37 * fVar45 + fVar34 * fVar42) - fVar41 * fVar43;
					fVar41 = (fVar46 + fVar41 * fVar45 + fVar34 * fVar27) - fVar39 * fVar42;
					fVar39 = (fVar47 + fVar39 * fVar45 + fVar34 * fVar43) - fVar48;
					fVar34 = ((fVar34 * fVar45 - fVar26) - fVar28) - fVar44;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pWVar2,hand);
			bStack_54 = 1;
			if (!bVar8) {
				bStack_54 = 2;
			}
			if (pUVar13 == null) goto LAB_02b9e1b0;
			UVar53.y = fVar38;
			UVar53.x = fVar35;
			UVar53.z = fVar40;
			UVar52 = UnityEngine_Transform.InverseTransformPoint(pUVar13,UVar53);
			fVar28 = UVar52.z;
			fVar27 = UVar52.y;
			fVar26 = UVar52.x;
			UVar51 = UnityEngine_Transform.get_rotation(pUVar13);
			UVar51 = UnityEngine_Quaternion.Inverse(UVar51);
			fVar45 = UVar51.w;
			fVar44 = UVar51.z;
			fVar43 = UVar51.y;
			fVar35 = UVar51.x;
			fVar42 = (fVar39 * fVar43 + fVar37 * fVar45 + fVar34 * fVar35) - fVar41 * fVar44;
			fVar40 = (fVar37 * fVar44 + fVar41 * fVar45 + fVar34 * fVar43) - fVar39 * fVar35;
			fVar38 = (fVar41 * fVar35 + fVar39 * fVar45 + fVar34 * fVar44) - fVar37 * fVar43;
			fVar35 = ((fVar34 * fVar45 - fVar37 * fVar35) - fVar41 * fVar43) - fVar39 * fVar44;
		}
		else {
		LAB_02b9d944:
			uVar24 = 0;
			fVar31 = 0.0;
			fVar29 = 0.0;
			fVar30 = 0.0;
			fVar32 = 0.0;
			fVar36 = 0.0;
			fVar33 = 0.0;
			fVar28 = 0.0;
			fVar27 = 0.0;
			fVar26 = 0.0;
		}
		pWVar17 = this.rig;
		if (pWVar17 == null) {
		LAB_02b9e1b0:
			ThrowNullReferenceException();
		}
		if (isLeft) {
			(pWVar17.leftOverride).localPosition.x = fVar25;
			pWVar3 = &pWVar17.leftOverride;
			(pWVar17.leftOverride).reference = pUStack_a8;
			*(undefined8 *)&pWVar17.leftOverride = uStack_b0;
			(pWVar17.leftOverride).localPosition.y = fVar31;
			(pWVar17.leftOverride).localPosition.z = fVar29;
			(pWVar17.leftOverride).localRotation.x = fVar30;
			(pWVar17.leftOverride).localRotation.y = fVar32;
			(pWVar17.leftOverride).localRotation.z = fVar36;
			(pWVar17.leftOverride).localRotation.w = fVar33;
			*(undefined4 *)&(pWVar17.leftOverride).field_0x2c = uVar24;
		}
		else {
			pWVar3 = &pWVar17.rightOverride;
			(pWVar17.rightOverride).localPosition.x = fVar25;
			(pWVar17.rightOverride).reference = pUStack_a8;
			*(undefined8 *)&pWVar17.rightOverride = uStack_b0;
			(pWVar17.rightOverride).localPosition.y = fVar31;
			(pWVar17.rightOverride).localPosition.z = fVar29;
			(pWVar17.rightOverride).localRotation.x = fVar30;
			(pWVar17.rightOverride).localRotation.y = fVar32;
			(pWVar17.rightOverride).localRotation.z = fVar36;
			(pWVar17.rightOverride).localRotation.w = fVar33;
			*(undefined4 *)&(pWVar17.rightOverride).field_0x2c = uVar24;
		}
		func_0x026009b8(&pWVar3.reference,0);
		(__return_storage_ptr__.localPosition).x = fVar26;
		(__return_storage_ptr__.localPosition).y = fVar27;
		(__return_storage_ptr__.localPosition).z = fVar28;
		(__return_storage_ptr__.localRotation).x = fVar42;
		(__return_storage_ptr__.localRotation).y = fVar40;
		(__return_storage_ptr__.localRotation).z = fVar38;
		__return_storage_ptr__.anchor = bStack_54;
		__return_storage_ptr__.field_0x3 = uVar6;
		*(undefined2 *)&__return_storage_ptr__.field_0x1 = uVar5;
		LAB_02b9e17c:
		(__return_storage_ptr__.localRotation).w = fVar35;
		return;
	}

	private GunRecoil RecoilOf(Transform reference, bool isLeft)
	{
		bool bVar1;
		long lVar2;
		Wardraft_Weapons_GunRecoil_o *pWVar3;
		undefined8 uVar4;
		UnityEngine_Transform_array *pUVar5;
		Wardraft_Weapons_GunRecoil_o *pWVar6;
		UnityEngine_Transform_o *y;
		Wardraft_Weapons_GunRecoil_array *pWVar7;

		pUVar5 = this.recoilRef;
		if (pUVar5 == null) goto LAB_02b9e448;
		if ((uint)pUVar5.Length <= (uint)isLeft) goto LAB_02b9e44c;
		y = pUVar5[isLeft];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(reference,y);
		if (bVar1) {
			pUVar5 = this.recoilRef;
			if (pUVar5 == null) goto LAB_02b9e448;
			if ((reference != null) && (lVar2 = func_0x02600b70(reference,(((pUVar5.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02b9e450:
				uVar4 = func_0x02600cac();
				FUN_02600b5c(uVar4,0);
			}
			if ((uint)pUVar5.Length <= (uint)isLeft) goto LAB_02b9e44c;
			pUVar5[isLeft] = reference;
			func_0x026009b8(pUVar5.m_Items + isLeft,reference);
			pWVar7 = this.recoilOf;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(reference,null);
			if (bVar1) {
				if ((reference == null) || (pWVar3 =  UnityEngine_Component.GetComponentInParent<object>(reference,  Method_UnityEngine_Component_GetComponentInParent<GunRecoil>__), pWVar7 == null)) goto LAB_02b9e448;
				pWVar6 = pWVar3;
				if (pWVar3 == null) goto LAB_02b9e3f8;
				lVar2 = func_0x02600b70(pWVar3,(((pWVar7.obj).klass)._1).element_class);
				if (lVar2 == 0) goto LAB_02b9e450;
			}
			else {
				if (pWVar7 == null) goto LAB_02b9e448;
				pWVar6 = 0x0;
		LAB_02b9e3f8:
				pWVar3 = 0x0;
			}
			if ((uint)pWVar7.Length <= (uint)isLeft) goto LAB_02b9e44c;
			pWVar7[isLeft] = pWVar3;
			func_0x026009b8(pWVar7.m_Items + isLeft,pWVar6);
		}
		pWVar7 = this.recoilOf;
		if (pWVar7 == null) {
		LAB_02b9e448:
			ThrowNullReferenceException();
		}
		if ((uint)isLeft < (uint)pWVar7.Length) {
			return pWVar7[isLeft];
		}
		LAB_02b9e44c:
		ThrowIndexOutOfRangeException();
	}

	public void .ctor()
	{
		UnityEngine_Transform_array *pUVar1;
		Wardraft_Weapons_GunRecoil_array *pWVar2;

		this.thumbWithGrip = 0.8;
		pUVar1 = func_0x02600adc(UnityEngine_Transform___TypeInfo,2);
		this.recoilRef = pUVar1;
		func_0x026009b8();
		pWVar2 =  func_0x02600adc(Wardraft_Weapons_GunRecoil___TypeInfo,2);
		this.recoilOf = pWVar2;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

