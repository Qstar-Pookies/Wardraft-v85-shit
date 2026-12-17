// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
[DefaultExecutionOrder(-3)]
public sealed class FocusHandHold : MonoBehaviour // TypeDefIndex: 215
{
	// Fields
	private static FocusHandHold instance; // 0x0
	public static Nullable<Vector3> TestRawLeft; // 0x8
	public static Nullable<Vector3> TestRawRight; // 0x18
	public const float ResumeBlendSeconds = 0.18;
	private bool holding; // 0x20
	private Transform root; // 0x28
	private Transform lc; // 0x30
	private Transform rc; // 0x38
	private Transform head; // 0x40
	private float blendStart; // 0x48
	public static Vector3 LeftPos; // 0x28
	public static Vector3 RightPos; // 0x34
	public static Vector3 LeftFwd; // 0x40
	public static Vector3 LeftUp; // 0x4C
	private bool blendWrote; // 0x4C
	private Vector3 savedLP; // 0x50
	private Vector3 savedLPr; // 0x5C
	private Vector3 wroteLP; // 0x68
	private Vector3 wroteLPr; // 0x74
	private Quaternion savedLR; // 0x80
	private Quaternion savedLRr; // 0x90
	public const float MaxPress = 0.1;

	// Properties
	public static bool Holding { get; }
	public static bool Blending { get; }

	// Methods

	public static bool get_Holding()
	{
		bool bVar1;
		Wardraft_Player_FocusHandHold_o *pWVar2;

		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_FocusHandHold.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Player_FocusHandHold.instance;
			bVar1 = pWVar2.holding != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static FocusHandHold Get()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Wardraft_Player_FocusHandHold_o *pWVar2;

		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_FocusHandHold.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[FocusHandHold]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			pWVar2 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FocusHandHold>__);
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_FocusHandHold_TypeInfo);
			}
			Wardraft_Player_FocusHandHold.instance = pWVar2;
			func_0x026009b8(Wardraft_Player_FocusHandHold_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Player_FocusHandHold.instance;
	}

	private void OnEnable()
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar6;
		Il2CppObject *obj;
		int iVar7;
		undefined1 auVar8 [16];
		System_Delegate_o *pSStack_68;
		ulong uStack_60;
		System_Delegate_o *apSStack_58 [2];
		bool abStack_44 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Player_FocusHandHold_BeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_01;
		}
		uStack_60 = 0;
		apSStack_58[0] = 0x0;
		pSStack_68 = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_44[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_44);
		iVar7 = 0;
		do {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar6 + 0x18) <= iVar7) {
		LAB_05434f38:
				apSStack_58[0] = 0x0;
				uStack_60 = (ulong)uVar1;
				pSVar4 = System_Delegate.Combine(0x0,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						apSStack_58[0] = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				apSStack_58[0] = pSVar4;
				func_0x026009b8(apSStack_58,pSVar4);
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e7ce8(pSVar6,iVar7,uStack_60,apSStack_58[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
				goto LAB_05435074;
			}
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if ((int)uVar1 < iVar2) goto LAB_05434f38;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			uVar3 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (uVar1 == uVar3) {
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				auVar8 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
				pSStack_68 = auVar8._8_8_;
				pSVar4 = System_Delegate.Combine(pSStack_68,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						pSStack_68 = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				pSStack_68 = pSVar4;
				func_0x026009b8(&pSStack_68,pSVar4);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e6c2c(pSVar6,iVar7,auVar8._0_8_,pSStack_68, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		LAB_05435074:
				if (abStack_44[0] != false) {
					System_Threading_Monitor.Exit(obj);
				}
				return;
			}
			iVar7 = iVar7 + 1;
		} while( true );
	}

	private void OnDisable()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar3;
		MethodInfo *extraout_x1;
		undefined8 uVar4;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar5;
		Il2CppObject *obj;
		int iVar6;
		undefined1 auVar7 [16];
		System_Delegate_o *apSStack_48 [2];
		bool abStack_34 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Player_FocusHandHold_BeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar4 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_01;
		}
		apSStack_48[0] = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_34[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_34);
		iVar6 = 0;
		while( true ) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar5 + 0x18) <= iVar6) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 < iVar2) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 == iVar2) break;
			iVar6 = iVar6 + 1;
		}
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		auVar7 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
		apSStack_48[0] = auVar7._8_8_;
		pSVar3 = System_Delegate.Remove(apSStack_48[0],__this_00);
		if (pSVar3 != null) {
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				ThrowInvalidCastException(pSVar3);
			}
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				apSStack_48[0] = pSVar3;
				ThrowInvalidCastException(pSVar3);
			}
		}
		apSStack_48[0] = pSVar3;
		func_0x026009b8(apSStack_48,pSVar3);
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		FUN_036e6c2c(pSVar5,iVar6,auVar7._0_8_,apSStack_48[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		if (apSStack_48[0] == null) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			FUN_036e8740(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_RemoveAt__);
		}
		LAB_05435414:
		if (abStack_34[0] != false) {
			System_Threading_Monitor.Exit(obj);
		}
		return;
	}

	public static void Begin()
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o position;
		undefined8 uVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		bool bVar8;
		Wardraft_Player_FocusHandHold_c *method_00;
		Wardraft_Player_FocusHandHold_o *pWVar9;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar10;
		MethodInfo *in_x4;
		GorillaLocomotion_Player_o *x_00;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Object_o *x_01;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float t;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Quaternion_o UVar22;
		UnityEngine_Quaternion_o a;
		UnityEngine_Quaternion_o a_00;
		UnityEngine_Quaternion_o b;
		UnityEngine_Quaternion_o b_00;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Quaternion_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Quaternion_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Quaternion_o UStack_90;
		UnityEngine_Vector3_o UStack_80;

		x_00 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar8) {
			return;
		}
		if (x_00 == null) goto LAB_02aabab4;
		pUVar11 = x_00.leftHandTransform;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar8) {
			return;
		}
		pUVar11 = x_00.rightHandTransform;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar8) {
			return;
		}
		method_00 = Wardraft_Player_FocusHandHold_TypeInfo;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar9 = Wardraft_Player_FocusHandHold.Get(method_00);
		pUVar11 = UnityEngine_Component.get_transform(x_00);
		if (pWVar9 == null) goto LAB_02aabab4;
		pWVar9.root = pUVar11;
		func_0x026009b8();
		pWVar9.lc = x_00.leftHandTransform;
		func_0x026009b8();
		pWVar9.rc = x_00.rightHandTransform;
		func_0x026009b8();
		x_01 = x_00.headCollider;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(x_01,null);
		if (bVar8) {
			x_00 = x_00.headCollider;
		joined_r0x02aabab0:
			if (x_00 == null) {
		LAB_02aabab4:
				ThrowNullReferenceException();
			}
		}
		else {
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar8 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar8) {
				x_00 = UnityEngine_Camera.get_main();
				goto joined_r0x02aabab0;
			}
		}
		pUVar11 = UnityEngine_Component.get_transform(x_00);
		pWVar9.head = pUVar11;
		func_0x026009b8();
		pWVar9.holding = true;
		pWVar9.blendStart = -1.0;
		UStack_80.z = 0.0;
		UStack_90.z = 0.0;
		UStack_90.w = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.w = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		pUVar11 = pWVar9.lc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar8) {
			return;
		}
		pUVar11 = pWVar9.rc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar8) {
			return;
		}
		pUVar11 = pWVar9.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar8) {
			return;
		}
		if (pWVar9.holding != false) {
			pUVar11 = pWVar9.head;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_FocusHandHold.CrossedPose(pUVar11,true,&UStack_c0,&UStack_d0,in_x4);
			Wardraft_Player_FocusHandHold.CrossedPose(pWVar9.head,false,&UStack_e0,&UStack_f0,in_x4);
			if (pWVar9.lc != null) {
				UVar22.z = UStack_d0.z;
				UVar22.w = UStack_d0.w;
				UVar22.x = UStack_d0.x;
				UVar22.y = UStack_d0.y;
				UVar21.z = UStack_c0.z;
				UVar21.x = UStack_c0.x;
				UVar21.y = UStack_c0.y;
				UnityEngine_Transform.SetPositionAndRotation(pWVar9.lc,UVar21,UVar22);
				if (pWVar9.rc != null) {
					rotation.z = UStack_f0.z;
					rotation.w = UStack_f0.w;
					rotation.x = UStack_f0.x;
					rotation.y = UStack_f0.y;
					position.z = UStack_e0.z;
					position.x = UStack_e0.x;
					position.y = UStack_e0.y;
					UnityEngine_Transform.SetPositionAndRotation(pWVar9.rc,position,rotation);
					return;
				}
			}
			goto LAB_02aadce0;
		}
		if (pWVar9.blendStart < 0.0) {
			return;
		}
		fVar12 = UnityEngine_Time.get_unscaledTime();
		fVar12 = (fVar12 - pWVar9.blendStart) / 0.18;
		if (1.0 <= fVar12) {
			pWVar9.blendStart = -1.0;
			return;
		}
		if (pWVar9.blendWrote == false) {
			if (pWVar9.lc == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localPosition(pWVar9.lc);
			pUVar11 = pWVar9.lc;
			(pWVar9.savedLP).x = UVar21.x;
			(pWVar9.savedLP).y = UVar21.y;
			(pWVar9.savedLP).z = UVar21.z;
			if (pUVar11 == null) goto LAB_02aadce0;
			UVar22 = UnityEngine_Transform.get_localRotation(pUVar11);
			pUVar11 = pWVar9.rc;
			(pWVar9.savedLR).x = UVar22.x;
			(pWVar9.savedLR).y = UVar22.y;
			(pWVar9.savedLR).z = UVar22.z;
			(pWVar9.savedLR).w = UVar22.w;
			if (pUVar11 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localPosition(pUVar11);
			pUVar11 = pWVar9.rc;
			(pWVar9.savedLPr).x = UVar21.x;
			(pWVar9.savedLPr).y = UVar21.y;
			(pWVar9.savedLPr).z = UVar21.z;
			if (pUVar11 == null) goto LAB_02aadce0;
			UVar22 = UnityEngine_Transform.get_localRotation(pUVar11);
			(pWVar9.savedLRr).x = UVar22.x;
			(pWVar9.savedLRr).y = UVar22.y;
			(pWVar9.savedLRr).z = UVar22.z;
			(pWVar9.savedLRr).w = UVar22.w;
		}
		pUVar11 = pWVar9.head;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.CrossedPose(pUVar11,true,&UStack_80,&UStack_90,in_x4);
		Wardraft_Player_FocusHandHold.CrossedPose(pWVar9.head,false,&UStack_a0,&UStack_b0,in_x4);
		fVar7 = UStack_80.z;
		pUVar11 = pWVar9.lc;
		if (pUVar11 != null) {
			fVar5 = UStack_80.x;
			fVar6 = UStack_80.y;
			pUVar10 = UnityEngine_Transform.get_parent(pUVar11);
			if (pUVar10 != null) {
				t = fVar12 * fVar12 * (3.0 - (fVar12 + fVar12));
				UVar21 = UnityEngine_Transform.TransformPoint(pUVar10,(pWVar9.savedLP).x,(pWVar9.savedLP).y,(pWVar9.savedLP).z);
				uVar3 = UStack_90._8_8_;
				uVar1 = UStack_90._0_8_;
				fVar12 = t;
				if (t < 0.0) {
					fVar12 = 0.0;
				}
				if ((pWVar9.lc != null) && (pUVar10 = UnityEngine_Transform.get_parent(pWVar9.lc), pUVar10 != null)) {
					UVar22 = UnityEngine_Transform.get_rotation(pUVar10);
					uVar4 = UStack_90._8_8_;
					uVar2 = UStack_90._0_8_;
					fVar16 = UVar22.w;
					fVar15 = UVar22.z;
					fVar14 = UVar22.y;
					fVar13 = UVar22.x;
					fVar17 = (pWVar9.savedLR).x;
					fVar20 = (pWVar9.savedLR).y;
					fVar19 = (pWVar9.savedLR).z;
					fVar18 = (pWVar9.savedLR).w;
					b.w = ((fVar16 * fVar18 - fVar13 * fVar17) - fVar14 * fVar20) - fVar15 * fVar19;
					b.x = (fVar14 * fVar19 + fVar16 * fVar17 + fVar13 * fVar18) - fVar15 * fVar20;
					b.y = (fVar15 * fVar17 + fVar16 * fVar20 + fVar14 * fVar18) - fVar13 * fVar19;
					b.z = (fVar13 * fVar20 + fVar16 * fVar19 + fVar15 * fVar18) - fVar14 * fVar17;
					UStack_90.z = (float)uVar3;
					UStack_90.w = SUB84(uVar3,4);
					a.z = UStack_90.z;
					a.w = UStack_90.w;
					UStack_90.x = (float)uVar1;
					UStack_90.y = SUB84(uVar1,4);
					a.x = UStack_90.x;
					a.y = UStack_90.y;
					UStack_90._0_8_ = uVar2;
					UStack_90._8_8_ = uVar4;
					UVar22 = UnityEngine_Quaternion.Slerp(a,b,t);
					position_00.y = fVar6 + fVar12 * (UVar21.y - fVar6);
					position_00.x = fVar5 + fVar12 * (UVar21.x - fVar5);
					position_00.z = fVar7 + fVar12 * (UVar21.z - fVar7);
					UnityEngine_Transform.SetPositionAndRotation(pUVar11,position_00,UVar22);
					fVar7 = UStack_a0.z;
					pUVar11 = pWVar9.rc;
					if (pUVar11 != null) {
						fVar5 = UStack_a0.x;
						fVar6 = UStack_a0.y;
						pUVar10 = UnityEngine_Transform.get_parent(pUVar11);
						if (pUVar10 != null) {
							UVar21 = UnityEngine_Transform.TransformPoint(pUVar10,(pWVar9.savedLPr).x,(pWVar9.savedLPr).y, (pWVar9.savedLPr).z);
							uVar3 = UStack_b0._8_8_;
							uVar1 = UStack_b0._0_8_;
							if ((pWVar9.rc != null) && (pUVar10 = UnityEngine_Transform.get_parent(pWVar9.rc), pUVar10 != null)) {
								UVar22 = UnityEngine_Transform.get_rotation(pUVar10);
								uVar4 = UStack_b0._8_8_;
								uVar2 = UStack_b0._0_8_;
								fVar16 = UVar22.w;
								fVar15 = UVar22.z;
								fVar14 = UVar22.y;
								fVar13 = UVar22.x;
								fVar17 = (pWVar9.savedLRr).x;
								fVar20 = (pWVar9.savedLRr).y;
								fVar19 = (pWVar9.savedLRr).z;
								fVar18 = (pWVar9.savedLRr).w;
								b_00.w = ((fVar16 * fVar18 - fVar13 * fVar17) - fVar14 * fVar20) - fVar15 * fVar19;
								b_00.x = (fVar14 * fVar19 + fVar16 * fVar17 + fVar13 * fVar18) - fVar15 * fVar20;
								b_00.y = (fVar15 * fVar17 + fVar16 * fVar20 + fVar14 * fVar18) - fVar13 * fVar19;
								b_00.z = (fVar13 * fVar20 + fVar16 * fVar19 + fVar15 * fVar18) - fVar14 * fVar17;
								UStack_b0.z = (float)uVar3;
								UStack_b0.w = SUB84(uVar3,4);
								a_00.z = UStack_b0.z;
								a_00.w = UStack_b0.w;
								UStack_b0.x = (float)uVar1;
								UStack_b0.y = SUB84(uVar1,4);
								a_00.x = UStack_b0.x;
								a_00.y = UStack_b0.y;
								UStack_b0._0_8_ = uVar2;
								UStack_b0._8_8_ = uVar4;
								UVar22 = UnityEngine_Quaternion.Slerp(a_00,b_00,t);
								position_01.y = fVar6 + fVar12 * (UVar21.y - fVar6);
								position_01.x = fVar5 + fVar12 * (UVar21.x - fVar5);
								position_01.z = fVar7 + fVar12 * (UVar21.z - fVar7);
								UnityEngine_Transform.SetPositionAndRotation(pUVar11,position_01,UVar22);
								if (pWVar9.lc != null) {
									UVar21 = UnityEngine_Transform.get_localPosition(pWVar9.lc);
									pUVar11 = pWVar9.rc;
									(pWVar9.wroteLP).x = UVar21.x;
									(pWVar9.wroteLP).y = UVar21.y;
									(pWVar9.wroteLP).z = UVar21.z;
									if (pUVar11 != null) {
										UVar21 = UnityEngine_Transform.get_localPosition(pUVar11);
										(pWVar9.wroteLPr).x = UVar21.x;
										(pWVar9.wroteLPr).y = UVar21.y;
										(pWVar9.wroteLPr).z = UVar21.z;
										pWVar9.blendWrote = true;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02aadce0:
		ThrowNullReferenceException();
	}

	public static bool HeldTouching(bool left)
	{
		return false;
	}

	public static void CrossedPose(Transform headT, bool left, out Vector3 pos, out Quaternion rot)
	{
		long lVar1;
		long lVar2;
		bool bVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Player_FocusHandHold_StaticFields *pWVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Quaternion_o UVar26;

		if (headT != null) {
			UVar24 = UnityEngine_Transform.get_position(headT);
			UVar25 = UnityEngine_Transform.get_forward(headT);
			fVar22 = UVar25.z;
			fVar20 = UVar25.x;
			fVar12 = fVar22 * fVar22 + fVar20 * fVar20 + 0.0;
			if (fVar12 < 0.0001) {
				UVar25 = UnityEngine_Transform.get_up(headT);
				fVar22 = UVar25.z;
				fVar20 = UVar25.x;
				fVar12 = fVar20 * fVar20 + 0.0 + fVar22 * fVar22;
			}
			if (fVar12 <= 1e-06) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar4.forwardVector).x;
				fVar21 = (pUVar4.forwardVector).y;
				fVar22 = (pUVar4.forwardVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar12);
				if (fVar12 <= 1e-05) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar20 = (pUVar4.zeroVector).x;
					fVar21 = (pUVar4.zeroVector).y;
					fVar22 = (pUVar4.zeroVector).z;
				}
				else {
					fVar20 = fVar20 / fVar12;
					fVar21 = 0.0 / fVar12;
					fVar22 = fVar22 / fVar12;
				}
			}
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = (pUVar4.upVector).y;
			fVar6 = (pUVar4.upVector).z;
			fVar8 = (pUVar4.upVector).x;
			fVar18 = fVar22 * fVar12 - fVar21 * fVar6;
			fVar6 = fVar20 * fVar6 - fVar22 * fVar8;
			fVar12 = fVar21 * fVar8 - fVar20 * fVar12;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar3 = cRam0000000005e09137 == '\0';
			}
			else {
				bVar3 = false;
			}
			pWVar5 = Wardraft_Player_FocusHandHold_TypeInfo.static_fields;
			lVar1 = 0x30;
			if (!left) {
				lVar1 = 0x3c;
			}
			lVar2 = 0x28;
			if (!left) {
				lVar2 = 0x34;
			}
			fVar8 = *(float *)((long)&pWVar5.instance + lVar2);
			lVar2 = 0x2c;
			if (!left) {
				lVar2 = 0x38;
			}
			fVar16 = *(float *)((long)&pWVar5.instance + lVar2);
			fVar13 = *(float *)((long)&pWVar5.instance + lVar1);
			if (bVar3) {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
			}
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar7 = (pUVar4.upVector).y;
			fVar9 = (pUVar4.upVector).z;
			pos.x = fVar20 * fVar13 + UVar24.x + fVar18 * fVar8 + fVar16 * (pUVar4.upVector).x;
			pos.y = fVar21 * fVar13 + UVar24.y + fVar6 * fVar8 + fVar16 * fVar7;
			pos.z = fVar22 * fVar13 + UVar24.z + fVar12 * fVar8 + fVar16 * fVar9;
			fVar8 = 1.0;
			if (!left) {
				fVar8 = -1.0;
			}
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar3 = cRam0000000005e09137 == '\0';
			}
			else {
				bVar3 = false;
			}
			pWVar5 = Wardraft_Player_FocusHandHold_TypeInfo.static_fields;
			fVar13 = fVar8 * (pWVar5.LeftFwd).x;
			if (bVar3) {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
				pWVar5 = Wardraft_Player_FocusHandHold_TypeInfo.static_fields;
			}
			fVar16 = (pWVar5.LeftFwd).y;
			fVar7 = (pWVar5.LeftFwd).z;
			fVar10 = (pWVar5.LeftUp).x;
			fVar17 = (pWVar5.LeftUp).y;
			fVar9 = (pWVar5.LeftUp).z;
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar23 = (pUVar4.upVector).x;
			fVar15 = (pUVar4.upVector).y;
			fVar11 = (pUVar4.upVector).z;
			fVar19 = fVar18 * fVar13 + fVar23 * fVar16 + fVar20 * fVar7;
			fVar14 = fVar6 * fVar13 + fVar15 * fVar16 + fVar21 * fVar7;
			fVar8 = fVar8 * fVar10;
			fVar13 = fVar12 * fVar13 + fVar11 * fVar16 + fVar22 * fVar7;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar16 = SQRT(fVar13 * fVar13 + fVar19 * fVar19 + fVar14 * fVar14);
			if (fVar16 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar19 = (pUVar4.zeroVector).x;
				fVar14 = (pUVar4.zeroVector).y;
				fVar13 = (pUVar4.zeroVector).z;
			}
			else {
				fVar13 = fVar13 / fVar16;
				fVar19 = fVar19 / fVar16;
				fVar14 = fVar14 / fVar16;
			}
			fVar20 = fVar18 * fVar8 + fVar23 * fVar17 + fVar20 * fVar9;
			fVar21 = fVar6 * fVar8 + fVar15 * fVar17 + fVar21 * fVar9;
			fVar12 = fVar12 * fVar8 + fVar11 * fVar17 + fVar22 * fVar9;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar22 = SQRT(fVar12 * fVar12 + fVar20 * fVar20 + fVar21 * fVar21);
			if (fVar22 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar4.zeroVector).x;
				fVar21 = (pUVar4.zeroVector).y;
				fVar12 = (pUVar4.zeroVector).z;
			}
			else {
				fVar20 = fVar20 / fVar22;
				fVar21 = fVar21 / fVar22;
				fVar12 = fVar12 / fVar22;
			}
			UVar24.y = fVar21;
			UVar24.x = fVar20;
			UVar24.z = fVar12;
			UVar25.y = fVar14;
			UVar25.x = fVar19;
			UVar25.z = fVar13;
			UVar26 = UnityEngine_Quaternion.LookRotation(UVar25,UVar24);
			rot.x = UVar26.x;
			rot.y = UVar26.y;
			rot.z = UVar26.z;
			rot.w = UVar26.w;
			return;
		}
		ThrowNullReferenceException();
	}

	public static void End()
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_Player_FocusHandHold_o *pWVar2;
		float fVar3;

		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_FocusHandHold.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			return;
		}
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_FocusHandHold.instance;
		if (pWVar2 != null) {
			if (pWVar2.holding == false) {
				return;
			}
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Player_FocusHandHold.instance;
				if (pWVar2 == null) goto LAB_02aac8d8;
			}
			pWVar2.holding = false;
			Wardraft_Player_FocusHandHold.ToRaw(pWVar2.lc,true,method_00);
			pWVar2 = Wardraft_Player_FocusHandHold.instance;
			if (pWVar2 != null) {
				Wardraft_Player_FocusHandHold.ToRaw(pWVar2.rc,false,method_00);
				pWVar2 = Wardraft_Player_FocusHandHold.instance;
				fVar3 = UnityEngine_Time.get_unscaledTime();
				if (pWVar2 != null) {
					pWVar2.blendStart = fVar3;
					return;
				}
			}
		}
		LAB_02aac8d8:
		ThrowNullReferenceException();
	}

	public static bool get_Blending()
	{
		bool bVar1;
		Wardraft_Player_FocusHandHold_o *pWVar2;

		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_FocusHandHold.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Player_FocusHandHold.instance;
			bVar1 = 0.0 <= pWVar2.blendStart;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static void ToRaw(Transform t, bool left)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		undefined8 *puVar4;
		bool bVar5;
		int node;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar8;
		UnityEngine_Quaternion_o UStack_80;
		UnityEngine_Vector3_o UStack_70;
		UnityEngine_XR_InputDevice_o UStack_60;
		System_Nullable_Vector3__o SStack_50;

		SStack_50.hasValue = false;
		SStack_50._1_3_ = 0;
		SStack_50.value.x = 0.0;
		SStack_50.value.y = 0.0;
		SStack_50.value.z = 0.0;
		UStack_60 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		UStack_70.z = 0.0;
		UStack_80.z = 0.0;
		UStack_80.w = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(t,null);
		if (!bVar5) {
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar1 = 8;
			if (!left) {
				lVar1 = 0x18;
			}
			puVar4 = (undefined8 *) ((long)&Wardraft_Player_FocusHandHold.instance + lVar1);
			SStack_50.value._4_8_ = puVar4[1];
			SStack_50._0_8_ = *puVar4;
			if (SStack_50.hasValue != false) {
				x = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					UVar6 = System_Nullable<Vector3>.get_Value(&SStack_50, Method_System_Nullable<Vector3>_get_Value__);
					if ((t != null) && (UVar8 = UnityEngine_Transform.get_rotation(t), x != null)) {
						lVar1 = 0xf0;
						if (!left) {
							lVar1 = 0xe4;
						}
						lVar2 = 0xec;
						if (!left) {
							lVar2 = 0xe0;
						}
						lVar3 = 0xe8;
						if (!left) {
							lVar3 = 0xdc;
						}
						UVar7.x = *(undefined4 *)((long)&x.klass + lVar3);
						UVar7.y = *(undefined4 *)((long)&x.klass + lVar2);
						UVar7.z = *(float *)((long)&x.klass + lVar1);
						UVar7 = UnityEngine_Quaternion.op_Multiply(UVar8,UVar7);
						value.z = UVar6.z - UVar7.z;
						value.y = UVar6.y - UVar7.y;
						value.x = UVar6.x - UVar7.x;
						UnityEngine_Transform.set_position(t,value);
						return;
					}
					goto LAB_02aae5b4;
				}
			}
			node = 4;
			if (!left) {
				node = 5;
			}
			UStack_60 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(node);
			bVar5 = UnityEngine_XR_InputDevice.get_isValid(&UStack_60);
			if (bVar5) {
				if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_60, (UnityEngine_XR_CommonUsages.devicePosition). _name_k__BackingField,&UStack_70);
				if (bVar5) {
					if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_60, (UnityEngine_XR_CommonUsages.deviceRotation). _name_k__BackingField,&UStack_80);
					if (bVar5) {
						if (t == null) {
		LAB_02aae5b4:
							ThrowNullReferenceException();
						}
						UVar6.z = UStack_70.z;
						UVar6.x = UStack_70.x;
						UVar6.y = UStack_70.y;
						UnityEngine_Transform.set_localPosition(t,UVar6);
						UVar8.z = UStack_80.z;
						UVar8.w = UStack_80.w;
						UVar8.x = UStack_80.x;
						UVar8.y = UStack_80.y;
						UnityEngine_Transform.set_localRotation(t,UVar8);
					}
				}
			}
		}
		return;
	}

	private void Update()
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o position;
		undefined8 uVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		bool bVar8;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		UnityEngine_Transform_o *pUVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float t;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o a;
		UnityEngine_Quaternion_o a_00;
		UnityEngine_Quaternion_o b;
		UnityEngine_Quaternion_o b_00;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Quaternion_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Quaternion_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Quaternion_o UStack_90;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		UStack_90.z = 0.0;
		UStack_90.w = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.w = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		pUVar10 = this.lc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.rc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		if (this.holding != false) {
			pUVar10 = this.head;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_c0,&UStack_d0,in_x4);
			Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_e0,&UStack_f0,in_x4);
			if (this.lc != null) {
				UVar21.z = UStack_d0.z;
				UVar21.w = UStack_d0.w;
				UVar21.x = UStack_d0.x;
				UVar21.y = UStack_d0.y;
				UVar20.z = UStack_c0.z;
				UVar20.x = UStack_c0.x;
				UVar20.y = UStack_c0.y;
				UnityEngine_Transform.SetPositionAndRotation(this.lc,UVar20,UVar21);
				if (this.rc != null) {
					rotation.z = UStack_f0.z;
					rotation.w = UStack_f0.w;
					rotation.x = UStack_f0.x;
					rotation.y = UStack_f0.y;
					position.z = UStack_e0.z;
					position.x = UStack_e0.x;
					position.y = UStack_e0.y;
					UnityEngine_Transform.SetPositionAndRotation(this.rc,position,rotation);
					return;
				}
			}
			goto LAB_02aadce0;
		}
		if (this.blendStart < 0.0) {
			return;
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		fVar11 = (fVar11 - this.blendStart) / 0.18;
		if (1.0 <= fVar11) {
			this.blendStart = -1.0;
			return;
		}
		if (this.blendWrote == false) {
			if (this.lc == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localPosition(this.lc);
			pUVar10 = this.lc;
			(this.savedLP).x = UVar20.x;
			(this.savedLP).y = UVar20.y;
			(this.savedLP).z = UVar20.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localRotation(pUVar10);
			pUVar10 = this.rc;
			(this.savedLR).x = UVar21.x;
			(this.savedLR).y = UVar21.y;
			(this.savedLR).z = UVar21.z;
			(this.savedLR).w = UVar21.w;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localPosition(pUVar10);
			pUVar10 = this.rc;
			(this.savedLPr).x = UVar20.x;
			(this.savedLPr).y = UVar20.y;
			(this.savedLPr).z = UVar20.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localRotation(pUVar10);
			(this.savedLRr).x = UVar21.x;
			(this.savedLRr).y = UVar21.y;
			(this.savedLRr).z = UVar21.z;
			(this.savedLRr).w = UVar21.w;
		}
		pUVar10 = this.head;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_80,&UStack_90,in_x4);
		Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_a0,&UStack_b0,in_x4);
		fVar7 = UStack_80.z;
		pUVar10 = this.lc;
		if (pUVar10 != null) {
			fVar5 = UStack_80.x;
			fVar6 = UStack_80.y;
			pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
			if (pUVar9 != null) {
				t = fVar11 * fVar11 * (3.0 - (fVar11 + fVar11));
				UVar20 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLP).x,(this.savedLP).y,(this.savedLP).z);
				uVar3 = UStack_90._8_8_;
				uVar1 = UStack_90._0_8_;
				fVar11 = t;
				if (t < 0.0) {
					fVar11 = 0.0;
				}
				if ((this.lc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.lc), pUVar9 != null)) {
					UVar21 = UnityEngine_Transform.get_rotation(pUVar9);
					uVar4 = UStack_90._8_8_;
					uVar2 = UStack_90._0_8_;
					fVar15 = UVar21.w;
					fVar14 = UVar21.z;
					fVar13 = UVar21.y;
					fVar12 = UVar21.x;
					fVar16 = (this.savedLR).x;
					fVar19 = (this.savedLR).y;
					fVar18 = (this.savedLR).z;
					fVar17 = (this.savedLR).w;
					b.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
					b.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
					b.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
					b.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
					UStack_90.z = (float)uVar3;
					UStack_90.w = SUB84(uVar3,4);
					a.z = UStack_90.z;
					a.w = UStack_90.w;
					UStack_90.x = (float)uVar1;
					UStack_90.y = SUB84(uVar1,4);
					a.x = UStack_90.x;
					a.y = UStack_90.y;
					UStack_90._0_8_ = uVar2;
					UStack_90._8_8_ = uVar4;
					UVar21 = UnityEngine_Quaternion.Slerp(a,b,t);
					position_00.y = fVar6 + fVar11 * (UVar20.y - fVar6);
					position_00.x = fVar5 + fVar11 * (UVar20.x - fVar5);
					position_00.z = fVar7 + fVar11 * (UVar20.z - fVar7);
					UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_00,UVar21);
					fVar7 = UStack_a0.z;
					pUVar10 = this.rc;
					if (pUVar10 != null) {
						fVar5 = UStack_a0.x;
						fVar6 = UStack_a0.y;
						pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
						if (pUVar9 != null) {
							UVar20 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLPr).x,(this.savedLPr).y, (this.savedLPr).z);
							uVar3 = UStack_b0._8_8_;
							uVar1 = UStack_b0._0_8_;
							if ((this.rc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.rc), pUVar9 != null)) {
								UVar21 = UnityEngine_Transform.get_rotation(pUVar9);
								uVar4 = UStack_b0._8_8_;
								uVar2 = UStack_b0._0_8_;
								fVar15 = UVar21.w;
								fVar14 = UVar21.z;
								fVar13 = UVar21.y;
								fVar12 = UVar21.x;
								fVar16 = (this.savedLRr).x;
								fVar19 = (this.savedLRr).y;
								fVar18 = (this.savedLRr).z;
								fVar17 = (this.savedLRr).w;
								b_00.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
								b_00.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
								b_00.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
								b_00.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
								UStack_b0.z = (float)uVar3;
								UStack_b0.w = SUB84(uVar3,4);
								a_00.z = UStack_b0.z;
								a_00.w = UStack_b0.w;
								UStack_b0.x = (float)uVar1;
								UStack_b0.y = SUB84(uVar1,4);
								a_00.x = UStack_b0.x;
								a_00.y = UStack_b0.y;
								UStack_b0._0_8_ = uVar2;
								UStack_b0._8_8_ = uVar4;
								UVar21 = UnityEngine_Quaternion.Slerp(a_00,b_00,t);
								position_01.y = fVar6 + fVar11 * (UVar20.y - fVar6);
								position_01.x = fVar5 + fVar11 * (UVar20.x - fVar5);
								position_01.z = fVar7 + fVar11 * (UVar20.z - fVar7);
								UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_01,UVar21);
								if (this.lc != null) {
									UVar20 = UnityEngine_Transform.get_localPosition(this.lc);
									pUVar10 = this.rc;
									(this.wroteLP).x = UVar20.x;
									(this.wroteLP).y = UVar20.y;
									(this.wroteLP).z = UVar20.z;
									if (pUVar10 != null) {
										UVar20 = UnityEngine_Transform.get_localPosition(pUVar10);
										(this.wroteLPr).x = UVar20.x;
										(this.wroteLPr).y = UVar20.y;
										(this.wroteLPr).z = UVar20.z;
										this.blendWrote = true;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02aadce0:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o position;
		undefined8 uVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		bool bVar8;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		UnityEngine_Transform_o *pUVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float t;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Quaternion_o a;
		UnityEngine_Quaternion_o a_00;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Quaternion_o b;
		UnityEngine_Quaternion_o b_00;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Quaternion_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Quaternion_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Quaternion_o UStack_90;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		UStack_90.z = 0.0;
		UStack_90.w = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.w = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		pUVar10 = this.lc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.rc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		if (this.holding != false) {
			pUVar10 = this.head;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_c0,&UStack_d0,in_x4);
			Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_e0,&UStack_f0,in_x4);
			if (this.lc != null) {
				UVar20.z = UStack_d0.z;
				UVar20.w = UStack_d0.w;
				UVar20.x = UStack_d0.x;
				UVar20.y = UStack_d0.y;
				UVar21.z = UStack_c0.z;
				UVar21.x = UStack_c0.x;
				UVar21.y = UStack_c0.y;
				UnityEngine_Transform.SetPositionAndRotation(this.lc,UVar21,UVar20);
				if (this.rc != null) {
					rotation.z = UStack_f0.z;
					rotation.w = UStack_f0.w;
					rotation.x = UStack_f0.x;
					rotation.y = UStack_f0.y;
					position.z = UStack_e0.z;
					position.x = UStack_e0.x;
					position.y = UStack_e0.y;
					UnityEngine_Transform.SetPositionAndRotation(this.rc,position,rotation);
					return;
				}
			}
			goto LAB_02aadce0;
		}
		if (this.blendStart < 0.0) {
			return;
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		fVar11 = (fVar11 - this.blendStart) / 0.18;
		if (1.0 <= fVar11) {
			this.blendStart = -1.0;
			return;
		}
		if (this.blendWrote == false) {
			if (this.lc == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localPosition(this.lc);
			pUVar10 = this.lc;
			(this.savedLP).x = UVar21.x;
			(this.savedLP).y = UVar21.y;
			(this.savedLP).z = UVar21.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localRotation(pUVar10);
			pUVar10 = this.rc;
			(this.savedLR).x = UVar20.x;
			(this.savedLR).y = UVar20.y;
			(this.savedLR).z = UVar20.z;
			(this.savedLR).w = UVar20.w;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localPosition(pUVar10);
			pUVar10 = this.rc;
			(this.savedLPr).x = UVar21.x;
			(this.savedLPr).y = UVar21.y;
			(this.savedLPr).z = UVar21.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localRotation(pUVar10);
			(this.savedLRr).x = UVar20.x;
			(this.savedLRr).y = UVar20.y;
			(this.savedLRr).z = UVar20.z;
			(this.savedLRr).w = UVar20.w;
		}
		pUVar10 = this.head;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_80,&UStack_90,in_x4);
		Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_a0,&UStack_b0,in_x4);
		fVar7 = UStack_80.z;
		pUVar10 = this.lc;
		if (pUVar10 != null) {
			fVar5 = UStack_80.x;
			fVar6 = UStack_80.y;
			pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
			if (pUVar9 != null) {
				t = fVar11 * fVar11 * (3.0 - (fVar11 + fVar11));
				UVar21 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLP).x,(this.savedLP).y,(this.savedLP).z);
				uVar3 = UStack_90._8_8_;
				uVar1 = UStack_90._0_8_;
				fVar11 = t;
				if (t < 0.0) {
					fVar11 = 0.0;
				}
				if ((this.lc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.lc), pUVar9 != null)) {
					UVar20 = UnityEngine_Transform.get_rotation(pUVar9);
					uVar4 = UStack_90._8_8_;
					uVar2 = UStack_90._0_8_;
					fVar15 = UVar20.w;
					fVar14 = UVar20.z;
					fVar13 = UVar20.y;
					fVar12 = UVar20.x;
					fVar16 = (this.savedLR).x;
					fVar19 = (this.savedLR).y;
					fVar18 = (this.savedLR).z;
					fVar17 = (this.savedLR).w;
					b.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
					b.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
					b.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
					b.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
					UStack_90.z = (float)uVar3;
					UStack_90.w = SUB84(uVar3,4);
					a.z = UStack_90.z;
					a.w = UStack_90.w;
					UStack_90.x = (float)uVar1;
					UStack_90.y = SUB84(uVar1,4);
					a.x = UStack_90.x;
					a.y = UStack_90.y;
					UStack_90._0_8_ = uVar2;
					UStack_90._8_8_ = uVar4;
					UVar20 = UnityEngine_Quaternion.Slerp(a,b,t);
					position_00.y = fVar6 + fVar11 * (UVar21.y - fVar6);
					position_00.x = fVar5 + fVar11 * (UVar21.x - fVar5);
					position_00.z = fVar7 + fVar11 * (UVar21.z - fVar7);
					UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_00,UVar20);
					fVar7 = UStack_a0.z;
					pUVar10 = this.rc;
					if (pUVar10 != null) {
						fVar5 = UStack_a0.x;
						fVar6 = UStack_a0.y;
						pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
						if (pUVar9 != null) {
							UVar21 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLPr).x,(this.savedLPr).y, (this.savedLPr).z);
							uVar3 = UStack_b0._8_8_;
							uVar1 = UStack_b0._0_8_;
							if ((this.rc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.rc), pUVar9 != null)) {
								UVar20 = UnityEngine_Transform.get_rotation(pUVar9);
								uVar4 = UStack_b0._8_8_;
								uVar2 = UStack_b0._0_8_;
								fVar15 = UVar20.w;
								fVar14 = UVar20.z;
								fVar13 = UVar20.y;
								fVar12 = UVar20.x;
								fVar16 = (this.savedLRr).x;
								fVar19 = (this.savedLRr).y;
								fVar18 = (this.savedLRr).z;
								fVar17 = (this.savedLRr).w;
								b_00.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
								b_00.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
								b_00.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
								b_00.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
								UStack_b0.z = (float)uVar3;
								UStack_b0.w = SUB84(uVar3,4);
								a_00.z = UStack_b0.z;
								a_00.w = UStack_b0.w;
								UStack_b0.x = (float)uVar1;
								UStack_b0.y = SUB84(uVar1,4);
								a_00.x = UStack_b0.x;
								a_00.y = UStack_b0.y;
								UStack_b0._0_8_ = uVar2;
								UStack_b0._8_8_ = uVar4;
								UVar20 = UnityEngine_Quaternion.Slerp(a_00,b_00,t);
								position_01.y = fVar6 + fVar11 * (UVar21.y - fVar6);
								position_01.x = fVar5 + fVar11 * (UVar21.x - fVar5);
								position_01.z = fVar7 + fVar11 * (UVar21.z - fVar7);
								UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_01,UVar20);
								if (this.lc != null) {
									UVar21 = UnityEngine_Transform.get_localPosition(this.lc);
									pUVar10 = this.rc;
									(this.wroteLP).x = UVar21.x;
									(this.wroteLP).y = UVar21.y;
									(this.wroteLP).z = UVar21.z;
									if (pUVar10 != null) {
										UVar21 = UnityEngine_Transform.get_localPosition(pUVar10);
										(this.wroteLPr).x = UVar21.x;
										(this.wroteLPr).y = UVar21.y;
										(this.wroteLPr).z = UVar21.z;
										this.blendWrote = true;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02aadce0:
		ThrowNullReferenceException();
	}

	[BeforeRenderOrder(600)]
	private void BeforeRender()
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o position;
		undefined8 uVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		bool bVar8;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		UnityEngine_Transform_o *pUVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float t;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Quaternion_o b;
		UnityEngine_Quaternion_o b_00;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o a;
		UnityEngine_Quaternion_o a_00;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Quaternion_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Quaternion_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Quaternion_o UStack_90;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		UStack_90.z = 0.0;
		UStack_90.w = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.w = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		pUVar10 = this.lc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.rc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		if (this.holding != false) {
			pUVar10 = this.head;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_c0,&UStack_d0,in_x4);
			Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_e0,&UStack_f0,in_x4);
			if (this.lc != null) {
				UVar21.z = UStack_d0.z;
				UVar21.w = UStack_d0.w;
				UVar21.x = UStack_d0.x;
				UVar21.y = UStack_d0.y;
				UVar20.z = UStack_c0.z;
				UVar20.x = UStack_c0.x;
				UVar20.y = UStack_c0.y;
				UnityEngine_Transform.SetPositionAndRotation(this.lc,UVar20,UVar21);
				if (this.rc != null) {
					rotation.z = UStack_f0.z;
					rotation.w = UStack_f0.w;
					rotation.x = UStack_f0.x;
					rotation.y = UStack_f0.y;
					position.z = UStack_e0.z;
					position.x = UStack_e0.x;
					position.y = UStack_e0.y;
					UnityEngine_Transform.SetPositionAndRotation(this.rc,position,rotation);
					return;
				}
			}
			goto LAB_02aadce0;
		}
		if (this.blendStart < 0.0) {
			return;
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		fVar11 = (fVar11 - this.blendStart) / 0.18;
		if (1.0 <= fVar11) {
			this.blendStart = -1.0;
			return;
		}
		if (this.blendWrote == false) {
			if (this.lc == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localPosition(this.lc);
			pUVar10 = this.lc;
			(this.savedLP).x = UVar20.x;
			(this.savedLP).y = UVar20.y;
			(this.savedLP).z = UVar20.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localRotation(pUVar10);
			pUVar10 = this.rc;
			(this.savedLR).x = UVar21.x;
			(this.savedLR).y = UVar21.y;
			(this.savedLR).z = UVar21.z;
			(this.savedLR).w = UVar21.w;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localPosition(pUVar10);
			pUVar10 = this.rc;
			(this.savedLPr).x = UVar20.x;
			(this.savedLPr).y = UVar20.y;
			(this.savedLPr).z = UVar20.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localRotation(pUVar10);
			(this.savedLRr).x = UVar21.x;
			(this.savedLRr).y = UVar21.y;
			(this.savedLRr).z = UVar21.z;
			(this.savedLRr).w = UVar21.w;
		}
		pUVar10 = this.head;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_80,&UStack_90,in_x4);
		Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_a0,&UStack_b0,in_x4);
		fVar7 = UStack_80.z;
		pUVar10 = this.lc;
		if (pUVar10 != null) {
			fVar5 = UStack_80.x;
			fVar6 = UStack_80.y;
			pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
			if (pUVar9 != null) {
				t = fVar11 * fVar11 * (3.0 - (fVar11 + fVar11));
				UVar20 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLP).x,(this.savedLP).y,(this.savedLP).z);
				uVar3 = UStack_90._8_8_;
				uVar1 = UStack_90._0_8_;
				fVar11 = t;
				if (t < 0.0) {
					fVar11 = 0.0;
				}
				if ((this.lc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.lc), pUVar9 != null)) {
					UVar21 = UnityEngine_Transform.get_rotation(pUVar9);
					uVar4 = UStack_90._8_8_;
					uVar2 = UStack_90._0_8_;
					fVar15 = UVar21.w;
					fVar14 = UVar21.z;
					fVar13 = UVar21.y;
					fVar12 = UVar21.x;
					fVar16 = (this.savedLR).x;
					fVar19 = (this.savedLR).y;
					fVar18 = (this.savedLR).z;
					fVar17 = (this.savedLR).w;
					b.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
					b.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
					b.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
					b.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
					UStack_90.z = (float)uVar3;
					UStack_90.w = SUB84(uVar3,4);
					a.z = UStack_90.z;
					a.w = UStack_90.w;
					UStack_90.x = (float)uVar1;
					UStack_90.y = SUB84(uVar1,4);
					a.x = UStack_90.x;
					a.y = UStack_90.y;
					UStack_90._0_8_ = uVar2;
					UStack_90._8_8_ = uVar4;
					UVar21 = UnityEngine_Quaternion.Slerp(a,b,t);
					position_00.y = fVar6 + fVar11 * (UVar20.y - fVar6);
					position_00.x = fVar5 + fVar11 * (UVar20.x - fVar5);
					position_00.z = fVar7 + fVar11 * (UVar20.z - fVar7);
					UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_00,UVar21);
					fVar7 = UStack_a0.z;
					pUVar10 = this.rc;
					if (pUVar10 != null) {
						fVar5 = UStack_a0.x;
						fVar6 = UStack_a0.y;
						pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
						if (pUVar9 != null) {
							UVar20 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLPr).x,(this.savedLPr).y, (this.savedLPr).z);
							uVar3 = UStack_b0._8_8_;
							uVar1 = UStack_b0._0_8_;
							if ((this.rc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.rc), pUVar9 != null)) {
								UVar21 = UnityEngine_Transform.get_rotation(pUVar9);
								uVar4 = UStack_b0._8_8_;
								uVar2 = UStack_b0._0_8_;
								fVar15 = UVar21.w;
								fVar14 = UVar21.z;
								fVar13 = UVar21.y;
								fVar12 = UVar21.x;
								fVar16 = (this.savedLRr).x;
								fVar19 = (this.savedLRr).y;
								fVar18 = (this.savedLRr).z;
								fVar17 = (this.savedLRr).w;
								b_00.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
								b_00.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
								b_00.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
								b_00.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
								UStack_b0.z = (float)uVar3;
								UStack_b0.w = SUB84(uVar3,4);
								a_00.z = UStack_b0.z;
								a_00.w = UStack_b0.w;
								UStack_b0.x = (float)uVar1;
								UStack_b0.y = SUB84(uVar1,4);
								a_00.x = UStack_b0.x;
								a_00.y = UStack_b0.y;
								UStack_b0._0_8_ = uVar2;
								UStack_b0._8_8_ = uVar4;
								UVar21 = UnityEngine_Quaternion.Slerp(a_00,b_00,t);
								position_01.y = fVar6 + fVar11 * (UVar20.y - fVar6);
								position_01.x = fVar5 + fVar11 * (UVar20.x - fVar5);
								position_01.z = fVar7 + fVar11 * (UVar20.z - fVar7);
								UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_01,UVar21);
								if (this.lc != null) {
									UVar20 = UnityEngine_Transform.get_localPosition(this.lc);
									pUVar10 = this.rc;
									(this.wroteLP).x = UVar20.x;
									(this.wroteLP).y = UVar20.y;
									(this.wroteLP).z = UVar20.z;
									if (pUVar10 != null) {
										UVar20 = UnityEngine_Transform.get_localPosition(pUVar10);
										(this.wroteLPr).x = UVar20.x;
										(this.wroteLPr).y = UVar20.y;
										(this.wroteLPr).z = UVar20.z;
										this.blendWrote = true;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02aadce0:
		ThrowNullReferenceException();
	}

	public static void RestoreVisualWrite()
	{
		bool bVar1;
		Wardraft_Player_FocusHandHold_o *x;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Player_FocusHandHold.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (x == null) goto LAB_02aae87c;
			if (x.blendWrote == false) {
				return;
			}
			x.blendWrote = false;
			pUVar2 = x.lc;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (x.lc == null) goto LAB_02aae87c;
				UVar6 = UnityEngine_Transform.get_localPosition(x.lc);
				fVar3 = UVar6.x - (x.wroteLP).x;
				fVar4 = UVar6.y - (x.wroteLP).y;
				fVar5 = UVar6.z - (x.wroteLP).z;
				if (fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4 < 9.9999994e-11) {
					if (x.lc == null) goto LAB_02aae87c;
					UnityEngine_Transform.set_localPosition(x.lc,x.savedLP);
					if (x.lc == null) goto LAB_02aae87c;
					UnityEngine_Transform.set_localRotation(x.lc,x.savedLR);
				}
			}
			pUVar2 = x.rc;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (x.rc != null) {
					UVar6 = UnityEngine_Transform.get_localPosition(x.rc);
					fVar3 = UVar6.x - (x.wroteLPr).x;
					fVar4 = UVar6.y - (x.wroteLPr).y;
					fVar5 = UVar6.z - (x.wroteLPr).z;
					if (9.9999994e-11 <= fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4) {
						return;
					}
					if (x.rc != null) {
						UnityEngine_Transform.set_localPosition(x.rc,x.savedLPr);
						pUVar2 = x.rc;
						if (pUVar2 != null) {
							fStack_28 = (x.savedLRr).z;
							fStack_24 = (x.savedLRr).w;
							fStack_30 = (x.savedLRr).x;
							fStack_2c = (x.savedLRr).y;
							if (pcRam0000000005e1b358 == (code *)0x0) {
								pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b358)(pUVar2,&fStack_30);
							return;
						}
					}
				}
		LAB_02aae87c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Apply()
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o position;
		undefined8 uVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		bool bVar8;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		UnityEngine_Transform_o *pUVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float t;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o a;
		UnityEngine_Quaternion_o a_00;
		UnityEngine_Quaternion_o b;
		UnityEngine_Quaternion_o b_00;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Quaternion_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Quaternion_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Quaternion_o UStack_90;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		UStack_90.z = 0.0;
		UStack_90.w = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.w = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		pUVar10 = this.lc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.rc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		pUVar10 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar8) {
			return;
		}
		if (this.holding != false) {
			pUVar10 = this.head;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_c0,&UStack_d0,in_x4);
			Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_e0,&UStack_f0,in_x4);
			if (this.lc != null) {
				UVar21.z = UStack_d0.z;
				UVar21.w = UStack_d0.w;
				UVar21.x = UStack_d0.x;
				UVar21.y = UStack_d0.y;
				UVar20.z = UStack_c0.z;
				UVar20.x = UStack_c0.x;
				UVar20.y = UStack_c0.y;
				UnityEngine_Transform.SetPositionAndRotation(this.lc,UVar20,UVar21);
				if (this.rc != null) {
					rotation.z = UStack_f0.z;
					rotation.w = UStack_f0.w;
					rotation.x = UStack_f0.x;
					rotation.y = UStack_f0.y;
					position.z = UStack_e0.z;
					position.x = UStack_e0.x;
					position.y = UStack_e0.y;
					UnityEngine_Transform.SetPositionAndRotation(this.rc,position,rotation);
					return;
				}
			}
			goto LAB_02aadce0;
		}
		if (this.blendStart < 0.0) {
			return;
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		fVar11 = (fVar11 - this.blendStart) / 0.18;
		if (1.0 <= fVar11) {
			this.blendStart = -1.0;
			return;
		}
		if (this.blendWrote == false) {
			if (this.lc == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localPosition(this.lc);
			pUVar10 = this.lc;
			(this.savedLP).x = UVar20.x;
			(this.savedLP).y = UVar20.y;
			(this.savedLP).z = UVar20.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localRotation(pUVar10);
			pUVar10 = this.rc;
			(this.savedLR).x = UVar21.x;
			(this.savedLR).y = UVar21.y;
			(this.savedLR).z = UVar21.z;
			(this.savedLR).w = UVar21.w;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar20 = UnityEngine_Transform.get_localPosition(pUVar10);
			pUVar10 = this.rc;
			(this.savedLPr).x = UVar20.x;
			(this.savedLPr).y = UVar20.y;
			(this.savedLPr).z = UVar20.z;
			if (pUVar10 == null) goto LAB_02aadce0;
			UVar21 = UnityEngine_Transform.get_localRotation(pUVar10);
			(this.savedLRr).x = UVar21.x;
			(this.savedLRr).y = UVar21.y;
			(this.savedLRr).z = UVar21.z;
			(this.savedLRr).w = UVar21.w;
		}
		pUVar10 = this.head;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.CrossedPose(pUVar10,true,&UStack_80,&UStack_90,in_x4);
		Wardraft_Player_FocusHandHold.CrossedPose(this.head,false,&UStack_a0,&UStack_b0,in_x4);
		fVar7 = UStack_80.z;
		pUVar10 = this.lc;
		if (pUVar10 != null) {
			fVar5 = UStack_80.x;
			fVar6 = UStack_80.y;
			pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
			if (pUVar9 != null) {
				t = fVar11 * fVar11 * (3.0 - (fVar11 + fVar11));
				UVar20 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLP).x,(this.savedLP).y,(this.savedLP).z);
				uVar3 = UStack_90._8_8_;
				uVar1 = UStack_90._0_8_;
				fVar11 = t;
				if (t < 0.0) {
					fVar11 = 0.0;
				}
				if ((this.lc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.lc), pUVar9 != null)) {
					UVar21 = UnityEngine_Transform.get_rotation(pUVar9);
					uVar4 = UStack_90._8_8_;
					uVar2 = UStack_90._0_8_;
					fVar15 = UVar21.w;
					fVar14 = UVar21.z;
					fVar13 = UVar21.y;
					fVar12 = UVar21.x;
					fVar16 = (this.savedLR).x;
					fVar19 = (this.savedLR).y;
					fVar18 = (this.savedLR).z;
					fVar17 = (this.savedLR).w;
					b.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
					b.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
					b.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
					b.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
					UStack_90.z = (float)uVar3;
					UStack_90.w = SUB84(uVar3,4);
					a.z = UStack_90.z;
					a.w = UStack_90.w;
					UStack_90.x = (float)uVar1;
					UStack_90.y = SUB84(uVar1,4);
					a.x = UStack_90.x;
					a.y = UStack_90.y;
					UStack_90._0_8_ = uVar2;
					UStack_90._8_8_ = uVar4;
					UVar21 = UnityEngine_Quaternion.Slerp(a,b,t);
					position_00.y = fVar6 + fVar11 * (UVar20.y - fVar6);
					position_00.x = fVar5 + fVar11 * (UVar20.x - fVar5);
					position_00.z = fVar7 + fVar11 * (UVar20.z - fVar7);
					UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_00,UVar21);
					fVar7 = UStack_a0.z;
					pUVar10 = this.rc;
					if (pUVar10 != null) {
						fVar5 = UStack_a0.x;
						fVar6 = UStack_a0.y;
						pUVar9 = UnityEngine_Transform.get_parent(pUVar10);
						if (pUVar9 != null) {
							UVar20 = UnityEngine_Transform.TransformPoint(pUVar9,(this.savedLPr).x,(this.savedLPr).y, (this.savedLPr).z);
							uVar3 = UStack_b0._8_8_;
							uVar1 = UStack_b0._0_8_;
							if ((this.rc != null) && (pUVar9 = UnityEngine_Transform.get_parent(this.rc), pUVar9 != null)) {
								UVar21 = UnityEngine_Transform.get_rotation(pUVar9);
								uVar4 = UStack_b0._8_8_;
								uVar2 = UStack_b0._0_8_;
								fVar15 = UVar21.w;
								fVar14 = UVar21.z;
								fVar13 = UVar21.y;
								fVar12 = UVar21.x;
								fVar16 = (this.savedLRr).x;
								fVar19 = (this.savedLRr).y;
								fVar18 = (this.savedLRr).z;
								fVar17 = (this.savedLRr).w;
								b_00.w = ((fVar15 * fVar17 - fVar12 * fVar16) - fVar13 * fVar19) - fVar14 * fVar18;
								b_00.x = (fVar13 * fVar18 + fVar15 * fVar16 + fVar12 * fVar17) - fVar14 * fVar19;
								b_00.y = (fVar14 * fVar16 + fVar15 * fVar19 + fVar13 * fVar17) - fVar12 * fVar18;
								b_00.z = (fVar12 * fVar19 + fVar15 * fVar18 + fVar14 * fVar17) - fVar13 * fVar16;
								UStack_b0.z = (float)uVar3;
								UStack_b0.w = SUB84(uVar3,4);
								a_00.z = UStack_b0.z;
								a_00.w = UStack_b0.w;
								UStack_b0.x = (float)uVar1;
								UStack_b0.y = SUB84(uVar1,4);
								a_00.x = UStack_b0.x;
								a_00.y = UStack_b0.y;
								UStack_b0._0_8_ = uVar2;
								UStack_b0._8_8_ = uVar4;
								UVar21 = UnityEngine_Quaternion.Slerp(a_00,b_00,t);
								position_01.y = fVar6 + fVar11 * (UVar20.y - fVar6);
								position_01.x = fVar5 + fVar11 * (UVar20.x - fVar5);
								position_01.z = fVar7 + fVar11 * (UVar20.z - fVar7);
								UnityEngine_Transform.SetPositionAndRotation(pUVar10,position_01,UVar21);
								if (this.lc != null) {
									UVar20 = UnityEngine_Transform.get_localPosition(this.lc);
									pUVar10 = this.rc;
									(this.wroteLP).x = UVar20.x;
									(this.wroteLP).y = UVar20.y;
									(this.wroteLP).z = UVar20.z;
									if (pUVar10 != null) {
										UVar20 = UnityEngine_Transform.get_localPosition(pUVar10);
										(this.wroteLPr).x = UVar20.x;
										(this.wroteLPr).y = UVar20.y;
										(this.wroteLPr).z = UVar20.z;
										this.blendWrote = true;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02aadce0:
		ThrowNullReferenceException();
	}

	public static bool HeldSpheres(out Vector3 left, out Vector3 right)
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		undefined8 uVar1;
		float fVar2;
		undefined8 uVar3;
		float fVar4;
		bool bVar5;
		MethodInfo *in_x4;
		GorillaLocomotion_Player_o *x;
		Wardraft_Player_FocusHandHold_o *pWVar6;
		UnityEngine_Transform_o *x_00;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Quaternion_o UStack_90;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Quaternion_o UStack_70;
		UnityEngine_Vector3_o UStack_60;

		UStack_60.z = 0.0;
		UStack_70.z = 0.0;
		UStack_70.w = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_80.z = 0.0;
		UStack_90.z = 0.0;
		UStack_90.w = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		right.z = 0.0;
		right.x = 0.0;
		right.y = 0.0;
		left.z = 0.0;
		left.x = 0.0;
		left.y = 0.0;
		x = GorillaLocomotion_Player._instance;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Player_FocusHandHold.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (!bVar5) {
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Player_FocusHandHold.instance;
			if (pWVar6 == null) {
		LAB_02aac4f4:
				ThrowNullReferenceException();
			}
			if (pWVar6.holding != false) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar5) {
					if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Player_FocusHandHold.instance;
					if (pWVar6 != null) {
						x_00 = pWVar6.head;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Equality(x_00,null);
						if (bVar5) {
							return false;
						}
						if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Player_FocusHandHold.instance;
						if (pWVar6 != null) {
							Wardraft_Player_FocusHandHold.CrossedPose(pWVar6.head,true,&UStack_60,&UStack_70,in_x4);
							pWVar6 = Wardraft_Player_FocusHandHold.instance;
							if ((pWVar6 != null) && (Wardraft_Player_FocusHandHold.CrossedPose(pWVar6.head,false,&UStack_80,&UStack_90,in_x4), fVar4 = UStack_60.z, uVar3 = UStack_60._0_8_, x != null)) {
								rotation_00.z = UStack_70.z;
								rotation_00.w = UStack_70.w;
								rotation_00.x = UStack_70.x;
								rotation_00.y = UStack_70.y;
								UVar7 = UnityEngine_Quaternion.op_Multiply(rotation_00,x.leftHandOffset);
								fVar2 = UStack_80.z;
								uVar1 = UStack_80._0_8_;
								left.z = fVar4 + UVar7.z;
								left.x = (float)uVar3 + UVar7.x;
								left.y = SUB84(uVar3,4) + UVar7.y;
								rotation.z = UStack_90.z;
								rotation.w = UStack_90.w;
								rotation.x = UStack_90.x;
								rotation.y = UStack_90.y;
								UVar7 = UnityEngine_Quaternion.op_Multiply(rotation,x.rightHandOffset);
								right.z = fVar2 + UVar7.z;
								right.x = (float)uVar1 + UVar7.x;
								right.y = SUB84(uVar1,4) + UVar7.y;
								return true;
							}
						}
					}
					goto LAB_02aac4f4;
				}
			}
		}
		return false;
	}

	private static Vector3 RawSphere(Player p, bool left)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		undefined8 *puVar5;
		bool bVar6;
		UnityEngine_Transform_o *pUVar7;
		int node;
		UnityEngine_Transform_o *pUVar8;
		float fVar9;
		float fVar10;
		float fVar12;
		float fVar13;
		float fVar15;
		float fVar16;
		float fVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Quaternion_o UVar24;
		UnityEngine_Quaternion_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;
		UnityEngine_XR_InputDevice_o UStack_80;
		System_Nullable_Vector3__o SStack_70;
		float fVar11;
		float fVar14;
		float fVar17;

		SStack_70.hasValue = false;
		SStack_70._1_3_ = 0;
		SStack_70.value.x = 0.0;
		SStack_70.value.y = 0.0;
		SStack_70.value.z = 0.0;
		UStack_80 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		UStack_90.z = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.w = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if (p == null) goto LAB_02aaeba8;
		lVar1 = 0x48;
		if (!left) {
			lVar1 = 0x40;
		}
		lVar2 = 0xf0;
		if (!left) {
			lVar2 = 0xe4;
		}
		lVar3 = 0xec;
		if (!left) {
			lVar3 = 0xe0;
		}
		lVar4 = 0xe8;
		if (!left) {
			lVar4 = 0xdc;
		}
		pUVar8 = *(UnityEngine_Transform_o **)((long)&p.klass + lVar1);
		uVar21 = *(undefined4 *)((long)&p.klass + lVar4);
		uVar20 = *(undefined4 *)((long)&p.klass + lVar3);
		fVar19 = *(float *)((long)&p.klass + lVar2);
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar1 = 8;
		if (!left) {
			lVar1 = 0x18;
		}
		puVar5 = (undefined8 *) ((long)&Wardraft_Player_FocusHandHold.instance + lVar1);
		SStack_70.value._4_8_ = puVar5[1];
		SStack_70._0_8_ = *puVar5;
		if (SStack_70.hasValue != false) {
			UVar22 = System_Nullable<Vector3>.get_Value(&SStack_70,Method_System_Nullable<Vector3>_get_Value__);
			fVar16 = UVar22.z;
			fVar13 = UVar22.y;
			fVar10 = UVar22.x;
			goto LAB_02aaeb88;
		}
		node = 4;
		if (!left) {
			node = 5;
		}
		UStack_80 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(node);
		bVar6 = UnityEngine_XR_InputDevice.get_isValid(&UStack_80);
		if (!bVar6) {
			if (pUVar8 == null) goto LAB_02aaeba8;
			goto LAB_02aaeb44;
		}
		if (pUVar8 == null) goto LAB_02aaeba8;
		pUVar7 = UnityEngine_Transform.get_parent(pUVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar6) {
			if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_80, (UnityEngine_XR_CommonUsages.devicePosition). _name_k__BackingField,&UStack_90);
			if (!bVar6) goto LAB_02aaeb44;
			if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_80, (UnityEngine_XR_CommonUsages.deviceRotation). _name_k__BackingField,&UStack_a0);
			if (!bVar6) goto LAB_02aaeb44;
			pUVar7 = UnityEngine_Transform.get_parent(pUVar8);
			if (pUVar7 == null) {
		LAB_02aaeba8:
				ThrowNullReferenceException();
			}
			UVar22 = UnityEngine_Transform.TransformPoint(pUVar7,UStack_90.x,UStack_90.y,UStack_90.z);
			fVar16 = UVar22.z;
			fVar13 = UVar22.y;
			fVar10 = UVar22.x;
			pUVar8 = UnityEngine_Transform.get_parent(pUVar8);
			if (pUVar8 == null) goto LAB_02aaeba8;
			UVar24 = UnityEngine_Transform.get_rotation(pUVar8);
			fVar17 = UVar24.w;
			fVar14 = UVar24.z;
			fVar11 = UVar24.y;
			fVar18 = UVar24.x;
			fVar9 = (fVar11 * UStack_a0.z + fVar17 * UStack_a0.x + fVar18 * UStack_a0.w) - fVar14 * UStack_a0.y;
			fVar12 = (fVar14 * UStack_a0.x + fVar17 * UStack_a0.y + fVar11 * UStack_a0.w) - fVar18 * UStack_a0.z;
			fVar15 = (fVar18 * UStack_a0.y + fVar17 * UStack_a0.z + fVar14 * UStack_a0.w) - fVar11 * UStack_a0.x;
			fVar18 = ((fVar17 * UStack_a0.w - fVar18 * UStack_a0.x) - fVar11 * UStack_a0.y) - fVar14 * UStack_a0.z;
		}
		else {
		LAB_02aaeb44:
			UVar22 = UnityEngine_Transform.get_position(pUVar8);
			fVar16 = UVar22.z;
			fVar13 = UVar22.y;
			fVar10 = UVar22.x;
			UVar24 = UnityEngine_Transform.get_rotation(pUVar8);
			fVar18 = UVar24.w;
			fVar15 = UVar24.z;
			fVar12 = UVar24.y;
			fVar9 = UVar24.x;
		}
		UVar24.y = fVar12;
		UVar24.x = fVar9;
		UVar24.w = fVar18;
		UVar24.z = fVar15;
		UVar22.y = (float)uVar20;
		UVar22.x = (float)uVar21;
		UVar22.z = fVar19;
		UVar22 = UnityEngine_Quaternion.op_Multiply(UVar24,UVar22);
		fVar10 = fVar10 + UVar22.x;
		fVar13 = fVar13 + UVar22.y;
		fVar16 = fVar16 + UVar22.z;
		LAB_02aaeb88:
		UVar23.y = fVar13;
		UVar23.x = fVar10;
		UVar23.z = fVar16;
		return UVar23;
	}

	public static bool HandsReachable(out string why)
	{
		System_String_o **ppSVar1;
		bool left;
		bool bVar2;
		UnityEngine_Transform_o *this;
		Il2CppObject *arg1;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		GorillaLocomotion_Player_o *p;
		UnityEngine_Object_o *x;
		System_String_o *arg0;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o UVar8;
		float fStack_94;
		UnityEngine_Vector3_o UStack_90;

		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		*why = "";
		func_0x026009b8(why,"");
		p = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(p,null);
		if (!bVar2) {
			if (p == null) {
		LAB_02aad338:
				ThrowNullReferenceException();
			}
			x = p.headCollider;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				return true;
			}
			bVar2 = true;
			do {
				left = bVar2;
				if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				c = Wardraft_Player_FocusHandHold.RawSphere(p,left,method_00);
				fVar4 = Wardraft_Player_FocusHandHold.Pressed(p,c,&UStack_90,method_00);
				if ((p.headCollider == null) || (this = UnityEngine_Component.get_transform(p.headCollider), this == null)) goto LAB_02aad338;
				UVar8 = UnityEngine_Transform.get_position(this);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = "{0} controller {1:F0} cm behind a surface";
				fVar5 = c.x - UVar8.x;
				fVar6 = c.y - UVar8.y;
				fVar7 = c.z - UVar8.z;
				if (p.maxArmLength < SQRT(fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6)) {
					ppSVar1 = &"left";
					if (!left) {
						ppSVar1 = &"right";
					}
					pSVar3 = System_String.Concat(*ppSVar1," controller out of reach");
		LAB_02aad2f8:
					*why = pSVar3;
					func_0x026009b8(why,pSVar3);
					return false;
				}
				if (0.1 < fVar4) {
					ppSVar1 = &"left";
					if (!left) {
						ppSVar1 = &"right";
					}
					arg0 = *ppSVar1;
					fStack_94 = fVar4 * 100.0;
					arg1 = func_0x02600b74(float_TypeInfo,&fStack_94);
					pSVar3 = System_String.Format(pSVar3,arg0,arg1);
					goto LAB_02aad2f8;
				}
				bVar2 = false;
			} while (left);
		}
		return true;
	}

	private static float Pressed(Player p, Vector3 c, out Vector3 safe)
	{
		bool bVar1;
		int layerMask;
		UnityEngine_Transform_o *this;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float maxDistance;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o direction;
		UnityEngine_RaycastHit_o UStack_90;

		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		if (((p != null) && (p.headCollider != null)) && (this = UnityEngine_Component.get_transform(p.headCollider), this != null)) {
			origin = UnityEngine_Transform.get_position(this);
			fVar6 = c.x - origin.x;
			fVar5 = c.y - origin.y;
			fVar4 = c.z - origin.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			maxDistance = SQRT(fVar4 * fVar4 + fVar6 * fVar6 + fVar5 * fVar5);
			safe.x = c.x;
			safe.y = c.y;
			safe.z = c.z;
			fVar2 = 0.0;
			if (0.0001 <= maxDistance) {
				fVar2 = p.minimumRaycastDistance;
				fVar3 = p.defaultPrecision;
				layerMask = UnityEngine_LayerMask.get_value(&p.locomotionEnabledLayers);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				direction.y = fVar5 / maxDistance;
				direction.x = fVar6 / maxDistance;
				direction.z = fVar4 / maxDistance;
				bVar1 = UnityEngine_Physics.SphereCast(origin,fVar2 * fVar3,direction,&UStack_90,maxDistance,layerMask,1);
				fVar2 = 0.0;
				if (bVar1) {
					fVar2 = UnityEngine_RaycastHit.get_distance(&UStack_90);
					fVar2 = fVar2 + -0.002;
					if (fVar2 <= 0.0) {
						fVar2 = 0.0;
					}
					safe.x = origin.x + (fVar6 / maxDistance) * fVar2;
					safe.y = origin.y + (fVar5 / maxDistance) * fVar2;
					safe.z = origin.z + (fVar4 / maxDistance) * fVar2;
					fVar2 = UnityEngine_RaycastHit.get_distance(&UStack_90);
					fVar2 = maxDistance - fVar2;
				}
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	public static Vector3 ResumeSphere(bool left, Vector3 held)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		GorillaLocomotion_Player_o *p;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UStack_50;

		fVar5 = held.z;
		fVar4 = held.y;
		fVar2 = held.x;
		p = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(p,null);
		if (!bVar1) {
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar6 = Wardraft_Player_FocusHandHold.RawSphere(p,left,method_01);
			UStack_50.x = UVar6.x - fVar2;
			UStack_50.y = UVar6.y - fVar4;
			UStack_50.z = UVar6.z - fVar5;
			method_00 = extraout_x1_00;
			if (UStack_50.z * UStack_50.z + UStack_50.x * UStack_50.x + UStack_50.y * UStack_50.y < 0.0225)
			{
				if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar3 = Wardraft_Player_FocusHandHold.Pressed(p,held,&UStack_50,method_01);
				method_00 = extraout_x1_01;
				if (fVar3 <= 0.015) goto LAB_02aac78c;
			}
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_02;
			}
			UVar6 = Wardraft_Player_FocusHandHold.SafeSphere(left,method_00);
			fVar5 = UVar6.z;
			fVar4 = UVar6.y;
			fVar2 = UVar6.x;
		}
		LAB_02aac78c:
		UVar6.y = fVar4;
		UVar6.x = fVar2;
		UVar6.z = fVar5;
		return UVar6;
	}

	public static Vector3 SafeSphere(bool left)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar2;
		GorillaLocomotion_Player_o *p;
		UnityEngine_Vector3_o UVar3;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		pUVar2 = (UnityEngine_Vector3_StaticFields *)&stack0xffffffffffffffd0;
		fStack_28 = 0.0;
		fStack_30 = 0.0;
		fStack_2c = 0.0;
		p = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(p,null);
		if (bVar1) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_30 = (pUVar2.zeroVector).x;
			fStack_2c = (pUVar2.zeroVector).y;
		}
		else {
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar3 = Wardraft_Player_FocusHandHold.RawSphere(p,left,method_00);
			Wardraft_Player_FocusHandHold.Pressed(p,UVar3,&stack0xffffffffffffffd0,method_00);
		}
		UVar3.z = (pUVar2.zeroVector).z;
		UVar3.y = fStack_2c;
		UVar3.x = fStack_30;
		return UVar3;
	}

	public void .ctor()
	{
		this.blendStart = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Player_FocusHandHold_c *pWVar1;
		Wardraft_Player_FocusHandHold_StaticFields *pWVar2;

		pWVar1 = Wardraft_Player_FocusHandHold_TypeInfo;
		pWVar2 = Wardraft_Player_FocusHandHold_TypeInfo.static_fields;
		(pWVar2.LeftPos).x = 0.15;
		(pWVar2.LeftPos).y = -0.24;
		(pWVar2.LeftPos).z = 0.07;
		pWVar2 = pWVar1.static_fields;
		(pWVar2.RightPos).x = -0.15;
		(pWVar2.RightPos).y = -0.275;
		(pWVar2.RightPos).z = 0.095;
		pWVar2 = pWVar1.static_fields;
		(pWVar2.LeftFwd).x = 0.75;
		(pWVar2.LeftFwd).y = 0.05;
		(pWVar2.LeftFwd).z = -0.65;
		pWVar2 = pWVar1.static_fields;
		(pWVar2.LeftUp).x = 0.0;
		(pWVar2.LeftUp).y = 1.0;
		(pWVar2.LeftUp).z = 0.0;
		return;
	}
}

