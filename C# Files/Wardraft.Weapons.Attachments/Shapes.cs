// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public static class Shapes // TypeDefIndex: 178
{
	// Methods

	public static Mesh RibbedSleeve(float x0, float x1, float z0, float z1, float top, float bottom, Nullable<Matrix4x4> frame)
	{
		int iVar1;
		bool bVar2;
		long lVar3;
		Wardraft_Weapons_Attachments_MeshKit_o *this;
		UnityEngine_Mesh_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Matrix4x4_StaticFields *pUVar5;
		int iVar6;
		double dVar7;
		float fVar8;
		double dVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o min;
		UnityEngine_Vector3_o min_00;
		UnityEngine_Vector3_o min_01;
		UnityEngine_Vector3_o min_02;
		UnityEngine_Vector3_o max;
		UnityEngine_Vector3_o max_00;
		UnityEngine_Vector3_o max_01;
		UnityEngine_Vector3_o max_02;
		undefined1 auVar13 [16];
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		double dStack_d8;
		undefined1 auStack_cc [3];
		undefined8 uStack_c9;
		undefined8 uStack_c1;
		undefined8 uStack_b9;
		undefined8 uStack_b1;
		undefined8 uStack_a9;
		undefined8 uStack_a1;
		undefined8 uStack_99;
		undefined8 uStack_91;
		long lStack_88;

		lVar3 = tpidr_el0;
		lStack_88 = *(long *)(lVar3 + 0x28);
		auVar13 = func_0x02600c80(Wardraft_Weapons_Attachments_MeshKit_TypeInfo,method);
		this = auVar13._0_8_;
		Wardraft_Weapons_Attachments_MeshKit.ctor(this,auVar13._8_8_);
		bVar2 = frame.hasValue;
		method_00 = 0x43;
		func_0x05699ae0(auStack_cc,&frame.field_0x1);
		if (bVar2 == false) {
			pUVar5 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
			uStack_f8._0_4_ = (pUVar5.identityMatrix).m22;
			uStack_f8._4_4_ = (pUVar5.identityMatrix).m32;
			uStack_100._0_4_ = (pUVar5.identityMatrix).m02;
			uStack_100._4_4_ = (pUVar5.identityMatrix).m12;
			uStack_e8._0_4_ = (pUVar5.identityMatrix).m23;
			uStack_e8._4_4_ = (pUVar5.identityMatrix).m33;
			uStack_f0._0_4_ = (pUVar5.identityMatrix).m03;
			uStack_f0._4_4_ = (pUVar5.identityMatrix).m13;
			uStack_118._0_4_ = (pUVar5.identityMatrix).m20;
			uStack_118._4_4_ = (pUVar5.identityMatrix).m30;
			uStack_120._0_4_ = (pUVar5.identityMatrix).m00;
			uStack_120._4_4_ = (pUVar5.identityMatrix).m10;
			uStack_108._0_4_ = (pUVar5.identityMatrix).m21;
			uStack_108._4_4_ = (pUVar5.identityMatrix).m31;
			uStack_110._0_4_ = (pUVar5.identityMatrix).m01;
			uStack_110._4_4_ = (pUVar5.identityMatrix).m11;
		}
		else {
			uStack_118 = uStack_c1;
			uStack_120 = uStack_c9;
			uStack_108 = uStack_b1;
			uStack_110 = uStack_b9;
			uStack_f8 = uStack_a1;
			uStack_100 = uStack_a9;
			uStack_e8 = uStack_91;
			uStack_f0 = uStack_99;
		}
		fVar11 = bottom + 0.005;
		(this.m).m22 = (float)(undefined4)uStack_f8;
		(this.m).m32 = (float)uStack_f8._4_4_;
		(this.m).m02 = (float)(undefined4)uStack_100;
		(this.m).m12 = (float)uStack_100._4_4_;
		(this.m).m23 = (float)(undefined4)uStack_e8;
		(this.m).m33 = (float)uStack_e8._4_4_;
		(this.m).m03 = (float)(undefined4)uStack_f0;
		(this.m).m13 = (float)uStack_f0._4_4_;
		(this.m).m20 = (float)(undefined4)uStack_118;
		(this.m).m30 = (float)uStack_118._4_4_;
		(this.m).m00 = (float)(undefined4)uStack_120;
		(this.m).m10 = (float)uStack_120._4_4_;
		(this.m).m21 = (float)(undefined4)uStack_108;
		(this.m).m31 = (float)uStack_108._4_4_;
		(this.m).m01 = (float)(undefined4)uStack_110;
		(this.m).m11 = (float)uStack_110._4_4_;
		min.y = fVar11;
		min.x = x0;
		min.z = z0;
		max.y = top;
		max.x = x1;
		max.z = z1;
		Wardraft_Weapons_Attachments_MeshKit.Box(this,min,max,2,0.0015,method_00);
		max_00.x = x1 + 0.0015;
		min_00.x = x0 + -0.0015;
		min_00.z = z0 + -0.002;
		max_00.y = fVar11 + 0.0005;
		max_00.z = z1 + 0.002;
		min_00.y = bottom;
		Wardraft_Weapons_Attachments_MeshKit.Box(this,min_00,max_00,2,0.0018,method_00);
		fVar10 = (top - bottom) + -0.005 + -0.004;
		fVar8 = fVar10 / 0.006;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)fVar8;
		dVar7 = (double)func_0x05699b50(dVar9,&dStack_d8);
		if (0.0 <= fVar8) {
			if (dVar7 != 0.5) {
				dStack_d8 = (double)(long)(dVar9 + 0.5);
				goto LAB_029bddd0;
			}
			dVar7 = 1.0;
		}
		else {
			if (dVar7 != -0.5) {
				dStack_d8 = (double)(long)(dVar9 + -0.5);
				goto LAB_029bddd0;
			}
			dVar7 = -1.0;
		}
		if (((long)dStack_d8 & 1U) != 0) {
			dStack_d8 = dStack_d8 + dVar7;
		}
		LAB_029bddd0:
		iVar1 = -0x80000000;
		if (dStack_d8 != INFINITY) {
			iVar1 = (int)dStack_d8;
		}
		if (5 < iVar1) {
			iVar1 = 6;
		}
		if (iVar1 < 3) {
			iVar1 = 2;
		}
		iVar6 = 0;
		do {
			fVar8 = fVar11 + 0.004 + ((fVar10 + -0.004) * ((float)iVar6 + 0.5)) / (float)iVar1;
			fVar12 = fVar8 + -0.0012;
			fVar8 = fVar8 + 0.0012;
			min_01.y = fVar12;
			min_01.x = x0 + -0.0009;
			min_01.z = z0 + 0.003;
			max_01.y = fVar8;
			max_01.x = x0 + 0.0005;
			max_01.z = z1 + -0.003;
			Wardraft_Weapons_Attachments_MeshKit.Box(this,min_01,max_01,1,0.0003,method_00);
			min_02.y = fVar12;
			min_02.x = x1 + -0.0005;
			min_02.z = z0 + 0.003;
			max_02.y = fVar8;
			max_02.x = x1 + 0.0009;
			max_02.z = z1 + -0.003;
			Wardraft_Weapons_Attachments_MeshKit.Box(this,min_02,max_02,1,0.0003,method_00);
			iVar6 = iVar6 + 1;
		} while (iVar1 != iVar6);
		pUVar4 = Wardraft_Weapons_Attachments_MeshKit.ToMesh(this,"ExtSleeve",method_00);
		if (*(long *)(lVar3 + 0x28) == lStack_88) {
			return pUVar4;
		}
		FUN_05699c00();
	}

	public static Mesh BeamStrip()
	{
		uint uVar1;
		UnityEngine_Object_o *this;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_Vector2_o UVar2;
		UnityEngine_Bounds_o UStack_40;

		this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,"LaserBeamStrip");
			value = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			if (value != null) {
				uVar1 = (uint)value.Length;
				if (uVar1 != 0) {
					value[0].x = 0.0;
					value[0].y = 0.0;
					value[0].z = 0.0;
					if (uVar1 != 1) {
						value[1].y = 0.0;
						value[1].z = 0.0;
						value[1].x = 0.0;
						if (2 < uVar1) {
							value[2].x = 0.0;
							value[2].y = 0.0;
							value[2].z = 1.0;
							if (uVar1 != 3) {
								value[3].x = 0.0;
								value[3].y = 0.0;
								value[3].z = 1.0;
								UnityEngine_Mesh.set_vertices(this,value);
								value_00 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
								if (value_00 == null) goto LAB_029be164;
								uVar1 = (uint)value_00.Length;
								if (uVar1 != 0) {
									value_00[0].x = -1.0;
									value_00[0].y = 0.0;
									if (uVar1 != 1) {
										value_00[1].x = 1.0;
										value_00[1].y = 0.0;
										if (2 < uVar1) {
											UVar2 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
											value_00[2] = UVar2;
											if (uVar1 != 3) {
												value_00[3].x = -1.0;
												value_00[3].y = 1.0;
												UnityEngine_Mesh.set_uv(this,value_00);
												value_01 = func_0x02600adc(int___TypeInfo,6);
												System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(value_01, _Field_<PrivateImplementationDetails>_0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567);
												UnityEngine_Mesh.set_triangles(this,value_01);
												UStack_40.m_Center.z = 0.5;
												UStack_40.m_Extents.x = 0.1;
												UStack_40.m_Center.x = 0.0;
												UStack_40.m_Center.y = 0.0;
												UStack_40.m_Extents.y = 0.1;
												UStack_40.m_Extents.z = 0.6;
												UnityEngine_Mesh.set_bounds(this,&UStack_40);
												return this;
											}
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_029be164:
		ThrowNullReferenceException();
	}

	public static Mesh Quad()
	{
		uint uVar1;
		UnityEngine_Object_o *this;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_Vector2_o UVar2;

		this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,"UnitQuad");
			value = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			if (value != null) {
				uVar1 = (uint)value.Length;
				if (uVar1 != 0) {
					value[0].x = -0.5;
					value[0].y = -0.5;
					value[0].z = 0.0;
					if (uVar1 != 1) {
						value[1].z = 0.0;
						value[1].x = 0.5;
						value[1].y = -0.5;
						if (2 < uVar1) {
							value[2].x = 0.5;
							value[2].y = 0.5;
							value[2].z = 0.0;
							if (uVar1 != 3) {
								value[3].x = -0.5;
								value[3].y = 0.5;
								value[3].z = 0.0;
								UnityEngine_Mesh.set_vertices(this,value);
								value_00 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
								if (value_00 == null) goto LAB_029be34c;
								uVar1 = (uint)value_00.Length;
								if ((uVar1 != 0) && (value_00[0].x = 0.0, value_00[0].y = 0.0, uVar1 != 1)) {
									value_00[1].x = 1.0;
									value_00[1].y = 0.0;
									if (2 < uVar1) {
										UVar2 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
										value_00[2] = UVar2;
										if (uVar1 != 3) {
											value_00[3].x = 0.0;
											value_00[3].y = 1.0;
											UnityEngine_Mesh.set_uv(this,value_00);
											value_01 = func_0x02600adc(int___TypeInfo,6);
											System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(value_01, _Field_<PrivateImplementationDetails>_0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567);
											UnityEngine_Mesh.set_triangles(this,value_01);
											UnityEngine_Mesh.RecalculateBounds(this);
											return this;
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_029be34c:
		ThrowNullReferenceException();
	}
}

