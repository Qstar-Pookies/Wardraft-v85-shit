// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Dev
public static class ClipHold // TypeDefIndex: 834
{
	// Methods

	public static HandGrabPoint Main(GameObject item)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		System_String_o *a;
		UnityEngine_Object_o *x;
		Wardraft_Interaction_HandGrabPoint_o *pWVar4;
		UnityEngine_Object_o *x_00;
		uint uVar5;

		if ((item != null) && (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(item,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<HandGrabPoint>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar5 = 0;
				do {
					if (uVar1 <= uVar5) goto LAB_02902c84;
					pWVar4 = pSVar3[(int)uVar5];
					if (pWVar4 == null) goto LAB_02902c80;
					a = UnityEngine_Object.get_name(pWVar4);
					bVar2 = System_String.op_Equality(a,"GripPoint");
					if (bVar2) {
						return pWVar4;
					}
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			x =  UnityEngine_GameObject.GetComponent<object>(item, Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) goto LAB_02902c80;
				x_00 = x[1].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar2) {
					if (x[1].monitor == null) goto LAB_02902c80;
					pWVar4 =  UnityEngine_Component.GetComponent<object>(x[1].monitor,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
					if (bVar2) {
						return pWVar4;
					}
				}
			}
			if (pSVar3.Length == 0) {
				pWVar4 = 0x0;
			}
			else {
				if ((int)pSVar3.Length == 0) {
		LAB_02902c84:
					ThrowIndexOutOfRangeException();
				}
				pWVar4 = pSVar3[0];
			}
			return pWVar4;
		}
		LAB_02902c80:
		ThrowNullReferenceException();
	}

	public static HandGrabPoint Support(GameObject item)
	{
		uint uVar1;
		bool bVar2;
		long lVar3;
		System_Object_array *pSVar4;
		System_String_o *a;
		ulong uVar5;
		System_String_o *b;
		Wardraft_Interaction_HandGrabPoint_o *this;
		ulong uVar6;
		uint uVar7;

		lVar3 = func_0x02600adc(string___TypeInfo,7);
		if (lVar3 == 0) {
		LAB_02902f1c:
			ThrowNullReferenceException();
		}
		if (*(int *)(lVar3 + 0x18) != 0) {
			*(undefined8 *)(lVar3 + 0x20) = "HandguardGrip";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (1 < *(uint *)(lVar3 + 0x18)) {
				*(undefined8 *)(lVar3 + 0x28) = "VerticalGrip";
				func_0x026009b8((undefined8 *)(lVar3 + 0x28));
				if (2 < *(uint *)(lVar3 + 0x18)) {
					*(undefined8 *)(lVar3 + 0x30) = "FrontGrip";
					func_0x026009b8((undefined8 *)(lVar3 + 0x30));
					if (3 < *(uint *)(lVar3 + 0x18)) {
						*(undefined8 *)(lVar3 + 0x38) = "PumpGrabPoint";
						func_0x026009b8((undefined8 *)(lVar3 + 0x38));
						if (4 < *(uint *)(lVar3 + 0x18)) {
							*(undefined8 *)(lVar3 + 0x40) = "SupportCup";
							func_0x026009b8((undefined8 *)(lVar3 + 0x40));
							if (5 < *(uint *)(lVar3 + 0x18)) {
								*(undefined8 *)(lVar3 + 0x48) = "ShroudGrip";
								func_0x026009b8((undefined8 *)(lVar3 + 0x48));
								if (6 < *(uint *)(lVar3 + 0x18)) {
									*(undefined8 *)(lVar3 + 0x50) = "SupportGripPoint";
									func_0x026009b8((undefined8 *)(lVar3 + 0x50));
									if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
										uVar6 = 0;
										uVar5 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
										do {
											if (uVar5 <= uVar6) goto LAB_02902f18;
											if (item == null) goto LAB_02902f1c;
											b = *(System_String_o **)(lVar3 + uVar6 * 8 + 0x20);
											pSVar4 = UnityEngine_GameObject.GetComponentsInChildren<object>(item,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<HandGrabPoint>__);
											if (pSVar4 == null) goto LAB_02902f1c;
											uVar1 = (uint)pSVar4.Length;
											if (0 < (int)uVar1) {
												uVar7 = 0;
												do {
													if (uVar1 <= uVar7) goto LAB_02902f18;
													this = pSVar4[(int)uVar7];
													if (this == null) goto LAB_02902f1c;
													a = UnityEngine_Object.get_name(this);
													bVar2 = System_String.op_Equality(a,b);
													if (bVar2) {
														return this;
													}
													uVar1 = (uint)pSVar4.Length;
													uVar7 = uVar7 + 1;
												} while ((int)uVar7 < (int)uVar1);
											}
											uVar5 = (ulong)*(uint *)(lVar3 + 0x18);
											uVar6 = uVar6 + 1;
										} while ((long)uVar6 < (long)(int)*(uint *)(lVar3 + 0x18));
									}
									return 0x0;
								}
							}
						}
					}
				}
			}
		}
		LAB_02902f18:
		ThrowIndexOutOfRangeException();
	}

	public static void Grip(PlayerModelRig rig, HandGrabPoint hp, bool left, float trigger = 0)
	{
		long lVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Quaternion_o value;
		bool bVar3;
		UnityEngine_Transform_o *parent;
		Wardraft_Interaction_HandPose_o *pose;
		Wardraft_Player_FingerCurl_o *this;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_e0;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_b0;
		UnityEngine_Quaternion_o UStack_80;
		UnityEngine_Vector3_o UStack_70;

		UStack_70.z = 0.0;
		UStack_80.z = 0.0;
		UStack_80.w = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		WStack_b0.localPosition.z = 0.0;
		WStack_b0.localRotation.x = 0.0;
		WStack_b0.localPosition.x = 0.0;
		WStack_b0.localPosition.y = 0.0;
		WStack_b0.localRotation.w = 0.0;
		WStack_b0._44_4_ = 0;
		WStack_b0.localRotation.y = 0.0;
		WStack_b0.localRotation.z = 0.0;
		WStack_b0.reference = 0x0;
		WStack_b0.active = false;
		WStack_b0._1_7_ = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(rig,null);
		if (!bVar3) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(hp,null);
			if (!bVar3) {
				if (rig != null) {
					lVar1 = 0x28;
					if (!left) {
						lVar1 = 0x30;
					}
					__this_00 = *(UnityEngine_Transform_o **)((long)&rig.klass + lVar1);
					UVar2 = UnityEngine_Vector3.zeroVector;
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_HandPoseFit.Placement(hp,left,UVar2,&UStack_70,&UStack_80);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar3) {
						if ((hp == null) || (parent = UnityEngine_Component.get_transform(hp), __this_00 == null)) goto LAB_029031fc;
						UnityEngine_Transform.SetParent(__this_00,parent,false);
						UVar2.z = UStack_70.z;
						UVar2.x = UStack_70.x;
						UVar2.y = UStack_70.y;
						UnityEngine_Transform.set_localPosition(__this_00,UVar2);
						value.z = UStack_80.z;
						value.w = UStack_80.w;
						value.x = UStack_80.x;
						value.y = UStack_80.y;
						UnityEngine_Transform.set_localRotation(__this_00,value);
					}
					else {
						WStack_b0.localPosition.z = 0.0;
						WStack_b0.localRotation.x = 0.0;
						WStack_b0.localPosition.x = 0.0;
						WStack_b0.localPosition.y = 0.0;
						WStack_b0.localRotation.w = 0.0;
						WStack_b0._44_4_ = 0;
						WStack_b0.localRotation.y = 0.0;
						WStack_b0.localRotation.z = 0.0;
						WStack_b0.reference = 0x0;
						WStack_b0.active = true;
						WStack_b0._1_7_ = 0;
						if (hp == null) goto LAB_029031fc;
					}
					WStack_b0.active = true;
					WStack_b0._1_7_ = 0;
					WStack_b0._44_4_ = 0;
					WStack_b0.localRotation.w = 0.0;
					WStack_b0.localRotation.z = 0.0;
					WStack_b0.localRotation.y = 0.0;
					WStack_b0.localRotation.x = 0.0;
					WStack_b0.localPosition.z = 0.0;
					WStack_b0.localPosition.x = 0.0;
					WStack_b0.localPosition.y = 0.0;
					WStack_b0.reference = 0x0;
					WStack_b0.reference = UnityEngine_Component.get_transform(hp);
					func_0x026009b8((ulong)&WStack_b0 | 8);
					WStack_b0.localPosition.x = UStack_70.x;
					WStack_b0.localPosition.y = UStack_70.y;
					WStack_b0.localPosition.z = UStack_70.z;
					WStack_b0.localRotation.z = UStack_80.z;
					WStack_b0.localRotation.w = UStack_80.w;
					WStack_b0.localRotation.x = UStack_80.x;
					WStack_b0.localRotation.y = UStack_80.y;
					WStack_e0.localRotation.x = WStack_b0.localRotation.x;
					WStack_e0.localPosition.z = UStack_70.z;
					WStack_e0._44_4_ = WStack_b0._44_4_;
					WStack_e0.localRotation.w = WStack_b0.localRotation.w;
					WStack_e0.localRotation.z = WStack_b0.localRotation.z;
					WStack_e0.localRotation.y = WStack_b0.localRotation.y;
					WStack_e0.reference = WStack_b0.reference;
					WStack_e0.active = WStack_b0.active;
					WStack_e0._1_7_ = WStack_b0._1_7_;
					WStack_e0.localPosition.x = UStack_70.x;
					WStack_e0.localPosition.y = UStack_70.y;
					Wardraft_Player_PlayerModelRig.SetHandOverride(rig,left,&WStack_e0);
					pose = Wardraft_Interaction_HandGrabPoint.GetPose(hp,left);
					this = Wardraft_Player_PlayerModelRig.Fingers(rig,left);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(pose,null);
					if (!bVar3) {
						pose = rig.emptyFistPose;
					}
					if (this != null) {
						Wardraft_Player_FingerCurl.SetHeld(this,pose,trigger);
						return;
					}
				}
		LAB_029031fc:
				ThrowNullReferenceException();
			}
		}
		return;
	}
}

