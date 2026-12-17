// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class LaserSweepSelfTest.<>c__DisplayClass24_0 // TypeDefIndex: 1204
{
	// Fields
	public GameObject site; // 0x10
	public Material mat; // 0x18
	public GunLaser laser; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal GameObject <Test>g__Wall|0(string n, Vector3 c, Vector3 s)
	{
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *parent;
		UnityEngine_Renderer_o *__this_01;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,n);
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			if ((this.site != null) && (parent = UnityEngine_GameObject.get_transform(this.site), pUVar1 != null)) {
				UnityEngine_Transform.SetParent(pUVar1,parent,false);
				pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_position(pUVar1,c);
					pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar1 != null) {
						UnityEngine_Transform.set_localScale(pUVar1,s);
						__this_01 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
						if (__this_01 != null) {
							UnityEngine_Renderer.set_sharedMaterial(__this_01,this.mat);
							return __this_00;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__1(Renderer x)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		UnityEngine_Object_o *y;

		if (this.laser != null) {
			y = this.laser.beam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,y);
			if (!bVar1) {
				return false;
			}
			if (this.laser != null) {
				pUVar3 = this.laser.dot;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(x,pUVar3);
				return (bool)(~bVar2 & 1);
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LaserSweepSelfTest.<Pose>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1205
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LaserSweepSelfTest <>4__this; // 0x20
	public GunLaser laser; // 0x28
	public Camera cam; // 0x30
	public RenderTexture rt; // 0x38
	public Texture2D tex; // 0x40
	public string name; // 0x48
	public bool verbose; // 0x50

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
		byte bVar1;
		byte bVar2;
		System_String_o **ppSVar3;
		UnityEngine_Camera_o *pUVar4;
		UnityEngine_RenderTexture_o *pUVar5;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o eye;
		System_String_o *format;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		float fVar11;
		int iVar12;
		UnityEngine_Color32_array *pUVar13;
		UnityEngine_Color32_array *pUVar14;
		UnityEngine_Color32_array *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		long lVar17;
		long lVar18;
		Wardraft_Dev_LaserSweepSelfTest_c *method_00;
		System_String_o *pSVar19;
		System_Object_array *pSVar20;
		Il2CppObject *pIVar21;
		System_String_o *pSVar22;
		undefined8 uVar23;
		MethodInfo *method_01;
		MethodInfo *pMVar24;
		MethodInfo *in_x3;
		bool bVar25;
		Wardraft_Weapons_Attachments_GunLaser_o *pWVar26;
		UnityEngine_Vector3_StaticFields *pUVar27;
		ulong uVar28;
		ulong uVar29;
		System_Text_StringBuilder_o *__this_00;
		byte bVar30;
		UnityEngine_Texture2D_o *pUVar31;
		ulong uVar32;
		UnityEngine_Object_o *pUVar33;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		System_String_o *pSVar34;
		byte bVar35;
		Wardraft_Dev_LaserSweepSelfTest_o *__this_03;
		bool bVar36;
		float *pfVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o camUp;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		bVar7 = false;
		if (this.__1__state == 1) {
			iVar12 = -1;
			goto LAB_02a37bf0;
		}
		if (this.__1__state != 0) {
			return false;
		}
		__this_03 = this.__4__this;
		this.__1__state = -1;
		if (__this_03 == null) goto LAB_02a37c24;
		__this_03.poses = __this_03.poses + 1;
		if (this.laser == null) goto LAB_02a37c24;
		Wardraft_Weapons_Attachments_GunLaser.UpdateNow(this.laser);
		pWVar26 = this.laser;
		if ((pWVar26 == null) || (__this_01 = pWVar26.beam, __this_01 == null)) goto LAB_02a37c24;
		__this_02 = pWVar26.dot;
		bVar7 = UnityEngine_Renderer.get_enabled(__this_01);
		if (__this_02 == null) goto LAB_02a37c24;
		bVar8 = UnityEngine_Renderer.get_enabled(__this_02);
		pUVar4 = this.cam;
		pUVar5 = this.rt;
		pUVar31 = this.tex;
		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LaserSweepSelfTest_TypeInfo);
		}
		pUVar13 = Wardraft_Dev_LaserSweepSelfTest.Grab(pUVar4,pUVar5,pUVar31,in_x3);
		UnityEngine_Renderer.set_enabled(__this_02,false);
		pUVar14 = Wardraft_Dev_LaserSweepSelfTest.Grab(this.cam,this.rt,this.tex,in_x3);
		UnityEngine_Renderer.set_enabled(__this_02,bVar8);
		UnityEngine_Renderer.set_enabled(__this_01,false);
		pUVar15 = Wardraft_Dev_LaserSweepSelfTest.Grab(this.cam,this.rt,this.tex,in_x3);
		pMVar24 = 0x0;
		UnityEngine_Renderer.set_enabled(__this_01,bVar7);
		fVar11 = (float)Wardraft_Dev_LaserSweepSelfTest.Diff(pUVar13,pUVar15,pMVar24);
		fStack_a4 = (float)Wardraft_Dev_LaserSweepSelfTest.Diff(pUVar13,pUVar14,pMVar24);
		pUVar16 = UnityEngine_Component.get_transform(__this_01);
		if (pUVar16 == null) goto LAB_02a37c24;
		UVar40 = UnityEngine_Transform.get_position(pUVar16);
		pUVar16 = UnityEngine_Component.get_transform(__this_01);
		if (pUVar16 == null) goto LAB_02a37c24;
		pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
		b = UnityEngine_Transform.TransformPoint(pUVar16,(pUVar27.forwardVector).x,(pUVar27.forwardVector).y, (pUVar27.forwardVector).z);
		lVar17 = func_0x02600adc(float___TypeInfo,2);
		if (lVar17 == 0) goto LAB_02a37c24;
		iVar12 = (int)*(ulong *)(lVar17 + 0x18);
		if ((iVar12 == 0) || (*(undefined4 *)(lVar17 + 0x20) = 0xbd03126f, iVar12 == 1)) goto LAB_02a37c28;
		*(undefined4 *)(lVar17 + 0x24) = 0x3d03126f;
		if (iVar12 < 1) {
			bVar35 = 1;
		}
		else {
			uVar32 = 0;
			uVar28 = *(ulong *)(lVar17 + 0x18) & 0xffffffff;
			bVar35 = 1;
			do {
				if (uVar28 <= uVar32) goto LAB_02a37c28;
				if (this.cam == null) goto LAB_02a37c24;
				fVar38 = *(float *)(lVar17 + uVar32 * 4 + 0x20);
				pUVar16 = UnityEngine_Component.get_transform(this.cam);
				if (pUVar16 == null) goto LAB_02a37c24;
				UVar41 = UnityEngine_Transform.get_position(pUVar16);
				if ((this.cam == null) || (pUVar16 = UnityEngine_Component.get_transform(this.cam), pUVar16 == null)) goto LAB_02a37c24;
				UVar42 = UnityEngine_Transform.get_right(pUVar16);
				lVar18 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,2);
				if (lVar18 == 0) goto LAB_02a37c24;
				iVar12 = (int)*(ulong *)(lVar18 + 0x18);
				if (iVar12 == 0) goto LAB_02a37c28;
				*(float *)(lVar18 + 0x20) = UVar40.x;
				*(float *)(lVar18 + 0x24) = UVar40.y;
				*(float *)(lVar18 + 0x28) = UVar40.z;
				if (iVar12 == 1) goto LAB_02a37c28;
				*(float *)(lVar18 + 0x2c) = b.x;
				*(float *)(lVar18 + 0x30) = b.y;
				*(float *)(lVar18 + 0x34) = b.z;
				if (0 < iVar12) {
					uVar28 = 0;
					uVar29 = *(ulong *)(lVar18 + 0x18) & 0xffffffff;
					pfVar37 = (float *)(lVar18 + 0x28);
					do {
						if (uVar29 <= uVar28) goto LAB_02a37c28;
						if (this.cam == null) goto LAB_02a37c24;
						fVar39 = *pfVar37;
						pUVar16 = UnityEngine_Component.get_transform(this.cam);
						if (pUVar16 == null) goto LAB_02a37c24;
						camUp = UnityEngine_Transform.get_up(pUVar16);
						method_00 = Wardraft_Dev_LaserSweepSelfTest_TypeInfo;
						if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						p.z = fVar39;
						p.x = pfVar37[-2];
						p.y = pfVar37[-1];
						eye.y = UVar41.y + fVar38 * UVar42.y;
						eye.x = UVar41.x + fVar38 * UVar42.x;
						eye.z = UVar41.z + fVar38 * UVar42.z;
						bVar9 = Wardraft_Dev_LaserSweepSelfTest.SideOk(UVar40,b,p,eye,camUp,method_00);
						uVar29 = (ulong)*(uint *)(lVar18 + 0x18);
						uVar28 = uVar28 + 1;
						bVar35 = bVar35 & bVar9;
						pfVar37 = pfVar37 + 3;
					} while ((long)uVar28 < (long)(int)*(uint *)(lVar18 + 0x18));
				}
				uVar28 = (ulong)*(uint *)(lVar17 + 0x18);
				uVar32 = uVar32 + 1;
			} while ((long)uVar32 < (long)(int)*(uint *)(lVar17 + 0x18));
		}
		if ((this.laser == null) || (this.cam == null)) goto LAB_02a37c24;
		UVar40 = UnityEngine_Camera.WorldToViewportPoint(this.cam,this.laser._DotSprite_k__BackingField);
		if (this.laser == null) goto LAB_02a37c24;
		if (this.laser._DotOnSurface_k__BackingField == false) {
		LAB_02a3733c:
			bVar9 = false;
		}
		else {
			if (this.cam == null) goto LAB_02a37c24;
			fVar38 = UnityEngine_Camera.get_nearClipPlane(this.cam);
			bVar9 = false;
			if (UVar40.y <= 0.01) goto LAB_02a3733c;
			if (((UVar40.x < 0.99) && (0.01 < UVar40.x)) && (fVar38 < UVar40.z)) {
				bVar9 = UVar40.y < 0.99;
			}
		}
		pSVar22 = "";
		bVar36 = (bool)(bVar9 ^ 1);
		bVar25 = bVar36;
		if (bVar9 != false && bVar8) {
			bVar25 = 0 < (int)fStack_a4;
		}
		if ((this.cam == null) || (pUVar16 = UnityEngine_Component.get_transform(this.cam), pUVar16 == null)) goto LAB_02a37c24;
		bVar1 = (bVar7 && 0 < (int)fVar11) & bVar35;
		UVar40 = UnityEngine_Transform.get_position(pUVar16);
		bVar10 = Wardraft_Dev_LaserSweepSelfTest.EyeInsideGun(__this_03,UVar40,method_01);
		if ((bVar1 == 0) || (bVar6 = bVar25 != false, bVar25 == false)) {
			bVar6 = bVar25 != false;
			if ((bVar25 != false || bVar10) || __this_03.holderView != true) {
				Wardraft_Dev_LaserSweepSelfTest.GunVisible(__this_03,false,pMVar24);
				pUVar4 = this.cam;
				pUVar5 = this.rt;
				pUVar31 = this.tex;
				if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar13 = Wardraft_Dev_LaserSweepSelfTest.Grab(pUVar4,pUVar5,pUVar31,in_x3);
				UnityEngine_Renderer.set_enabled(__this_02,false);
				pUVar14 = Wardraft_Dev_LaserSweepSelfTest.Grab(this.cam,this.rt,this.tex,in_x3);
				UnityEngine_Renderer.set_enabled(__this_02,bVar8);
				UnityEngine_Renderer.set_enabled(__this_01,false);
				pUVar15 = Wardraft_Dev_LaserSweepSelfTest.Grab(this.cam,this.rt,this.tex,in_x3);
				pMVar24 = 0x0;
				UnityEngine_Renderer.set_enabled(__this_01,bVar7);
				Wardraft_Dev_LaserSweepSelfTest.GunVisible(__this_03,true,pMVar24);
				bVar25 = false;
				if (bVar7) {
					if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar12 = Wardraft_Dev_LaserSweepSelfTest.Diff(pUVar13,pUVar15,pMVar24);
					bVar25 = 0 < iVar12;
				}
				bVar30 = bVar25 & bVar35;
				bVar2 = 0;
				if (bVar9 != false) {
					bVar2 = bVar30;
				}
				if (bVar9 != false && bVar8) {
					if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar12 = Wardraft_Dev_LaserSweepSelfTest.Diff(pUVar13,pUVar14,pMVar24);
					bVar36 = 0 < iVar12;
					bVar30 = bVar2;
				}
				if ((bVar36 & bVar30) != 0) {
					__this_03.gunHid = __this_03.gunHid + 1;
					ppSVar3 = &" (the test eye is INSIDE the rifle's stock here: impossible pose, the stock hides it)";
					if (!bVar10) {
						ppSVar3 = &" (hidden only by an object between the viewer and it (the gun / the other player's body): expected)";
					}
					pSVar22 = *ppSVar3;
					bVar6 = true;
					goto LAB_02a37570;
				}
			}
			if (bVar1 != 0) goto LAB_02a37570;
			bVar7 = false;
		}
		else {
		LAB_02a37570:
			bVar7 = true;
			__this_03.beamOk = __this_03.beamOk + 1;
		}
		if ((bVar9 != false) && (__this_03.dotInView = __this_03.dotInView + 1, bVar6)) {
			__this_03.dotOk = __this_03.dotOk + 1;
		}
		if (this.laser == null) goto LAB_02a37c24;
		pUVar33 = this.laser._DotCollider_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar33,null);
		pSVar19 = "nothing";
		if (bVar8) {
			if ((this.laser == null) || (pUVar33 = this.laser._DotCollider_k__BackingField, pUVar33 == null)) goto LAB_02a37c24;
			pSVar19 = UnityEngine_Object.get_name(pUVar33);
		}
		if ((bool)(bVar7 & bVar6)) {
			if (this.verbose == false) {
				if (pSVar22 == null) goto LAB_02a37c24;
				if (pSVar22._stringLength < 1) goto LAB_02a37bd8;
			}
			__this_00 = __this_03.r;
			pSVar20 = func_0x02600adc(object___TypeInfo,6);
			if (pSVar20 == null) goto LAB_02a37c24;
			pSVar34 = this.name;
			if ((pSVar34 != null) && (lVar17 = func_0x02600b70(pSVar34,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0))
			{
		LAB_02a37c2c:
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			if ((int)pSVar20.Length == 0) {
		LAB_02a37c28:
				ThrowIndexOutOfRangeException();
			}
			pSVar20[0] = pSVar34;
			func_0x026009b8(pSVar20.m_Items,pSVar34);
			fStack_a8 = fVar11;
			pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			if ((pIVar21 != null) && (lVar17 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 2) goto LAB_02a37c28;
			pSVar20[1] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 1,pIVar21);
			format = "  PASS  {0}: beam {1} px, dot {2} on {3} ({4:F2} m from the eye){5}";
			pSVar34 = "behind the eye";
			if (bVar9 != false) {
				pSVar34 = System_Int32.ToString((int)&fStack_a4);
				pSVar34 = System_String.Concat(pSVar34," px");
			}
			if ((pSVar34 != null) && (lVar17 = func_0x02600b70(pSVar34,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 3) goto LAB_02a37c28;
			pSVar20[2] = pSVar34;
			func_0x026009b8(pSVar20.m_Items + 2,pSVar34);
			if ((pSVar19 != null) && (lVar17 = func_0x02600b70(pSVar19,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 4) goto LAB_02a37c28;
			pSVar20[3] = pSVar19;
			func_0x026009b8(pSVar20.m_Items + 3,pSVar19);
			if ((this.cam == null) || (pUVar16 = UnityEngine_Component.get_transform(this.cam), pUVar16 == null)) {
		LAB_02a37c24:
				ThrowNullReferenceException();
			}
			UVar40 = UnityEngine_Transform.get_position(pUVar16);
			pWVar26 = this.laser;
			if (pWVar26 == null) goto LAB_02a37c24;
			fVar39 = (pWVar26._DotSprite_k__BackingField).x;
			fVar38 = (pWVar26._DotSprite_k__BackingField).y;
			fVar11 = (pWVar26._DotSprite_k__BackingField).z;
			fVar39 = UVar40.x - fVar39;
			fVar38 = UVar40.y - fVar38;
			fVar11 = UVar40.z - fVar11;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_a8 = SQRT(fVar11 * fVar11 + fVar39 * fVar39 + fVar38 * fVar38);
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			if ((pIVar21 != null) && (lVar17 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 5) goto LAB_02a37c28;
			pSVar20[4] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 4,pIVar21);
			if ((pSVar22 != null) && (lVar17 = func_0x02600b70(pSVar22,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 6) goto LAB_02a37c28;
			pSVar20[5] = pSVar22;
			func_0x026009b8(pSVar20.m_Items + 5,pSVar22);
			pSVar22 = System_String.Format(format,pSVar20);
			if (__this_00 == null) goto LAB_02a37c24;
			System_Text_StringBuilder.AppendLine(__this_00,pSVar22);
		}
		else {
			pSVar20 = func_0x02600adc(object___TypeInfo,8);
			if (pSVar20 == null) goto LAB_02a37c24;
			pSVar22 = this.name;
			if ((pSVar22 != null) && (lVar17 = func_0x02600b70(pSVar22,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((int)pSVar20.Length == 0) goto LAB_02a37c28;
			pSVar20[0] = pSVar22;
			func_0x026009b8(pSVar20.m_Items,pSVar22);
			pSVar22 = "{0}: beam {1} ({2} px, math {3}), dot {4} ({5} px, on {6}, {7:F2} m)";
			ppSVar3 = &"ok";
			if (!bVar7) {
				ppSVar3 = &"NOT VISIBLE";
			}
			pSVar34 = *ppSVar3;
			if ((pSVar34 != null) && (lVar17 = func_0x02600b70(pSVar34,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 2) goto LAB_02a37c28;
			pSVar20[1] = pSVar34;
			func_0x026009b8(pSVar20.m_Items + 1,pSVar34);
			fStack_a8 = fVar11;
			pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			if ((pIVar21 != null) && (lVar17 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 3) goto LAB_02a37c28;
			pSVar20[2] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 2,pIVar21);
			ppSVar3 = &"ok";
			if (bVar35 == 0) {
				ppSVar3 = &"NaN/zero";
			}
			pSVar34 = *ppSVar3;
			if ((pSVar34 != null) && (lVar17 = func_0x02600b70(pSVar34,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 4) goto LAB_02a37c28;
			pSVar20[3] = pSVar34;
			func_0x026009b8(pSVar20.m_Items + 3,pSVar34);
			ppSVar3 = &"ok";
			if (!bVar6) {
				ppSVar3 = &"NOT VISIBLE";
			}
			pSVar34 = *ppSVar3;
			if ((pSVar34 != null) && (lVar17 = func_0x02600b70(pSVar34,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 5) goto LAB_02a37c28;
			pSVar20[4] = pSVar34;
			func_0x026009b8(pSVar20.m_Items + 4,pSVar34);
			fStack_a8 = fStack_a4;
			pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			if ((pIVar21 != null) && (lVar17 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 6) goto LAB_02a37c28;
			pSVar20[5] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 5,pIVar21);
			if ((pSVar19 != null) && (lVar17 = func_0x02600b70(pSVar19,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 7) goto LAB_02a37c28;
			pSVar20[6] = pSVar19;
			func_0x026009b8(pSVar20.m_Items + 6,pSVar19);
			if ((this.cam == null) || (pUVar16 = UnityEngine_Component.get_transform(this.cam), pUVar16 == null)) goto LAB_02a37c24;
			UVar40 = UnityEngine_Transform.get_position(pUVar16);
			pWVar26 = this.laser;
			if (pWVar26 == null) goto LAB_02a37c24;
			fVar39 = (pWVar26._DotSprite_k__BackingField).x;
			fVar38 = (pWVar26._DotSprite_k__BackingField).y;
			fVar11 = (pWVar26._DotSprite_k__BackingField).z;
			fVar39 = UVar40.x - fVar39;
			fVar38 = UVar40.y - fVar38;
			fVar11 = UVar40.z - fVar11;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_ac = SQRT(fVar11 * fVar11 + fVar39 * fVar39 + fVar38 * fVar38);
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_ac);
			if ((pIVar21 != null) && (lVar17 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02a37c2c;
			if ((uint)pSVar20.Length < 8) goto LAB_02a37c28;
			pSVar20[7] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 7,pIVar21);
			pMVar24 = 0x0;
			pSVar22 = System_String.Format(pSVar22,pSVar20);
			Wardraft_Dev_LaserSweepSelfTest.Fail(__this_03,pSVar22,pMVar24);
		}
		LAB_02a37bd8:
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar12 = 1;
		bVar7 = true;
		LAB_02a37bf0:
		this.__1__state = iVar12;
		return bVar7;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LaserSweepSelfTest_<Pose>d__29_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LaserSweepSelfTest.<Test>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1206
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LaserSweepSelfTest <>4__this; // 0x20
	private LaserSweepSelfTest.<>c__DisplayClass24_0 <>8__1; // 0x28
	private Vector3 <C>5__2; // 0x30
	private Material <bodyMat>5__3; // 0x40
	private GameObject <front>5__4; // 0x48
	private GameObject <other>5__5; // 0x50
	private Camera <real>5__6; // 0x58
	private bool <realOn>5__7; // 0x60
	private GameObject <camGo>5__8; // 0x68
	private Camera <cam>5__9; // 0x70
	private RenderTexture <rt>5__10; // 0x78
	private Texture2D <tex>5__11; // 0x80
	private GameObject <holder>5__12; // 0x88
	private GameObject <go>5__13; // 0x90
	private GunAttachments <att>5__14; // 0x98
	private Gun <gun>5__15; // 0xA0
	private Vector3 <gunAt>5__16; // 0xA8
	private List<ValueTuple<string, Vector3>> <dirs>5__17; // 0xB8
	private int <i0>5__18; // 0xC0
	private int <pass>5__19; // 0xC4
	private int <p0>5__20; // 0xC8
	private int <b0>5__21; // 0xCC
	private int <d0>5__22; // 0xD0
	private int <v0>5__23; // 0xD4
	private int <h0>5__24; // 0xD8
	private int <i>5__25; // 0xDC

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
		int iVar2;
		UnityEngine_Vector3_o fromDirection;
		UnityEngine_Vector3_o fromDirection_00;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o toDirection;
		UnityEngine_Vector3_o *pUVar3;
		UnityEngine_Vector3_o *pUVar4;
		int iVar5;
		int iVar6;
		bool bVar7;
		Wardraft_Weapons_Attachments_Loadout_o l;
		int iVar8;
		UnityEngine_Shader_o *pUVar9;
		UnityEngine_Material_o *pUVar10;
		UnityEngine_GameObject_o *pUVar11;
		UnityEngine_SphereCollider_o *__this_00;
		UnityEngine_CapsuleCollider_o *__this_01;
		UnityEngine_Object_o *obj;
		UnityEngine_Renderer_o *pUVar12;
		UnityEngine_Object_o *pUVar13;
		System_Object_array *pSVar14;
		Il2CppObject *pIVar15;
		long lVar16;
		System_String_o *pSVar17;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar18;
		Wardraft_Weapons_Gun_o *pWVar19;
		Il2CppObject *arg1;
		UnityEngine_RenderTexture_o *__this_02;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_03;
		System_Type_o *pSVar20;
		System_Predicate_object__o *__this_04;
		UnityEngine_Renderer_array *pUVar21;
		System_Collections_Generic_List_ValueTuple_string__Vector3___o *pSVar22;
		UnityEngine_Transform_o *pUVar23;
		UnityEngine_GameObject_o *pUVar24;
		UnityEngine_Transform_o *pUVar25;
		System_Collections_IEnumerator_o *pSVar26;
		undefined8 uVar27;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar28;
		UnityEngine_Vector3_o *pUVar29;
		MethodInfo *in_x7;
		uint uVar30;
		Wardraft_Weapons_Attachments_GunLaser_StaticFields *pWVar31;
		System_ValueTuple_string__Vector3__array *pSVar32;
		UnityEngine_Vector3_StaticFields *pUVar33;
		ulong uVar34;
		uint uVar35;
		ulong uVar36;
		Wardraft_Weapons_Attachments_GunAttachments_o **ppWVar37;
		UnityEngine_Camera_o *pUVar38;
		UnityEngine_Texture2D_o *pUVar39;
		Wardraft_Dev_LaserSweepSelfTest___c__DisplayClass24_0_o **ppWVar40;
		UnityEngine_Camera_o **ppUVar41;
		Wardraft_Dev_LaserSweepSelfTest___c__DisplayClass24_0_o *pWVar42;
		Wardraft_Weapons_Attachments_GunLaser_o **ppWVar43;
		System_Text_StringBuilder_o *pSVar44;
		Wardraft_Weapons_Gun_o **ppWVar45;
		UnityEngine_GameObject_o **ppUVar46;
		UnityEngine_GameObject_o **ppUVar47;
		UnityEngine_Material_o **ppUVar48;
		System_Collections_Generic_List_ValueTuple_string__Vector3___o **ppSVar49;
		Wardraft_Weapons_Attachments_GunLaser_o *pWVar50;
		UnityEngine_Camera_o **ppUVar51;
		UnityEngine_Rigidbody_o *__this_05;
		float *pfVar52;
		System_String_o *pSVar53;
		Wardraft_Dev_LaserSweepSelfTest_o *__this_06;
		undefined4 uVar54;
		float fVar55;
		undefined4 uVar56;
		float fVar57;
		undefined4 uVar58;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined4 uVar61;
		undefined4 uVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		undefined4 uVar65;
		undefined4 uVar66;
		undefined4 uVar67;
		float fVar68;
		undefined4 uVar69;
		undefined4 uVar70;
		undefined4 uVar71;
		undefined4 uVar72;
		undefined4 uVar73;
		undefined4 uVar74;
		undefined4 uVar75;
		undefined4 uVar76;
		float fVar77;
		undefined4 uVar78;
		undefined4 uVar79;
		undefined4 uVar80;
		undefined4 uVar81;
		undefined4 uVar82;
		float fVar83;
		undefined4 uVar84;
		undefined4 uVar85;
		undefined4 uVar86;
		float fVar87;
		undefined4 uVar88;
		undefined4 uVar89;
		undefined4 uVar90;
		undefined4 uVar91;
		undefined4 uVar92;
		undefined4 uVar93;
		undefined4 uVar94;
		undefined4 uVar95;
		undefined4 uVar96;
		undefined4 uVar97;
		undefined4 uVar98;
		undefined4 uVar99;
		float fVar100;
		float fVar101;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o c_02;
		UnityEngine_Vector3_o c_03;
		UnityEngine_Vector3_o c_04;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o UVar102;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Color_o value_05;
		UnityEngine_Color_o value_06;
		UnityEngine_Quaternion_o UVar103;
		UnityEngine_Quaternion_o value_07;
		UnityEngine_Vector3_o s;
		UnityEngine_Vector3_o s_00;
		UnityEngine_Vector3_o s_01;
		UnityEngine_Vector3_o s_02;
		UnityEngine_Vector3_o s_03;
		UnityEngine_Vector3_o s_04;
		UnityEngine_Vector3_o upwards;
		System_String_o *pSStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		System_String_o *pSStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		System_String_o *pSStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		System_String_o *pSStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		System_String_o *pSStack_148;
		undefined8 uStack_140;
		undefined8 uStack_138;
		UnityEngine_Vector3_o UStack_130;
		UnityEngine_Vector3_o UStack_120;
		UnityEngine_Vector3_o UStack_110;
		UnityEngine_Vector3_o UStack_100;
		undefined8 uStack_f0;
		float fStack_e8;
		System_String_o *pSStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		System_String_o *pSStack_c0;
		undefined4 uStack_b8;
		float fStack_b4;
		float fStack_b0;
		undefined4 uStack_ac;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_98 [4];

		aWStack_98[0].code = 0;
		fStack_e8 = 0.0;
		uStack_f0 = 0;
		UStack_100.z = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		UStack_110.z = 0.0;
		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		UStack_120.z = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		UStack_130.z = 0.0;
		UStack_130.x = 0.0;
		UStack_130.y = 0.0;
		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_06 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar42 =  func_0x02600c80(Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0_TypeInfo,method);
			System_Object.ctor(pWVar42);
			ppWVar40 = &this.__8__1;
			*ppWVar40 = pWVar42;
			func_0x026009b8(ppWVar40,pWVar42);
			if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_LaserSweepSelfTest._Running_k__BackingField = true;
			if (__this_06 != null) {
				__this_06.fails = 0;
				__this_06.poses = 0;
				__this_06.beamOk = 0;
				__this_06.dotOk = 0;
				__this_06.dotInView = 0;
				pSVar44 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar44,"=== Laser sweep self-test (v3) ===\n");
				__this_06.r = pSVar44;
				func_0x026009b8(&__this_06.r,pSVar44);
				(this._C_5__2).z = 0.0;
				pWVar42 = this.__8__1;
				(this._C_5__2).x = 0.0;
				(this._C_5__2).y = 900.0;
				pUVar24 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar24,"__LaserSweep");
				if (pWVar42 != null) {
					ppUVar47 = &pWVar42.site;
					*ppUVar47 = pUVar24;
					func_0x026009b8(ppUVar47,pUVar24);
					pWVar42 = *ppWVar40;
					pUVar9 = UnityEngine_Shader.Find("Unlit/Color");
					pUVar10 = func_0x02600c80(UnityEngine_Material_TypeInfo);
					UnityEngine_Material.ctor(pUVar10,pUVar9);
					if (pWVar42 != null) {
						ppUVar48 = &pWVar42.mat;
						*ppUVar48 = pUVar10;
						func_0x026009b8(ppUVar48,pUVar10);
						if ((*ppWVar40 != null) && (pUVar10 = (*ppWVar40).mat, pUVar10 != null)) {
							value_05.b = 0.25;
							value_05.a = 1.0;
							value_05.r = 0.22;
							value_05.g = 0.23;
							UnityEngine_Material.set_color(pUVar10,value_05);
							pUVar9 = UnityEngine_Shader.Find("Unlit/Color");
							pUVar10 = func_0x02600c80(UnityEngine_Material_TypeInfo);
							pMVar28 = 0x0;
							UnityEngine_Material.ctor(pUVar10,pUVar9);
							ppUVar48 = &this._bodyMat_5__3;
							*ppUVar48 = pUVar10;
							func_0x026009b8(ppUVar48,pUVar10);
							if (*ppUVar48 != null) {
								value_06.b = 0.13;
								value_06.a = 1.0;
								value_06.r = 0.12;
								value_06.g = 0.12;
								UnityEngine_Material.set_color(*ppUVar48,value_06);
								pWVar42 = this.__8__1;
								uVar80 = (this._C_5__2).x;
								uVar84 = (this._C_5__2).y;
								fVar83 = (this._C_5__2).z;
								if (pWVar42 != null) {
									uVar27 = NEON_fmov(0x40c00000,4);
									pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar61 = (pUVar33.downVector).x;
									uVar69 = (pUVar33.downVector).y;
									fVar100 = (float)uVar27;
									fVar87 = (float)((ulong)uVar27 >> 0x20);
									c.z = fVar83 + (pUVar33.downVector).z * 6.0;
									c.x = (float)uVar80 + (float)uVar61 * fVar100;
									c.y = (float)uVar84 + (float)uVar69 * fVar87;
									s.z = 12.0;
									s.x = 12.0;
									s.y = 0.1;
									Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0.<Test>g__Wall_0(pWVar42,"Floor",c,s,pMVar28);
									pWVar42 = this.__8__1;
									uVar88 = (this._C_5__2).x;
									uVar93 = (this._C_5__2).y;
									fVar83 = (this._C_5__2).z;
									if (pWVar42 != null) {
										pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
										uVar62 = (pUVar33.upVector).x;
										uVar70 = (pUVar33.upVector).y;
										c_00.z = fVar83 + (pUVar33.upVector).z * 6.0;
										c_00.x = (float)uVar88 + (float)uVar62 * fVar100;
										c_00.y = (float)uVar93 + (float)uVar70 * fVar87;
										s_00.z = 12.0;
										s_00.x = 12.0;
										s_00.y = 0.1;
										Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0.<Test>g__Wall_0(pWVar42,"Ceil",c_00,s_00,pMVar28);
										pWVar42 = this.__8__1;
										uVar89 = (this._C_5__2).x;
										uVar94 = (this._C_5__2).y;
										fVar83 = (this._C_5__2).z;
										if (pWVar42 != null) {
											pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar63 = (pUVar33.leftVector).x;
											uVar71 = (pUVar33.leftVector).y;
											c_01.z = fVar83 + (pUVar33.leftVector).z * 6.0;
											c_01.x = (float)uVar89 + (float)uVar63 * fVar100;
											c_01.y = (float)uVar94 + (float)uVar71 * fVar87;
											s_01.z = 12.0;
											s_01.x = 0.1;
											s_01.y = 12.0;
											Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0.<Test>g__Wall_0(pWVar42,"L",c_01,s_01,pMVar28);
											pWVar42 = this.__8__1;
											uVar90 = (this._C_5__2).x;
											uVar95 = (this._C_5__2).y;
											fVar83 = (this._C_5__2).z;
											if (pWVar42 != null) {
												pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
												uVar64 = (pUVar33.rightVector).x;
												uVar72 = (pUVar33.rightVector).y;
												c_02.z = fVar83 + (pUVar33.rightVector).z * 6.0;
												c_02.x = (float)uVar90 + (float)uVar64 * fVar100;
												c_02.y = (float)uVar95 + (float)uVar72 * fVar87;
												s_02.z = 12.0;
												s_02.x = 0.1;
												s_02.y = 12.0;
												Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0.<Test>g__Wall_0(pWVar42,"R",c_02,s_02,pMVar28);
												pWVar42 = this.__8__1;
												uVar91 = (this._C_5__2).x;
												uVar96 = (this._C_5__2).y;
												fVar83 = (this._C_5__2).z;
												if (pWVar42 != null)
												{
													pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
													uVar65 = (pUVar33.forwardVector).x;
													uVar73 = (pUVar33.forwardVector).y;
													c_03.z = fVar83 + (pUVar33.forwardVector).z * 6.0;
													c_03.x = (float)uVar91 + (float)uVar65 * fVar100;
													c_03.y = (float)uVar96 + (float)uVar73 * fVar87;
													s_03.z = 0.1;
													s_03.x = 12.0;
													s_03.y = 12.0;
													pUVar24 = Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0.<Test>g__Wall_0(pWVar42,"F",c_03,s_03,pMVar28);
													this._front_5__4 = pUVar24;
													func_0x026009b8(&this._front_5__4,pUVar24);
													pWVar42 = this.__8__1;
													uVar92 = (this._C_5__2).x;
													uVar97 = (this._C_5__2).y;
													fVar83 = (this._C_5__2).z;
													if (pWVar42 != null) {
														pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
														uVar66 = (pUVar33.backVector).x;
														uVar74 = (pUVar33.backVector).y;
														c_04.z = fVar83 + (pUVar33.backVector).z * 6.0;
														c_04.x = (float)uVar92 + (float)uVar66 * fVar100;
														c_04.y = (float)uVar97 + (float)uVar74 * fVar87;
														s_04.z = 0.1;
														s_04.x = 12.0;
														s_04.y = 12.0;
														Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0.<Test>g__Wall_0(pWVar42,"B",c_04,s_04,pMVar28);
														iVar8 = UnityEngine_LayerMask.NameToLayer("Hitbox");
														pUVar24 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
														UnityEngine_GameObject.ctor(pUVar24,"OwnHeadHitbox");
														if (pUVar24 != null) {
															UnityEngine_GameObject.set_layer(pUVar24,iVar8);
															pUVar23 = UnityEngine_GameObject.get_transform(pUVar24);
															if (((*ppWVar40 != null) && (pUVar11 = (*ppWVar40).site, pUVar11 != null)) && (pUVar25 = UnityEngine_GameObject.get_transform(pUVar11), pUVar23 != null)) {
																UnityEngine_Transform.SetParent(pUVar23,pUVar25,false);
																pUVar23 = UnityEngine_GameObject.get_transform(pUVar24);
																if (pUVar23 != null) {
																	UnityEngine_Transform.set_position(pUVar23,this._C_5__2);
																	__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar24,

																										Method_UnityEngine_GameObject_AddComponent<SphereCollider>__);
																	if (__this_00 != null) {
																		UnityEngine_SphereCollider.set_radius(__this_00,0.12);
																		pUVar24 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																		UnityEngine_GameObject.ctor(pUVar24,"OtherPlayerHitbox");
																		ppUVar47 = &this._other_5__5;
																		*ppUVar47 = pUVar24;
																		func_0x026009b8(ppUVar47,pUVar24);
																		if (*ppUVar47 != null) {
																			UnityEngine_GameObject.set_layer(*ppUVar47,iVar8);
																			if (*ppUVar47 != null) {
																				pUVar23 = UnityEngine_GameObject.get_transform(*ppUVar47);
																				if (((*ppWVar40 != null) && (pUVar24 = (*ppWVar40).site, pUVar24 != null)) && (pUVar25 = UnityEngine_GameObject.get_transform(pUVar24), pUVar23 != null)) {
																					UnityEngine_Transform.SetParent(pUVar23,pUVar25,false);
																					if ((*ppUVar47 != null) && (pUVar23 = UnityEngine_GameObject.get_transform(*ppUVar47), pUVar23 != null)) {
																						value.z = (this._C_5__2).z + 3.0;
																						value.y = (this._C_5__2).y + -0.3;
																						value.x = (this._C_5__2).x + 0.6;
																						UnityEngine_Transform.set_position(pUVar23,value);
																						if ((this._other_5__5 != null) && (__this_01 = 

																										UnityEngine_GameObject.AddComponent<object>(this._other_5__5, 

																										Method_UnityEngine_GameObject_AddComponent<CapsuleCollider>__), __this_01 != null)) {
																							UnityEngine_CapsuleCollider.set_radius(__this_01,0.18);
																							UnityEngine_CapsuleCollider.set_height(__this_01,1.5);
																							pUVar13 =  UnityEngine_GameObject.CreatePrimitive(1);
																							if (pUVar13 != null) {
																								obj =  UnityEngine_GameObject.GetComponent<object>(pUVar13, 

																										Method_UnityEngine_GameObject_GetComponent<Collider>__);
																								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																									func_0x02600b6c(UnityEngine_Object_TypeInfo);
																								}
																								UnityEngine_Object.Destroy(obj);
																								UnityEngine_Object.set_name(pUVar13,"OtherPlayerBody");
																								pUVar23 = UnityEngine_GameObject.get_transform( pUVar13);
																								if (((*ppWVar40 != null) && (pUVar24 = (*ppWVar40).site, pUVar24 != null)) && (pUVar25 = UnityEngine_GameObject.get_transform(pUVar24), pUVar23 != null)) {
																									UnityEngine_Transform.SetParent(pUVar23,pUVar25,false);
																									pUVar23 = UnityEngine_GameObject.get_transform( pUVar13);
																									if (((*ppUVar47 != null) && (pUVar25 = UnityEngine_GameObject.get_transform(*ppUVar47), pUVar25 != null)) && (UVar102 = UnityEngine_Transform.get_position(pUVar25), pUVar23 != null)) {
																										UnityEngine_Transform.set_position(pUVar23,UVar102);
																										pUVar23 = UnityEngine_GameObject.get_transform( pUVar13);
																										if (pUVar23 != null) {
																											value_00.z = 0.46;
																											value_00.x = 0.46;
																											value_00.y = 0.78;
																											UnityEngine_Transform.set_localScale(pUVar23,value_00);
																											pUVar12 = 

																										UnityEngine_GameObject.GetComponent<object>(pUVar13, 

																										Method_UnityEngine_GameObject_GetComponent<Renderer>__);
																										if (pUVar12 != null) {
																											UnityEngine_Renderer.set_sharedMaterial(pUVar12,this._bodyMat_5__3);
																											pUVar12 = 

																										UnityEngine_GameObject.GetComponent<object>(pUVar13, 

																										Method_UnityEngine_GameObject_GetComponent<Renderer>__);
																										__this_06.bodyRenderer = pUVar12;
																										func_0x026009b8();
																										pUVar38 = UnityEngine_Camera.get_main();
																										ppUVar41 = &this._real_5__6;
																										*ppUVar41 = pUVar38;
																										func_0x026009b8(ppUVar41,pUVar38);
																										bVar7 = UnityEngine_Object.op_Inequality( *ppUVar41, 0x0);
																										if (bVar7) {
																											if (*ppUVar41 == null) goto code_r0x02a3b16c;
																											bVar7 = UnityEngine_Behaviour.get_enabled( *ppUVar41);
																										}
																										else {
																											bVar7 = false;
																										}
																										this._realOn_5__7 = bVar7;
																										pUVar24 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar24,"__LaserEye");
																										ppUVar47 = &this._camGo_5__8;
																										*ppUVar47 = pUVar24;
																										func_0x026009b8(ppUVar47,pUVar24);
																										if (*ppUVar47 != null)
																										{
																											FUN_054639bc(*ppUVar47,"MainCamera",0);
																											if (*ppUVar47 != null) {
																												pUVar38 = 

																										UnityEngine_GameObject.AddComponent<object>(*ppUVar47, 

																										Method_UnityEngine_GameObject_AddComponent<Camera>__);
																										ppUVar51 = &this._cam_5__9;
																										*ppUVar51 = pUVar38;
																										func_0x026009b8(ppUVar51,pUVar38);
																										pUVar38 = this._real_5__6;
																										if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										bVar7 = UnityEngine_Object.op_Inequality(pUVar38,null);
																										if (bVar7) {
																											if (*ppUVar51 == null) goto code_r0x02a3b16c;
																											UnityEngine_Camera.CopyFrom(*ppUVar51,*ppUVar41);
																										}
																										if (*ppUVar51 != null) {
																											UnityEngine_Camera.set_stereoTargetEye(*ppUVar51,0);
																											if (*ppUVar51 != null) {
																												UnityEngine_Camera.set_fieldOfView(*ppUVar51,60.0);
																												if (*ppUVar51 != null)
																												{
																													UnityEngine_Camera.set_nearClipPlane(*ppUVar51,0.01);
																													if (*ppUVar51 != null) {
																														UnityEngine_Camera.set_farClipPlane(*ppUVar51,90.0);
																														if (*ppUVar51 != null) {
																															UnityEngine_Camera.set_clearFlags(*ppUVar51,2);
																															if (*ppUVar51 != null) {

																										UnityEngine_Camera.set_backgroundColor(*ppUVar51, (UnityEngine_Color_o) (ZEXT816(0x3f80000000000000) << 0x40));
																										if (*ppUVar51 != null) {
																											UnityEngine_Camera.set_cullingMask(*ppUVar51,-1);
																											if (*ppUVar51 != null) {
																												UnityEngine_Behaviour.set_enabled( *ppUVar51,true);
																												if (*ppUVar47 != null) {
																													pUVar23 = UnityEngine_GameObject.get_transform(*ppUVar47);
																										UVar102 = this._C_5__2;
																										if (pUVar23 != null) {
																											UnityEngine_Transform.SetPositionAndRotation(pUVar23,UVar102, UnityEngine_Quaternion_TypeInfo. static_fields.identityQuaternion);
																											pUVar38 = *ppUVar41;
																											if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											bVar7 = UnityEngine_Object.op_Inequality( pUVar38,null);
																											if (bVar7) {
																												if (*ppUVar41 == null) goto code_r0x02a3b16c;
																												UnityEngine_Behaviour.set_enabled( *ppUVar41,false);
																											}
																											iVar8 = __this_06.size;
																											__this_02 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
																										UnityEngine_RenderTexture.ctor(__this_02,iVar8,iVar8,0x18);
																										if (__this_02 != null) {
																											UnityEngine_RenderTexture.set_antiAliasing(__this_02,1);
																											this._rt_5__10 = __this_02;
																											func_0x026009b8(&this._rt_5__10,__this_02);
																											if (this._cam_5__9 != null) {
																												UnityEngine_Camera.set_targetTexture(this._cam_5__9,this._rt_5__10);
																												iVar8 = __this_06.size;
																												pUVar39 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
																										UnityEngine_Texture2D.ctor(pUVar39,iVar8,iVar8,3,false);
																										this._tex_5__11 = pUVar39;
																										func_0x026009b8(&this._tex_5__11,pUVar39);
																										__this_03 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
																										if (__this_03 !=  0x0) {
																											iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_03,"MartenC5");
																										pUVar24 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_03,iVar8);
																										pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar11,"__LaserGun");
																										ppUVar47 = &this._holder_5__12;
																										*ppUVar47 = pUVar11;
																										func_0x026009b8(ppUVar47,pUVar11);
																										if (*ppUVar47 != null)
																										{
																											UnityEngine_GameObject.SetActive(*ppUVar47,false);
																											if (*ppUVar47 != null) {
																												pUVar23 = UnityEngine_GameObject.get_transform(*ppUVar47);
																										if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(UnityEngine_Object_TypeInfo);
																										}
																										pUVar24 =  UnityEngine_Object.Instantiate<object>(pUVar24, pUVar23, Method_UnityEngine_Object_Instantiate<GameObject>__);
																										ppUVar46 = &this._go_5__13;
																										*ppUVar46 = pUVar24;
																										func_0x026009b8(ppUVar46,pUVar24);
																										if ((*ppUVar46 != null) && (pSVar14 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar46,true, 

																										Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar14 != null)) {
																											uVar30 = (uint)pSVar14.Length;
																											if (0 < (int)uVar30) {
																												uVar35 = 0;
																												do {
																													if (uVar30 <= uVar35) goto code_r0x02a3b170;
																													pUVar13 =  pSVar14[(int)uVar35];
																													if ((pUVar13 == null) || (pSVar20 = System_Object.GetType( pUVar13), pSVar20 == null)) goto code_r0x02a3b16c;
																										lVar16 = (*(pSVar20.klass.vtable)._24_unknown. methodPtr)(pSVar20,(pSVar20.klass. vtable)._24_unknown. method);
																										if (lVar16 != 0) {
																											pSVar20 = System_Object.GetType(pUVar13);
																											if ((pSVar20 == null) || (pSVar17 =  (*(pSVar20.klass.vtable). _24_unknown.methodPtr) (pSVar20,(pSVar20.klass .vtable). _24_unknown. method), pSVar17 == null)) goto code_r0x02a3b16c;
																											bVar7 = System_String.StartsWith(pSVar17,"Wardraft.Network");
																											if (bVar7) {
																												if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																													func_0x02600b6c();
																												}
																												UnityEngine_Object.DestroyImmediate(pUVar13);
																											}
																										}
																										uVar30 = (uint)pSVar14.Length;
																										uVar35 = uVar35 + 1;
																										} while ((int)uVar35 < (int)uVar30);
																										}
																										if ((*ppUVar46 != null) && (pSVar14 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar46,true, 

																										Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pSVar14 != null)) {
																											uVar30 = (uint)pSVar14.Length;
																											if (0 < (int)uVar30) {
																												uVar35 = 0;
																												do {
																													if (uVar30 <= uVar35) goto code_r0x02a3b170;
																													__this_05 =  pSVar14[(int)uVar35];
																													if (__this_05 == null) goto code_r0x02a3b16c;
																													UnityEngine_Rigidbody.set_isKinematic(__this_05,true);
																													UnityEngine_Rigidbody.set_useGravity(__this_05,false);
																													uVar30 = (uint)pSVar14.Length;
																													uVar35 = uVar35 + 1;
																												} while ((int)uVar35 < (int)uVar30);
																											}
																											if ((*ppUVar46 != null) && (pSVar14 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar46,true, 

																										Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar14 != null)) {
																											uVar30 = (uint)pSVar14.Length;
																											if (0 < (int)uVar30) {
																												uVar35 = 0;
																												do {
																													if (uVar30 <= uVar35) goto code_r0x02a3b170;
																													if ( pSVar14[(int)uVar35] == null) goto code_r0x02a3b16c;
																													UnityEngine_Collider.set_enabled( pSVar14[(int)uVar35], false);
																													uVar30 = (uint)pSVar14.Length;
																													uVar35 = uVar35 + 1;
																												} while ((int)uVar35 < (int)uVar30);
																											}
																											if (*ppUVar47 != null) {
																												UnityEngine_GameObject.SetActive(*ppUVar47,true);
																												this.__2__current = 0x0;
																												func_0x026009b8(&this.__2__current,0);
																												this.__1__state = 1;
																												return true;
																											}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x02a3b16c;
		case 1:
			this.__1__state = -1;
			if (this._go_5__13 != null) {
				pWVar18 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__13,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
				ppWVar37 = &this._att_5__14;
				*ppWVar37 = pWVar18;
				func_0x026009b8(ppWVar37,pWVar18);
				pWVar18 = *ppWVar37;
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				aWStack_98[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
				l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_98,3,6);
				if (pWVar18 != null) {
					Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar18,l);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 2;
		code_r0x02a3a610:
					this.__1__state = iVar8;
					return true;
				}
			}
			goto code_r0x02a3b16c;
		case 2:
			this.__1__state = -1;
			if (this._att_5__14 == null) goto code_r0x02a3b16c;
			pWVar42 = this.__8__1;
			pUVar13 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(this._att_5__14,3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
			pWVar50 = 0x0;
			if (bVar7) {
				if ((this._att_5__14 == null) || (pUVar24 = Wardraft_Weapons_Attachments_GunAttachments.Instance(this._att_5__14,3), pUVar24 == null)) goto code_r0x02a3b16c;
				pWVar50 =  UnityEngine_GameObject.GetComponent<object>(pUVar24, Method_UnityEngine_GameObject_GetComponent<GunLaser>__);
			}
			if (pWVar42 == null) goto code_r0x02a3b16c;
			ppWVar43 = &pWVar42.laser;
			*ppWVar43 = pWVar50;
			func_0x026009b8(ppWVar43);
			if (this.__8__1 == null) goto code_r0x02a3b16c;
			pWVar50 = this.__8__1.laser;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar28 = 0x0;
			bVar7 = UnityEngine_Object.op_Equality(pWVar50,null);
			if (!bVar7) {
				if (this._go_5__13 == null) goto code_r0x02a3b16c;
				pWVar19 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__13, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				ppWVar45 = &this._gun_5__15;
				*ppWVar45 = pWVar19;
				func_0x026009b8(ppWVar45,pWVar19);
				if (*ppWVar45 == null) goto code_r0x02a3b16c;
				(*ppWVar45)._IsAuthority_k__BackingField = false;
				uVar54 = (this._C_5__2).x;
				uVar56 = (this._C_5__2).y;
				fVar83 = (this._C_5__2).z;
				(this._gunAt_5__16).x = (float)uVar54 + 0.12;
				(this._gunAt_5__16).y = (float)uVar56 + -0.14;
				(this._gunAt_5__16).z = fVar83 + 0.4;
				pSVar22 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Vector3>>_TypeInfo);
				FUN_03564720(pSVar22, Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>__ctor__);
				ppSVar49 = &this._dirs_5__17;
				*ppSVar49 = pSVar22;
				func_0x026009b8(ppSVar49,pSVar22);
				iVar8 = -0x4b;
				do {
					uVar30 = 0xfffffff1;
					do {
						pSVar22 = *ppSVar49;
						pSStack_160 = CONCAT44(pSStack_160._4_4_,uVar30 + 0xf);
						pIVar15 = func_0x02600b74(int_TypeInfo,&pSStack_160);
						pSStack_178 = CONCAT44(pSStack_178._4_4_,iVar8);
						arg1 = func_0x02600b74(int_TypeInfo,&pSStack_178);
						pSVar17 = System_String.Format("yaw {0,3} pitch {1,3}",pIVar15,arg1);
						UVar102.y = (float)(int)(uVar30 + 0xf) * 0.017453292;
						UVar102.x = (float)-iVar8 * 0.017453292;
						UVar102.z = 0.0;
						uVar75 = 0;
						uVar59 = 0;
						UVar103 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar102);
						UVar102 = UnityEngine_Quaternion.op_Multiply(UVar103,UnityEngine_Vector3.forwardVector);
						pSStack_148 = 0x0;
						uStack_140 = 0;
						uStack_138 = 0;
						FUN_03cb1698(UVar102.x,CONCAT44(uVar59,UVar102.y),CONCAT44(uVar75,UVar102.z),&pSStack_148, pSVar17,Method_System_ValueTuple<string,_Vector3>__ctor__);
						pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
						if (pSVar22 == null) goto code_r0x02a3b16c;
						uStack_d8 = uStack_140;
						pSStack_e0 = pSStack_148;
						uStack_d0 = uStack_138;
						pSVar32 = pSVar22._items;
						pSVar22._version = pSVar22._version + 1;
						if (pSVar32 == null) goto code_r0x02a3b16c;
						uVar35 = pSVar22._size;
						if (uVar35 < (uint)pSVar32.Length) {
							pSVar22._size = uVar35 + 1;
							*(undefined8 *)&pSVar32[(int)uVar35].Item2.z = uStack_138;
							pSVar32[(int)uVar35].Item2.x = (float)(undefined4)uStack_140;
							pSVar32[(int)uVar35].Item2.y = (float)uStack_140._4_4_;
							pSVar32[(int)uVar35].Item1 = pSStack_148;
							func_0x026009b8(pSVar32.m_Items + (int)uVar35,0);
						}
						else {
							uStack_b8 = (undefined4)uStack_140;
							fStack_b4 = (float)((ulong)uStack_140 >> 0x20);
							pSStack_c0 = pSStack_148;
							fStack_b0 = (float)uStack_138;
							uStack_ac = (undefined4)((ulong)uStack_138 >> 0x20);
							FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *)(*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
						}
						uVar30 = uVar30 + 0xf;
					} while (uVar30 < 0x159);
					bVar7 = iVar8 < 0x3d;
					iVar8 = iVar8 + 0xf;
				} while (bVar7);
				pSVar22 = *ppSVar49;
				pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
				pSStack_148 = 0x0;
				uStack_140 = 0;
				uStack_138 = 0;
				FUN_03cb1698((pUVar33.downVector).x,(pUVar33.downVector).y,(pUVar33.downVector).z, &pSStack_148,"STRAIGHT DOWN", Method_System_ValueTuple<string,_Vector3>__ctor__);
				pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
				if (pSVar22 == null) goto code_r0x02a3b16c;
				uStack_d8 = uStack_140;
				pSStack_e0 = pSStack_148;
				uStack_d0 = uStack_138;
				pSVar32 = pSVar22._items;
				pSVar22._version = pSVar22._version + 1;
				if (pSVar32 == null) goto code_r0x02a3b16c;
				uVar30 = pSVar22._size;
				if (uVar30 < (uint)pSVar32.Length) {
					pSVar22._size = uVar30 + 1;
					*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_138;
					pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_140;
					pSVar32[(int)uVar30].Item2.y = (float)uStack_140._4_4_;
					pSVar32[(int)uVar30].Item1 = pSStack_148;
					func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
				}
				else {
					uStack_b8 = (undefined4)uStack_140;
					fStack_b4 = (float)((ulong)uStack_140 >> 0x20);
					pSStack_c0 = pSStack_148;
					fStack_b0 = (float)uStack_138;
					uStack_ac = (undefined4)((ulong)uStack_138 >> 0x20);
					FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *)(*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
				}
				pSVar22 = *ppSVar49;
				pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
				pSStack_160 = 0x0;
				uStack_158 = 0;
				uStack_150 = 0;
				FUN_03cb1698((pUVar33.upVector).x,(pUVar33.upVector).y,(pUVar33.upVector).z,&pSStack_160, "STRAIGHT UP",Method_System_ValueTuple<string,_Vector3>__ctor__);
				pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
				if (pSVar22 == null) goto code_r0x02a3b16c;
				uStack_d8 = uStack_158;
				pSStack_e0 = pSStack_160;
				uStack_d0 = uStack_150;
				pSVar32 = pSVar22._items;
				pSVar22._version = pSVar22._version + 1;
				if (pSVar32 == null) goto code_r0x02a3b16c;
				uVar30 = pSVar22._size;
				if (uVar30 < (uint)pSVar32.Length) {
					pSVar22._size = uVar30 + 1;
					*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_150;
					pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_158;
					pSVar32[(int)uVar30].Item2.y = (float)uStack_158._4_4_;
					pSVar32[(int)uVar30].Item1 = pSStack_160;
					func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
				}
				else {
					uStack_b8 = (undefined4)uStack_158;
					fStack_b4 = (float)((ulong)uStack_158 >> 0x20);
					pSStack_c0 = pSStack_160;
					fStack_b0 = (float)uStack_150;
					uStack_ac = (undefined4)((ulong)uStack_150 >> 0x20);
					FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *)(*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
				}
				if (*ppSVar49 == null) goto code_r0x02a3b16c;
				this._i0_5__18 = (*ppSVar49)._size;
				lVar16 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
				if (lVar16 == 0) goto code_r0x02a3b16c;
				uVar30 = (uint)*(ulong *)(lVar16 + 0x18);
				if (uVar30 != 0) {
					fVar83 = (UnityEngine_Vector3.zeroVector).z;
					*(undefined8 *)(lVar16 + 0x20) = *(undefined8 *)&UnityEngine_Vector3.zeroVector;
					*(float *)(lVar16 + 0x28) = fVar83;
					if (uVar30 != 1) {
						*(undefined4 *)(lVar16 + 0x34) = 0;
						*(undefined8 *)(lVar16 + 0x2c) = 0x3b449ba6;
						if (2 < uVar30) {
							*(undefined4 *)(lVar16 + 0x40) = 0;
							*(undefined8 *)(lVar16 + 0x38) = 0x3b03126f00000000;
							if (uVar30 != 3) {
								*(undefined4 *)(lVar16 + 0x4c) = 0;
								*(undefined8 *)(lVar16 + 0x44) = 0x3ca3d70a3cf5c28f;
								if (0 < (int)uVar30) {
									uVar36 = 0;
									uVar34 = *(ulong *)(lVar16 + 0x18) & 0xffffffff;
									pfVar52 = (float *)(lVar16 + 0x28);
									do {
										if (uVar34 <= uVar36) goto code_r0x02a3b170;
										uStack_f0 = *(undefined8 *)(pfVar52 + -2);
										fStack_e8 = *pfVar52;
										pSVar22 = this._dirs_5__17;
										pSVar17 = func_0x029028d4(&uStack_f0,"F3",0,0);
										pSVar17 = System_String.Concat("AT THE EYE ",pSVar17);
										fVar83 = fStack_e8;
										uVar27 = uStack_f0;
										uVar81 = (this._C_5__2).x;
										uVar85 = (this._C_5__2).y;
										fVar87 = (this._C_5__2).z;
										uVar98 = (this._gunAt_5__16).x;
										uVar99 = (this._gunAt_5__16).y;
										fVar100 = (this._gunAt_5__16).z;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar55 = ((float)uVar81 + (float)uVar27) - (float)uVar98;
										fVar57 = ((float)uVar85 + (float)((ulong)uVar27 >> 0x20)) - (float)uVar99;
										fVar100 = (fVar87 + fVar83) - fVar100;
										fVar83 = SQRT(fVar100 * fVar100 + fVar55 * fVar55 + fVar57 * fVar57);
										if (fVar83 <= 1e-05) {
											pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar34._0_4_ = (pUVar33.zeroVector).x;
											uVar34._4_4_ = (pUVar33.zeroVector).y;
											fVar100 = (pUVar33.zeroVector).z;
										}
										else {
											uVar34 = CONCAT44(fVar57 / fVar83,fVar55 / fVar83);
											fVar100 = fVar100 / fVar83;
										}
										pSStack_148 = 0x0;
										uStack_140 = 0;
										uStack_138 = 0;
										FUN_03cb1698(uVar34,uVar34 >> 0x20,fVar100,&pSStack_148,pSVar17, Method_System_ValueTuple<string,_Vector3>__ctor__);
										pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
										if (pSVar22 == null) goto code_r0x02a3b16c;
										uStack_d8 = uStack_140;
										pSStack_e0 = pSStack_148;
										uStack_d0 = uStack_138;
										pSVar32 = pSVar22._items;
										pSVar22._version = pSVar22._version + 1;
										if (pSVar32 == null) goto code_r0x02a3b16c;
										uVar30 = pSVar22._size;
										if (uVar30 < (uint)pSVar32.Length) {
											pSVar22._size = uVar30 + 1;
											*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_138;
											pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_140;
											pSVar32[(int)uVar30].Item2.y = (float)uStack_140._4_4_;
											pSVar32[(int)uVar30].Item1 = pSStack_148;
											func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
										}
										else {
											uStack_b8 = (undefined4)uStack_140;
											fStack_b4 = (float)((ulong)uStack_140 >> 0x20);
											pSStack_c0 = pSStack_148;
											fStack_b0 = (float)uStack_138;
											uStack_ac = (undefined4)((ulong)uStack_138 >> 0x20);
											FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *)(*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
										}
										uVar34 = (ulong)*(uint *)(lVar16 + 0x18);
										uVar36 = uVar36 + 1;
										pfVar52 = pfVar52 + 3;
									} while ((long)uVar36 < (long)(int)*(uint *)(lVar16 + 0x18));
								}
								if (this._other_5__5 != null) {
									pSVar22 = this._dirs_5__17;
									pUVar23 = UnityEngine_GameObject.get_transform(this._other_5__5);
									if (pUVar23 != null) {
										UVar102 = UnityEngine_Transform.get_position(pUVar23);
										fVar83 = (this._gunAt_5__16).x;
										fVar100 = (this._gunAt_5__16).y;
										fVar87 = (this._gunAt_5__16).z;
										fVar83 = UVar102.x - fVar83;
										fVar100 = UVar102.y - fVar100;
										fVar87 = UVar102.z - fVar87;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar55 = SQRT(fVar87 * fVar87 + fVar83 * fVar83 + fVar100 * fVar100);
										if (fVar55 <= 1e-05) {
											pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar83 = (pUVar33.zeroVector).x;
											fVar100 = (pUVar33.zeroVector).y;
											fVar87 = (pUVar33.zeroVector).z;
										}
										else {
											fVar83 = fVar83 / fVar55;
											fVar100 = fVar100 / fVar55;
											fVar87 = fVar87 / fVar55;
										}
										pSStack_148 = 0x0;
										uStack_140 = 0;
										uStack_138 = 0;
										FUN_03cb1698(fVar83,fVar100,fVar87,&pSStack_148,"AT THE OTHER PLAYER", Method_System_ValueTuple<string,_Vector3>__ctor__);
										pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
										if (pSVar22 != null) {
											uStack_d8 = uStack_140;
											pSStack_e0 = pSStack_148;
											uStack_d0 = uStack_138;
											pSVar32 = pSVar22._items;
											pSVar22._version = pSVar22._version + 1;
											if (pSVar32 != null) {
												uVar30 = pSVar22._size;
												if (uVar30 < (uint)pSVar32.Length) {
													pSVar22._size = uVar30 + 1;
													*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_138;
													pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_140;
													pSVar32[(int)uVar30].Item2.y = (float)uStack_140._4_4_;
													pSVar32[(int)uVar30].Item1 = pSStack_148;
													func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
												}
												else {
													uStack_b8 = (undefined4)uStack_140;
													fStack_b4 = (float)((ulong)uStack_140 >> 0x20);
													pSStack_c0 = pSStack_148;
													fStack_b0 = (float)uStack_138;
													uStack_ac = (undefined4)((ulong)uStack_138 >> 0x20);
													FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *) (*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
												}
												if (this._other_5__5 != null) {
													pSVar22 = this._dirs_5__17;
													pUVar23 = UnityEngine_GameObject.get_transform(this._other_5__5);
													if (pUVar23 != null) {
														UVar102 = UnityEngine_Transform.get_position(pUVar23);
														uVar82 = (this._gunAt_5__16).x;
														uVar86 = (this._gunAt_5__16).y;
														pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
														fVar83 = (this._gunAt_5__16).z;
														uVar67 = (pUVar33.upVector).x;
														uVar76 = (pUVar33.upVector).y;
														fVar100 = (pUVar33.upVector).z;
														fVar87 = (UVar102.x + (float)uVar67 * 0.6) - (float)uVar82;
														fVar55 = (UVar102.y + (float)uVar76 * 0.6) - (float)uVar86;
														fVar83 = (UVar102.z + fVar100 * 0.6) - fVar83;
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														fVar100 = SQRT(fVar83 * fVar83 + fVar87 * fVar87 + fVar55 * fVar55);
														if (fVar100 <= 1e-05) {
															pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
															uVar36._0_4_ = (pUVar33.zeroVector).x;
															uVar36._4_4_ = (pUVar33.zeroVector).y;
															fVar83 = (pUVar33.zeroVector).z;
														}
														else {
															uVar36 = CONCAT44(fVar55 / fVar100,fVar87 / fVar100);
															fVar83 = fVar83 / fVar100;
														}
														pSStack_160 = 0x0;
														uStack_158 = 0;
														uStack_150 = 0;
														FUN_03cb1698(uVar36,uVar36 >> 0x20,fVar83,&pSStack_160, "AT THE OTHER PLAYER'S HEAD", Method_System_ValueTuple<string,_Vector3>__ctor__);
														pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
														if (pSVar22 != null)
														{
															uStack_d8 = uStack_158;
															pSStack_e0 = pSStack_160;
															uStack_d0 = uStack_150;
															pSVar32 = pSVar22._items;
															pSVar22._version = pSVar22._version + 1;
															if (pSVar32 != null) {
																uVar30 = pSVar22._size;
																if (uVar30 < (uint)pSVar32.Length) {
																	pSVar22._size = uVar30 + 1;
																	*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_150;
																	pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_158;
																	pSVar32[(int)uVar30].Item2.y = (float)uStack_158._4_4_;
																	pSVar32[(int)uVar30].Item1 = pSStack_160;
																	func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
																}
																else {
																	uStack_b8 = (undefined4)uStack_158;
																	fStack_b4 = (float)((ulong)uStack_158 >> 0x20);
																	pSStack_c0 = pSStack_160;
																	fStack_b0 = (float)uStack_150;
																	uStack_ac = (undefined4)((ulong)uStack_150 >> 0x20);
																	FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *) (*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
																}
																pSVar22 = *ppSVar49;
																uVar75 = 0;
																uVar59 = 0;
																UVar103 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) ZEXT812(0x3f060a923d0efa35));
																UVar102 = UnityEngine_Quaternion.op_Multiply(UVar103,UnityEngine_Vector3_TypeInfo. static_fields.forwardVector);
																pSStack_178 = 0x0;
																uStack_170 = 0;
																uStack_168 = 0;
																FUN_03cb1698(UVar102.x,CONCAT44(uVar59,UVar102.y), CONCAT44(uVar75,UVar102.z),&pSStack_178, "ALONG THE FLOOR (grazing 2 deg)", Method_System_ValueTuple<string,_Vector3>__ctor__);
																pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
																if (pSVar22 !=  0x0) {
																	uStack_d8 = uStack_170;
																	pSStack_e0 = pSStack_178;
																	uStack_d0 = uStack_168;
																	pSVar32 = pSVar22._items;
																	pSVar22._version = pSVar22._version + 1;
																	if (pSVar32 != null) {
																		uVar30 = pSVar22._size;
																		if (uVar30 < (uint)pSVar32.Length) {
																			pSVar22._size = uVar30 + 1;
																			*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_168;
																			pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_170;
																			pSVar32[(int)uVar30].Item2.y = (float)uStack_170._4_4_;
																			pSVar32[(int)uVar30].Item1 = pSStack_178;
																			func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
																		}
																		else {
																			uStack_b8 = (undefined4)uStack_170;
																			fStack_b4 = (float)((ulong)uStack_170 >> 0x20);
																			pSStack_c0 = pSStack_178;
																			fStack_b0 = (float)uStack_168;
																			uStack_ac = (undefined4)((ulong)uStack_168 >> 0x20);
																			FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *) (*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
																		}
																		pSVar22 = *ppSVar49;
																		uVar75 = 0;
																		uVar59 = 0;
																		UVar103 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) (ZEXT412(0x3fc25c20) << 0x20));
																		UVar102 = UnityEngine_Quaternion.op_Multiply(UVar103,UnityEngine_Vector3_TypeInfo. static_fields.forwardVector);
																		pSStack_190 = 0x0;
																		uStack_188 = 0;
																		uStack_180 = 0;
																		FUN_03cb1698(UVar102.x,CONCAT44(uVar59,UVar102.y), CONCAT44(uVar75,UVar102.z),&pSStack_190, "ALONG THE RIGHT WALL (grazing)", Method_System_ValueTuple<string,_Vector3>__ctor__);
																		pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
																		if (pSVar22 != null) {
																			uStack_d8 = uStack_188;
																			pSStack_e0 = pSStack_190;
																			uStack_d0 = uStack_180;
																			pSVar32 = pSVar22._items;
																			pSVar22._version = pSVar22._version + 1;
																			if (pSVar32 != null)
																			{
																				uVar30 = pSVar22._size;
																				if (uVar30 < (uint)pSVar32.Length) {
																					pSVar22._size = uVar30 + 1;
																					*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_180;
																					pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_188;
																					pSVar32[(int)uVar30].Item2.y = (float)uStack_188._4_4_;
																					pSVar32[(int)uVar30].Item1 = pSStack_190;
																					func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
																				}
																				else {
																					uStack_b8 = (undefined4)uStack_188;
																					fStack_b4 = (float)((ulong)uStack_188 >> 0x20);
																					pSStack_c0 = pSStack_190;
																					fStack_b0 = (float)uStack_180;
																					uStack_ac = (undefined4)((ulong)uStack_180 >> 0x20);
																					FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *) (*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
																				}
																				pSVar22 = this._dirs_5__17;
																				fVar83 = (this._gunAt_5__16).x;
																				fVar100 = (this._gunAt_5__16).y;
																				fVar87 = (this._gunAt_5__16).z;
																				fVar55 = (this._C_5__2).x;
																				fVar57 = (this._C_5__2).y;
																				fVar101 = (this._C_5__2).z;
																				fVar83 = fVar83 - fVar55;
																				fVar100 = fVar100 - fVar57;
																				fVar87 = fVar87 - fVar101;
																				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				fVar55 = SQRT(fVar87 * fVar87 + fVar83 * fVar83 + fVar100 * fVar100);
																				if (fVar55 <= 1e-05) {
																					pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
																					fVar83 = (pUVar33.zeroVector).x;
																					fVar100 = (pUVar33.zeroVector).y;
																					fVar87 = (pUVar33.zeroVector).z;
																				}
																				else {
																					fVar83 = fVar83 / fVar55;
																					fVar100 = fVar100 / fVar55;
																					fVar87 = fVar87 / fVar55;
																				}
																				pSStack_1a8 = 0x0;
																				uStack_1a0 = 0;
																				uStack_198 = 0;
																				FUN_03cb1698(fVar83,fVar100,fVar87,&pSStack_1a8, "AWAY ALONG THE VIEW LINE", Method_System_ValueTuple<string,_Vector3>__ctor__);
																				pMVar28 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_Add__;
																				if (pSVar22 != null) {
																					uStack_d8 = uStack_1a0;
																					pSStack_e0 = pSStack_1a8;
																					uStack_d0 = uStack_198;
																					pSVar32 = pSVar22._items;
																					pSVar22._version = pSVar22._version + 1;
																					if (pSVar32 != null) {
																						uVar30 = pSVar22._size;
																						if (uVar30 < (uint)pSVar32.Length) {
																							pSVar22._size = uVar30 + 1;
																							*(undefined8 *)&pSVar32[(int)uVar30].Item2.z = uStack_198;
																							pSVar32[(int)uVar30].Item2.x = (float)(undefined4)uStack_1a0;
																							pSVar32[(int)uVar30].Item2.y = (float)uStack_1a0._4_4_;
																							pSVar32[(int)uVar30].Item1 = pSStack_1a8;
																							func_0x026009b8(pSVar32.m_Items + (int)uVar30,0);
																						}
																						else {
																							uStack_b8 = (undefined4)uStack_1a0;
																							fStack_b4 = (float)((ulong)uStack_1a0 >> 0x20);
																							pSStack_c0 = pSStack_1a8;
																							fStack_b0 = (float)uStack_198;
																							uStack_ac = (undefined4)((ulong)uStack_198 >> 0x20);
																							FUN_03565040(pSVar22,&pSStack_c0, *(undefined8 *) (*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
																						}
																						if (this._go_5__13 != null)
																						{
																							pSVar14 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__13,true, 

																										Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
																							pWVar42 = this.__8__1;
																							__this_04 =  func_0x02600c80(System_Predicate<Renderer>_TypeInfo);
																							System_Predicate<object>.ctor(__this_04,pWVar42, (longlong)

																										Method_Wardraft_Dev_LaserSweepSelfTest_<>c__DisplayClass24_0_<Test>b__1__,null);
																							pUVar21 =  FUN_03332a34(pSVar14,__this_04,

																										Method_System_Array_FindAll<Renderer>__);
																							if (__this_06 != null) {
																								__this_06.gunRenderers = pUVar21;
																								func_0x026009b8();
																								iVar8 = 0;
																								this._pass_5__19 = 0;
																								while (iVar8 < 2) {
																									__this_06.holderView = iVar8 == 0;
																									pSStack_c0 =  ((ulong)pSStack_c0._2_6_ << 0x10);
																									System_Nullable<bool>.ctor(&pSStack_c0, iVar8 == 0,  Method_System_Nullable<bool>__ctor__);
																									if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo ._2).cctor_finished == 0) {
																										func_0x02600b6c();
																									}
																									Wardraft_Weapons_Attachments_GunLaser_TypeInfo. static_fields.TestLocalHeld = pSStack_c0._0_2_;
																									if (__this_06.r == null) goto code_r0x02a3b16c;
																									ppSVar1 = &" -- ANOTHER player's view of the same gun (a remote copy)";
																									if (__this_06.holderView != false) {
																										ppSVar1 = &" -- the HOLDER's view (their own gun in front of them)";
																									}
																									System_Text_StringBuilder.AppendLine(__this_06.r,*ppSVar1);
																									iVar2 = __this_06.dotInView;
																									iVar5 = __this_06.poses;
																									iVar6 = __this_06.beamOk;
																									iVar8 = 0;
																									this._d0_5__22 = __this_06.dotOk;
																									this._v0_5__23 = iVar2;
																									this._p0_5__20 = iVar5;
																									this._b0_5__21 = iVar6;
																									this._h0_5__24 = __this_06.gunHid;
																									this._i_5__25 = 0;
		code_r0x02a3a69c:
																									pSVar22 = this._dirs_5__17;
																									if (pSVar22 == null) goto code_r0x02a3b16c;
																									if (iVar8 < pSVar22._size) {
																										FUN_03564c84(&pSStack_c0,pSVar22,iVar8,

																										Method_System_Collections_Generic_List<ValueTuple<string,_Vector3>>_get_Item__);
																										fVar83 = fStack_b4;
																										pSVar17 = pSStack_c0;
																										if (this._go_5__13 == null) goto code_r0x02a3b16c;
																										toDirection.y = fStack_b4;
																										toDirection.x = (float)uStack_b8;
																										toDirection.z = fStack_b0;
																										forward.y = fStack_b4;
																										forward.x = (float)uStack_b8;
																										forward.z = fStack_b0;
																										iVar8 = this._i_5__25;
																										iVar2 = this._i0_5__18;
																										pUVar23 = UnityEngine_GameObject.get_transform(this._go_5__13);
																										UVar102 = this._gunAt_5__16;
																										if (ABS(fVar83) <= 0.98) {
																											pUVar33 = UnityEngine_Vector3_TypeInfo. static_fields;
																											pUVar29 = &pUVar33.upVector;
																											pUVar3 = &pUVar33.upVector;
																											pUVar4 = &pUVar33.upVector;
																										}
																										else {
																											pUVar33 = UnityEngine_Vector3_TypeInfo. static_fields;
																											pUVar29 = &pUVar33.forwardVector;
																											pUVar3 = &pUVar33.forwardVector;
																											pUVar4 = &pUVar33.forwardVector;
																										}
																										upwards.z = pUVar4.z;
																										upwards.y = pUVar3.y;
																										upwards.x = pUVar29.x;
																										UVar103 = UnityEngine_Quaternion.LookRotation(forward,upwards);
																										if (pUVar23 == null) goto code_r0x02a3b16c;
																										UnityEngine_Transform.SetPositionAndRotation(pUVar23,UVar102,UVar103);
																										if (this._gun_5__15 == null) goto code_r0x02a3b16c;
																										pUVar29 = &UStack_110;
																										Wardraft_Weapons_Gun.GetAimRay(this._gun_5__15,&UStack_100,pUVar29);
																										if (this._go_5__13 == null) goto code_r0x02a3b16c;
																										pUVar23 = UnityEngine_GameObject.get_transform(this._go_5__13);
																										fromDirection_00.z = UStack_110.z;
																										fromDirection_00.x = UStack_110.x;
																										fromDirection_00.y = UStack_110.y;
																										UVar103 = UnityEngine_Quaternion.FromToRotation(fromDirection_00,toDirection);
																										fVar55 = UVar103.w;
																										fVar87 = UVar103.z;
																										fVar100 = UVar103.y;
																										fVar83 = UVar103.x;
																										if ((this._go_5__13 == null) || (pUVar25 = UnityEngine_GameObject.get_transform(this._go_5__13), pUVar25 == null)) goto code_r0x02a3b16c;
																										UVar103 = UnityEngine_Transform.get_rotation(pUVar25);
																										fVar77 = UVar103.w;
																										fVar68 = UVar103.z;
																										fVar101 = UVar103.y;
																										fVar57 = UVar103.x;
																										if (pUVar23 == null) goto code_r0x02a3b16c;
																										UVar103.w = ((fVar55 * fVar77 - fVar83 * fVar57) - fVar100 * fVar101) - fVar87 * fVar68;
																										UVar103.z = (fVar83 * fVar101 + fVar55 * fVar68 + fVar87 * fVar77) - fVar100 * fVar57;
																										UVar103.y = (fVar87 * fVar57 + fVar55 * fVar101 + fVar100 * fVar77) - fVar83 * fVar68;
																										UVar103.x = (fVar100 * fVar68 + fVar55 * fVar57 + fVar83 * fVar77) - fVar87 * fVar101;
																										UnityEngine_Transform.set_rotation(pUVar23,UVar103);
																										if ((this._go_5__13 == null) || (pUVar23 = UnityEngine_GameObject.get_transform(this._go_5__13), pUVar23 == null)) goto code_r0x02a3b16c;
																										UVar102 = UnityEngine_Transform.get_position(pUVar23);
																										value_04.x = UVar102.x + ((this._gunAt_5__16).x - UStack_100.x);
																										value_04.y = UVar102.y + ((this._gunAt_5__16).y - UStack_100.y);
																										value_04.z = UVar102.z + ((this._gunAt_5__16).z - UStack_100.z);
																										UnityEngine_Transform.set_position(pUVar23,value_04);
																										if ((UnityEngine_Physics_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										UnityEngine_Physics.SyncTransforms();
																										if (this._camGo_5__8 == null) goto code_r0x02a3b16c;
																										pUVar23 = UnityEngine_GameObject.get_transform(this._camGo_5__8);
																										if (this.__8__1 == null) goto code_r0x02a3b16c;
																										UVar102 = this._C_5__2;
																										pWVar50 = this.__8__1.laser;
																										if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2) .cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Dev_LaserSweepSelfTest.Aim(pUVar23,UVar102,pWVar50, pUVar29);
																										if ((this.__8__1 == null) || (__this_06 ==  0x0)) goto code_r0x02a3b16c;
																										pSVar26 = Wardraft_Dev_LaserSweepSelfTest.Pose(__this_06,pSVar17, this._cam_5__9, this._rt_5__10, this._tex_5__11, this.__8__1.laser, iVar2 <= iVar8,in_x7);
																										this.__2__current = pSVar26;
																										func_0x026009b8(&this.__2__current,pSVar26);
																										iVar8 = 3;
																										goto code_r0x02a3a610;
																									}
																									if (__this_06 == null) goto code_r0x02a3b16c;
																									pSVar44 = __this_06.r;
																									pSVar14 =  func_0x02600adc(object___TypeInfo,6);
																									pSVar17 = "  {0}: {1} poses, beam visible in {2}; dot in front of the eye in {3}, visible in {4} ({5} hidden only by an object in between, listed above)";
																									ppSVar1 = &"other player";
																									if (__this_06.holderView != false) {
																										ppSVar1 = &"holder";
																									}
																									if (pSVar14 == null) goto code_r0x02a3b16c;
																									pSVar53 = *ppSVar1;
																									if ((pSVar53 != null) && (lVar16 = func_0x02600b70(pSVar53,(((pSVar14.obj).klass)._1) .element_class), lVar16 == 0)) goto code_r0x02a3b174;
																									if ((int)pSVar14.Length == 0) goto code_r0x02a3b170;
																									pSVar14[0] = pSVar53;
																									func_0x026009b8(pSVar14.m_Items,pSVar53);
																									pSStack_c0 =  CONCAT44(pSStack_c0._4_4_, __this_06.poses - this._p0_5__20);
																									pIVar15 =  func_0x02600b74(int_TypeInfo,&pSStack_c0);
																									if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1) .element_class), lVar16 == 0)) goto code_r0x02a3b174;
																									if ((uint)pSVar14.Length < 2) goto code_r0x02a3b170;
																									pSVar14[1] = pIVar15;
																									func_0x026009b8(pSVar14.m_Items + 1,pIVar15);
																									pSStack_e0 =  CONCAT44(pSStack_e0._4_4_, __this_06.beamOk - this._b0_5__21);
																									pIVar15 =  func_0x02600b74(int_TypeInfo,&pSStack_e0);
																									if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1) .element_class), lVar16 == 0)) goto code_r0x02a3b174;
																									if ((uint)pSVar14.Length < 3) goto code_r0x02a3b170;
																									pSVar14[2] = pIVar15;
																									func_0x026009b8(pSVar14.m_Items + 2,pIVar15);
																									pSStack_148 =  CONCAT44(pSStack_148._4_4_, __this_06.dotInView - this._v0_5__23);
																									pIVar15 =  func_0x02600b74(int_TypeInfo,&pSStack_148);
																									if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1) .element_class), lVar16 == 0)) goto code_r0x02a3b174;
																									if ((uint)pSVar14.Length < 4) goto code_r0x02a3b170;
																									pSVar14[3] = pIVar15;
																									func_0x026009b8(pSVar14.m_Items + 3,pIVar15);
																									pSStack_160 =  CONCAT44(pSStack_160._4_4_, __this_06.dotOk - this._d0_5__22);
																									pIVar15 =  func_0x02600b74(int_TypeInfo,&pSStack_160);
																									if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1) .element_class), lVar16 == 0)) goto code_r0x02a3b174;
																									if ((uint)pSVar14.Length < 5) goto code_r0x02a3b170;
																									pSVar14[4] = pIVar15;
																									func_0x026009b8(pSVar14.m_Items + 4,pIVar15);
																									pSStack_178 =  CONCAT44(pSStack_178._4_4_, __this_06.gunHid - this._h0_5__24);
																									pIVar15 =  func_0x02600b74(int_TypeInfo,&pSStack_178);
																									if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1) .element_class), lVar16 == 0)) goto code_r0x02a3b174;
																									if ((uint)pSVar14.Length < 6) goto code_r0x02a3b170;
																									pSVar14[5] = pIVar15;
																									func_0x026009b8(pSVar14.m_Items + 5,pIVar15);
																									pSVar17 = System_String.Format(pSVar17,pSVar14);
																									if (pSVar44 == null) goto code_r0x02a3b16c;
																									System_Text_StringBuilder.AppendLine(pSVar44,pSVar17);
																									iVar8 = this._pass_5__19 + 1;
																									this._pass_5__19 = iVar8;
																								}
																								pSStack_c0 =  ((ulong)pSStack_c0._2_6_ << 0x10);
																								System_Nullable<bool>.ctor(&pSStack_c0,true, Method_System_Nullable<bool>__ctor__);
																								if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo. _2).cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								Wardraft_Weapons_Attachments_GunLaser_TypeInfo. static_fields.TestLocalHeld = pSStack_c0._0_2_;
																								__this_06.holderView = true;
																								if (this._front_5__4 != null) {
																									pUVar23 = UnityEngine_GameObject.get_transform(this._front_5__4);
																									uVar78 = (this._C_5__2).x;
																									uVar79 = (this._C_5__2).y;
																									fVar83 = (this._C_5__2).z;
																									if (pUVar23 != null) {
																										pUVar33 = UnityEngine_Vector3_TypeInfo. static_fields;
																										uVar58 = (pUVar33.forwardVector).x;
																										uVar60 = (pUVar33.forwardVector).y;
																										value_01.z = fVar83 + (pUVar33.forwardVector).z * 120.0;
																										value_01.x = (float)uVar78 + (float)uVar58 * 120.0;
																										value_01.y = (float)uVar79 + (float)uVar60 * 120.0;
																										UnityEngine_Transform.set_position(pUVar23,value_01);
																										if ((this._front_5__4 != null) && (pUVar23 = UnityEngine_GameObject.get_transform(this._front_5__4), pUVar23 != null)) {
																											value_02.z = 0.1;
																											value_02.x = 60.0;
																											value_02.y = 60.0;
																											UnityEngine_Transform.set_localScale(pUVar23,value_02);
																											lVar16 = func_0x02600adc(string___TypeInfo,4);
																											if (lVar16 != 0) {
																												if (*(int *)(lVar16 + 0x18) != 0) {
																													*(undefined8 *)(lVar16 + 0x20) = "L";
																													func_0x026009b8((undefined8 *) (lVar16 + 0x20));
																													if (1 < *(uint *)(lVar16 + 0x18)) {
																														*(undefined8 *)(lVar16 + 0x28) = "R";
																														func_0x026009b8((undefined8 *) (lVar16 + 0x28));
																														if (2 < *(uint *)(lVar16 + 0x18)) {
																															*(undefined8 *)(lVar16 + 0x30) = "Floor";
																															func_0x026009b8((undefined8 *) (lVar16 + 0x30));
																															if (3 < *(uint *)(lVar16 + 0x18)) {
																																*(undefined8 *)(lVar16 + 0x38) = "Ceil";
																																func_0x026009b8((undefined8 *) (lVar16 + 0x38));
																																if (0 < (int)*(ulong *)(lVar16 + 0x18)) {
																																	uVar36 = 0;
																																	uVar34 = *(ulong *)(lVar16 + 0x18) & 0xffffffff;
																																	do {
																																		if (uVar34 <= uVar36) goto code_r0x02a3b170;
																																		if ((this.__8__1 == null) || (pUVar24 = this.__8__1.site, pUVar24 == null)) goto code_r0x02a3b16c;
																										pSVar17 = *(System_String_o **) (lVar16 + 0x20 + uVar36 * 8);
																										pUVar23 = UnityEngine_GameObject.get_transform(pUVar24);
																										if ((pUVar23 == null) || ((pUVar23 = UnityEngine_Transform.Find(pUVar23,pSVar17), pUVar23 == 0x0 || (pUVar24 = UnityEngine_Component.get_gameObject(pUVar23), pUVar24 == null)))) goto code_r0x02a3b16c;
																										UnityEngine_GameObject.SetActive(pUVar24,false);
																										uVar34 = (ulong)*(uint *)(lVar16 + 0x18);
																										uVar36 = uVar36 + 1;
																										} while ((long)uVar36 < (long)(int)*(uint *)(lVar16 + 0x18));
																										}
																										if ((UnityEngine_Physics_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										UnityEngine_Physics.SyncTransforms();
																										if (this._go_5__13 != null) {
																											pUVar23 = UnityEngine_GameObject.get_transform(this._go_5__13);
																											UVar102 = this._gunAt_5__16;
																											if (cRam0000000005e09066 == '\0') {
																												func_0x02600a0c(& UnityEngine_Quaternion_TypeInfo);
																										cRam0000000005e09066 = '\x01';
																										}
																										if (pUVar23 != null) {
																											UnityEngine_Transform.SetPositionAndRotation(pUVar23,UVar102, UnityEngine_Quaternion_TypeInfo. static_fields.identityQuaternion);
																											if (this._gun_5__15 != null) {
																												pUVar29 = &UStack_130;
																												Wardraft_Weapons_Gun.GetAimRay(this._gun_5__15,&UStack_120, pUVar29);
																												if (this._go_5__13 != null) {
																													pUVar23 = UnityEngine_GameObject.get_transform(this._go_5__13);
																										fromDirection.z = UStack_130.z;
																										fromDirection.x = UStack_130.x;
																										fromDirection.y = UStack_130.y;
																										UVar103 = UnityEngine_Quaternion.FromToRotation(fromDirection, UnityEngine_Vector3_TypeInfo .static_fields. forwardVector);
																										fVar55 = UVar103.w;
																										fVar87 = UVar103.z;
																										fVar100 = UVar103.y;
																										fVar83 = UVar103.x;
																										if ((this._go_5__13 != null) && (pUVar25 = UnityEngine_GameObject.get_transform(this._go_5__13), pUVar25 != null)) {
																											UVar103 = UnityEngine_Transform.get_rotation(pUVar25);
																											fVar77 = UVar103.w;
																											fVar68 = UVar103.z;
																											fVar101 = UVar103.y;
																											fVar57 = UVar103.x;
																											if (pUVar23 != null) {
																												value_07.w = ((fVar55 * fVar77 - fVar83 * fVar57) - fVar100 * fVar101) - fVar87 * fVar68;
																												value_07.z = (fVar83 * fVar101 + fVar55 * fVar68 + fVar87 * fVar77) - fVar100 * fVar57;
																												value_07.y = (fVar87 * fVar57 + fVar55 * fVar101 + fVar100 * fVar77) - fVar83 * fVar68;
																												value_07.x = (fVar100 * fVar68 + fVar55 * fVar57 + fVar83 * fVar77) - fVar87 * fVar101;
																												UnityEngine_Transform.set_rotation(pUVar23,value_07);
																												if ((this._go_5__13 != null) && (pUVar23 = UnityEngine_GameObject.get_transform(this._go_5__13), pUVar23 != null)) {
																											UVar102 = UnityEngine_Transform.get_position(pUVar23);
																											value_03.x = UVar102.x + ((this._gunAt_5__16).x - UStack_120.x);
																											value_03.y = UVar102.y + ((this._gunAt_5__16).y - UStack_120.y);
																											value_03.z = UVar102.z + ((this._gunAt_5__16).z - UStack_120.z);
																											UnityEngine_Transform.set_position(pUVar23,value_03);
																											UnityEngine_Physics.SyncTransforms();
																											if (this._camGo_5__8 != null) {
																												pUVar23 = UnityEngine_GameObject.get_transform(this._camGo_5__8);
																										if (this.__8__1 != null) {
																											UVar102 = this._C_5__2;
																											pWVar50 = this.__8__1.laser;
																											if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo. _2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											Wardraft_Dev_LaserSweepSelfTest.Aim(pUVar23,UVar102,pWVar50, pUVar29);
																											if (this.__8__1 != null) {
																											pSVar26 = Wardraft_Dev_LaserSweepSelfTest.Pose(__this_06, "WALL 120 m AWAY (past the far plane)", this._cam_5__9, this._rt_5__10, this._tex_5__11, this.__8__1.laser,true, in_x7);
																											this.__2__current = pSVar26;
																											func_0x026009b8(&this.__2__current,pSVar26);
																											this.__1__state = 4;
																											return true;
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										goto code_r0x02a3b16c;
																										}
																										}
																										}
																										}
																										goto code_r0x02a3b170;
																										}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
								goto code_r0x02a3b16c;
							}
						}
					}
				}
				goto code_r0x02a3b170;
			}
			if (__this_06 == null) goto code_r0x02a3b16c;
			Wardraft_Dev_LaserSweepSelfTest.Fail(__this_06,"no laser on the test gun",pMVar28);
			break;
		case 3:
			this.__1__state = -1;
			iVar8 = this._i_5__25 + 1;
			this._i_5__25 = iVar8;
			goto code_r0x02a3a69c;
		case 4:
			this.__1__state = -1;
			if (__this_06 == null) goto code_r0x02a3b16c;
		}
		pSVar44 = __this_06.r;
		pSVar14 = func_0x02600adc(object___TypeInfo,6);
		pSStack_c0 = CONCAT44(pSStack_c0._4_4_,__this_06.poses);
		pIVar15 = func_0x02600b74(int_TypeInfo,&pSStack_c0);
		if (pSVar14 == null) goto code_r0x02a3b16c;
		if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) {
		code_r0x02a3b174:
			uVar27 = func_0x02600cac();
			FUN_02600b5c(uVar27,0);
		}
		if ((int)pSVar14.Length != 0) {
			pSVar14[0] = pIVar15;
			func_0x026009b8(pSVar14.m_Items,pIVar15);
			pSStack_e0 = CONCAT44(pSStack_e0._4_4_,__this_06.beamOk);
			pIVar15 = func_0x02600b74(int_TypeInfo,&pSStack_e0);
			if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a3b174;
			if (1 < (uint)pSVar14.Length) {
				pSVar14[1] = pIVar15;
				func_0x026009b8(pSVar14.m_Items + 1,pIVar15);
				pSStack_148 = CONCAT44(pSStack_148._4_4_,__this_06.poses);
				pIVar15 = func_0x02600b74(int_TypeInfo,&pSStack_148);
				if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a3b174;
				if (2 < (uint)pSVar14.Length) {
					pSVar14[2] = pIVar15;
					func_0x026009b8(pSVar14.m_Items + 2,pIVar15);
					pSStack_160 = CONCAT44(pSStack_160._4_4_,__this_06.dotInView);
					pIVar15 = func_0x02600b74(int_TypeInfo,&pSStack_160);
					if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a3b174;
					if (3 < (uint)pSVar14.Length) {
						pSVar14[3] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 3,pIVar15);
						pSStack_178 = CONCAT44(pSStack_178._4_4_,__this_06.dotOk);
						pIVar15 = func_0x02600b74(int_TypeInfo,&pSStack_178);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a3b174;
						if (4 < (uint)pSVar14.Length) {
							pSVar14[4] = pIVar15;
							func_0x026009b8(pSVar14.m_Items + 4,pIVar15);
							pSStack_190 = CONCAT44(pSStack_190._4_4_,__this_06.dotInView);
							pIVar15 = func_0x02600b74(int_TypeInfo,&pSStack_190);
							if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a3b174;
							if (5 < (uint)pSVar14.Length) {
								pSVar14[5] = pIVar15;
								func_0x026009b8(pSVar14.m_Items + 5,pIVar15);
								pSVar17 = System_String.Format("  ALL: poses {0}: beam visible in {1}/{2}; dot in front of the eye in {3}, visible in {4}/{5}",pSVar14);
								if (pSVar44 != null) {
									System_Text_StringBuilder.AppendLine(pSVar44,pSVar17);
									if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar31 = Wardraft_Weapons_Attachments_GunLaser_TypeInfo.static_fields;
									(pWVar31.TestLocalHeld).hasValue = false;
									(pWVar31.TestLocalHeld).value = false;
									iVar8 = __this_06.fails;
									if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_LaserSweepSelfTest._Failures_k__BackingField = iVar8;
									pSVar44 = __this_06.r;
									pSVar17 = "ALL PASSED";
									if (__this_06.fails != 0) {
										pSVar17 = System_Int32.ToString((int)&__this_06.fails);
										pSVar17 = System_String.Concat(pSVar17," FAILED");
									}
									if (pSVar44 != null) {
										System_Text_StringBuilder.AppendLine(pSVar44,pSVar17);
										pSVar44 = __this_06.r;
										if (pSVar44 != null) {
											pSVar17 =  (*(pSVar44.klass.vtable)._3_ToString.methodPtr) (pSVar44,(pSVar44.klass.vtable)._3_ToString.method);
											if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_LaserSweepSelfTest_TypeInfo);
											}
											if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_LaserSweepSelfTest. _LastReport_k__BackingField = pSVar17;
											func_0x026009b8(Wardraft_Dev_LaserSweepSelfTest_TypeInfo.static_fields,pSVar17);
											System_IO_Directory.CreateDirectory("Logs");
											if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											System_IO_File.WriteAllText("Logs/laser_sweep.txt", Wardraft_Dev_LaserSweepSelfTest. _LastReport_k__BackingField);
											if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar17 = Wardraft_Dev_LaserSweepSelfTest. _LastReport_k__BackingField;
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar17);
											pUVar38 = this._real_5__6;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar7 = UnityEngine_Object.op_Inequality(pUVar38,null);
											if (bVar7) {
												if (this._real_5__6 == null) goto code_r0x02a3b16c;
												UnityEngine_Behaviour.set_enabled(this._real_5__6,this._realOn_5__7);
											}
											if (this._cam_5__9 != null) {
												UnityEngine_Camera.set_targetTexture(this._cam_5__9,null);
												if (this._rt_5__10 != null) {
													UnityEngine_RenderTexture.Release(this._rt_5__10);
													pUVar39 = this._tex_5__11;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Object.Destroy(pUVar39);
													UnityEngine_Object.Destroy(this._camGo_5__8);
													UnityEngine_Object.Destroy(this._holder_5__12);
													if (this.__8__1 != null) {
														UnityEngine_Object.Destroy(this.__8__1.site);
														if (this.__8__1 != null) {
															UnityEngine_Object.Destroy(this.__8__1.mat);
															UnityEngine_Object.Destroy(this._bodyMat_5__3);
															if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0)
															{
																func_0x02600b6c();
															}
															if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0)
															{
																func_0x02600b6c();
															}
															Wardraft_Dev_LaserSweepSelfTest. _Running_k__BackingField = false;
															return false;
														}
													}
												}
											}
										}
									}
								}
		code_r0x02a3b16c:
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		code_r0x02a3b170:
		ThrowIndexOutOfRangeException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LaserSweepSelfTest_<Test>d__24_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class LaserSweepSelfTest : MonoBehaviour // TypeDefIndex: 1207
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public int size; // 0x20
	private StringBuilder r; // 0x28
	private int fails; // 0x30
	private int poses; // 0x34
	private int beamOk; // 0x38
	private int dotOk; // 0x3C
	private int dotInView; // 0x40
	private int gunHid; // 0x44
	private Renderer[] gunRenderers; // 0x48
	private Renderer bodyRenderer; // 0x50
	private bool holderView; // 0x58

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LaserSweepSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LaserSweepSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LaserSweepSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LaserSweepSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_LaserSweepSelfTest_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LaserSweepSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LaserSweepSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LaserSweepSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LaserSweepSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LaserSweepSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LaserSweepSelfTest._Failures_k__BackingField = value;
		return;
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_LaserSweepSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_LaserSweepSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_LaserSweepSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(LaserSweepSelfTest.<Test>d__24))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LaserSweepSelfTest_<Test>d__24_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Fail(string s)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.fails = this.fails + 1;
		__this_00 = this.r;
		pSVar5 = System_String.Concat("  FAIL  ",s);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	private static void Aim(Transform cam, Vector3 eye, GunLaser laser)
	{
		bool bVar1;
		int mask;
		UnityEngine_Collider_o *pUVar2;
		UnityEngine_Renderer_o *this;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		System_Func_Collider__bool__o *pSVar6;
		byte bVar7;
		Wardraft_Weapons_Gun_o *x;
		Wardraft_Weapons_GunData_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Interaction_Grabbable_o *x_00;
		UnityEngine_Object_o *pUVar10;
		System_Func_Collider__bool__o **ppSVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		double dVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Quaternion_o UVar25;
		UnityEngine_RaycastHit_o UStack_b0;
		float fStack_84;
		float fStack_38;

		if (laser == null) {
		LAB_02a36048:
			ThrowNullReferenceException();
		}
		Wardraft_Weapons_Attachments_GunLaser.UpdateNow(laser);
		if (laser.emitter == null) goto LAB_02a36048;
		UVar24 = UnityEngine_Transform.get_position(laser.emitter);
		fStack_38 = UVar24.x - eye.x;
		fVar18 = UVar24.y - eye.y;
		fVar17 = UVar24.z - eye.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar13 = SQRT(fVar17 * fVar17 + fStack_38 * fStack_38 + fVar18 * fVar18);
		if (fVar13 <= 1e-05) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_38 = (pUVar5.zeroVector).x;
			fStack_84 = (pUVar5.zeroVector).y;
			fVar17 = (pUVar5.zeroVector).z;
		}
		else {
			fStack_38 = fStack_38 / fVar13;
			fStack_84 = fVar18 / fVar13;
			fVar17 = fVar17 / fVar13;
		}
		fVar18 = (laser._DotSprite_k__BackingField).x;
		fVar20 = (laser._DotSprite_k__BackingField).y;
		fVar13 = (laser._DotSprite_k__BackingField).z;
		fVar18 = fVar18 - eye.x;
		fVar20 = fVar20 - eye.y;
		fVar13 = fVar13 - eye.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar14 = SQRT(fVar13 * fVar13 + fVar18 * fVar18 + fVar20 * fVar20);
		if (fVar14 <= 1e-05) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar18 = (pUVar5.zeroVector).x;
			fVar20 = (pUVar5.zeroVector).y;
			fVar13 = (pUVar5.zeroVector).z;
		}
		else {
			fVar18 = fVar18 / fVar14;
			fVar20 = fVar20 / fVar14;
			fVar13 = fVar13 / fVar14;
		}
		if (cam == null) goto LAB_02a36048;
		UnityEngine_Transform.set_position(cam,eye);
		fVar14 = fStack_84;
		fVar16 = fStack_84 * fStack_84;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar16 = SQRT((fVar17 * fVar17 + fStack_38 * fStack_38 + fVar16) * (fVar13 * fVar13 + fVar18 * fVar18 + fVar20 * fVar20));
		if (fVar16 < 1e-15) {
		LAB_02a35f2c:
			fStack_38 = fStack_38 + fVar18;
			fVar14 = fVar14 + fVar20;
			fVar17 = fVar17 + fVar13;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar18 = SQRT(fVar17 * fVar17 + fStack_38 * fStack_38 + fVar14 * fVar14);
			if (fVar18 <= 1e-05) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_38 = (pUVar5.zeroVector).x;
				fVar14 = (pUVar5.zeroVector).y;
				fVar17 = (pUVar5.zeroVector).z;
			}
			else {
				fStack_38 = fStack_38 / fVar18;
				fVar14 = fVar14 / fVar18;
				fVar17 = fVar17 / fVar18;
			}
		}
		else {
			fVar16 = (fVar17 * fVar13 + fStack_38 * fVar18 + fVar14 * fVar20) / fVar16;
			if (fVar16 < -1.0) {
				fVar16 = -1.0;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar15 = (double)FUN_05699c10((double)fVar16);
			if ((float)dVar15 * 57.29578 < 44.0) goto LAB_02a35f2c;
		}
		UVar24.y = fVar14;
		UVar24.x = fStack_38;
		UVar24.z = fVar17;
		UVar25 = UnityEngine_Quaternion.LookRotation(UVar24,UnityEngine_Vector3.upVector);
		UnityEngine_Transform.set_rotation(cam,UVar25);
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		x = laser.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (laser.gun == null) goto LAB_029b8634;
		pWVar8 = laser.gun.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar1) {
			return;
		}
		pUVar9 = laser.emitter;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar1) {
			return;
		}
		pMVar4 = extraout_x1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_00;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_02;
		}
		if (Wardraft_Interaction_HandGrabber.focusFrozen == false) {
		LAB_029b8020:
			bVar7 = 0;
		}
		else {
			x_00 = laser.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			pMVar4 = extraout_x1_03;
			if (!bVar1) goto LAB_029b8020;
			if (laser.grabbable == null) goto LAB_029b8634;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(laser.grabbable);
			pMVar4 = extraout_x1_04;
			if (!bVar1) goto LAB_029b8020;
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_05;
			}
			bVar7 = (Wardraft_Weapons_Attachments_GunLaser.TestLocalHeld).hasValue ^ 1;
		}
		bVar1 = Wardraft_Weapons_Attachments_GunLaser.get_InHand(laser,pMVar4);
		if (bVar7 == 0 && (~bVar1 & 1U) == 0) {
			if (laser.frameDirty != false) {
				Wardraft_Weapons_Attachments_GunLaser.RebuildFrame(laser,method_00);
			}
			if ((laser.gun != null) && (pUVar9 = UnityEngine_Component.get_transform(laser.gun), pUVar9 != null)) {
				UVar24 = UnityEngine_Transform.TransformPoint(pUVar9,(laser.emitLocal).x,(laser.emitLocal).y,(laser.emitLocal).z);
				fVar14 = UVar24.z;
				fVar13 = UVar24.y;
				fVar17 = UVar24.x;
				UVar22 = UnityEngine_Transform.TransformDirection(pUVar9,(laser.dirLocal).x,(laser.dirLocal).y,(laser.dirLocal).z);
				fVar16 = UVar22.z;
				fVar20 = UVar22.y;
				fVar18 = UVar22.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar16 * fVar16 + fVar18 * fVar18 + fVar20 * fVar20);
				if (fVar12 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar18 = (pUVar5.zeroVector).x;
					fVar20 = (pUVar5.zeroVector).y;
					fVar16 = (pUVar5.zeroVector).z;
				}
				else {
					fVar18 = fVar18 / fVar12;
					fVar20 = fVar20 / fVar12;
					fVar16 = fVar16 / fVar12;
				}
				ppSVar11 = &laser.holderFilter;
				pSVar6 = *ppSVar11;
				(laser._BeamStart_k__BackingField).x = fVar17;
				(laser._BeamStart_k__BackingField).y = fVar13;
				(laser._BeamStart_k__BackingField).z = fVar14;
				laser._BeamStartOffset_k__BackingField = 0.0;
				(laser._BeamDir_k__BackingField).x = fVar18;
				(laser._BeamDir_k__BackingField).y = fVar20;
				(laser._BeamDir_k__BackingField).z = fVar16;
				if (pSVar6 == null) {
					pSVar6 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar6,laser, (longlong)Method_Wardraft_Weapons_Attachments_GunLaser_IsHolderBody__, 0x0);
					laser.holderFilter = pSVar6;
					func_0x026009b8(ppSVar11,pSVar6);
				}
				if ((laser.gun != null) && (pWVar8 = laser.gun.data, pWVar8 != null)) {
					fVar12 = laser.maxRange;
					mask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar8.bulletHitMask).m_Mask);
					pSVar6 = *ppSVar11;
					if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_GunLaser_TypeInfo);
					}
					UVar22.y = fVar20;
					UVar22.x = fVar18;
					UVar22.z = fVar16;
					bVar1 = Wardraft_Weapons_Attachments_GunLaser.Cast(UVar24,UVar22,fVar12,mask,&UStack_b0,pSVar6,in_x3);
					if (bVar1) {
						UVar22 = UnityEngine_RaycastHit.get_point(&UStack_b0);
						fVar12 = UVar22.z;
						fVar21 = UVar22.y;
						fVar19 = UVar22.x;
						laser._DotOnSurface_k__BackingField = true;
						pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						laser._DotCollider_k__BackingField = pUVar2;
						func_0x026009b8(&laser._DotCollider_k__BackingField,pUVar2);
						pUVar10 = laser.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar4 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (laser.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(laser.dot);
							if (!bVar1) {
								if (laser.dot == null) goto LAB_029b8634;
								pMVar4 = 0x0;
								UnityEngine_Renderer.set_enabled(laser.dot,true);
							}
							UVar23 = UnityEngine_RaycastHit.get_normal(&UStack_b0);
							pUVar2 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
							Wardraft_Weapons_Attachments_GunLaser.PlaceDot(laser,UVar22,UVar23,pUVar2,pMVar4);
						}
					}
					else {
						laser._DotCollider_k__BackingField = 0x0;
						fVar12 = laser.maxRange;
						laser._DotOnSurface_k__BackingField = false;
						func_0x026009b8(&laser._DotCollider_k__BackingField,0);
						pUVar10 = laser.dot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar19 = fVar17 + fVar18 * fVar12;
						fVar21 = fVar13 + fVar20 * fVar12;
						fVar12 = fVar14 + fVar16 * fVar12;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar1) {
							if (laser.dot == null) goto LAB_029b8634;
							bVar1 = UnityEngine_Renderer.get_enabled(laser.dot);
							if (bVar1) {
								if (laser.dot == null) goto LAB_029b8634;
								UnityEngine_Renderer.set_enabled(laser.dot,false);
							}
						}
					}
					(laser._DotPoint_k__BackingField).x = fVar19;
					(laser._DotPoint_k__BackingField).y = fVar21;
					(laser._DotPoint_k__BackingField).z = fVar12;
					pUVar10 = laser.beam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (!bVar1) {
						return;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this = laser.beam;
					if (this != null) {
						fVar17 = SQRT((fVar14 - fVar12) * (fVar14 - fVar12) + (fVar13 - fVar21) * (fVar13 - fVar21) + (fVar17 - fVar19) * (fVar17 - fVar19));
						if (fVar17 < 0.001) {
							UnityEngine_Renderer.set_enabled(this,false);
							return;
						}
						bVar1 = UnityEngine_Renderer.get_enabled(this);
						if (!bVar1) {
							if (laser.beam == null) goto LAB_029b8634;
							UnityEngine_Renderer.set_enabled(laser.beam,true);
						}
						pUVar3 = UnityEngine_Component.get_transform(laser);
						if (pUVar3 != null) {
							UVar22 = UnityEngine_Transform.get_lossyScale(pUVar3);
							if (laser.beam != null) {
								pUVar3 = UnityEngine_Component.get_transform(laser.beam);
								UVar23 = UnityEngine_Transform.get_up(pUVar9);
								forward.y = fVar20;
								forward.x = fVar18;
								forward.z = fVar16;
								UVar25 = UnityEngine_Quaternion.LookRotation(forward,UVar23);
								if (pUVar3 != null) {
									UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar24,UVar25);
									if ((laser.beam != null) && (pUVar9 = UnityEngine_Component.get_transform(laser.beam), pUVar9 != null)) {
										UVar23.z = fVar17 / UVar22.x;
										UVar23.x = 1.0;
										UVar23.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar9,UVar23);
										return;
									}
								}
							}
						}
					}
				}
			}
		LAB_029b8634:
			ThrowNullReferenceException();
		}
		pUVar10 = laser.beam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (laser.beam == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(laser.beam);
			if (bVar1) {
				if (laser.beam == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(laser.beam,false);
			}
		}
		pUVar10 = laser.dot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (laser.dot == null) goto LAB_029b8634;
			bVar1 = UnityEngine_Renderer.get_enabled(laser.dot);
			if (bVar1) {
				if (laser.dot == null) goto LAB_029b8634;
				UnityEngine_Renderer.set_enabled(laser.dot,false);
			}
		}
		laser._DotCollider_k__BackingField = 0x0;
		laser._DotOnSurface_k__BackingField = false;
		func_0x026009b8(&laser._DotCollider_k__BackingField,0);
		return;
	}

	private void GunVisible(bool on)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Renderer_o *pUVar3;
		ulong uVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Renderer_array *pUVar6;
		ulong uVar7;

		pUVar6 = this.gunRenderers;
		if (pUVar6 != null) {
			if (0 < (int)pUVar6.Length) {
				uVar7 = 0;
				uVar4 = pUVar6.Length & 0xffffffff;
				do {
					pUVar5 = pUVar6[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					if (bVar2) {
						if (pUVar5 == null) goto LAB_02a36164;
						UnityEngine_Renderer.set_enabled(pUVar5,on);
					}
					uVar1 = (uint)pUVar6.Length;
					uVar4 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			pUVar5 = this.bodyRenderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (!bVar2) {
				return;
			}
			pUVar3 = this.bodyRenderer;
			if (pUVar3 != null) {
				if (pcRam0000000005e1a1e8 == (code *)0x0) {
					pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1e8)(pUVar3,on);
				return;
			}
		}
		LAB_02a36164:
		ThrowNullReferenceException();
	}

	private bool EyeInsideGun(Vector3 eye)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		ulong uVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_array *pUVar5;
		bool bVar6;
		ulong uVar7;
		UnityEngine_Bounds_o UStack_98;
		UnityEngine_Bounds_o UStack_80;

		UStack_80.m_Center.x = 0.0;
		UStack_80.m_Center.y = 0.0;
		UStack_80.m_Center.z = 0.0;
		UStack_80.m_Extents.x = 0.0;
		UStack_80.m_Extents.y = 0.0;
		UStack_80.m_Extents.z = 0.0;
		pUVar5 = this.gunRenderers;
		if (pUVar5 != null) {
			iVar3 = (int)pUVar5.Length;
			bVar6 = 0 < iVar3;
			if (0 < iVar3) {
				uVar7 = 0;
				uVar4 = pUVar5.Length & 0xffffffff;
				do {
					x = pUVar5[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02a362c0;
						bVar2 = UnityEngine_Renderer.get_enabled(x);
						if (bVar2) {
							UnityEngine_Renderer.get_bounds(&UStack_98,x);
							UStack_80.m_Center.z = UStack_98.m_Center.z;
							UStack_80.m_Extents.x = UStack_98.m_Extents.x;
							UStack_80.m_Center.x = UStack_98.m_Center.x;
							UStack_80.m_Center.y = UStack_98.m_Center.y;
							UStack_80.m_Extents.y = UStack_98.m_Extents.y;
							UStack_80.m_Extents.z = UStack_98.m_Extents.z;
							UnityEngine_Bounds.Expand(&UStack_80,0.04);
							bVar2 = UnityEngine_Bounds.Contains(&UStack_80,eye);
							if (bVar2) {
								return bVar6;
							}
						}
					}
					uVar1 = (uint)pUVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
					bVar6 = (long)uVar7 < (long)(int)uVar1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return bVar6;
		}
		LAB_02a362c0:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LaserSweepSelfTest.<Pose>d__29))]
	private IEnumerator Pose(string name, Camera cam, RenderTexture rt, Texture2D tex, GunLaser laser, bool verbose)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LaserSweepSelfTest_<Pose>d__29_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[3].klass = name;
		func_0x026009b8(__this_00 + 3,name);
		__this_00[2].klass = cam;
		func_0x026009b8(__this_00 + 2,cam);
		__this_00[2].monitor = rt;
		func_0x026009b8(&__this_00[2].monitor,rt);
		*(UnityEngine_Texture2D_o **)&__this_00[2].field_0x10 = tex;
		func_0x026009b8(&__this_00[2].field_0x10,tex);
		*(Wardraft_Weapons_Attachments_GunLaser_o **)&__this_00[1].field_0x10 = laser;
		func_0x026009b8(&__this_00[1].field_0x10,laser);
		*(bool *)&__this_00[3].monitor = verbose;
		return __this_00;
	}

	private static bool SideOk(Vector3 a, Vector3 b, Vector3 p, Vector3 eye, Vector3 camUp)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		fVar9 = eye.x - p.x;
		fVar6 = eye.y - p.y;
		fVar4 = eye.z - p.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar7 = SQRT(fVar4 * fVar4 + fVar9 * fVar9 + fVar6 * fVar6);
		fVar10 = (b.x - a.x) + 0.0;
		fVar8 = (b.y - a.y) + 1e-07;
		fVar5 = (b.z - a.z) + 0.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar3 = SQRT(fVar5 * fVar5 + fVar10 * fVar10 + fVar8 * fVar8);
		if (fVar7 <= 0.0001) {
			fVar7 = 0.0001;
		}
		if (fVar3 <= 1e-05) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar10 = (pUVar2.zeroVector).x;
			fVar8 = (pUVar2.zeroVector).y;
			fVar5 = (pUVar2.zeroVector).z;
		}
		else {
			fVar10 = fVar10 / fVar3;
			fVar8 = fVar8 / fVar3;
			fVar5 = fVar5 / fVar3;
		}
		fVar4 = fVar4 / fVar7;
		fVar9 = fVar9 / fVar7;
		fVar6 = fVar6 / fVar7;
		fVar7 = fVar4 * fVar8 - fVar6 * fVar5;
		fVar5 = fVar9 * fVar5 - fVar4 * fVar10;
		fVar10 = fVar6 * fVar10 - fVar9 * fVar8;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			bVar1 = cRam0000000005e0912f == '\0';
		}
		else {
			bVar1 = false;
		}
		if (bVar1) {
			func_0x02600a0c(&System_Math_TypeInfo);
			cRam0000000005e0912f = '\x01';
		}
		fVar8 = camUp.z * fVar6 - camUp.y * fVar4;
		fVar4 = camUp.x * fVar4 - camUp.z * fVar9;
		fVar6 = camUp.y * fVar9 - camUp.x * fVar6;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = SQRT(fVar6 * fVar6 + fVar8 * fVar8 + fVar4 * fVar4);
		fVar3 = SQRT(fVar10 * fVar10 + fVar7 * fVar7 + fVar5 * fVar5);
		if (fVar9 <= 0.0001) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar2.rightVector).x;
			fVar4 = (pUVar2.rightVector).y;
			fVar6 = (pUVar2.rightVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar9 <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar2.zeroVector).x;
				fVar4 = (pUVar2.zeroVector).y;
				fVar6 = (pUVar2.zeroVector).z;
			}
			else {
				fVar8 = fVar8 / fVar9;
				fVar4 = fVar4 / fVar9;
				fVar6 = fVar6 / fVar9;
			}
		}
		fVar9 = fVar3 / 0.05;
		if (1.0 < fVar3 / 0.05) {
			fVar9 = 1.0;
		}
		fVar8 = fVar8 + fVar9 * (fVar7 / fVar3 - fVar8);
		fVar4 = fVar4 + fVar9 * (fVar5 / fVar3 - fVar4);
		fVar6 = fVar6 + fVar9 * (fVar10 / fVar3 - fVar6);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = SQRT(fVar6 * fVar6 + fVar8 * fVar8 + fVar4 * fVar4);
		if (fVar9 <= 1e-05) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar2.zeroVector).x;
			fVar4 = (pUVar2.zeroVector).y;
			fVar6 = (pUVar2.zeroVector).z;
		}
		else {
			fVar8 = fVar8 / fVar9;
			fVar4 = fVar4 / fVar9;
			fVar6 = fVar6 / fVar9;
		}
		if ((uint)ABS(fVar8) < 0x7f800001) {
			bVar1 = 0.5 < fVar8 * fVar8 + fVar4 * fVar4 + fVar6 * fVar6;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static Color32[] Grab(Camera cam, RenderTexture rt, Texture2D tex)
	{
		undefined1 auVar1 [16];
		int iVar2;
		int iVar3;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Color32_array *pUVar4;

		if (cam != null) {
			UnityEngine_Camera.Render(cam);
			value = UnityEngine_RenderTexture.get_active();
			UnityEngine_RenderTexture.set_active(rt);
			if (rt != null) {
				iVar2 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
				iVar3 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
				if (tex != null) {
					auVar1._4_4_ = (float)iVar3;
					auVar1._0_4_ = (float)iVar2;
					auVar1._8_8_ = 0;
					UnityEngine_Texture2D.ReadPixels(tex,(UnityEngine_Rect_o)(auVar1 << 0x40),0,0);
					UnityEngine_Texture2D.Apply(tex,false);
					UnityEngine_RenderTexture.set_active(value);
					if (pcRam0000000005e1a858 == (code *)0x0) {
						pcRam0000000005e1a858 = (code *)func_0x026009d0(&UNK_011613ff /* constant table: int[] {1953066581, 1735279993, 778399337, 1954047316} */,0);
					}
					pUVar4 = (*pcRam0000000005e1a858)(tex,0);
					return pUVar4;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static int Diff(Color32[] a, Color32[] b)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		byte bVar5;
		byte bVar6;
		int iVar7;
		ulong uVar8;
		int iVar9;
		ulong uVar10;
		byte *pbVar11;
		byte *pbVar12;

		if (a == null) {
		LAB_02a36b60:
			ThrowNullReferenceException();
		}
		if ((int)a.Length < 1) {
			iVar9 = 0;
		}
		else {
			iVar9 = 0;
			uVar10 = 0;
			uVar8 = a.Length & 0xffffffff;
			pbVar11 = (byte *)((long)&b[0].rgba + 2);
			pbVar12 = (byte *)((long)&a[0].rgba + 2);
			do {
				if (uVar8 <= uVar10) {
		LAB_02a36b5c:
					ThrowIndexOutOfRangeException();
				}
				if (b == null) goto LAB_02a36b60;
				if ((uint)b.Length <= uVar10) goto LAB_02a36b5c;
				bVar5 = pbVar12[-2];
				bVar6 = pbVar11[-2];
				iVar7 = (uint)bVar5 - (uint)bVar6;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = -iVar7;
				if (-1 < iVar7) {
					iVar1 = iVar7;
				}
				if (((uint)a.Length <= uVar10) || ((uint)b.Length <= uVar10)) goto LAB_02a36b5c;
				bVar5 = pbVar12[-1];
				bVar6 = pbVar11[-1];
				iVar7 = (uint)bVar5 - (uint)bVar6;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = -iVar7;
				if (-1 < iVar7) {
					iVar2 = iVar7;
				}
				if (((uint)a.Length <= uVar10) || ((uint)b.Length <= uVar10)) goto LAB_02a36b5c;
				bVar5 = *pbVar12;
				bVar6 = *pbVar11;
				iVar7 = (uint)bVar5 - (uint)bVar6;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar4 = (uint)a.Length;
				uVar8 = (ulong)uVar4;
				iVar3 = -iVar7;
				if (-1 < iVar7) {
					iVar3 = iVar7;
				}
				uVar10 = uVar10 + 1;
				pbVar11 = pbVar11 + 4;
				if (2 < (uint)(iVar2 + iVar1 + iVar3)) {
					iVar9 = iVar9 + 1;
				}
				pbVar12 = pbVar12 + 4;
			} while ((long)uVar10 < (long)(int)uVar4);
		}
		return iVar9;
	}

	public void .ctor()
	{
		this.size = 0x400;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LaserSweepSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_LaserSweepSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_LaserSweepSelfTest_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

