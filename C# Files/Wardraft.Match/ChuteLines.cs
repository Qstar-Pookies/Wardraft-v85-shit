// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class ChuteLines // TypeDefIndex: 483
{
	// Fields
	public const int Lines = 8;
	public const int Points = 10;
	public const int Sides = 4;
	private const float Radius = 0.0065;
	private const int Iterations = 6;
	private readonly Vector3[] p; // 0x10
	private readonly Vector3[] prev; // 0x18
	private readonly Vector3[] verts; // 0x20
	private readonly Vector3[] normals; // 0x28
	private readonly Mesh mesh; // 0x30
	private float segment; // 0x38
	private bool frozen; // 0x3C
	private int stillFrames; // 0x40
	private float simTime; // 0x44
	private Plane ground; // 0x48
	private bool groundOn; // 0x58
	private Matrix4x4 crateToLocal; // 0x5C
	private Matrix4x4 crateToWorld; // 0x9C
	private Vector3 crateHalf; // 0xDC
	private bool crateBoxOn; // 0xE8
	private float footprintRaise; // 0xEC
	private Vector3 footprintHalf; // 0xF0
	private bool footprintOn; // 0xFC

	// Properties
	public Mesh Mesh { get; }
	public bool Frozen { get; }

	// Methods

	public Mesh get_Mesh()
	{
		return this.mesh;
	}

	public bool get_Frozen()
	{
		return this.frozen;
	}

	public void .ctor(Color color)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		uint uVar5;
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
		UnityEngine_Matrix4x4_c *pUVar16;
		bool bVar17;
		int iVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		UnityEngine_Vector3_array *pUVar21;
		UnityEngine_Color_array *value;
		UnityEngine_Vector2_array *value_00;
		long lVar22;
		UnityEngine_Object_o *pUVar23;
		undefined8 *puVar24;
		System_String_o *pSVar25;
		float *pfVar26;
		int iVar27;
		ulong uVar28;
		ulong uVar29;
		uint uVar30;
		float *pfVar31;
		float *pfVar32;
		ulong uVar33;
		UnityEngine_Matrix4x4_StaticFields *pUVar34;
		long lVar35;
		int *piVar36;
		float *pfVar37;
		float *pfVar38;
		float *pfVar39;
		int iVar40;
		int iVar41;
		long lVar42;
		float *pfVar43;
		int iVar44;
		UnityEngine_Mesh_o **ppUVar45;
		UnityEngine_Vector3_array **ppUVar46;
		UnityEngine_ILogger_o *pUVar47;
		UnityEngine_Vector3_array **ppUVar48;
		undefined8 unaff_x24;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		uint uVar54;

		uVar54 = (uint)((ulong)unaff_x24 >> 0x20);
		pUVar21 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x50);
		this.p = pUVar21;
		func_0x026009b8();
		pUVar21 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x50);
		this.prev = pUVar21;
		func_0x026009b8();
		pUVar16 = UnityEngine_Matrix4x4_TypeInfo;
		pUVar34 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
		fVar52 = (pUVar34.identityMatrix).m22;
		fVar53 = (pUVar34.identityMatrix).m32;
		fVar6 = (pUVar34.identityMatrix).m02;
		fVar7 = (pUVar34.identityMatrix).m12;
		fVar49 = (pUVar34.identityMatrix).m33;
		fVar50 = (pUVar34.identityMatrix).m03;
		fVar51 = (pUVar34.identityMatrix).m13;
		fVar12 = (pUVar34.identityMatrix).m20;
		fVar13 = (pUVar34.identityMatrix).m30;
		fVar14 = (pUVar34.identityMatrix).m00;
		fVar15 = (pUVar34.identityMatrix).m10;
		fVar8 = (pUVar34.identityMatrix).m21;
		fVar9 = (pUVar34.identityMatrix).m31;
		fVar10 = (pUVar34.identityMatrix).m01;
		fVar11 = (pUVar34.identityMatrix).m11;
		(this.crateToLocal).m23 = (pUVar34.identityMatrix).m23;
		(this.crateToLocal).m33 = fVar49;
		(this.crateToLocal).m03 = fVar50;
		(this.crateToLocal).m13 = fVar51;
		(this.crateToLocal).m22 = fVar52;
		(this.crateToLocal).m32 = fVar53;
		(this.crateToLocal).m02 = fVar6;
		(this.crateToLocal).m12 = fVar7;
		(this.crateToLocal).m21 = fVar8;
		(this.crateToLocal).m31 = fVar9;
		(this.crateToLocal).m01 = fVar10;
		(this.crateToLocal).m11 = fVar11;
		(this.crateToLocal).m20 = fVar12;
		(this.crateToLocal).m30 = fVar13;
		(this.crateToLocal).m00 = fVar14;
		(this.crateToLocal).m10 = fVar15;
		pUVar34 = pUVar16.static_fields;
		fVar52 = (pUVar34.identityMatrix).m22;
		fVar53 = (pUVar34.identityMatrix).m32;
		fVar6 = (pUVar34.identityMatrix).m02;
		fVar7 = (pUVar34.identityMatrix).m12;
		fVar49 = (pUVar34.identityMatrix).m33;
		fVar50 = (pUVar34.identityMatrix).m03;
		fVar51 = (pUVar34.identityMatrix).m13;
		fVar12 = (pUVar34.identityMatrix).m20;
		fVar13 = (pUVar34.identityMatrix).m30;
		fVar14 = (pUVar34.identityMatrix).m00;
		fVar15 = (pUVar34.identityMatrix).m10;
		fVar8 = (pUVar34.identityMatrix).m21;
		fVar9 = (pUVar34.identityMatrix).m31;
		fVar10 = (pUVar34.identityMatrix).m01;
		fVar11 = (pUVar34.identityMatrix).m11;
		(this.crateToWorld).m23 = (pUVar34.identityMatrix).m23;
		(this.crateToWorld).m33 = fVar49;
		(this.crateToWorld).m03 = fVar50;
		(this.crateToWorld).m13 = fVar51;
		(this.crateToWorld).m22 = fVar52;
		(this.crateToWorld).m32 = fVar53;
		(this.crateToWorld).m02 = fVar6;
		(this.crateToWorld).m12 = fVar7;
		(this.crateToWorld).m21 = fVar8;
		(this.crateToWorld).m31 = fVar9;
		(this.crateToWorld).m01 = fVar10;
		(this.crateToWorld).m11 = fVar11;
		(this.crateToWorld).m20 = fVar12;
		(this.crateToWorld).m30 = fVar13;
		(this.crateToWorld).m00 = fVar14;
		(this.crateToWorld).m10 = fVar15;
		System_Object.ctor(this);
		pUVar21 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x180);
		ppUVar46 = &this.verts;
		*ppUVar46 = pUVar21;
		func_0x026009b8(ppUVar46,pUVar21);
		if (*ppUVar46 != null) {
			pUVar21 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(int)(*ppUVar46).Length);
			ppUVar48 = &this.normals;
			*ppUVar48 = pUVar21;
			func_0x026009b8(ppUVar48,pUVar21);
			if (this.verts != null) {
				value =  func_0x02600adc(UnityEngine_Color_.TypeInfo,(int)this.verts.Length);
				if (*ppUVar46 != null) {
					value_00 =  func_0x02600adc(UnityEngine_Vector2_.TypeInfo,(int)(*ppUVar46).Length);
					lVar22 = func_0x02600adc(int___TypeInfo,0x720);
					if (value != null) {
						uVar33 = 0;
						lVar35 = 0;
						iVar41 = 0;
						pfVar37 = &value_00[0].y;
						pfVar38 = &value[0].a;
						pfVar39 = &value[0x2c].a;
						iVar40 = 0x2e;
						fVar49 = color.r * 0.8;
						fVar50 = color.g * 0.8;
						fVar51 = color.b * 0.8;
						fVar52 = color.a * 0.8;
						do {
							lVar42 = 0;
							iVar44 = (int)lVar35 * 0x30;
							uVar29 = uVar33;
							pfVar26 = pfVar37;
							pfVar43 = pfVar38;
							do {
								uVar28 = 0;
								pfVar31 = pfVar43;
								pfVar32 = pfVar26;
								do {
									iVar27 = (int)uVar28;
									fVar53 = 1.0;
									if ((uVar28 & 1) != 0) {
										fVar53 = 0.85;
									}
									if ((ulong)(uint)value.Length <= uVar29 + uVar28) goto LAB_027a7eec;
									((pfVar31 + -3)).r = color.r * fVar53;
									pfVar31[-2] = color.g * fVar53;
									pfVar31[-1] = color.b * fVar53;
									*pfVar31 = color.a * fVar53;
									if (value_00 == null) goto LAB_027a7ef0;
									if ((ulong)(uint)value_00.Length <= uVar29 + uVar28) goto LAB_027a7eec;
									uVar28 = uVar28 + 1;
									((pfVar32 + -1)).x = (float)iVar27 * 0.25;
									*pfVar32 = (float)(int)lVar42 * 0.4;
									pfVar32 = pfVar32 + 2;
									pfVar31 = pfVar31 + 4;
								} while (uVar28 != 4);
								lVar42 = lVar42 + 1;
								pfVar26 = pfVar26 + 8;
								uVar29 = uVar29 + 4;
								pfVar43 = pfVar43 + 0x10;
							} while (lVar42 != 10);
							if (lVar22 == 0) goto LAB_027a7ef0;
							uVar4 = *(uint *)(lVar22 + 0x18);
							iVar27 = 0;
							uVar29 = uVar33 & 0xffffffff;
							do {
								iVar18 = iVar41;
								iVar41 = 0;
								uVar30 = 0;
								do {
									uVar1 = iVar18 + iVar41;
									if (uVar4 <= uVar1) goto LAB_027a7eec;
									iVar2 = (int)uVar29 + uVar30;
									*(int *)(lVar22 + (long)(int)uVar1 * 4 + 0x20) = iVar2;
									if (uVar4 <= uVar1 + 1) goto LAB_027a7eec;
									uVar30 = uVar30 + 1;
									uVar5 = uVar30 & 3 | iVar44 + iVar27 * 4;
									*(uint *)(lVar22 + (long)(int)(uVar1 + 1) * 4 + 0x20) = uVar5;
									if (uVar4 <= uVar1 + 2) goto LAB_027a7eec;
									iVar2 = iVar2 + 4;
									*(int *)(lVar22 + (long)(int)(uVar1 + 2) * 4 + 0x20) = iVar2;
									if (uVar4 <= uVar1 + 3) goto LAB_027a7eec;
									*(uint *)(lVar22 + (long)(iVar18 + iVar41 + 3) * 4 + 0x20) = uVar5;
									if (uVar4 <= uVar1 + 4) goto LAB_027a7eec;
									*(uint *)(lVar22 + (long)(iVar18 + iVar41 + 4) * 4 + 0x20) = uVar5 + 4;
									if (uVar4 <= uVar1 + 5) goto LAB_027a7eec;
									iVar3 = iVar18 + iVar41;
									iVar41 = iVar41 + 6;
									*(int *)(lVar22 + (long)(iVar3 + 5) * 4 + 0x20) = iVar2;
								} while (iVar41 != 0x18);
								iVar27 = iVar27 + 1;
								uVar29 = (ulong)((int)uVar29 + 4);
								iVar41 = iVar18 + 0x18;
							} while (iVar27 != 9);
							uVar29 = (ulong)(uint)value.Length;
							lVar42 = -4;
							pfVar26 = pfVar39;
							do {
								if (uVar29 <= uVar33 + lVar42 + 0x2c) goto LAB_027a7eec;
								pfVar26[-0x13] = fVar49;
								pfVar26[-0x12] = fVar50;
								pfVar26[-0x11] = fVar51;
								pfVar26[-0x10] = fVar52;
								if (uVar29 <= uVar33 + lVar42 + 0x30) goto LAB_027a7eec;
								((pfVar26 + -3)).r = fVar49;
								pfVar26[-2] = fVar50;
								pfVar26[-1] = fVar51;
								*pfVar26 = fVar52;
								bVar17 = lVar42 != -1;
								lVar42 = lVar42 + 1;
								pfVar26 = pfVar26 + 4;
							} while (bVar17);
							uVar4 = *(uint *)(lVar22 + 0x18);
							iVar41 = 0;
							iVar2 = iVar18 + 0x18;
							iVar27 = iVar40;
							do {
								uVar30 = iVar2 + iVar41;
								if (uVar4 <= uVar30) {
		LAB_027a7eec:
									ThrowIndexOutOfRangeException();
								}
								*(int *)(lVar22 + (long)(int)uVar30 * 4 + 0x20) = iVar44 + 0x28;
								if (uVar4 <= uVar30 + 1) goto LAB_027a7eec;
								*(int *)(lVar22 + (long)(int)(uVar30 + 1) * 4 + 0x20) = iVar27 + -4;
								if (uVar4 <= uVar30 + 2) goto LAB_027a7eec;
								*(int *)(lVar22 + (long)(int)(uVar30 + 2) * 4 + 0x20) = iVar27 + -5;
								if (uVar4 <= uVar30 + 3) goto LAB_027a7eec;
								*(int *)(lVar22 + (long)(iVar2 + iVar41 + 3) * 4 + 0x20) = iVar44 + 0x2c;
								if (uVar4 <= uVar30 + 4) goto LAB_027a7eec;
								*(int *)(lVar22 + (long)(iVar2 + iVar41 + 4) * 4 + 0x20) = iVar27 + -1;
								if (uVar4 <= uVar30 + 5) goto LAB_027a7eec;
								iVar3 = iVar2 + iVar41;
								iVar41 = iVar41 + 6;
								*(int *)(lVar22 + (long)(iVar3 + 5) * 4 + 0x20) = iVar27;
								iVar27 = iVar27 + 1;
							} while (iVar41 != 0xc);
							lVar35 = lVar35 + 1;
							pfVar37 = pfVar37 + 0x60;
							uVar33 = uVar33 + 0x30;
							pfVar38 = pfVar38 + 0xc0;
							pfVar39 = pfVar39 + 0xc0;
							iVar41 = iVar18 + 0x24;
							iVar40 = iVar40 + 0x30;
						} while (lVar35 != 8);
						pUVar23 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
						UnityEngine_Mesh.ctor(pUVar23);
						if (pUVar23 != null) {
							UnityEngine_Object.set_name(pUVar23,"ChuteLines");
							ppUVar45 = &this.mesh;
							*ppUVar45 = pUVar23;
							func_0x026009b8(ppUVar45,pUVar23);
							if (*ppUVar45 != null) {
								UnityEngine_Mesh.MarkDynamic(*ppUVar45);
								if (*ppUVar45 != null) {
									UnityEngine_Mesh.set_vertices(*ppUVar45,*ppUVar46);
									if (*ppUVar45 != null) {
										UnityEngine_Mesh.set_normals(*ppUVar45,*ppUVar48);
										if (*ppUVar45 != null) {
											UnityEngine_Mesh.set_colors(*ppUVar45,value);
											if (*ppUVar45 != null) {
												UnityEngine_Mesh.set_uv(*ppUVar45,value_00);
												pUVar23 = *ppUVar45;
												if (pUVar23 != null) {
													if (pcRam0000000005e1a6f0 == (code *)0x0) {
														pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */,lVar22,0);
													}
													uVar33 = (*pcRam0000000005e1a6f0)(pUVar23);
													if ((uVar33 & 1) != 0) {
														uVar19 = FUN_054652b8(lVar22,0);
														uVar20 = FUN_054652b8(lVar22,0);
														FUN_0544a7ac(pUVar23,0xffffffff,1,lVar22,uVar19,0,uVar20,1, (ulong)uVar54 << 0x20);
														return;
													}
													pSVar25 = UnityEngine_Object.get_name(pUVar23);
													pSVar25 = System_String.Format("Not allowed to access triangles/indices on mesh '{0}' (isReadable is false; Read/Write must be enabled in import settings)",pSVar25);
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pUVar47 = UnityEngine_Debug.s_Logger;
													lVar22 = *(long *)pUVar47;
													uVar33 = (ulong)*(ushort *)(lVar22 + 0x12e);
													if (uVar33 != 0) {
														piVar36 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
														do {
															if (*(UnityEngine_ILogger_c **)(piVar36 + -2) == UnityEngine_ILogger_TypeInfo) {
																puVar24 = (undefined8 *)(lVar22 + (long)(*piVar36 + 3) * 0x10 + 0x138);
																goto LAB_054392a0;
															}
															uVar33 = uVar33 - 1;
															piVar36 = piVar36 + 4;
														} while (uVar33 != 0);
													}
													puVar24 = (undefined8 *) func_0x025e35b8(pUVar47,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
													(*(code *)*puVar24)(pUVar47,0,pSVar25,puVar24[1]);
													return;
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
		LAB_027a7ef0:
		ThrowNullReferenceException();
	}

	public void Reset(Vector3[] crateEnds, Vector3[] farEnds, float length, float bow)
	{
		uint uVar1;
		UnityEngine_Vector3_array *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		long lVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Vector3_o *pUVar7;
		float *pfVar8;
		int iVar9;
		UnityEngine_Vector3_array *pUVar10;
		uint uVar11;
		long lVar12;
		uint uVar13;
		int iVar14;
		long lVar15;
		ulong uVar16;
		UnityEngine_Mesh_o *__this_00;
		long lVar17;
		float *pfVar18;
		long lVar19;
		long lVar20;
		int iVar21;
		UnityEngine_Vector3_o *pUVar22;
		long lVar23;
		long lVar24;
		float fVar25;
		ulong uVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		float fVar34;
		undefined4 uVar35;
		float fVar36;
		float fVar37;
		undefined4 uVar38;
		undefined4 uVar40;
		ulong uVar39;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined8 uVar43;
		float fVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined8 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		long lStack_f8;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		UnityEngine_Bounds_o UStack_b8;

		if (length <= 0.0) {
			if (crateEnds == null) goto LAB_027a83f4;
			uVar16 = 0;
			pfVar8 = &farEnds[0].y;
			pfVar18 = &crateEnds[0].y;
			do {
				if ((uint)crateEnds.Length <= uVar16) goto LAB_027a83f0;
				if (farEnds == null) goto LAB_027a83f4;
				if ((uint)farEnds.Length <= uVar16) goto LAB_027a83f0;
				fVar37 = ((pfVar18 + -1)).x;
				uVar43 = *(undefined8 *)pfVar18;
				fVar44 = ((pfVar8 + -1)).x;
				uVar47 = *(undefined8 *)pfVar8;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar37 = fVar37 - fVar44;
				fVar44 = (float)uVar43 - (float)uVar47;
				fVar28 = (float)((ulong)uVar43 >> 0x20) - (float)((ulong)uVar47 >> 0x20);
				fVar37 = SQRT(fVar28 * fVar28 + fVar37 * fVar37 + fVar44 * fVar44);
				uVar16 = uVar16 + 1;
				pfVar8 = pfVar8 + 3;
				if (length <= fVar37) {
					length = fVar37;
				}
				pfVar18 = pfVar18 + 3;
			} while (uVar16 != 8);
		}
		this.segment = length / 9.0;
		if (farEnds != null) {
			lVar19 = 0;
			uVar16 = 0;
			UStack_b8.m_Center.x = 0.0;
			UStack_b8.m_Center.y = 0.0;
			uStack_c0 = farEnds;
			do {
				pUVar6 = uStack_c0;
				if ((uint)uStack_c0.Length <= uVar16) {
		LAB_027a83f0:
					ThrowIndexOutOfRangeException();
				}
				pUVar7 = uStack_c0.m_Items + uVar16;
				fVar37 = pUVar7.x;
				if (crateEnds == null) break;
				if ((uint)crateEnds.Length <= uVar16) goto LAB_027a83f0;
				uVar41 = uStack_c0[uVar16].y;
				uVar42 = uStack_c0[uVar16].z;
				pUVar22 = crateEnds.m_Items + uVar16;
				fVar44 = pUVar22.x;
				uVar45 = crateEnds[uVar16].y;
				uVar46 = crateEnds[uVar16].z;
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar28 = (pUVar5.upVector).z;
				fVar31 = (pUVar5.upVector).x;
				fVar30 = (pUVar5.upVector).y;
				fVar37 = fVar37 - fVar44;
				fVar44 = ((float)uVar41 - (float)uVar45) * fVar28 - ((float)uVar42 - (float)uVar46) * fVar30;
				fVar28 = ((float)uVar42 - (float)uVar46) * fVar31 - fVar37 * fVar28;
				fVar30 = fVar37 * fVar30 - ((float)uVar41 - (float)uVar45) * fVar31;
				fVar37 = fVar30 * fVar30 + fVar44 * fVar44 + fVar28 * fVar28;
				if (fVar37 <= 1e-08) {
					if (cRam0000000005e091e6 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e091e6 = '\x01';
						pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					uStack_c8._0_4_ = (pUVar5.rightVector).x;
					uStack_c8._4_4_ = (pUVar5.rightVector).y;
					fVar30 = (pUVar5.rightVector).z;
				}
				else {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar37 = SQRT(fVar37);
					if (fVar37 <= 1e-05) {
						pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
						uStack_c8._0_4_ = (pUVar5.zeroVector).x;
						uStack_c8._4_4_ = (pUVar5.zeroVector).y;
						fVar30 = (pUVar5.zeroVector).z;
					}
					else {
						uStack_c8 = CONCAT44(fVar28 / fVar37,fVar44 / fVar37);
						fVar30 = fVar30 / fVar37;
					}
				}
				lVar24 = 0;
				lVar23 = 0;
				do {
					if (((uint)crateEnds.Length <= uVar16) || ((uint)uStack_c0.Length <= uVar16)) goto LAB_027a83f0;
					fVar37 = (float)(int)lVar23 / 9.0;
					UStack_b8.m_Center.z = fVar37;
					if (fVar37 < 0.0) {
						UStack_b8.m_Center.z = 0.0;
					}
					UStack_b8.m_Extents.y = 0.0;
					UStack_b8.m_Extents.z = 0.0;
					UStack_b8.m_Extents.x = 0.0;
					pUVar10 = this.p;
					pUVar2 = this.prev;
					uVar48 = pUVar22.x;
					uVar49 = pUVar22.y;
					fVar31 = crateEnds[uVar16].z;
					uVar38 = pUVar7.x;
					uVar40 = pUVar7.y;
					fVar28 = pUVar6[uVar16].z;
					fVar44 = (float)func_0x05699af0(fVar37 * 3.1415927);
					fVar37 = fVar44 * bow;
					if ((uVar16 & 1) != 0) {
						fVar37 = -(fVar44 * bow);
					}
					if (pUVar2 == null) goto LAB_027a83f4;
					if ((ulong)(uint)pUVar2.Length <= (ulong)(UStack_b8.m_Center._0_8_ + lVar23)) goto LAB_027a83f0;
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar37 = ((float)(int)uVar16 * 0.1 + 0.6) * fVar37;
					fVar44 = fVar44 * bow * 0.5;
					uVar33 = (pUVar5.upVector).x;
					uVar35 = (pUVar5.upVector).y;
					uVar43 = CONCAT44((float)((ulong)uStack_c8 >> 0x20) * fVar37 + (float)uVar49 + ((float)uVar40 - (float)uVar49) * UStack_b8.m_Center.z + (float)uVar35 * fVar44, (float)uStack_c8 * fVar37 + (float)uVar48 + ((float)uVar38 - (float)uVar48) * UStack_b8.m_Center.z + (float)uVar33 * fVar44);
					fVar37 = fVar30 * fVar37 + fVar31 + UStack_b8.m_Center.z * (fVar28 - fVar31) + fVar44 * (pUVar5.upVector).z;
					*(undefined8 *)((long)&pUVar2[0].x + lVar24 + lVar19) = uVar43;
					*(float *)((long)&pUVar2[0].z + lVar24 + lVar19) = fVar37;
					if (pUVar10 == null) goto LAB_027a83f4;
					if ((ulong)(uint)pUVar10.Length <= (ulong)(UStack_b8.m_Center._0_8_ + lVar23)) goto LAB_027a83f0;
					lVar20 = lVar24 + lVar19;
					lVar24 = lVar24 + 0xc;
					lVar23 = lVar23 + 1;
					*(undefined8 *)((long)&pUVar10[0].x + lVar20) = uVar43;
					*(float *)((long)&pUVar10[0].z + lVar20) = fVar37;
				} while (lVar24 != 0x78);
				uVar16 = uVar16 + 1;
				lVar19 = lVar19 + 0x78;
				UStack_b8.m_Center._0_8_ = UStack_b8.m_Center._0_8_ + 10;
				if (uVar16 == 8) {
					this.frozen = false;
					this.stillFrames = 0;
					this.simTime = 0.0;
					this.footprintOn = false;
					this.crateBoxOn = false;
					this.groundOn = false;
					lStack_f8 = 0;
					lVar24 = 0;
					lVar19 = 0;
					do {
						pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar37 = (pUVar5.zeroVector).x;
						fVar44 = (pUVar5.zeroVector).y;
						fVar28 = (pUVar5.zeroVector).z;
						lVar20 = lVar24;
						uVar16 = 0;
						lVar23 = lVar19;
						do {
							pUVar6 = this.p;
							if (pUVar6 == null) goto LAB_027a8bcc;
							uVar11 = (uint)pUVar6.Length;
							iVar21 = (int)uVar16;
							iVar9 = 0;
							if (uVar16 != 0) {
								iVar9 = iVar21 + -1;
							}
							iVar14 = (int)(lStack_f8 * 10);
							uVar1 = iVar9 + iVar14;
							if (uVar11 <= uVar1) goto LAB_027a8bc8;
							uVar39 = uVar16 + 1;
							iVar9 = (int)uVar39;
							if (8 < uVar16) {
								iVar9 = 9;
							}
							uVar13 = iVar9 + iVar14;
							if (uVar11 <= uVar13) goto LAB_027a8bc8;
							pUVar22 = pUVar6.m_Items + (int)uVar1;
							pUVar7 = pUVar6.m_Items + (int)uVar13;
							fVar30 = pUVar7.x - pUVar22.x;
							fVar31 = pUVar7.y - pUVar22.y;
							uStack_c8._4_4_ = pUVar7.z - pUVar22.z;
							if (fVar30 * fVar30 + fVar31 * fVar31 + uStack_c8._4_4_ * uStack_c8._4_4_ < 1e-10) {
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar30 = (pUVar5.upVector).x;
								fVar31 = (pUVar5.upVector).y;
								uStack_c8._4_4_ = (pUVar5.upVector).z;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar25 = SQRT(uStack_c8._4_4_ * uStack_c8._4_4_ + fVar30 * fVar30 + fVar31 * fVar31);
							if (fVar25 <= 1e-05) {
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar30 = (pUVar5.zeroVector).x;
								fVar31 = (pUVar5.zeroVector).y;
								uStack_c8._4_4_ = (pUVar5.zeroVector).z;
								if (uVar16 != 0) goto LAB_027a85f8;
		LAB_027a8664:
								if (0.9 <= ABS(fVar31)) {
									pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
									pUVar7 = &pUVar5.rightVector;
									pUVar22 = &pUVar5.rightVector;
									pUVar3 = &pUVar5.rightVector;
								}
								else {
									pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
									pUVar7 = &pUVar5.upVector;
									pUVar22 = &pUVar5.upVector;
									pUVar3 = &pUVar5.upVector;
								}
								fVar37 = fVar31 * pUVar3.z - uStack_c8._4_4_ * pUVar22.y;
								fVar44 = uStack_c8._4_4_ * pUVar7.x - fVar30 * pUVar3.z;
								fVar28 = fVar30 * pUVar22.y - fVar31 * pUVar7.x;
							}
							else {
								fVar30 = fVar30 / fVar25;
								fVar31 = fVar31 / fVar25;
								uStack_c8._4_4_ = uStack_c8._4_4_ / fVar25;
								if (uVar16 == 0) goto LAB_027a8664;
		LAB_027a85f8:
								fVar25 = fVar28 * uStack_c8._4_4_ + fVar37 * fVar30 + fVar44 * fVar31;
								fVar37 = fVar37 - fVar30 * fVar25;
								fVar44 = fVar44 - fVar31 * fVar25;
								fVar28 = fVar28 - uStack_c8._4_4_ * fVar25;
							}
							if (fVar37 * fVar37 + fVar44 * fVar44 + fVar28 * fVar28 < 1e-10) {
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar28 = (pUVar5.rightVector).y;
								fVar44 = (pUVar5.rightVector).z;
								fVar25 = (pUVar5.rightVector).x;
								fVar37 = fVar31 * fVar44 - uStack_c8._4_4_ * fVar28;
								fVar44 = uStack_c8._4_4_ * fVar25 - fVar30 * fVar44;
								fVar28 = fVar30 * fVar28 - fVar31 * fVar25;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar25 = SQRT(fVar28 * fVar28 + fVar37 * fVar37 + fVar44 * fVar44);
							if (fVar25 <= 1e-05) {
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar37 = (pUVar5.zeroVector).x;
								fVar44 = (pUVar5.zeroVector).y;
								fVar28 = (pUVar5.zeroVector).z;
							}
							else {
								fVar37 = fVar37 / fVar25;
								fVar44 = fVar44 / fVar25;
								fVar28 = fVar28 / fVar25;
							}
							lVar17 = 0;
							lVar15 = 0;
							uVar26 = uVar16 + lStack_f8 * 10;
							do {
								fVar25 = (float)(int)lVar15 * 3.1415927;
								func_0x05699b70((fVar25 + fVar25) * 0.25,(long)&uStack_c0 + 4,&uStack_c0);
								pUVar6 = this.p;
								if (pUVar6 == null) goto LAB_027a8bcc;
								if ((uint)pUVar6.Length <= uVar26) goto LAB_027a8bc8;
								pUVar10 = this.verts;
								if (pUVar10 == null) goto LAB_027a8bcc;
								if ((ulong)(uint)pUVar10.Length <= (ulong)(lVar23 + lVar15)) goto LAB_027a8bc8;
								fVar34 = pUVar6[uVar26].y;
								fVar36 = pUVar6[uVar26].z;
								fVar25 = fVar37 * (float)uStack_c0 + (fVar31 * fVar28 - uStack_c8._4_4_ * fVar44) * uStack_c0._4_4_;
								fVar27 = fVar44 * (float)uStack_c0 + (uStack_c8._4_4_ * fVar37 - fVar30 * fVar28) * uStack_c0._4_4_;
								fVar29 = fVar28 * (float)uStack_c0 + (fVar30 * fVar44 - fVar31 * fVar37) * uStack_c0._4_4_;
								lVar12 = lVar17 + lVar20;
								*(float *)((long)&pUVar10[0].x + lVar12) = fVar25 * 0.0065 + pUVar6[uVar26].x;
								*(float *)((long)&pUVar10[0].y + lVar12) = fVar27 * 0.0065 + fVar34;
								*(float *)((long)&pUVar10[0].z + lVar12) = fVar29 * 0.0065 + fVar36;
								pUVar6 = this.normals;
								if (pUVar6 == null) goto LAB_027a8bcc;
								if ((ulong)(uint)pUVar6.Length <= (ulong)(lVar23 + lVar15)) goto LAB_027a8bc8;
								lVar12 = lVar17 + lVar20;
								lVar17 = lVar17 + 0xc;
								lVar15 = lVar15 + 1;
								*(float *)((long)&pUVar6[0].x + lVar12) = fVar25;
								*(float *)((long)&pUVar6[0].y + lVar12) = fVar27;
								*(float *)((long)&pUVar6[0].z + lVar12) = fVar29;
							} while (lVar17 != 0x30);
							if ((iVar21 == 9) || (iVar21 == 0)) {
								uVar11 = (int)lStack_f8 * 0x30 + 0x28U | (uint)(uVar16 != 0) << 2;
								lVar17 = 0;
								lVar15 = 0;
								fVar29 = -fVar30;
								fVar25 = -fVar31;
								fVar27 = -uStack_c8._4_4_;
								if (uVar16 != 0) {
									fVar29 = fVar30;
									fVar25 = fVar31;
									fVar27 = uStack_c8._4_4_;
								}
								lVar12 = ((long)(int)uVar11 * 2 + (long)(int)uVar11) * 4;
								do {
									pUVar6 = this.verts;
									if (pUVar6 == null) goto LAB_027a8bcc;
									uVar1 = (uint)pUVar6.Length;
									if (((ulong)uVar1 <= (ulong)(lVar23 + lVar15)) || (uVar13 = uVar11 + (int)lVar15, uVar1 <= uVar13)) goto LAB_027a8bc8;
									uVar32 = *(undefined4 *)((long)&pUVar6[0].z + lVar17 + lVar20);
									lVar4 = lVar17 + lVar12;
									*(undefined8 *)((long)&pUVar6[0].x + lVar4) = *(undefined8 *)((long)&pUVar6[0].x + lVar17 + lVar20);
									*(undefined4 *)((long)&pUVar6[0].z + lVar4) = uVar32;
									pUVar6 = this.normals;
									if (pUVar6 == null) goto LAB_027a8bcc;
									if ((uint)pUVar6.Length <= uVar13) goto LAB_027a8bc8;
									lVar4 = lVar17 + lVar12;
									lVar17 = lVar17 + 0xc;
									lVar15 = lVar15 + 1;
									*(float *)((long)&pUVar6[0].x + lVar4) = fVar29;
									*(float *)((long)&pUVar6[0].y + lVar4) = fVar25;
									*(float *)((long)&pUVar6[0].z + lVar4) = fVar27;
								} while (lVar17 != 0x30);
							}
							lVar23 = lVar23 + 4;
							lVar20 = lVar20 + 0x30;
							uVar16 = uVar39;
						} while (uVar39 != 10);
						lStack_f8 = lStack_f8 + 1;
						lVar19 = lVar19 + 0x30;
						lVar24 = lVar24 + 0x240;
					} while (lStack_f8 != 8);
					if (this.mesh != null) {
						UnityEngine_Mesh.set_vertices(this.mesh,this.verts);
						if (this.mesh != null) {
							UnityEngine_Mesh.set_normals(this.mesh,this.normals);
							pUVar6 = this.p;
							if (pUVar6 != null) {
								iVar9 = (int)pUVar6.Length;
								if (iVar9 == 0) {
		LAB_027a8bc8:
									ThrowIndexOutOfRangeException();
								}
								uVar39._0_4_ = pUVar6[0].x;
								uVar39._4_4_ = pUVar6[0].y;
								fVar44 = pUVar6[0].z;
								uVar16 = uVar39;
								fVar37 = fVar44;
								if (1 < iVar9) {
									lVar19 = (pUVar6.Length & 0xffffffff) - 1;
									pfVar8 = &pUVar6[1].z;
									do {
										uVar26._0_4_ = ((pfVar8 + -2)).x;
										uVar26._4_4_ = ((pfVar8 + -2)).y;
										fVar28 = *pfVar8;
										if (fVar28 <= fVar37) {
											fVar37 = fVar28;
										}
										uVar16 = uVar16 ^ (uVar16 ^ uVar26) & ~CONCAT44(-(uint)((float)(uVar16 >> 0x20) < (float)uVar26._4_4_),-(uint)((float)uVar16 < (float)(undefined4)uVar26));
										uVar39 = uVar39 ^ (uVar39 ^ uVar26) & ~CONCAT44(-(uint)((float)uVar26._4_4_ < (float)(uVar39 >> 0x20)),-(uint)((float)(undefined4)uVar26 < (float)uVar39));
										if (fVar44 <= fVar28) {
											fVar44 = fVar28;
										}
										lVar19 = lVar19 + -1;
										pfVar8 = pfVar8 + 3;
									} while (lVar19 != 0);
								}
								__this_00 = this.mesh;
								if (__this_00 != null) {
									pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar28 = (float)(uVar39 >> 0x20);
									fVar30 = (float)(uVar16 >> 0x20);
									uVar50 = (pUVar5.oneVector).x;
									uVar51 = (pUVar5.oneVector).y;
									UStack_b8.m_Center.y = (fVar28 + fVar30) * 0.5;
									UStack_b8.m_Center.x = ((float)uVar39 + (float)uVar16) * 0.5;
									UStack_b8.m_Center.z = (fVar44 + fVar37) * 0.5;
									UStack_b8.m_Extents.z = ((fVar44 - fVar37) + (pUVar5.oneVector).z * 0.026) * 0.5;
									UStack_b8.m_Extents.x = (((float)uVar39 - (float)uVar16) + (float)uVar50 * 0.026) * 0.5;
									UStack_b8.m_Extents.y = ((fVar28 - fVar30) + (float)uVar51 * 0.026) * 0.5;
									UnityEngine_Mesh.set_bounds(__this_00,&UStack_b8);
									return;
								}
							}
						}
					}
		LAB_027a8bcc:
					ThrowNullReferenceException();
				}
			} while( true );
		}
		LAB_027a83f4:
		ThrowNullReferenceException();
	}

	public void Unfreeze()
	{
		this.frozen = false;
		this.stillFrames = 0;
		this.simTime = 0.0;
		return;
	}

	public void SetGround(Vector3 point, Vector3 normal)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar3 = normal.z;
		fVar4 = normal.y;
		fVar5 = normal.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
			method = extraout_x1_00;
		}
		fVar2 = SQRT(fVar3 * fVar3 + fVar5 * fVar5 + fVar4 * fVar4);
		if (fVar2 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = (pUVar1.zeroVector).x;
			fVar4 = (pUVar1.zeroVector).y;
			fVar3 = (pUVar1.zeroVector).z;
		}
		else {
			fVar5 = fVar5 / fVar2;
			fVar4 = fVar4 / fVar2;
			fVar3 = fVar3 / fVar2;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		fVar2 = SQRT(fVar3 * fVar3 + fVar5 * fVar5 + fVar4 * fVar4);
		if (fVar2 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = (pUVar1.zeroVector).x;
			fVar4 = (pUVar1.zeroVector).y;
			fVar3 = (pUVar1.zeroVector).z;
		}
		else {
			fVar5 = fVar5 / fVar2;
			fVar4 = fVar4 / fVar2;
			fVar3 = fVar3 / fVar2;
		}
		(this.ground).m_Normal.x = fVar5;
		(this.ground).m_Normal.y = fVar4;
		(this.ground).m_Normal.z = fVar3;
		(this.ground).m_Distance = -(point.z * fVar3 + point.x * fVar5 + point.y * fVar4);
		this.groundOn = true;
		return;
	}

	public void SetCrateBox(Matrix4x4 worldToCrate, Vector3 half, bool on)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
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
		UnityEngine_Matrix4x4_o aUStack_b0 [2];

		fVar4 = worldToCrate.m22;
		fVar5 = worldToCrate.m32;
		fVar6 = worldToCrate.m02;
		fVar7 = worldToCrate.m12;
		fVar1 = worldToCrate.m33;
		fVar2 = worldToCrate.m03;
		fVar3 = worldToCrate.m13;
		fVar12 = worldToCrate.m20;
		fVar13 = worldToCrate.m30;
		fVar14 = worldToCrate.m00;
		fVar15 = worldToCrate.m10;
		fVar8 = worldToCrate.m21;
		fVar9 = worldToCrate.m31;
		fVar10 = worldToCrate.m01;
		fVar11 = worldToCrate.m11;
		(this.crateToLocal).m23 = worldToCrate.m23;
		(this.crateToLocal).m33 = fVar1;
		(this.crateToLocal).m03 = fVar2;
		(this.crateToLocal).m13 = fVar3;
		(this.crateToLocal).m22 = fVar4;
		(this.crateToLocal).m32 = fVar5;
		(this.crateToLocal).m02 = fVar6;
		(this.crateToLocal).m12 = fVar7;
		(this.crateToLocal).m21 = fVar8;
		(this.crateToLocal).m31 = fVar9;
		(this.crateToLocal).m01 = fVar10;
		(this.crateToLocal).m11 = fVar11;
		(this.crateToLocal).m20 = fVar12;
		(this.crateToLocal).m30 = fVar13;
		(this.crateToLocal).m00 = fVar14;
		(this.crateToLocal).m10 = fVar15;
		UnityEngine_Matrix4x4.get_inverse(aUStack_b0,worldToCrate);
		(this.crateToWorld).m23 = aUStack_b0[0].m23;
		(this.crateToWorld).m33 = aUStack_b0[0].m33;
		(this.crateToWorld).m03 = aUStack_b0[0].m03;
		(this.crateToWorld).m13 = aUStack_b0[0].m13;
		(this.crateToWorld).m22 = aUStack_b0[0].m22;
		(this.crateToWorld).m32 = aUStack_b0[0].m32;
		(this.crateToWorld).m02 = aUStack_b0[0].m02;
		(this.crateToWorld).m12 = aUStack_b0[0].m12;
		(this.crateToWorld).m21 = aUStack_b0[0].m21;
		(this.crateToWorld).m31 = aUStack_b0[0].m31;
		(this.crateToWorld).m01 = aUStack_b0[0].m01;
		(this.crateToWorld).m11 = aUStack_b0[0].m11;
		(this.crateToWorld).m20 = aUStack_b0[0].m20;
		(this.crateToWorld).m30 = aUStack_b0[0].m30;
		(this.crateToWorld).m00 = aUStack_b0[0].m00;
		(this.crateToWorld).m10 = aUStack_b0[0].m10;
		(this.crateHalf).x = half.x;
		(this.crateHalf).y = half.y;
		(this.crateHalf).z = half.z;
		this.crateBoxOn = on;
		return;
	}

	public void SetFootprint(Matrix4x4 worldToCrate, Vector3 half, float raise, bool on)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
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

		fVar13 = worldToCrate.m20;
		fVar14 = worldToCrate.m30;
		fVar15 = worldToCrate.m00;
		fVar16 = worldToCrate.m10;
		fVar9 = worldToCrate.m21;
		fVar10 = worldToCrate.m31;
		fVar11 = worldToCrate.m01;
		fVar12 = worldToCrate.m11;
		fVar5 = worldToCrate.m22;
		fVar6 = worldToCrate.m32;
		fVar7 = worldToCrate.m02;
		fVar8 = worldToCrate.m12;
		fVar1 = worldToCrate.m23;
		fVar2 = worldToCrate.m33;
		fVar3 = worldToCrate.m03;
		fVar4 = worldToCrate.m13;
		(this.footprintHalf).y = half.y;
		(this.footprintHalf).z = half.z;
		this.footprintRaise = raise;
		(this.footprintHalf).x = half.x;
		(this.crateToLocal).m23 = fVar1;
		(this.crateToLocal).m33 = fVar2;
		(this.crateToLocal).m03 = fVar3;
		(this.crateToLocal).m13 = fVar4;
		(this.crateToLocal).m22 = fVar5;
		(this.crateToLocal).m32 = fVar6;
		(this.crateToLocal).m02 = fVar7;
		(this.crateToLocal).m12 = fVar8;
		(this.crateToLocal).m21 = fVar9;
		(this.crateToLocal).m31 = fVar10;
		(this.crateToLocal).m01 = fVar11;
		(this.crateToLocal).m11 = fVar12;
		(this.crateToLocal).m20 = fVar13;
		(this.crateToLocal).m30 = fVar14;
		(this.crateToLocal).m00 = fVar15;
		(this.crateToLocal).m10 = fVar16;
		this.footprintOn = on;
		return;
	}

	public bool Step(Vector3[] crateEnds, Vector3[] farEnds, float dt, bool mayFreeze)
	{
		float *pfVar1;
		float *pfVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		long lVar4;
		long lVar5;
		ulong uVar6;
		ulong uVar7;
		ulong uVar8;
		ulong uVar9;
		long lVar10;
		UnityEngine_Vector3_array *pUVar11;
		UnityEngine_Vector3_array *pUVar12;
		int iVar13;
		long lVar14;
		float fVar15;
		undefined8 uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		undefined8 uVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;

		if (this.frozen != false) {
			return false;
		}
		if (dt < 0.001) {
			dt = 0.001;
		}
		this.simTime = dt + this.simTime;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar24 = UnityEngine_Physics.get_gravity();
		fVar17 = dt * dt;
		fVar15 = (float)func_0x05699ba0(0x3f7c28f6,dt * 90.0);
		lVar4 = 0;
		uVar8 = 1;
		uVar6 = 0;
		do {
			lVar10 = 0;
			uVar9 = uVar6 * 10;
			uVar7 = uVar8;
			do {
				pUVar11 = this.p;
				if (pUVar11 == null) goto LAB_027a93e4;
				if ((uint)pUVar11.Length <= uVar7) goto LAB_027a93e8;
				pUVar12 = this.prev;
				if (pUVar12 == null) goto LAB_027a93e4;
				if ((uint)pUVar12.Length <= uVar7) goto LAB_027a93e8;
				uVar16 = *(undefined8 *)((long)&pUVar11[1].x + lVar10 + lVar4);
				fVar18 = *(float *)((long)&pUVar11[1].z + lVar10 + lVar4);
				lVar14 = lVar10 + lVar4;
				uVar21 = *(undefined8 *)((long)&pUVar12[1].x + lVar14);
				fVar23 = *(float *)((long)&pUVar12[1].z + lVar14);
				*(undefined8 *)((long)&pUVar12[1].x + lVar14) = uVar16;
				*(float *)((long)&pUVar12[1].z + lVar14) = fVar18;
				pUVar11 = this.p;
				if (pUVar11 == null) goto LAB_027a93e4;
				if ((uint)pUVar11.Length <= uVar7) goto LAB_027a93e8;
				fVar19 = (float)((ulong)uVar16 >> 0x20);
				lVar14 = lVar10 + lVar4;
				lVar10 = lVar10 + 0xc;
				uVar7 = uVar7 + 1;
				*(ulong *)((long)&pUVar11[1].x + lVar14) = CONCAT44(UVar24.y * fVar17 + fVar19 + fVar15 * (fVar19 - (float)((ulong)uVar21 >> 0x20)), UVar24.x * fVar17 + (float)uVar16 + fVar15 * ((float)uVar16 - (float)uVar21));
				*(float *)((long)&pUVar11[1].z + lVar14) = fVar17 * UVar24.z + fVar18 + fVar15 * (fVar18 - fVar23);
			} while (lVar10 != 0x60);
			pUVar11 = this.p;
			if (pUVar11 == null) goto LAB_027a93e4;
			if ((uint)pUVar11.Length <= uVar9) goto LAB_027a93e8;
			pUVar12 = this.prev;
			if (pUVar12 == null) goto LAB_027a93e4;
			if ((uint)pUVar12.Length <= uVar9) goto LAB_027a93e8;
			fVar18 = pUVar11[uVar6 * 10].y;
			fVar23 = pUVar11[uVar6 * 10].z;
			pUVar12[uVar6 * 10].x = pUVar11[uVar6 * 10].x;
			pUVar12[uVar6 * 10].y = fVar18;
			pUVar12[uVar6 * 10].z = fVar23;
			if (crateEnds == null) goto LAB_027a93e4;
			if ((uint)crateEnds.Length <= uVar6) goto LAB_027a93e8;
			pUVar11 = this.p;
			if (pUVar11 == null) goto LAB_027a93e4;
			if ((uint)pUVar11.Length <= uVar9) goto LAB_027a93e8;
			fVar18 = crateEnds[uVar6].y;
			fVar23 = crateEnds[uVar6].z;
			pUVar11[uVar6 * 10].x = crateEnds[uVar6].x;
			pUVar11[uVar6 * 10].y = fVar18;
			pUVar11[uVar6 * 10].z = fVar23;
			pUVar11 = this.p;
			if (pUVar11 == null) goto LAB_027a93e4;
			uVar9 = uVar9 + 9;
			if ((uint)pUVar11.Length <= uVar9) goto LAB_027a93e8;
			pUVar12 = this.prev;
			if (pUVar12 == null) goto LAB_027a93e4;
			if ((uint)pUVar12.Length <= uVar9) goto LAB_027a93e8;
			fVar18 = pUVar11[uVar6 * 10 + 9].y;
			fVar23 = pUVar11[uVar6 * 10 + 9].z;
			pUVar12[uVar6 * 10 + 9].x = pUVar11[uVar6 * 10 + 9].x;
			pUVar12[uVar6 * 10 + 9].y = fVar18;
			pUVar12[uVar6 * 10 + 9].z = fVar23;
			if (farEnds == null) goto LAB_027a93e4;
			if ((uint)farEnds.Length <= uVar6) goto LAB_027a93e8;
			pUVar11 = this.p;
			if (pUVar11 == null) goto LAB_027a93e4;
			if ((uint)pUVar11.Length <= uVar9) goto LAB_027a93e8;
			fVar18 = farEnds[uVar6].y;
			fVar23 = farEnds[uVar6].z;
			uVar7 = uVar6 + 1;
			uVar8 = uVar8 + 10;
			lVar4 = lVar4 + 0x78;
			pUVar11[uVar6 * 10 + 9].x = farEnds[uVar6].x;
			pUVar11[uVar6 * 10 + 9].y = fVar18;
			pUVar11[uVar6 * 10 + 9].z = fVar23;
			uVar6 = uVar7;
		} while (uVar7 != 8);
		iVar13 = 0;
		method_00 = extraout_x1;
		do {
			lVar10 = 0;
			lVar4 = 0;
			uVar8 = 1;
			do {
				lVar14 = 0;
				uVar6 = uVar8;
				do {
					pUVar11 = this.p;
					if (pUVar11 == null) goto LAB_027a93e4;
					if ((uint)pUVar11.Length <= uVar6) goto LAB_027a93e8;
					lVar5 = lVar14 + lVar10;
					fVar15 = *(float *)((long)&pUVar11[1].z + lVar5);
					uVar16 = *(undefined8 *)((long)&pUVar11[1].x + lVar5);
					uVar21 = *(undefined8 *)((long)&pUVar11[0].x + lVar5);
					fVar17 = *(float *)((long)&pUVar11[0].z + lVar5);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_01;
					}
					fVar18 = (float)uVar16 - (float)uVar21;
					fVar23 = (float)((ulong)uVar16 >> 0x20) - (float)((ulong)uVar21 >> 0x20);
					fVar15 = fVar15 - fVar17;
					fVar17 = SQRT(fVar18 * fVar18 + fVar23 * fVar23 + fVar15 * fVar15);
					if ((1e-06 <= fVar17) && (fVar17 = (fVar17 - this.segment) / fVar17, 0.0 < fVar17)) {
						pUVar11 = this.p;
						if (pUVar11 == null) goto LAB_027a93e4;
						uVar7 = (ulong)(uint)pUVar11.Length;
						if (lVar14 == 0) {
							if (uVar7 <= uVar6) goto LAB_027a93e8;
							lVar5 = (long)pUVar11.m_Items + lVar10 + -0x20;
							uVar16 = CONCAT44((float)((ulong)*(undefined8 *)(lVar5 + 0x2c) >> 0x20) - fVar23 * fVar17,(float)*(undefined8 *)(lVar5 + 0x2c) - fVar18 * fVar17);
							fVar15 = *(float *)(lVar5 + 0x34) - fVar15 * fVar17;
						}
						else {
							if (uVar7 <= uVar6 - 1) goto LAB_027a93e8;
							lVar5 = lVar14 + lVar10;
							uVar16 = *(undefined8 *)((long)&pUVar11[0].x + lVar5);
							fVar19 = *(float *)((long)&pUVar11[0].z + lVar5);
							fVar20 = (float)uVar16;
							fVar22 = (float)((ulong)uVar16 >> 0x20);
							if (lVar14 == 0x60) {
								*(ulong *)((long)&pUVar11[0].x + lVar5) = CONCAT44(fVar23 * fVar17 + fVar22,fVar18 * fVar17 + fVar20);
								*(float *)((long)&pUVar11[0].z + lVar5) = fVar15 * fVar17 + fVar19;
								break;
							}
							fVar17 = fVar17 * 0.5;
							*(ulong *)((long)&pUVar11[0].x + lVar5) = CONCAT44(fVar23 * fVar17 + fVar22,fVar18 * fVar17 + fVar20);
							*(float *)((long)&pUVar11[0].z + lVar5) = fVar15 * fVar17 + fVar19;
							pUVar11 = this.p;
							if (pUVar11 == null) goto LAB_027a93e4;
							if ((uint)pUVar11.Length <= uVar6) goto LAB_027a93e8;
							lVar5 = (long)pUVar11.m_Items + lVar14 + lVar10 + -0x20;
							uVar16 = CONCAT44((float)((ulong)*(undefined8 *)(lVar5 + 0x2c) >> 0x20) - fVar23 * fVar17,(float)*(undefined8 *)(lVar5 + 0x2c) - fVar18 * fVar17);
							fVar15 = *(float *)(lVar5 + 0x34) - fVar15 * fVar17;
						}
						*(undefined8 *)(lVar5 + 0x2c) = uVar16;
						*(float *)(lVar5 + 0x34) = fVar15;
					}
					lVar14 = lVar14 + 0xc;
					uVar6 = uVar6 + 1;
				} while (lVar14 != 0x6c);
				lVar4 = lVar4 + 1;
				uVar8 = uVar8 + 10;
				lVar10 = lVar10 + 0x78;
			} while (lVar4 != 8);
			Wardraft_Match_ChuteLines.Collide(this,method_00);
			iVar13 = iVar13 + 1;
			method_00 = method_01;
		} while (iVar13 != 6);
		pUVar11 = this.p;
		if (pUVar11 == null) {
		LAB_027a93e4:
			ThrowNullReferenceException();
		}
		uVar3 = (uint)pUVar11.Length;
		if ((long)((ulong)uVar3 << 0x20) < 1) {
			fVar15 = 0.0;
		}
		else {
			lVar4 = 0;
			uVar8 = 0;
			fVar15 = 0.0;
			do {
				if (uVar3 <= uVar8) {
		LAB_027a93e8:
					ThrowIndexOutOfRangeException();
				}
				pUVar12 = this.prev;
				if (pUVar12 == null) goto LAB_027a93e4;
				if ((uint)pUVar12.Length <= uVar8) goto LAB_027a93e8;
				pfVar1 = (float *)((long)&pUVar11[0].x + lVar4);
				uVar16 = *(undefined8 *)((long)&pUVar11[0].y + lVar4);
				pfVar2 = (float *)((long)&pUVar12[0].x + lVar4);
				uVar21 = *(undefined8 *)((long)&pUVar12[0].y + lVar4);
				uVar8 = uVar8 + 1;
				lVar4 = lVar4 + 0xc;
				fVar17 = *pfVar1 - *pfVar2;
				fVar18 = (float)uVar16 - (float)uVar21;
				fVar23 = (float)((ulong)uVar16 >> 0x20) - (float)((ulong)uVar21 >> 0x20);
				fVar17 = fVar17 * fVar17 + fVar18 * fVar18 + fVar23 * fVar23;
				if (fVar17 <= fVar15) {
					fVar17 = fVar15;
				}
				fVar15 = fVar17;
			} while ((long)uVar8 < (long)(int)uVar3);
		}
		Wardraft_Match_ChuteLines.Write(this,method_01);
		if (!mayFreeze) {
			return true;
		}
		if (1.5999998e-07 <= fVar15) {
			this.stillFrames = 0;
		}
		else {
			iVar13 = this.stillFrames + 1;
			this.stillFrames = iVar13;
			if (0x14 < iVar13) goto LAB_027a93ac;
		}
		if (this.simTime <= 12.0) {
			return true;
		}
		LAB_027a93ac:
		this.frozen = true;
		return true;
	}

	public void Settle(Vector3[] crateEnds, Vector3[] farEnds)
	{
		MethodInfo *in_x4;
		int iVar1;

		iVar1 = 0xf0;
		do {
			if (this.frozen != false) break;
			Wardraft_Match_ChuteLines.Step(this,crateEnds,farEnds,0.016666668,true,in_x4);
			iVar1 = iVar1 + -1;
		} while (iVar1 != 0);
		this.frozen = true;
		return;
	}

	private void Collide()
	{
		UnityEngine_Vector3_o *pUVar1;
		long lVar2;
		UnityEngine_Vector3_array *pUVar3;
		long lVar4;
		long lVar5;
		ulong uVar6;
		long lVar7;
		ulong uVar8;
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
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o point;

		fVar19 = 0.0085;
		lVar4 = 0;
		lVar5 = 0;
		uVar6 = 1;
		do {
			lVar7 = 0;
			uVar8 = uVar6;
			do {
				pUVar3 = this.p;
				if (pUVar3 == null) {
		LAB_027a96c8:
					ThrowNullReferenceException();
				}
				if ((uint)pUVar3.Length <= uVar8) {
		LAB_027a96cc:
					ThrowIndexOutOfRangeException();
				}
				lVar2 = lVar7 + lVar4;
				pUVar1 = ((long)&pUVar3[1].x + lVar2);
				fVar16 = pUVar1.x;
				fVar17 = *(float *)((long)&pUVar3[1].y + lVar2);
				fVar18 = *(float *)((long)&pUVar3[1].z + lVar2);
				if (this.crateBoxOn != false) {
					UVar20 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&this.crateToLocal,*pUVar1);
					fVar10 = UVar20.z;
					fVar9 = UVar20.x;
					fVar12 = ((this.crateHalf).x + 0.0065) - ABS(fVar9);
					if (0.0 < fVar12) {
						fVar11 = (this.crateHalf).y;
						fVar13 = (fVar11 + 0.0065) - ABS(UVar20.y - fVar11);
						if ((0.0 < fVar13) && (fVar14 = ((this.crateHalf).z + 0.0065) - ABS(fVar10), 0.0 < fVar14)) {
							fVar16 = UVar20.y - fVar11;
							if ((fVar12 < fVar13) || (fVar14 < fVar13)) {
								if (fVar12 <= fVar14) {
									if (fVar9 < 0.0) {
										fVar12 = -fVar12;
									}
									fVar9 = fVar9 + fVar12;
								}
								else {
									if (fVar10 < 0.0) {
										fVar14 = -fVar14;
									}
									fVar10 = fVar10 + fVar14;
								}
							}
							else {
								if (fVar16 < 0.0) {
									fVar13 = -fVar13;
								}
								fVar16 = fVar16 + fVar13;
							}
							UVar20.y = fVar11 + fVar16;
							UVar20.x = fVar9;
							UVar20.z = fVar10;
							UVar20 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&this.crateToWorld,UVar20);
							fVar18 = UVar20.z;
							fVar17 = UVar20.y;
							fVar16 = UVar20.x;
						}
					}
				}
				if (this.groundOn != false) {
					fVar12 = fVar19;
					if (this.footprintOn != false) {
						point.y = fVar17;
						point.x = fVar16;
						point.z = fVar18;
						UVar20 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&this.crateToLocal,point);
						if ((ABS(UVar20.x) < (this.footprintHalf).x) && (ABS(UVar20.z) < (this.footprintHalf).z)) {
							fVar12 = this.footprintRaise + 0.0085;
						}
					}
					fVar9 = (this.ground).m_Normal.x;
					fVar10 = (this.ground).m_Normal.y;
					fVar13 = (this.ground).m_Normal.z;
					fVar11 = (this.ground).m_Distance + fVar18 * fVar13 + fVar16 * fVar9 + fVar17 * fVar10;
					if (fVar11 < fVar12) {
						pUVar3 = this.prev;
						if (pUVar3 == null) goto LAB_027a96c8;
						if ((uint)pUVar3.Length <= uVar8) goto LAB_027a96cc;
						fVar12 = fVar12 - fVar11;
						lVar2 = lVar7 + lVar4;
						fVar16 = fVar16 + fVar9 * fVar12;
						fVar17 = fVar17 + fVar10 * fVar12;
						fVar18 = fVar18 + fVar13 * fVar12;
						fVar12 = fVar16 - *(float *)((long)&pUVar3[1].x + lVar2);
						fVar11 = fVar17 - *(float *)((long)&pUVar3[1].y + lVar2);
						fVar14 = fVar18 - *(float *)((long)&pUVar3[1].z + lVar2);
						fVar15 = fVar13 * fVar14 + fVar9 * fVar12 + fVar10 * fVar11;
						*(float *)((long)&pUVar3[1].x + lVar2) = fVar16 - (fVar12 - fVar9 * fVar15) * 0.6;
						*(float *)((long)&pUVar3[1].y + lVar2) = fVar17 - (fVar11 - fVar10 * fVar15) * 0.6;
						*(float *)((long)&pUVar3[1].z + lVar2) = fVar18 - (fVar14 - fVar13 * fVar15) * 0.6;
					}
				}
				pUVar3 = this.p;
				if (pUVar3 == null) goto LAB_027a96c8;
				if ((uint)pUVar3.Length <= uVar8) goto LAB_027a96cc;
				lVar2 = lVar7 + lVar4;
				lVar7 = lVar7 + 0xc;
				uVar8 = uVar8 + 1;
				*(float *)((long)&pUVar3[1].x + lVar2) = fVar16;
				*(float *)((long)&pUVar3[1].y + lVar2) = fVar17;
				*(float *)((long)&pUVar3[1].z + lVar2) = fVar18;
			} while (lVar7 != 0x60);
			lVar5 = lVar5 + 1;
			uVar6 = uVar6 + 10;
			lVar4 = lVar4 + 0x78;
			if (lVar5 == 8) {
				return;
			}
		} while( true );
	}

	private void Write()
	{
		uint uVar1;
		UnityEngine_Vector3_o *pUVar2;
		long lVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Vector3_o *pUVar6;
		float *pfVar7;
		int iVar8;
		UnityEngine_Vector3_o *pUVar9;
		UnityEngine_Vector3_array *pUVar10;
		uint uVar11;
		long lVar12;
		uint uVar13;
		int iVar14;
		long lVar15;
		UnityEngine_Mesh_o *__this_00;
		long lVar16;
		long lVar17;
		long lVar18;
		int iVar19;
		long lVar20;
		long lVar21;
		float fVar22;
		ulong uVar23;
		float fVar24;
		float fVar25;
		undefined4 uVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		ulong uVar30;
		float fVar31;
		ulong uVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		long lStack_f8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		UnityEngine_Bounds_o UStack_b8;

		lStack_f8 = 0;
		lVar17 = 0;
		lVar20 = 0;
		do {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar33 = (pUVar4.zeroVector).x;
			fVar34 = (pUVar4.zeroVector).y;
			fVar35 = (pUVar4.zeroVector).z;
			lVar18 = lVar17;
			uVar32 = 0;
			lVar21 = lVar20;
			do {
				pUVar5 = this.p;
				if (pUVar5 == null) goto LAB_027a8bcc;
				uVar11 = (uint)pUVar5.Length;
				iVar19 = (int)uVar32;
				iVar8 = 0;
				if (uVar32 != 0) {
					iVar8 = iVar19 + -1;
				}
				iVar14 = (int)(lStack_f8 * 10);
				uVar1 = iVar8 + iVar14;
				if (uVar11 <= uVar1) goto LAB_027a8bc8;
				uVar30 = uVar32 + 1;
				iVar8 = (int)uVar30;
				if (8 < uVar32) {
					iVar8 = 9;
				}
				uVar13 = iVar8 + iVar14;
				if (uVar11 <= uVar13) goto LAB_027a8bc8;
				pUVar9 = pUVar5.m_Items + (int)uVar1;
				pUVar6 = pUVar5.m_Items + (int)uVar13;
				fVar29 = pUVar6.x - pUVar9.x;
				fVar31 = pUVar6.y - pUVar9.y;
				fStack_c4 = pUVar6.z - pUVar9.z;
				if (fVar29 * fVar29 + fVar31 * fVar31 + fStack_c4 * fStack_c4 < 1e-10) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar29 = (pUVar4.upVector).x;
					fVar31 = (pUVar4.upVector).y;
					fStack_c4 = (pUVar4.upVector).z;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar22 = SQRT(fStack_c4 * fStack_c4 + fVar29 * fVar29 + fVar31 * fVar31);
				if (fVar22 <= 1e-05) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar29 = (pUVar4.zeroVector).x;
					fVar31 = (pUVar4.zeroVector).y;
					fStack_c4 = (pUVar4.zeroVector).z;
					if (uVar32 != 0) goto LAB_027a85f8;
		LAB_027a8664:
					if (0.9 <= ABS(fVar31)) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar6 = &pUVar4.rightVector;
						pUVar9 = &pUVar4.rightVector;
						pUVar2 = &pUVar4.rightVector;
					}
					else {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar6 = &pUVar4.upVector;
						pUVar9 = &pUVar4.upVector;
						pUVar2 = &pUVar4.upVector;
					}
					fVar33 = fVar31 * pUVar2.z - fStack_c4 * pUVar9.y;
					fVar34 = fStack_c4 * pUVar6.x - fVar29 * pUVar2.z;
					fVar35 = fVar29 * pUVar9.y - fVar31 * pUVar6.x;
				}
				else {
					fVar29 = fVar29 / fVar22;
					fVar31 = fVar31 / fVar22;
					fStack_c4 = fStack_c4 / fVar22;
					if (uVar32 == 0) goto LAB_027a8664;
		LAB_027a85f8:
					fVar22 = fVar35 * fStack_c4 + fVar33 * fVar29 + fVar34 * fVar31;
					fVar33 = fVar33 - fVar29 * fVar22;
					fVar34 = fVar34 - fVar31 * fVar22;
					fVar35 = fVar35 - fStack_c4 * fVar22;
				}
				if (fVar33 * fVar33 + fVar34 * fVar34 + fVar35 * fVar35 < 1e-10) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar35 = (pUVar4.rightVector).y;
					fVar34 = (pUVar4.rightVector).z;
					fVar22 = (pUVar4.rightVector).x;
					fVar33 = fVar31 * fVar34 - fStack_c4 * fVar35;
					fVar34 = fStack_c4 * fVar22 - fVar29 * fVar34;
					fVar35 = fVar29 * fVar35 - fVar31 * fVar22;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar22 = SQRT(fVar35 * fVar35 + fVar33 * fVar33 + fVar34 * fVar34);
				if (fVar22 <= 1e-05) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar33 = (pUVar4.zeroVector).x;
					fVar34 = (pUVar4.zeroVector).y;
					fVar35 = (pUVar4.zeroVector).z;
				}
				else {
					fVar33 = fVar33 / fVar22;
					fVar34 = fVar34 / fVar22;
					fVar35 = fVar35 / fVar22;
				}
				lVar16 = 0;
				lVar15 = 0;
				uVar23 = uVar32 + lStack_f8 * 10;
				do {
					fVar22 = (float)(int)lVar15 * 3.1415927;
					func_0x05699b70((fVar22 + fVar22) * 0.25,&fStack_bc,&fStack_c0);
					pUVar5 = this.p;
					if (pUVar5 == null) goto LAB_027a8bcc;
					if ((uint)pUVar5.Length <= uVar23) goto LAB_027a8bc8;
					pUVar10 = this.verts;
					if (pUVar10 == null) goto LAB_027a8bcc;
					if ((ulong)(uint)pUVar10.Length <= (ulong)(lVar21 + lVar15)) goto LAB_027a8bc8;
					fVar27 = pUVar5[uVar23].y;
					fVar28 = pUVar5[uVar23].z;
					fVar22 = fVar33 * fStack_c0 + (fVar31 * fVar35 - fStack_c4 * fVar34) * fStack_bc;
					fVar24 = fVar34 * fStack_c0 + (fStack_c4 * fVar33 - fVar29 * fVar35) * fStack_bc;
					fVar25 = fVar35 * fStack_c0 + (fVar29 * fVar34 - fVar31 * fVar33) * fStack_bc;
					lVar12 = lVar16 + lVar18;
					*(float *)((long)&pUVar10[0].x + lVar12) = fVar22 * 0.0065 + pUVar5[uVar23].x;
					*(float *)((long)&pUVar10[0].y + lVar12) = fVar24 * 0.0065 + fVar27;
					*(float *)((long)&pUVar10[0].z + lVar12) = fVar25 * 0.0065 + fVar28;
					pUVar5 = this.normals;
					if (pUVar5 == null) goto LAB_027a8bcc;
					if ((ulong)(uint)pUVar5.Length <= (ulong)(lVar21 + lVar15)) goto LAB_027a8bc8;
					lVar12 = lVar16 + lVar18;
					lVar16 = lVar16 + 0xc;
					lVar15 = lVar15 + 1;
					*(float *)((long)&pUVar5[0].x + lVar12) = fVar22;
					*(float *)((long)&pUVar5[0].y + lVar12) = fVar24;
					*(float *)((long)&pUVar5[0].z + lVar12) = fVar25;
				} while (lVar16 != 0x30);
				if ((iVar19 == 9) || (iVar19 == 0)) {
					uVar11 = (int)lStack_f8 * 0x30 + 0x28U | (uint)(uVar32 != 0) << 2;
					lVar16 = 0;
					lVar15 = 0;
					fVar25 = -fVar29;
					fVar22 = -fVar31;
					fVar24 = -fStack_c4;
					if (uVar32 != 0) {
						fVar25 = fVar29;
						fVar22 = fVar31;
						fVar24 = fStack_c4;
					}
					lVar12 = ((long)(int)uVar11 * 2 + (long)(int)uVar11) * 4;
					do {
						pUVar5 = this.verts;
						if (pUVar5 == null) goto LAB_027a8bcc;
						uVar1 = (uint)pUVar5.Length;
						if (((ulong)uVar1 <= (ulong)(lVar21 + lVar15)) || (uVar13 = uVar11 + (int)lVar15, uVar1 <= uVar13)) goto LAB_027a8bc8;
						uVar26 = *(undefined4 *)((long)&pUVar5[0].z + lVar16 + lVar18);
						lVar3 = lVar16 + lVar12;
						*(undefined8 *)((long)&pUVar5[0].x + lVar3) = *(undefined8 *)((long)&pUVar5[0].x + lVar16 + lVar18);
						*(undefined4 *)((long)&pUVar5[0].z + lVar3) = uVar26;
						pUVar5 = this.normals;
						if (pUVar5 == null) goto LAB_027a8bcc;
						if ((uint)pUVar5.Length <= uVar13) goto LAB_027a8bc8;
						lVar3 = lVar16 + lVar12;
						lVar16 = lVar16 + 0xc;
						lVar15 = lVar15 + 1;
						*(float *)((long)&pUVar5[0].x + lVar3) = fVar25;
						*(float *)((long)&pUVar5[0].y + lVar3) = fVar22;
						*(float *)((long)&pUVar5[0].z + lVar3) = fVar24;
					} while (lVar16 != 0x30);
				}
				lVar21 = lVar21 + 4;
				lVar18 = lVar18 + 0x30;
				method = extraout_x1_01;
				uVar32 = uVar30;
			} while (uVar30 != 10);
			lStack_f8 = lStack_f8 + 1;
			lVar20 = lVar20 + 0x30;
			lVar17 = lVar17 + 0x240;
		} while (lStack_f8 != 8);
		if (this.mesh != null) {
			UnityEngine_Mesh.set_vertices(this.mesh,this.verts);
			if (this.mesh != null) {
				UnityEngine_Mesh.set_normals(this.mesh,this.normals);
				pUVar5 = this.p;
				if (pUVar5 != null) {
					iVar8 = (int)pUVar5.Length;
					if (iVar8 == 0) {
		LAB_027a8bc8:
						ThrowIndexOutOfRangeException();
					}
					uVar30._0_4_ = pUVar5[0].x;
					uVar30._4_4_ = pUVar5[0].y;
					fVar34 = pUVar5[0].z;
					uVar32 = uVar30;
					fVar33 = fVar34;
					if (1 < iVar8) {
						lVar20 = (pUVar5.Length & 0xffffffff) - 1;
						pfVar7 = &pUVar5[1].z;
						do {
							uVar23._0_4_ = ((pfVar7 + -2)).x;
							uVar23._4_4_ = ((pfVar7 + -2)).y;
							fVar35 = *pfVar7;
							if (fVar35 <= fVar33) {
								fVar33 = fVar35;
							}
							uVar32 = uVar32 ^ (uVar32 ^ uVar23) & ~CONCAT44(-(uint)((float)(uVar32 >> 0x20) < (float)uVar23._4_4_), -(uint)((float)uVar32 < (float)(undefined4)uVar23));
							uVar30 = uVar30 ^ (uVar30 ^ uVar23) & ~CONCAT44(-(uint)((float)uVar23._4_4_ < (float)(uVar30 >> 0x20)), -(uint)((float)(undefined4)uVar23 < (float)uVar30));
							if (fVar34 <= fVar35) {
								fVar34 = fVar35;
							}
							lVar20 = lVar20 + -1;
							pfVar7 = pfVar7 + 3;
						} while (lVar20 != 0);
					}
					__this_00 = this.mesh;
					if (__this_00 != null) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar35 = (float)(uVar30 >> 0x20);
						fVar29 = (float)(uVar32 >> 0x20);
						uVar36 = (pUVar4.oneVector).x;
						uVar37 = (pUVar4.oneVector).y;
						UStack_b8.m_Center.y = (fVar35 + fVar29) * 0.5;
						UStack_b8.m_Center.x = ((float)uVar30 + (float)uVar32) * 0.5;
						UStack_b8.m_Center.z = (fVar34 + fVar33) * 0.5;
						UStack_b8.m_Extents.z = ((fVar34 - fVar33) + (pUVar4.oneVector).z * 0.026) * 0.5;
						UStack_b8.m_Extents.y = ((fVar35 - fVar29) + (float)uVar37 * 0.026) * 0.5;
						UStack_b8.m_Extents.x = (((float)uVar30 - (float)uVar32) + (float)uVar36 * 0.026) * 0.5;
						UnityEngine_Mesh.set_bounds(__this_00,&UStack_b8);
						return;
					}
				}
			}
		}
		LAB_027a8bcc:
		ThrowNullReferenceException();
	}
}

