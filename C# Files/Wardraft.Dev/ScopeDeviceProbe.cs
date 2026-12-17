// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class ScopeDeviceProbe.<Start>d__1 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1415
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ScopeDeviceProbe <>4__this; // 0x20
	private Camera <head>5__2; // 0x28
	private GameObject <gun>5__3; // 0x30
	private Transform <lens>5__4; // 0x38
	private int <f>5__5; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		undefined1 auVar3 [16];
		bool bVar4;
		int iVar5;
		int iVar6;
		float fVar7;
		Il2CppObject *pIVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_RenderTexture_o *pUVar10;
		UnityEngine_Texture2D_o *__this_00;
		UnityEngine_Color_array *pUVar11;
		UnityEngine_Camera_o *pUVar12;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_01;
		UnityEngine_GameObject_o *pUVar13;
		System_Object_array *pSVar14;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_Transform_o **ppUVar17;
		Il2CppObject *arg1;
		System_String_o *pSVar18;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Object_o *obj;
		System_String_o *pSVar19;
		System_String_o *pSVar20;
		UnityEngine_Material_o *pUVar21;
		UnityEngine_Shader_o *__this_03;
		undefined8 uVar22;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar23;
		ulong uVar24;
		float *pfVar25;
		long lVar26;
		UnityEngine_Camera_o **ppUVar27;
		UnityEngine_GameObject_o **ppUVar28;
		UnityEngine_Object_c *__this_04;
		uint uVar29;
		UnityEngine_RenderTexture_o *value;
		System_String_o *pSVar30;
		Wardraft_Dev_ScopeDeviceProbe_o *__this_05;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar39;
		UnityEngine_Color_o UVar40;
		UnityEngine_Color_o UVar41;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		undefined1 auStack_a4 [4];

		auStack_a4[0] = 0;
		iVar5 = this.__1__state;
		if (iVar5 == 2) {
			__this_05 = this.__4__this;
			pUVar13 = this._gun_5__3;
			this.__1__state = -1;
			iVar5 = this._f_5__5 + 1;
			this._f_5__5 = iVar5;
			if (pUVar13 == null) goto LAB_02af0d44;
			if (0x59 < iVar5) {
				pUVar9 =  UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<ScopeView>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
				__this_04 = 0x0;
				if (bVar4) {
					if (pUVar9 == null) goto LAB_02af0d44;
					__this_04 = pUVar9[5].klass;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_04,null);
				value = 0x0;
				if (bVar4) {
					if (__this_04 == null) goto LAB_02af0d44;
					value = UnityEngine_Camera.get_targetTexture(__this_04);
				}
				pSVar18 = "none";
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(value,null);
				if (bVar4) {
					pUVar10 = UnityEngine_RenderTexture.get_active();
					UnityEngine_RenderTexture.set_active(value);
					if (value == null) goto LAB_02af0d44;
					iVar5 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
					iVar6 = (*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
					__this_00 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					UnityEngine_Texture2D.ctor(__this_00,iVar5,iVar6,4,false);
					iVar5 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
					iVar6 = (*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
					if (__this_00 == null) goto LAB_02af0d44;
					fVar7 = 0.0;
					auVar3._4_4_ = (float)iVar6;
					auVar3._0_4_ = (float)iVar5;
					auVar3._8_8_ = 0;
					UnityEngine_Texture2D.ReadPixels(__this_00,(UnityEngine_Rect_o)(auVar3 << 0x40),0,0);
					UnityEngine_Texture2D.Apply(__this_00);
					UnityEngine_RenderTexture.set_active(pUVar10);
					pUVar11 = UnityEngine_Texture2D.GetPixels(__this_00);
					if (pUVar11 == null) goto LAB_02af0d44;
					uVar24 = pUVar11.Length;
					fVar32 = 0.0;
					fVar31 = 0.0;
					uVar23 = uVar24 & 0xffffffff;
					iVar5 = (int)uVar24;
					if (0 < (long)(uVar24 << 0x20)) {
						lVar26 = (long)iVar5;
						fVar31 = 0.0;
						fVar32 = 0.0;
						fVar7 = 0.0;
						pfVar25 = &pUVar11[0].b;
						uVar24 = uVar23;
						do {
							if (uVar24 == 0) goto LAB_02af0d48;
							lVar26 = lVar26 + -1;
							uVar24 = uVar24 - 1;
							fVar31 = fVar31 + ((pfVar25 + -2)).r;
							fVar32 = fVar32 + pfVar25[-1];
							fVar7 = fVar7 + *pfVar25;
							pfVar25 = pfVar25 + 4;
						} while (lVar26 != 0);
					}
					fVar33 = (float)iVar5;
					if (iVar5 < 1) {
						fVar34 = 0.0;
					}
					else {
						fVar34 = 0.0;
						pfVar25 = &pUVar11[0].b;
						do {
							uVar23 = uVar23 - 1;
							fVar34 = fVar34 + ABS((((pfVar25 + -2)).r * 0.299 + pfVar25[-1] * 0.587 + *pfVar25 * 0.114) - ((fVar7 / fVar33) * 0.114 + (fVar31 / fVar33) * 0.299 + (fVar32 / fVar33) * 0.587));
							pfVar25 = pfVar25 + 4;
						} while (uVar23 != 0);
					}
					pSVar14 = func_0x02600adc(object___TypeInfo,6);
					fStack_c8 = (float)(*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
					pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_c8);
					if (pSVar14 == null) goto LAB_02af0d44;
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((int)pSVar14.Length == 0) goto LAB_02af0d48;
					pSVar14[0] = pIVar8;
					func_0x026009b8(pSVar14.m_Items,pIVar8);
					fStack_d8 = (float)(*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
					pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_d8);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 2) goto LAB_02af0d48;
					pSVar14[1] = pIVar8;
					func_0x026009b8(pSVar14.m_Items + 1,pIVar8);
					fStack_a8 = fVar31 / fVar33;
					pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a8);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 3) goto LAB_02af0d48;
					pSVar14[2] = pIVar8;
					func_0x026009b8(pSVar14.m_Items + 2,pIVar8);
					fStack_ac = fVar32 / fVar33;
					pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_ac);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 4) goto LAB_02af0d48;
					pSVar14[3] = pIVar8;
					func_0x026009b8(pSVar14.m_Items + 3,pIVar8);
					fStack_b0 = fVar7 / fVar33;
					pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_b0);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 5) goto LAB_02af0d48;
					pSVar14[4] = pIVar8;
					func_0x026009b8(pSVar14.m_Items + 4,pIVar8);
					fStack_b4 = fVar34 / (float)(int)pUVar11.Length;
					pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_b4);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 6) goto LAB_02af0d48;
					pSVar14[5] = pIVar8;
					func_0x026009b8(pSVar14.m_Items + 5,pIVar8);
					pSVar18 = System_String.Format("{0}x{1} mean ({2:F2}, {3:F2}, {4:F2}) detail {5:F3}",pSVar14);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(__this_00);
				}
				if (this._lens_5__4 == null) goto LAB_02af0d44;
				__this_02 =  UnityEngine_Component.GetComponent<object>(this._lens_5__4,  Method_UnityEngine_Component_GetComponent<Renderer>__);
				pSVar19 = "n/a";
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(value,null);
				if (bVar4) {
					obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(obj,"__ProbeEye");
					if (obj == null) goto LAB_02af0d44;
					pUVar15 = UnityEngine_GameObject.get_transform(obj);
					if ((this._head_5__2 == null) || (pUVar16 = UnityEngine_Component.get_transform(this._head_5__2), pUVar16 == null)) goto LAB_02af0d44;
					UVar35 = UnityEngine_Transform.get_position(pUVar16);
					if ((this._head_5__2 == null) || ((pUVar16 = UnityEngine_Component.get_transform(this._head_5__2), pUVar16 == 0x0 || (UVar39 = UnityEngine_Transform.get_rotation(pUVar16), pUVar15 == null)))) goto LAB_02af0d44;
					UnityEngine_Transform.SetPositionAndRotation(pUVar15,UVar35,UVar39);
					pUVar12 =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
					if (pUVar12 == null) goto LAB_02af0d44;
					UnityEngine_Behaviour.set_enabled(pUVar12,false);
					UnityEngine_Camera.set_fieldOfView(pUVar12,60.0);
					UnityEngine_Camera.set_nearClipPlane(pUVar12,0.01);
					if (this._head_5__2 == null) goto LAB_02af0d44;
					iVar5 = UnityEngine_Camera.get_cullingMask(this._head_5__2);
					UnityEngine_Camera.set_cullingMask(pUVar12,iVar5);
					pUVar10 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
					UnityEngine_RenderTexture.ctor(pUVar10,0x200,0x200,0x10);
					UnityEngine_Camera.set_targetTexture(pUVar12,pUVar10);
					if (__this_04 == null) goto LAB_02af0d44;
					UnityEngine_Camera.Render(__this_04);
					UnityEngine_Camera.Render(pUVar12);
					if (this._lens_5__4 == null) goto LAB_02af0d44;
					UVar35 = UnityEngine_Transform.TransformPoint(this._lens_5__4,0.006345,0.006345,0.0);
					UVar35 = UnityEngine_Camera.WorldToViewportPoint(pUVar12,UVar35);
					UVar40 = Wardraft_Dev_ScopeDeviceProbe.<Start>g__Px_1_0(pUVar10,UVar35.x,UVar35.y,method_00);
					UVar41 = Wardraft_Dev_ScopeDeviceProbe.<Start>g__Px_1_0(value,0.725,0.725,method_01);
					pSVar14 = func_0x02600adc(object___TypeInfo,4);
					fStack_c8 = UVar40.r;
					fStack_c4 = UVar40.g;
					fStack_c0 = UVar40.b;
					fStack_bc = UVar40.a;
					pIVar8 = func_0x02600b74(UnityEngine_Color_TypeInfo,&fStack_c8);
					if (pSVar14 == null) goto LAB_02af0d44;
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((int)pSVar14.Length == 0) goto LAB_02af0d48;
					pSVar14[0] = pIVar8;
					func_0x026009b8(pSVar14.m_Items,pIVar8);
					fStack_d8 = UVar41.r;
					fStack_d4 = UVar41.g;
					fStack_d0 = UVar41.b;
					fStack_cc = UVar41.a;
					pIVar8 = func_0x02600b74(UnityEngine_Color_TypeInfo,&fStack_d8);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 2) goto LAB_02af0d48;
					pSVar14[1] = pIVar8;
					fVar7 = ABS(UVar40.b - UVar41.b) + ABS(UVar40.r - UVar41.r) + ABS(UVar40.g - UVar41.g);
					func_0x026009b8(pSVar14.m_Items + 1,pIVar8);
					fStack_a8 = fVar7;
					pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a8);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 3) goto LAB_02af0d48;
					pSVar14[2] = pIVar8;
					func_0x026009b8(pSVar14.m_Items + 2,pIVar8);
					pSVar19 = "eye sees {0} vs scope picture {1} diff {2:F2} => {3}";
					ppSVar1 = &"VISIBLE";
					if (0.2 <= fVar7) {
						ppSVar1 = &"NOT VISIBLE";
					}
					pSVar30 = *ppSVar1;
					if ((pSVar30 != null) && (lVar26 = func_0x02600b70(pSVar30,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 4) goto LAB_02af0d48;
					pSVar14[3] = pSVar30;
					func_0x026009b8(pSVar14.m_Items + 3,pSVar30);
					pSVar19 = System_String.Format(pSVar19,pSVar14);
					UnityEngine_Camera.set_targetTexture(pUVar12,null);
					if (pUVar10 == null) goto LAB_02af0d44;
					UnityEngine_RenderTexture.Release(pUVar10);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(obj);
				}
				pSVar14 = func_0x02600adc(object___TypeInfo,4);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
				pSVar30 = "[ScopeProbe] active {0}, camera {1}, fov {2:F2}, RT {3}, ";
				if (bVar4) {
					if (pUVar9 == null) goto LAB_02af0d44;
					bVar4 = *(char *)((long)&pUVar9[6].m_CachedPtr + 4) != '\0';
				}
				else {
					bVar4 = false;
				}
				fStack_c8 = (float)CONCAT31(fStack_c8._1_3_,bVar4);
				pIVar8 = func_0x02600b74(bool_TypeInfo,&fStack_c8);
				if (pSVar14 == null) goto LAB_02af0d44;
				if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0))
				{
		LAB_02af0d4c:
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				if ((int)pSVar14.Length == 0) goto LAB_02af0d48;
				pSVar14[0] = pIVar8;
				func_0x026009b8(pSVar14.m_Items,pIVar8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_04,null);
				pSVar20 = "none";
				if (bVar4) {
					if (__this_04 == null) goto LAB_02af0d44;
					auStack_a4[0] = UnityEngine_Behaviour.get_enabled(__this_04);
					if ((bool_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(bool_TypeInfo);
					}
					pSVar20 = System_Boolean.ToString(SUB81(auStack_a4,0));
				}
				if ((pSVar20 != null) && (lVar26 = func_0x02600b70(pSVar20,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
				if ((uint)pSVar14.Length < 2) goto LAB_02af0d48;
				pSVar14[1] = pSVar20;
				func_0x026009b8(pSVar14.m_Items + 1,pSVar20);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_04,null);
				fVar7 = 0.0;
				if (bVar4) {
					if (__this_04 == null) goto LAB_02af0d44;
					fVar7 = UnityEngine_Camera.get_fieldOfView(__this_04);
				}
				fStack_c8 = fVar7;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_c8);
				if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
				if ((uint)pSVar14.Length < 3) goto LAB_02af0d48;
				pSVar14[2] = pIVar8;
				func_0x026009b8(pSVar14.m_Items + 2,pIVar8);
				if ((pSVar18 != null) && (lVar26 = func_0x02600b70(pSVar18,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
				if ((uint)pSVar14.Length < 4) {
		LAB_02af0d48:
					ThrowIndexOutOfRangeException();
				}
				pSVar14[3] = pSVar18;
				func_0x026009b8(pSVar14.m_Items + 3,pSVar18);
				pSVar18 = System_String.Format(pSVar30,pSVar14);
				pSVar14 = func_0x02600adc(object___TypeInfo,4);
				if (pSVar14 != null) {
					if ((pSVar19 != null) && (lVar26 = func_0x02600b70(pSVar19,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((int)pSVar14.Length == 0) goto LAB_02af0d48;
					pSVar14[0] = pSVar19;
					func_0x026009b8(pSVar14.m_Items,pSVar19);
					if (((__this_02 == null) || (pUVar21 = UnityEngine_Renderer.get_sharedMaterial(__this_02), pUVar21 == null)) || (pUVar9 =  UnityEngine_Material.get_shader(pUVar21), pUVar9 == null)) goto LAB_02af0d44;
					pSVar19 = UnityEngine_Object.get_name(pUVar9);
					if ((pSVar19 != null) && (lVar26 = func_0x02600b70(pSVar19,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if ((uint)pSVar14.Length < 2) goto LAB_02af0d48;
					pSVar14[1] = pSVar19;
					func_0x026009b8(pSVar14.m_Items + 1,pSVar19);
					pUVar21 = UnityEngine_Renderer.get_sharedMaterial(__this_02);
					if ((pUVar21 == null) || (__this_03 = UnityEngine_Material.get_shader(pUVar21), __this_03 == null)) goto LAB_02af0d44;
					bVar4 = UnityEngine_Shader.get_isSupported(__this_03);
					fStack_a8 = (float)CONCAT31(fStack_a8._1_3_,bVar4);
					pIVar8 = func_0x02600b74(bool_TypeInfo,&fStack_a8);
					if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
					if (2 < (uint)pSVar14.Length) {
						pSVar14[2] = pIVar8;
						func_0x026009b8(pSVar14.m_Items + 2,pIVar8);
						fStack_d8 = (float)UnityEngine_SystemInfo.get_graphicsDeviceType();
						pIVar8 =  func_0x02600b74(UnityEngine_Rendering_GraphicsDeviceType_TypeInfo,&fStack_d8);
						if ((pIVar8 != null) && (lVar26 = func_0x02600b70(pIVar8,(((pSVar14.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02af0d4c;
						if (3 < (uint)pSVar14.Length) {
							pSVar14[3] = pIVar8;
							func_0x026009b8(pSVar14.m_Items + 3,pIVar8);
							pSVar19 = System_String.Format("{0}, lens shader {1} supported {2}, graphics {3}",pSVar14);
							pSVar18 = System_String.Concat(pSVar18,pSVar19);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar18);
							if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppUVar17 = &Wardraft_Weapons_ScopeView.TestEye;
							*ppUVar17 = 0x0;
							func_0x026009b8(ppUVar17,0);
							pUVar9 = this._gun_5__3;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar9);
							if (__this_05 != null) {
								pUVar9 =  UnityEngine_Component.get_gameObject(__this_05);
								UnityEngine_Object.Destroy(pUVar9);
								return false;
							}
							goto LAB_02af0d44;
						}
					}
					goto LAB_02af0d48;
				}
				goto LAB_02af0d44;
			}
		}
		else {
			if (iVar5 != 1) {
				if (iVar5 == 0) {
					this.__1__state = -1;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo,method);
					}
					UnityEngine_Debug.Log("[ScopeProbe] armed, waiting 10 s");
					pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar8,10.0);
					this.__2__current = pIVar8;
					func_0x026009b8(&this.__2__current,pIVar8);
					this.__1__state = 1;
					return true;
				}
				return false;
			}
			this.__1__state = -1;
			pUVar12 = UnityEngine_Camera.get_main();
			ppUVar27 = &this._head_5__2;
			*ppUVar27 = pUVar12;
			func_0x026009b8(ppUVar27,pUVar12);
			__this_01 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar4) {
				if (__this_01 == null) goto LAB_02af0d44;
				fVar7 = (float)Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_01,"Osprey50");
			}
			else {
				fVar7 = -NAN;
			}
			pUVar12 = *ppUVar27;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
			if (((int)fVar7 < 0) || (bVar4)) {
				pUVar12 = *ppUVar27;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
				fStack_d8 = (float)CONCAT31(fStack_d8._1_3_,bVar4);
				pIVar8 = func_0x02600b74(bool_TypeInfo,&fStack_d8);
				fStack_c8 = fVar7;
				arg1 = func_0x02600b74(int_TypeInfo,&fStack_c8);
				pSVar18 = System_String.Format("[ScopeProbe] FAIL: head {0}, Osprey in library {1}",pIVar8,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar18);
				return false;
			}
			if (__this_01 == null) goto LAB_02af0d44;
			pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_01,(int)fVar7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pUVar13 =  UnityEngine_Object.Instantiate<object>(pUVar13, Method_UnityEngine_Object_Instantiate<GameObject>__);
			ppUVar28 = &this._gun_5__3;
			*ppUVar28 = pUVar13;
			func_0x026009b8(ppUVar28,pUVar13);
			if ((*ppUVar28 == null) || (pSVar14 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar28,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pSVar14 == null)) goto LAB_02af0d44;
			uVar2 = (uint)pSVar14.Length;
			if (0 < (int)uVar2) {
				uVar29 = 0;
				do {
					if (uVar2 <= uVar29) goto LAB_02af0d48;
					if (pSVar14[(int)uVar29] == null) goto LAB_02af0d44;
					UnityEngine_Rigidbody.set_isKinematic(pSVar14[(int)uVar29],true);
					uVar2 = (uint)pSVar14.Length;
					uVar29 = uVar29 + 1;
				} while ((int)uVar29 < (int)uVar2);
			}
			if ((*ppUVar28 == null) || (pUVar15 = UnityEngine_GameObject.get_transform(*ppUVar28), pUVar15 == null)) goto LAB_02af0d44;
			pUVar15 = UnityEngine_Transform.Find(pUVar15,"ScopeLens");
			this._lens_5__4 = pUVar15;
			func_0x026009b8();
			pUVar13 = this._gun_5__3;
			this._f_5__5 = 0;
			if (pUVar13 == null) goto LAB_02af0d44;
		}
		pUVar15 = UnityEngine_GameObject.get_transform(pUVar13);
		if (((this._head_5__2 != null) && (pUVar16 = UnityEngine_Component.get_transform(this._head_5__2), pUVar16 != null)) && (UVar39 = UnityEngine_Transform.get_rotation(pUVar16), pUVar15 != null)) {
			UnityEngine_Transform.set_rotation(pUVar15,UVar39);
			if ((this._gun_5__3 != null) && (pUVar15 = UnityEngine_GameObject.get_transform(this._gun_5__3), pUVar15 != null)) {
				UVar35 = UnityEngine_Transform.get_position(pUVar15);
				if ((this._head_5__2 != null) && (pUVar16 = UnityEngine_Component.get_transform(this._head_5__2), pUVar16 != null)) {
					UVar36 = UnityEngine_Transform.get_position(pUVar16);
					if ((this._head_5__2 != null) && (pUVar16 = UnityEngine_Component.get_transform(this._head_5__2), pUVar16 != null)) {
						UVar37 = UnityEngine_Transform.get_forward(pUVar16);
						if (this._lens_5__4 != null) {
							UVar38 = UnityEngine_Transform.get_position(this._lens_5__4);
							value_00.x = UVar35.x + ((UVar36.x + UVar37.x * 0.07) - UVar38.x);
							value_00.y = UVar35.y + ((UVar36.y + UVar37.y * 0.07) - UVar38.y);
							value_00.z = UVar35.z + ((UVar36.z + UVar37.z * 0.07) - UVar38.z);
							UnityEngine_Transform.set_position(pUVar15,value_00);
							if (this._head_5__2 != null) {
								pUVar15 = UnityEngine_Component.get_transform(this._head_5__2);
								if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
								}
								ppUVar17 = &Wardraft_Weapons_ScopeView.TestEye;
								*ppUVar17 = pUVar15;
								func_0x026009b8(ppUVar17,pUVar15);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								this.__1__state = 2;
								return true;
							}
						}
					}
				}
			}
		}
		LAB_02af0d44:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ScopeDeviceProbe_<Start>d__1_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ScopeDeviceProbe : MonoBehaviour // TypeDefIndex: 1416
{
	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		System_String_o *pSVar3;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar4;
		undefined8 uVar5;
		long lVar6;
		long lVar7;
		longlong *plVar8;
		long lVar9;
		System_RuntimeTypeHandle_o handle;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Application.get_persistentDataPath();
		if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_IO_Path_TypeInfo);
		}
		pSVar3 = System_IO_Path.Combine(pSVar3,"scopeprobe");
		bVar2 = System_IO_File.Exists(pSVar3);
		if (!bVar2) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"__ScopeDeviceProbe");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<ScopeDeviceProbe>__;
		plVar8 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<ScopeDeviceProbe>__ + 0x38);
		if (plVar8 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar8 = *(longlong **)(pMVar1 + 0x38);
			if (plVar8 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar8 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar8;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = System_Type.GetTypeFromHandle(handle);
		uVar5 = FUN_054637c4(target,pSVar4,0);
		lVar7 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
			lVar7 = func_0x025e34b4(lVar7);
		}
		lVar7 = func_0x02600b70(uVar5,lVar7);
		lVar9 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
			lVar9 = func_0x025e34b4(lVar9);
		}
		if ((lVar7 != 0) && (lVar6 = func_0x02600b70(lVar7,lVar9), lVar6 == 0)) {
			ThrowInvalidCastException(lVar7,lVar9);
		}
		return;
	}

	[IteratorStateMachine(typeof(ScopeDeviceProbe.<Start>d__1))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ScopeDeviceProbe_<Start>d__1_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[CompilerGenerated]
	internal static Color <Start>g__Px|1_0(RenderTexture r, float u, float v)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Texture2D_o *this;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Rect_o source;
		UnityEngine_Color_o UVar8;

		value = UnityEngine_RenderTexture.get_active();
		UnityEngine_RenderTexture.set_active(r);
		this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,1,1,4,false);
		if (r != null) {
			iVar1 = (*(r.klass.vtable)._4_get_width.methodPtr)(r,(r.klass.vtable)._4_get_width.method);
			iVar2 = (*(r.klass.vtable)._4_get_width.methodPtr)(r,(r.klass.vtable)._4_get_width.method);
			iVar3 = (*(r.klass.vtable)._6_get_height.methodPtr)(r,(r.klass.vtable)._6_get_height.method);
			iVar4 = (*(r.klass.vtable)._6_get_height.methodPtr)(r,(r.klass.vtable)._6_get_height.method);
			if (this != null) {
				fVar6 = (float)iVar3 * v;
				fVar5 = (float)iVar1 * u;
				fVar7 = (float)(iVar4 + -1);
				if (fVar6 <= (float)(iVar4 + -1)) {
					fVar7 = fVar6;
				}
				if (fVar6 < 0.0) {
					fVar7 = 0.0;
				}
				fVar6 = (float)(iVar2 + -1);
				if (fVar5 <= (float)(iVar2 + -1)) {
					fVar6 = fVar5;
				}
				if (fVar5 < 0.0) {
					fVar6 = 0.0;
				}
				source.m_YMin = fVar7;
				source.m_XMin = fVar6;
				source.m_Width = 1.0;
				source.m_Height = 1.0;
				UnityEngine_Texture2D.ReadPixels(this,source,0,0);
				UnityEngine_Texture2D.Apply(this);
				UnityEngine_RenderTexture.set_active(value);
				UVar8 = UnityEngine_Texture2D.GetPixel(this,0,0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(this);
				return UVar8;
			}
		}
		ThrowNullReferenceException();
	}
}

