// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class MuzzleCheckDebugView : MonoBehaviour // TypeDefIndex: 136
{
	// Fields
	private static readonly Color ClearColor; // 0x0
	private static readonly Color BlockedColor; // 0x10
	private LineRenderer shoulderToGrip; // 0x20
	private LineRenderer gripToMuzzle; // 0x28
	private Transform marker; // 0x30
	private bool toggledOn; // 0x38
	private bool stickWasDown; // 0x39
	private InputDevice rightDevice; // 0x40

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Bootstrap()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Application.get_isEditor();
		if (!bVar2) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Debug.get_isDebugBuild();
			if (!bVar2) {
				return;
			}
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"MuzzleCheckDebugView");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<MuzzleCheckDebugView>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<MuzzleCheckDebugView>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar7 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar7;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		uVar4 = FUN_054637c4(target,pSVar3,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4(lVar6);
		}
		lVar6 = func_0x02600b70(uVar4,lVar6);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
			lVar8 = func_0x025e34b4(lVar8);
		}
		if ((lVar6 != 0) && (lVar5 = func_0x02600b70(lVar6,lVar8), lVar5 == 0)) {
			ThrowInvalidCastException(lVar6,lVar8);
		}
		return;
	}

	private void LateUpdate()
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_XR_InputDevice_o *__this_00;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o end;
		UnityEngine_Vector3_o start;
		UnityEngine_Color_o color;
		UnityEngine_Color_o color_00;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o start_00;
		UnityEngine_Vector3_o end_00;
		UnityEngine_Color_o *pUVar5;
		UnityEngine_Color_o *pUVar6;
		UnityEngine_Color_o *pUVar7;
		bool bVar8;
		bool bVar9;
		Wardraft_Weapons_MuzzleCheckDebugView_o *method_00;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar10;
		UnityEngine_GameObject_o *pUVar11;
		MethodInfo *method_01;
		MethodInfo *method_02;
		byte bVar12;
		Wardraft_Weapons_MuzzleCheck_StaticFields *pWVar13;
		Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *pWVar14;
		long lVar15;
		long lVar16;
		long lVar17;
		Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *pWVar18;
		UnityEngine_Object_o *pUVar19;
		UnityEngine_LineRenderer_o *pUVar20;
		float fVar21;
		undefined4 uVar22;
		float fVar23;
		undefined4 uVar24;
		float fVar25;
		float fVar26;
		UnityEngine_XR_InputDevice_o UVar27;
		bool abStack_44 [4];

		method_00 = this;
		abStack_44[0] = false;
		pWVar10 = Wardraft_Weapons_MuzzleCheckSettings.Get(method_00);
		if (pWVar10 == null) goto LAB_028c4a54;
		if (pWVar10.toggleDebugWithRightStick != false) {
			__this_00 = &this.rightDevice;
			bVar8 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
			if (!bVar8) {
				UVar27 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(5);
				this.rightDevice = UVar27;
			}
			bVar8 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
			if (bVar8) {
				if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.primary2DAxisClick). _name_k__BackingField,abStack_44);
				bVar12 = abStack_44[0];
			}
			else {
				bVar12 = 0;
				bVar8 = false;
			}
			if (((bool)(bVar8 & bVar12) != false) && (this.stickWasDown == false)) {
				this.toggledOn = (bool)(this.toggledOn ^ 1);
			}
			this.stickWasDown = (bool)(bVar8 & bVar12);
			if (pWVar10 == null) goto LAB_028c4a54;
		}
		if ((pWVar10.showDebug == false) && (this.toggledOn == false)) {
		LAB_028c4708:
			bVar8 = false;
		}
		else {
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_MuzzleCheck.Last).Valid == false) goto LAB_028c4708;
			pUVar19 = this.shoulderToGrip;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pUVar19,null);
			if (bVar8) {
				Wardraft_Weapons_MuzzleCheckDebugView.Build(this,method_01);
			}
			bVar8 = true;
		}
		pUVar19 = this.shoulderToGrip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Equality(pUVar19,null);
		if (bVar9) {
			return;
		}
		if ((this.shoulderToGrip != null) && (pUVar11 = UnityEngine_Component.get_gameObject(this.shoulderToGrip), pUVar11 != null)) {
			UnityEngine_GameObject.SetActive(pUVar11,bVar8);
			if ((this.gripToMuzzle != null) && (pUVar11 = UnityEngine_Component.get_gameObject(this.gripToMuzzle), pUVar11 != null)) {
				method_02 = 0x0;
				UnityEngine_GameObject.SetActive(pUVar11,bVar8);
				if (bVar8) {
					if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar13 = Wardraft_Weapons_MuzzleCheck_TypeInfo.static_fields;
					pUVar20 = this.shoulderToGrip;
					pUVar1 = &(pWVar13.Last).Shoulder;
					start_00 = *pUVar1;
					a = *pUVar1;
					pUVar1 = &(pWVar13.Last).Grip;
					start = *pUVar1;
					end = *pUVar1;
					a_00 = *pUVar1;
					b = *pUVar1;
					pUVar1 = &(pWVar13.Last).Muzzle;
					end_00 = *pUVar1;
					b_00 = *pUVar1;
					bVar8 = (pWVar13.Last).ShoulderToGripBlocked;
					bVar9 = (pWVar13.Last).GripToMuzzleBlocked;
					bVar3 = (pWVar13.Last).MuzzleInside;
					bVar4 = (pWVar13.Last).HasBlockPoint;
					value = (pWVar13.Last).BlockPoint;
					if ((Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_MuzzleCheckDebugView.SetLine(pUVar20,a,b,(bool)(bVar8 & 1),method_02);
					pUVar20 = this.gripToMuzzle;
					if ((Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_MuzzleCheckDebugView.SetLine(pUVar20,a_00,b_00,(bool)((bVar3 | bVar9) & 1),method_02);
					if ((this.marker != null) && (pUVar11 = UnityEngine_Component.get_gameObject(this.marker), pUVar11 != null)) {
						UnityEngine_GameObject.SetActive(pUVar11,(bool)(bVar4 & 1));
						if ((bVar4 & 1U) != 0) {
							if (this.marker == null) goto LAB_028c4a54;
							UnityEngine_Transform.set_position(this.marker,value);
						}
						if ((Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar14 = Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo.static_fields;
						if ((bVar8 & 1U) == 0) {
							lVar15 = 0xc;
							lVar16 = 8;
							lVar17 = 4;
							pWVar18 = pWVar14;
						}
						else {
							lVar15 = 0x1c;
							lVar16 = 0x18;
							lVar17 = 0x14;
							pWVar18 = (Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *)&pWVar14.BlockedColor;
						}
						fVar21 = (pWVar18.ClearColor).r;
						uVar22 = *(undefined4 *)((long)&(pWVar14.ClearColor).r + lVar17);
						uVar24 = *(undefined4 *)((long)&(pWVar14.ClearColor).r + lVar16);
						fVar26 = *(float *)((long)&(pWVar14.ClearColor).r + lVar15);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						color.g = (float)uVar22;
						color.r = fVar21;
						color.b = (float)uVar24;
						color.a = fVar26;
						UnityEngine_Debug.DrawLine(start_00,end,color);
						uVar2 = (Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo._2).cctor_finished;
						if (((bVar9 | bVar3) & 1U) == 0) {
							if (uVar2 == 0) {
								func_0x02600b6c();
							}
							pWVar14 = Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo.static_fields;
							pUVar5 = &pWVar14.ClearColor;
							pUVar6 = &pWVar14.ClearColor;
							pUVar7 = &pWVar14.ClearColor;
						}
						else {
							if (uVar2 == 0) {
								func_0x02600b6c();
							}
							pWVar18 = Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo.static_fields;
							pWVar14 = (Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *)&pWVar18.BlockedColor;
							pUVar5 = &pWVar18.BlockedColor;
							pUVar6 = &pWVar18.BlockedColor;
							pUVar7 = &pWVar18.BlockedColor;
						}
						fVar21 = (pWVar14.ClearColor).r;
						fVar26 = pUVar5.g;
						fVar23 = pUVar6.b;
						fVar25 = pUVar7.a;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						color_00.g = fVar26;
						color_00.r = fVar21;
						color_00.b = fVar23;
						color_00.a = fVar25;
						UnityEngine_Debug.DrawLine(start,end_00,color_00);
						return;
					}
				}
				else if ((this.marker != null) && (pUVar11 = UnityEngine_Component.get_gameObject(this.marker), pUVar11 != null)) {
					UnityEngine_GameObject.SetActive(pUVar11,false);
					return;
				}
			}
		}
		LAB_028c4a54:
		ThrowNullReferenceException();
	}

	private static void SetLine(LineRenderer line, Vector3 a, Vector3 b, bool blocked)
	{
		Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *pWVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *pWVar5;
		UnityEngine_Color_o value;

		if (line != null) {
			UnityEngine_LineRenderer.SetPosition(line,0,a);
			UnityEngine_LineRenderer.SetPosition(line,1,b);
			if ((Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo.static_fields;
			if (blocked) {
				lVar2 = 0x1c;
				lVar3 = 0x18;
				lVar4 = 0x14;
				pWVar5 = (Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *)&pWVar1.BlockedColor;
			}
			else {
				lVar2 = 0xc;
				lVar3 = 8;
				lVar4 = 4;
				pWVar5 = pWVar1;
			}
			value.g = (float)*(undefined4 *)((long)&(pWVar1.ClearColor).r + lVar4);
			value.r = (pWVar5.ClearColor).r;
			value.a = (float)*(undefined4 *)((long)&(pWVar1.ClearColor).r + lVar2);
			value.b = (float)*(undefined4 *)((long)&(pWVar1.ClearColor).r + lVar3);
			UnityEngine_LineRenderer.set_startColor(line,value);
			if (pcRam0000000005e1a128 == (code *)0x0) {
				pcRam0000000005e1a128 = (code *)func_0x026009d0(&UNK_01176446 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701734732} */,0);
			}
			(*pcRam0000000005e1a128)(line,&stack0xffffffffffffffd0);
			return;
		}
		ThrowNullReferenceException();
	}

	private void Build() { /* the decompiler could not read this method */ }

	private LineRenderer MakeLine(string name, Material material)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_Renderer_o *__this_02;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<LineRenderer>__);
				if (__this_02 != null) {
					UnityEngine_Renderer.set_sharedMaterial(__this_02,material);
					UnityEngine_LineRenderer.set_positionCount(__this_02,2);
					UnityEngine_LineRenderer.set_widthMultiplier(__this_02,0.004);
					UnityEngine_LineRenderer.set_useWorldSpace(__this_02,true);
					UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
					UnityEngine_Renderer.set_receiveShadows(__this_02,false);
					return __this_02;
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

	private static void .cctor()
	{
		Wardraft_Weapons_MuzzleCheckDebugView_StaticFields *pWVar1;

		pWVar1 = Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo.static_fields;
		(pWVar1.ClearColor).b = 0.3;
		(pWVar1.ClearColor).a = 1.0;
		(pWVar1.ClearColor).r = 0.2;
		(pWVar1.ClearColor).g = 1.0;
		pWVar1 = Wardraft_Weapons_MuzzleCheckDebugView_TypeInfo.static_fields;
		(pWVar1.BlockedColor).b = 0.1;
		(pWVar1.BlockedColor).a = 1.0;
		(pWVar1.BlockedColor).r = 1.0;
		(pWVar1.BlockedColor).g = 0.15;
		return;
	}
}

