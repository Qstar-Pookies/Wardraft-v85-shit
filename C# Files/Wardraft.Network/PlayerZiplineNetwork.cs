// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
[NetworkBehaviourWeaved(3)]
public class PlayerZiplineNetwork : NetworkBehaviour // TypeDefIndex: 458
{
	// Fields
	[SerializeField]
	private ZiplineTrolleyVisuals visuals; // 0x68
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[DefaultForProperty("TrolleyMask", 0, 1)]
	private byte _TrolleyMask; // 0x70
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[DefaultForProperty("RideSpeed", 1, 1)]
	private float _RideSpeed; // 0x74
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[DefaultForProperty("Touches", 2, 1)]
	private byte _Touches; // 0x78

	// Properties
	[Networked]
	[NetworkedWeaved(0, 1)]
	private byte TrolleyMask { get; set; }
	[Networked]
	[NetworkedWeaved(1, 1)]
	private float RideSpeed { get; set; }
	[Networked]
	[NetworkedWeaved(2, 1)]
	private byte Touches { get; set; }

	// Methods

	private byte get_TrolleyMask()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if ((byte *)this.Ptr != (byte *)0x0) {
			return *(byte *)this.Ptr;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.TrolleyMask. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_get_TrolleyMask__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_TrolleyMask(byte value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if ((byte *)this.Ptr != (byte *)0x0) {
			*(byte *)this.Ptr = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.TrolleyMask. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_set_TrolleyMask__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private float get_RideSpeed()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return (float)this.Ptr[1];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.RideSpeed. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_get_RideSpeed__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_RideSpeed(float value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			this.Ptr[1] = (int)value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.RideSpeed. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_set_RideSpeed__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private byte get_Touches()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(byte *)(this.Ptr + 2);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.Touches. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_get_Touches__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_Touches(byte value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			*(byte *)(this.Ptr + 2) = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.Touches. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_set_Touches__);
		FUN_02600b5c(__this_00,uVar1);
	}

	public override void Spawned()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Wardraft_Maps_ZiplineTrolleyVisuals_o **ppWVar4;
		Wardraft_Maps_ZiplineTrolleyVisuals_o *pWVar5;

		ppWVar4 = &this.visuals;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar3) {
			pWVar5 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<ZiplineTrolleyVisuals>__);
			this.visuals = pWVar5;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		byte bVar2;
		byte bVar3;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar4;
		ulong uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar6;
		byte bVar7;
		Fusion_NetworkObject_o *pFVar8;
		Wardraft_Maps_ZiplineRider_o *__this_01;
		Fusion_NetworkRunner_o *exists;
		float fVar9;
		float fVar10;
		float fVar11;
		double dVar12;
		float fVar13;
		float fVar14;
		double dStack_48;

		pFVar8 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar8,null);
		if (bVar1) {
			return;
		}
		pFVar8 = this._object;
		if (pFVar8 == null) goto LAB_0278c5d0;
		exists = pFVar8._runner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Implicit(exists);
		if (!bVar1) {
			return;
		}
		if (pFVar8._runner == null) goto LAB_0278c5d0;
		uVar5 = func_0x026bdfb8(pFVar8._runner,pFVar8,0);
		if ((uVar5 & 1) == 0) {
			return;
		}
		pFVar8 = this._object;
		if (pFVar8 == null) {
			return;
		}
		if (((byte)pFVar8.RuntimeFlags >> 1 & 1) != 0) {
			return;
		}
		uVar5 = func_0x02763d4c(pFVar8,0);
		if ((uVar5 & 1) == 0) {
			return;
		}
		__this_01 = Wardraft_Maps_ZiplineRider._Local_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar1) {
			if (__this_01 == null) goto LAB_0278c5d0;
			bVar2 = Wardraft_Maps_ZiplineRider.get_Mask(__this_01);
		}
		else {
			bVar2 = 0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		fVar9 = 0.0;
		if (bVar1) {
			if (__this_01 == null) goto LAB_0278c5d0;
			fVar9 = Wardraft_Maps_ZiplineRider.get_Speed(__this_01);
			fVar9 = fVar9 * 10.0;
			dVar12 = (double)func_0x05699b50((double)fVar9,&dStack_48);
			if (0.0 <= fVar9) {
				if (dVar12 == 0.5) {
					fVar10 = 1.0;
					goto LAB_0278c474;
				}
				fVar9 = (float)(int)(fVar9 + 0.5);
			}
			else if (dVar12 == -0.5) {
				fVar10 = -1.0;
		LAB_0278c474:
				fVar9 = (float)dStack_48;
				if (((long)dStack_48 & 1U) != 0) {
					fVar9 = (float)dStack_48 + fVar10;
				}
			}
			else {
				fVar9 = (float)(int)(fVar9 + -0.5);
			}
			fVar9 = fVar9 / 10.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar1) {
			if (__this_01 == null) {
		LAB_0278c5d0:
				ThrowNullReferenceException();
			}
			bVar7 = __this_01._TouchCount_k__BackingField;
		}
		else {
			bVar7 = 0;
		}
		bVar3 = Wardraft_Network_PlayerZiplineNetwork.get_TrolleyMask(this,method_00);
		method_01 = extraout_x1_00;
		if (bVar3 != bVar2) {
			Wardraft_Network_PlayerZiplineNetwork.set_TrolleyMask(this,bVar2,pMVar6);
			method_01 = extraout_x1_01;
		}
		fVar10 = Wardraft_Network_PlayerZiplineNetwork.get_RideSpeed(this,method_01);
		pMVar6 = extraout_x1_02;
		fVar13 = ABS(fVar10);
		if (ABS(fVar10) <= ABS(fVar9)) {
			fVar13 = ABS(fVar9);
		}
		fVar14 = UnityEngine_Mathf.Epsilon * 8.0;
		fVar11 = fVar13 * 1e-06;
		if (fVar13 * 1e-06 <= fVar14) {
			fVar11 = fVar14;
		}
		if (fVar11 <= ABS(fVar9 - fVar10)) {
			Wardraft_Network_PlayerZiplineNetwork.set_RideSpeed(this,fVar9,pMVar6);
			pMVar6 = extraout_x1_04;
		}
		bVar2 = Wardraft_Network_PlayerZiplineNetwork.get_Touches(this,pMVar6);
		if (bVar7 == bVar2) {
			return;
		}
		if (this.Ptr == (int *)0x0) {
			func_0x02600a20(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02600c80();
			message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.Touches. Networked properties can only be accessed when Spawned() has been called.");
			System_InvalidOperationException.ctor(__this_00,message);
			uVar4 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_set_Touches__);
			FUN_02600b5c(__this_00,uVar4);
		}
		*(byte *)(this.Ptr + 2) = bVar7;
		return;
	}

	public override void Render()
	{
		byte bVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		ulong uVar5;
		Wardraft_Maps_ZiplineSettings_o *st;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Fusion_NetworkObject_o *pFVar6;
		Wardraft_Maps_ZiplineTrolleyVisuals_o *pWVar7;
		Fusion_NetworkRunner_o *exists;
		UnityEngine_AudioClip_o *clip;
		float fVar8;
		UnityEngine_Vector3_o at;
		MethodInfo *method_00;

		pFVar6 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pFVar6,null);
		if (!bVar2) {
			pFVar6 = this._object;
			if (pFVar6 == null) {
		LAB_0278c744:
				ThrowNullReferenceException();
			}
			exists = pFVar6._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			if (bVar2) {
				if (pFVar6._runner == null) goto LAB_0278c744;
				uVar5 = func_0x026bdfb8(pFVar6._runner,pFVar6,0);
				if (((uVar5 & 1) != 0) && (((pFVar6 = this._object, pFVar6 == 0x0 || (((byte)pFVar6.RuntimeFlags >> 1 & 1) != 0)) || (uVar5 = func_0x02763d4c(pFVar6,0), (uVar5 & 1) == 0)))) {
					pWVar7 = this.visuals;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
					if (!bVar2) {
						pWVar7 = this.visuals;
						bVar3 = Wardraft_Network_PlayerZiplineNetwork.get_TrolleyMask(this,method_01);
						fVar8 = Wardraft_Network_PlayerZiplineNetwork.get_RideSpeed(this,method_02);
						bVar4 = Wardraft_Network_PlayerZiplineNetwork.get_Touches(this,method_03);
						method_00 = (ulong)bVar4;
						if (pWVar7 != null) {
							st = Wardraft_Maps_ZiplineSettings.Get(pWVar7);
							bVar1 = pWVar7.mask;
							pWVar7.mask = bVar3;
							pWVar7.speed = fVar8;
							bVar3 = bVar3 & (bVar1 ^ 0xff);
							if (bVar3 != 0) {
								clip = st.grabClip;
								fVar8 = st.grabVolume;
								at = Wardraft_Maps_ZiplineTrolleyVisuals.HandAt(pWVar7,(bool)(bVar3 & 1),method_00);
								Wardraft_Maps_ZiplineTrolleyVisuals.Shot(pWVar7,clip,fVar8,at,method_00);
							}
							if ((pWVar7.hasTouches != false) && (pWVar7.touches != bVar4)) {
								Wardraft_Maps_ZiplineTrolleyVisuals.CableGrab(pWVar7,st,method_00);
							}
							pWVar7.touches = bVar4;
							pWVar7.hasTouches = true;
							return;
						}
						goto LAB_0278c744;
					}
				}
			}
		}
		return;
	}

	public void .ctor()
	{
		this.DefaultReplicated = true;
		this.Flags = 0x10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool )
	{
		System_InvalidOperationException_o *this;
		System_String_o *message;
		undefined8 uVar1;
		MethodInfo *method;

		Wardraft_Network_PlayerZiplineNetwork.set_TrolleyMask(param_1,param_1._TrolleyMask,param_3);
		Wardraft_Network_PlayerZiplineNetwork.set_RideSpeed(param_1,param_1._RideSpeed,method);
		if (param_1.Ptr != (int *)0x0) {
			*(byte *)(param_1.Ptr + 2) = param_1._Touches;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		this = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerZiplineNetwork.Touches. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(this,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerZiplineNetwork_set_Touches__);
		FUN_02600b5c(this,uVar1);
	}

	[WeaverGenerated]
	public override void CopyStateToBackingFields()
	{
		byte bVar1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float fVar2;

		bVar1 = Wardraft_Network_PlayerZiplineNetwork.get_TrolleyMask(this,method);
		this._TrolleyMask = bVar1;
		fVar2 = Wardraft_Network_PlayerZiplineNetwork.get_RideSpeed(this,method_00);
		this._RideSpeed = fVar2;
		bVar1 = Wardraft_Network_PlayerZiplineNetwork.get_Touches(this,method_01);
		this._Touches = bVar1;
		return;
	}
}

