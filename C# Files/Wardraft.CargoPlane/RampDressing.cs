// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
[DefaultExecutionOrder(100)]
public sealed class RampDressing : MonoBehaviour // TypeDefIndex: 322
{
	// Fields
	public Transform ramp; // 0x20
	[Tooltip("The 2 wall pins (plane space = this object's parent space) the arm bodies turn on.")]
	public Vector3[] armTop; // 0x28
	[Tooltip("The 2 clevis pins on the ramp (ramp-local).")]
	public Vector3[] armBottom; // 0x30
	[Tooltip("Piece meshes: origin = its own pin, +Z = toward the other pin.")]
	public Mesh bodyPiece; // 0x38
	[Tooltip("Piece meshes: origin = its own pin, +Z = toward the other pin.")]
	public Mesh rodPiece; // 0x40
	public MeshFilter armsFilter; // 0x48
	public Transform[] bodyHolders; // 0x50
	public Transform[] rodHolders; // 0x58
	[Tooltip("Dressing meshes whose seam-glow vertices (colour = glowColor) fade with the openness.")]
	public MeshFilter[] glowFilters; // 0x60
	public Color glowColor; // 0x68
	[Tooltip("Openness (0..1) at which the seam glow is gone.")]
	public float glowGoneAt; // 0x78
	[Tooltip("Every moving dressing collider (never pushes the player's head / body).")]
	public Collider[] noBodyPush; // 0x80
	private Mesh armsMesh; // 0x88
	private Vector3[] bodyV; // 0x90
	private Vector3[] bodyN; // 0x98
	private Vector3[] rodV; // 0xA0
	private Vector3[] rodN; // 0xA8
	private Vector3[] outV; // 0xB0
	private Vector3[] outN; // 0xB8
	private Quaternion lastRot; // 0xC0
	private Vector3 lastPos; // 0xD0
	private bool posed; // 0xDC
	private Mesh[] glowMeshes; // 0xE0
	private int[][] glowIdx; // 0xE8
	private float[][] glowBase; // 0xF0
	private Color[][] glowCols; // 0xF8
	private float lastGlow; // 0x100
	private Player ignoredFor; // 0x108
	private float nextIgnore; // 0x110
	[CompilerGenerated]
	private int <Poses>k__BackingField; // 0x114
	[CompilerGenerated]
	private float <GlowNow>k__BackingField; // 0x118

	// Properties
	public int Poses { get; set; }
	public float GlowNow { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_Poses()
	{
		return this._Poses_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Poses(int value)
	{
		this._Poses_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_GlowNow()
	{
		return this._GlowNow_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GlowNow(float value)
	{
		this._GlowNow_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		int *piVar1;
		UnityEngine_Color_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		MethodInfo *pMVar6;
		bool bVar7;
		uint uVar8;
		UnityEngine_Vector3_array *pUVar9;
		UnityEngine_Vector2_array *value;
		UnityEngine_Color_array *pUVar10;
		System_Int32_array *pSVar11;
		System_Int32_array *pSVar12;
		System_Int32_array *value_00;
		UnityEngine_Vector2_array *pUVar13;
		UnityEngine_Vector2_array *pUVar14;
		UnityEngine_Color_array *pUVar15;
		UnityEngine_Color_array *pUVar16;
		UnityEngine_Mesh_array *pUVar17;
		System_Int32_array_array *pSVar18;
		System_Single_array_array *pSVar19;
		UnityEngine_Color_array_array *pUVar20;
		UnityEngine_Object_o *pUVar21;
		UnityEngine_Mesh_o *pUVar22;
		UnityEngine_Object_o *__this_00;
		System_String_o *pSVar23;
		System_Collections_Generic_List_int__o *__this_01;
		System_Single_array *pSVar24;
		MethodInfo *extraout_x1;
		ulong uVar25;
		ulong uVar26;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		int iVar27;
		long lVar28;
		long lVar29;
		uint uVar30;
		int iVar31;
		int iVar32;
		ulong uVar33;
		UnityEngine_MeshFilter_array *pUVar34;
		long lVar35;
		long lVar36;
		int iVar37;
		UnityEngine_Object_o *pUVar38;
		UnityEngine_Vector3_array **ppUVar39;
		UnityEngine_Vector3_array **ppUVar40;
		UnityEngine_Mesh_array **ppUVar41;
		System_Int32_array_array **ppSVar42;
		UnityEngine_Color_array_array **ppUVar43;
		int iVar44;
		ulong uVar45;
		float *pfVar46;
		System_Single_array_array **ppSVar47;
		UnityEngine_Mesh_o **ppUVar48;

		pUVar38 = this.bodyPiece;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar38,null);
		if (bVar7) {
			pUVar38 = this.rodPiece;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar38,null);
			if (bVar7) {
				pUVar38 = this.armsFilter;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar38,null);
				if (bVar7) {
					if (this.bodyPiece == null) goto LAB_02cd8238;
					bVar7 = UnityEngine_Mesh.get_isReadable(this.bodyPiece);
					if (bVar7) {
						if (this.rodPiece == null) goto LAB_02cd8238;
						bVar7 = UnityEngine_Mesh.get_isReadable(this.rodPiece);
						if (bVar7) {
							if (this.bodyPiece == null) goto LAB_02cd8238;
							pUVar9 = UnityEngine_Mesh.get_vertices(this.bodyPiece);
							this.bodyV = pUVar9;
							func_0x026009b8(&this.bodyV,pUVar9);
							if (this.bodyPiece == null) goto LAB_02cd8238;
							pUVar9 = UnityEngine_Mesh.get_normals(this.bodyPiece);
							this.bodyN = pUVar9;
							func_0x026009b8(&this.bodyN,pUVar9);
							if (this.rodPiece == null) goto LAB_02cd8238;
							pUVar9 = UnityEngine_Mesh.get_vertices(this.rodPiece);
							ppUVar39 = &this.rodV;
							*ppUVar39 = pUVar9;
							func_0x026009b8(ppUVar39,pUVar9);
							if (this.rodPiece == null) goto LAB_02cd8238;
							pUVar9 = UnityEngine_Mesh.get_normals(this.rodPiece);
							this.rodN = pUVar9;
							func_0x026009b8(&this.rodN,pUVar9);
							if ((this.bodyV == null) || (*ppUVar39 == null)) goto LAB_02cd8238;
							uVar33 = this.bodyV.Length;
							uVar45 = (*ppUVar39).Length;
							iVar31 = (int)uVar33;
							iVar44 = (int)uVar45;
							pUVar9 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(iVar44 + iVar31) * 2);
							ppUVar39 = &this.outV;
							*ppUVar39 = pUVar9;
							func_0x026009b8(ppUVar39,pUVar9);
							if (*ppUVar39 == null) goto LAB_02cd8238;
							pUVar9 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(int)(*ppUVar39).Length);
							ppUVar40 = &this.outN;
							*ppUVar40 = pUVar9;
							func_0x026009b8(ppUVar40,pUVar9);
							if (this.outV == null) goto LAB_02cd8238;
							value =  func_0x02600adc(UnityEngine_Vector2_.TypeInfo,(int)this.outV.Length);
							if (*ppUVar39 == null) goto LAB_02cd8238;
							pUVar10 =  func_0x02600adc(UnityEngine_Color_.TypeInfo,(int)(*ppUVar39).Length);
							if (this.bodyPiece == null) goto LAB_02cd8238;
							pSVar11 = UnityEngine_Mesh.get_triangles(this.bodyPiece);
							if (((this.rodPiece == null) || (pSVar12 = UnityEngine_Mesh.get_triangles(this.rodPiece), pSVar11 == null)) || (pSVar12 == null)) goto LAB_02cd8238;
							value_00 =  func_0x02600adc(int___TypeInfo, ((int)pSVar12.Length + (int)pSVar11.Length) * 2);
							if (this.bodyPiece == null) goto LAB_02cd8238;
							pUVar13 = UnityEngine_Mesh.get_uv(this.bodyPiece);
							if (this.rodPiece == null) goto LAB_02cd8238;
							pUVar14 = UnityEngine_Mesh.get_uv(this.rodPiece);
							if (this.bodyPiece == null) goto LAB_02cd8238;
							pUVar15 = UnityEngine_Mesh.get_colors(this.bodyPiece);
							if (this.rodPiece == null) goto LAB_02cd8238;
							pUVar16 = UnityEngine_Mesh.get_colors(this.rodPiece);
							lVar35 = 0;
							lVar36 = 0;
							iVar32 = 0;
							iVar37 = 0;
							uVar8 = iVar31 << 1;
							do {
								if (0 < iVar31) {
									if (pUVar13 == null) goto LAB_02cd8238;
									uVar25 = 0;
									lVar28 = lVar35;
									do {
										if ((uint)pUVar13.Length <= uVar25) goto LAB_02cd825c;
										if (value == null) goto LAB_02cd8238;
										if ((ulong)(uint)value.Length <= lVar36 + uVar25) goto LAB_02cd825c;
										lVar29 = lVar28 >> 0x20;
										value[lVar29] = pUVar13[uVar25];
										if (pUVar15 == null) goto LAB_02cd8238;
										if ((uint)pUVar15.Length <= uVar25) goto LAB_02cd825c;
										if (pUVar10 == null) goto LAB_02cd8238;
										if ((ulong)(uint)pUVar10.Length <= lVar36 + uVar25) goto LAB_02cd825c;
										pUVar2 = pUVar15.m_Items + uVar25;
										fVar3 = pUVar2.a;
										fVar4 = pUVar2.r;
										fVar5 = pUVar2.g;
										uVar25 = uVar25 + 1;
										lVar28 = lVar28 + 0x100000000;
										pUVar10[lVar29].b = pUVar2.b;
										pUVar10[lVar29].a = fVar3;
										pUVar10[lVar29].r = fVar4;
										pUVar10[lVar29].g = fVar5;
									} while ((uVar33 & 0xffffffff) != uVar25);
								}
								uVar25 = pSVar11.Length;
								iVar27 = (int)uVar25;
								if (0 < iVar27) {
									uVar26 = 0;
									do {
										if ((uVar25 & 0xffffffff) <= uVar26) goto LAB_02cd825c;
										if (value_00 == null) goto LAB_02cd8238;
										uVar30 = iVar32 + (int)uVar26;
										if ((uint)value_00.Length <= uVar30) goto LAB_02cd825c;
										piVar1 = pSVar11.m_Items + uVar26;
										uVar26 = uVar26 + 1;
										value_00[(int)uVar30] = *piVar1 + (int)lVar36;
									} while ((long)uVar26 < (long)iVar27);
									iVar32 = iVar32 + (int)uVar26;
								}
								iVar37 = iVar37 + 1;
								lVar36 = lVar36 + (uVar33 & 0xffffffff);
								lVar35 = lVar35 + (uVar33 << 0x20);
							} while (iVar37 != 2);
							iVar31 = 0;
							do {
								if (0 < iVar44) {
									if (pUVar14 == null) goto LAB_02cd8238;
									uVar33 = 0;
									lVar36 = (ulong)uVar8 << 0x20;
									do {
										if ((uint)pUVar14.Length <= uVar33) goto LAB_02cd825c;
										if (value == null) goto LAB_02cd8238;
										uVar25 = uVar8 + uVar33;
										if ((uint)value.Length <= uVar25) goto LAB_02cd825c;
										lVar35 = lVar36 >> 0x20;
										value[lVar35] = pUVar14[uVar33];
										if (pUVar16 == null) goto LAB_02cd8238;
										if ((uint)pUVar16.Length <= uVar33) goto LAB_02cd825c;
										if (pUVar10 == null) goto LAB_02cd8238;
										if ((uint)pUVar10.Length <= uVar25) goto LAB_02cd825c;
										pUVar2 = pUVar16.m_Items + uVar33;
										fVar3 = pUVar2.a;
										fVar4 = pUVar2.r;
										fVar5 = pUVar2.g;
										uVar33 = uVar33 + 1;
										lVar36 = lVar36 + 0x100000000;
										pUVar10[lVar35].b = pUVar2.b;
										pUVar10[lVar35].a = fVar3;
										pUVar10[lVar35].r = fVar4;
										pUVar10[lVar35].g = fVar5;
									} while ((uVar45 & 0xffffffff) != uVar33);
								}
								uVar33 = pSVar12.Length;
								iVar37 = (int)uVar33;
								if (0 < iVar37) {
									uVar25 = 0;
									do {
										if ((uVar33 & 0xffffffff) <= uVar25) goto LAB_02cd825c;
										if (value_00 == null) goto LAB_02cd8238;
										uVar30 = iVar32 + (int)uVar25;
										if ((uint)value_00.Length <= uVar30) goto LAB_02cd825c;
										piVar1 = pSVar12.m_Items + uVar25;
										uVar25 = uVar25 + 1;
										value_00[(int)uVar30] = *piVar1 + uVar8;
									} while ((long)uVar25 < (long)iVar37);
									iVar32 = iVar32 + (int)uVar25;
								}
								iVar31 = iVar31 + 1;
								uVar8 = uVar8 + iVar44;
							} while (iVar31 != 2);
							pUVar38 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
							UnityEngine_Mesh.ctor(pUVar38);
							if (pUVar38 == null) goto LAB_02cd8238;
							UnityEngine_Object.set_name(pUVar38,"RampArms (runtime)");
							ppUVar48 = &this.armsMesh;
							*ppUVar48 = pUVar38;
							func_0x026009b8(ppUVar48,pUVar38);
							if (*ppUVar48 == null) goto LAB_02cd8238;
							UnityEngine_Mesh.MarkDynamic(*ppUVar48);
							if (*ppUVar48 == null) goto LAB_02cd8238;
							UnityEngine_Mesh.set_vertices(*ppUVar48,*ppUVar39);
							if (*ppUVar48 == null) goto LAB_02cd8238;
							UnityEngine_Mesh.set_normals(*ppUVar48,*ppUVar40);
							if (*ppUVar48 == null) goto LAB_02cd8238;
							UnityEngine_Mesh.set_uv(*ppUVar48,value);
							if (*ppUVar48 == null) goto LAB_02cd8238;
							UnityEngine_Mesh.set_colors(*ppUVar48,pUVar10);
							if (*ppUVar48 == null) goto LAB_02cd8238;
							UnityEngine_Mesh.set_triangles(*ppUVar48,value_00);
							if (this.armsFilter == null) goto LAB_02cd8238;
							UnityEngine_MeshFilter.set_sharedMesh(this.armsFilter,*ppUVar48);
						}
					}
				}
			}
		}
		if (this.glowFilters == null) {
			return;
		}
		pUVar17 =  func_0x02600adc(UnityEngine_Mesh_.TypeInfo,(int)this.glowFilters.Length);
		ppUVar41 = &this.glowMeshes;
		*ppUVar41 = pUVar17;
		func_0x026009b8(ppUVar41,pUVar17);
		if (this.glowFilters != null) {
			pSVar18 =  func_0x02600adc(int___.TypeInfo,(int)this.glowFilters.Length);
			ppSVar42 = &this.glowIdx;
			*ppSVar42 = pSVar18;
			func_0x026009b8(ppSVar42,pSVar18);
			if (this.glowFilters != null) {
				pSVar19 =  func_0x02600adc(float___.TypeInfo,(int)this.glowFilters.Length);
				ppSVar47 = &this.glowBase;
				*ppSVar47 = pSVar19;
				func_0x026009b8(ppSVar47,pSVar19);
				if (this.glowFilters != null) {
					pUVar20 =  func_0x02600adc(UnityEngine_Color_____TypeInfo, (int)this.glowFilters.Length);
					ppUVar43 = &this.glowCols;
					*ppUVar43 = pUVar20;
					func_0x026009b8(ppUVar43,pUVar20);
					pUVar34 = this.glowFilters;
					if (pUVar34 != null) {
						uVar33 = 0;
						do {
							uVar8 = (uint)pUVar34.Length;
							if ((long)(int)uVar8 <= (long)uVar33) {
								return;
							}
							if (uVar8 <= uVar33) goto LAB_02cd825c;
							pUVar38 = pUVar34[uVar33];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Equality(pUVar38,null);
							if (!bVar7) {
								if (pUVar38 == null) break;
								pUVar21 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar7 = UnityEngine_Object.op_Equality(pUVar21,null);
								if (!bVar7) {
									pUVar22 = UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
									if (pUVar22 == null) break;
									bVar7 = UnityEngine_Mesh.get_isReadable(pUVar22);
									if (bVar7) {
										pUVar22 = UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										pUVar21 =  UnityEngine_Object.Instantiate<object>(pUVar22,  Method_UnityEngine_Object_Instantiate<Mesh>__);
										__this_00 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
										if (__this_00 == null) break;
										pSVar23 = UnityEngine_Object.get_name(__this_00);
										pSVar23 = System_String.Concat(pSVar23," (runtime)");
										if (pUVar21 == null) break;
										UnityEngine_Object.set_name(pUVar21,pSVar23);
										pUVar10 = UnityEngine_Mesh.get_colors(pUVar21);
										__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
										System_Collections_Generic_List<int>.ctor(__this_01,  Method_System_Collections_Generic_List<int>__ctor__);
										if (pUVar10 == null) break;
										if (0 < (int)pUVar10.Length) {
											uVar45 = 0;
											uVar25 = pUVar10.Length & 0xffffffff;
											pfVar46 = &pUVar10[0].a;
											method_00 = extraout_x1_00;
											do {
												if (uVar25 <= uVar45) goto LAB_02cd825c;
												bVar7 = Wardraft_CargoPlane_RampDressing.IsGlow(this,*(pfVar46 + -3),method_00);
												pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
												method_00 = extraout_x1_01;
												if (bVar7) {
													if (__this_01 == null) goto LAB_02cd8238;
													pSVar11 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar11 == null) goto LAB_02cd8238;
													uVar8 = __this_01._size;
													if (uVar8 < (uint)pSVar11.Length) {
														__this_01._size = uVar8 + 1;
														pSVar11[(int)uVar8] = (int)uVar45;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(__this_01,(int)uVar45, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
														method_00 = extraout_x1_02;
													}
												}
												uVar8 = (uint)pUVar10.Length;
												uVar25 = (ulong)uVar8;
												uVar45 = uVar45 + 1;
												pfVar46 = pfVar46 + 4;
											} while ((long)uVar45 < (long)(int)uVar8);
										}
										if (__this_01 == null) break;
										if (__this_01._size == 0) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.Destroy(pUVar21);
										}
										else {
											pUVar17 = *ppUVar41;
											if (pUVar17 == null) break;
											if ((uint)pUVar17.Length <= uVar33) {
		LAB_02cd825c:
												ThrowIndexOutOfRangeException();
											}
											pUVar17[uVar33] = pUVar21;
											func_0x026009b8(pUVar17.m_Items + uVar33,pUVar21);
											pSVar18 = *ppSVar42;
											pSVar11 = System_Collections_Generic_List<int>.ToArray(__this_01,  Method_System_Collections_Generic_List<int>_ToArray__);
											if (pSVar18 == null) break;
											if ((uint)pSVar18.Length <= uVar33) goto LAB_02cd825c;
											pSVar18[uVar33] = pSVar11;
											func_0x026009b8();
											pUVar20 = *ppUVar43;
											if (pUVar20 == null) break;
											if ((uint)pUVar20.Length <= uVar33) goto LAB_02cd825c;
											pUVar20[uVar33] = pUVar10;
											func_0x026009b8(pUVar20.m_Items + uVar33,pUVar10);
											pSVar19 = *ppSVar47;
											pSVar24 =  func_0x02600adc(float___TypeInfo,__this_01._size);
											if (pSVar19 == null) break;
											if ((uint)pSVar19.Length <= uVar33) goto LAB_02cd825c;
											pSVar19[uVar33] = pSVar24;
											func_0x026009b8();
											if (0 < __this_01._size) {
												uVar45 = 0;
												do {
													pSVar19 = *ppSVar47;
													if (pSVar19 == null) goto LAB_02cd8238;
													if ((uint)pSVar19.Length <= uVar33) goto LAB_02cd825c;
													pSVar24 = pSVar19[uVar33];
													uVar8 = System_Collections_Generic_List<int>.get_Item(__this_01,(int)uVar45,  Method_System_Collections_Generic_List<int>_get_Item__);
													if ((uint)pUVar10.Length <= uVar8) goto LAB_02cd825c;
													if (pSVar24 == null) goto LAB_02cd8238;
													if ((uint)pSVar24.Length <= uVar45) goto LAB_02cd825c;
													uVar25 = uVar45 + 1;
													pSVar24[uVar45] = pUVar10[(int)uVar8].a;
													uVar45 = uVar25;
												} while ((long)uVar25 < (long)__this_01._size);
											}
											UnityEngine_MeshFilter.set_sharedMesh(pUVar38,pUVar21);
										}
									}
								}
							}
							pUVar34 = this.glowFilters;
							uVar33 = uVar33 + 1;
						} while (pUVar34 != null);
					}
				}
			}
		}
		LAB_02cd8238:
		ThrowNullReferenceException();
	}

	private bool IsGlow(Color c)
	{
		if (((ABS(c.r - (this.glowColor).r) < 0.01) && (ABS(c.g - (this.glowColor).g) < 0.01)) && (ABS(c.b - (this.glowColor).b) < 0.01)) {
			return ABS(c.a - (this.glowColor).a) < 0.01;
		}
		return false;
	}

	private void OnDestroy()
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		ulong uVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Mesh_array *pUVar5;
		ulong uVar6;

		pUVar4 = this.armsMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar2) {
			pUVar4 = this.armsMesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar4);
		}
		pUVar5 = this.glowMeshes;
		if ((pUVar5 != null) && (0 < (int)pUVar5.Length)) {
			uVar6 = 0;
			uVar3 = pUVar5.Length & 0xffffffff;
			do {
				pUVar4 = pUVar5[uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar4);
				}
				uVar1 = (uint)pUVar5.Length;
				uVar3 = (ulong)uVar1;
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		return;
	}

	private void LateUpdate()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		Wardraft_CargoPlane_RampDoor_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *method_02;
		ulong uVar5;
		UnityEngine_Transform_o *x;
		GorillaLocomotion_Player_o *x_00;
		UnityEngine_Object_o *x_01;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Collider_o *pUVar7;
		UnityEngine_Collider_array *pUVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Quaternion_o UVar14;

		x = this.ramp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar4) {
			method_01 = extraout_x1_00;
			if (this.posed != false) {
				if (this.ramp == null) {
		LAB_02cd8590:
					ThrowNullReferenceException();
				}
				UVar14 = UnityEngine_Transform.get_rotation(this.ramp);
				method_01 = extraout_x1_01;
				if ((((UVar14.z == (this.lastRot).z) && (UVar14.x == (this.lastRot).x)) && (UVar14.y == (this.lastRot).y)) && (UVar14.w == (this.lastRot).w)) {
					if (this.ramp == null) goto LAB_02cd8590;
					UVar13 = UnityEngine_Transform.get_position(this.ramp);
					fVar10 = UVar13.x - (this.lastPos).x;
					fVar11 = UVar13.y - (this.lastPos).y;
					fVar12 = UVar13.z - (this.lastPos).z;
					method_01 = extraout_x1_02;
					if (fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11 < 9.9999994e-11) goto LAB_02cd84c4;
				}
			}
			Wardraft_CargoPlane_RampDressing.PoseArms(this,method_01);
		}
		LAB_02cd84c4:
		method_00 = Wardraft_CargoPlane_RampDoor_TypeInfo;
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar11 = Wardraft_CargoPlane_RampDoor.get_Openness(method_00);
		fVar12 = this.lastGlow;
		fVar11 = fVar11 / this.glowGoneAt;
		fVar10 = fVar11;
		if (1.0 < fVar11) {
			fVar10 = 1.0;
		}
		fVar10 = 1.0 - fVar10;
		if (fVar11 < 0.0) {
			fVar10 = 1.0;
		}
		if (((0.002 < ABS(fVar10 - fVar12)) || ((fVar12 != 0.0 && (fVar10 == 0.0)))) || ((fVar12 != 1.0 && (fVar10 == 1.0)))) {
			Wardraft_CargoPlane_RampDressing.FadeGlow(this,fVar10,method_02);
		}
		fVar10 = UnityEngine_Time.get_unscaledTime();
		if (fVar10 < this.nextIgnore) {
			return;
		}
		fVar10 = UnityEngine_Time.get_unscaledTime();
		this.nextIgnore = fVar10 + 1.0;
		x_00 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(x_00,null);
		if ((!bVar4) && (pUVar8 = this.noBodyPush, pUVar8 != null)) {
			if (0 < (int)pUVar8.Length) {
				uVar9 = 0;
				uVar5 = pUVar8.Length & 0xffffffff;
				do {
					x_01 = pUVar8[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(x_01,null);
					if (!bVar4) {
						pUVar6 = x_00.headCollider;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (bVar4) {
							pUVar7 = x_00.headCollider;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Physics.IgnoreCollision(x_01,pUVar7,true);
						}
						pUVar6 = x_00.bodyCollider;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (bVar4) {
							pUVar7 = x_00.bodyCollider;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Physics.IgnoreCollision(x_01,pUVar7,true);
						}
					}
					uVar2 = (uint)pUVar8.Length;
					uVar5 = (ulong)uVar2;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar2);
			}
			this.ignoredFor = x_00;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)&this.ignoredFor >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar3 = '\x01';
					bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar4) {
						*puVar1 = *puVar1 | 1L << ((ulong)&this.ignoredFor >> 0xc & 0x3f);
						cVar3 = ExclusiveMonitorsStatus();
					}
				} while (cVar3 != '\0');
			}
			return;
		}
		return;
	}

	public static bool Exact(Quaternion a, Quaternion b)
	{
		bool bVar1;

		bVar1 = false;
		if (((a.z == b.z) && (a.x == b.x)) && (a.y == b.y)) {
			bVar1 = a.w == b.w;
		}
		return bVar1;
	}

	public void PieceFrames(int side, out Vector3 bodyPos, out Quaternion bodyRot, out Vector3 rodPos, out Quaternion rodRot)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_array *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float x;
		float y;
		float z;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar10;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			pUVar3 = this.armTop;
			if (pUVar3 != null) {
				if ((uint)pUVar3.Length <= (uint)side) {
		LAB_02cd9278:
					ThrowIndexOutOfRangeException();
				}
				x = pUVar3[side].x;
				y = pUVar3[side].y;
				z = pUVar3[side].z;
				if (bVar1) {
					if (pUVar2 == null) goto LAB_02cd9274;
					UVar9 = UnityEngine_Transform.TransformPoint(pUVar2,x,y,z);
					z = UVar9.z;
					y = UVar9.y;
					x = UVar9.x;
				}
				pUVar3 = this.armBottom;
				if (pUVar3 != null) {
					if ((uint)pUVar3.Length <= (uint)side) goto LAB_02cd9278;
					if (this.ramp != null) {
						UVar9 = UnityEngine_Transform.TransformPoint(this.ramp,pUVar3[side].x,pUVar3[side].y, pUVar3[side].z);
						fVar7 = UVar9.x - x;
						fVar8 = UVar9.y - y;
						fVar6 = UVar9.z - z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar5 = SQRT(fVar6 * fVar6 + fVar7 * fVar7 + fVar8 * fVar8);
						if (fVar5 <= 1e-05) {
							pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar7 = (pUVar4.zeroVector).x;
							fVar8 = (pUVar4.zeroVector).y;
							fVar6 = (pUVar4.zeroVector).z;
						}
						else {
							fVar7 = fVar7 / fVar5;
							fVar8 = fVar8 / fVar5;
							fVar6 = fVar6 / fVar5;
						}
						bodyPos.x = x;
						bodyPos.y = y;
						bodyPos.z = z;
						forward.y = fVar8;
						forward.x = fVar7;
						forward.z = fVar6;
						UVar10 = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
						bodyRot.x = UVar10.x;
						bodyRot.y = UVar10.y;
						bodyRot.z = UVar10.z;
						bodyRot.w = UVar10.w;
						rodPos.z = UVar9.z;
						rodPos.x = UVar9.x;
						rodPos.y = UVar9.y;
						UVar9.z = -fVar6;
						UVar9.y = -fVar8;
						UVar9.x = -fVar7;
						UVar10 = UnityEngine_Quaternion.LookRotation(UVar9,UnityEngine_Vector3.upVector);
						rodRot.x = UVar10.x;
						rodRot.y = UVar10.y;
						rodRot.z = UVar10.z;
						rodRot.w = UVar10.w;
						return;
					}
				}
			}
		}
		LAB_02cd9274:
		ThrowNullReferenceException();
	}

	private void PoseArms()
	{
		long lVar1;
		uint uVar2;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o q;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o pos;
		UnityEngine_Quaternion_o q_00;
		UnityEngine_Vector3_o pos_00;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		long lVar5;
		long lVar6;
		UnityEngine_Vector3_array *pUVar7;
		UnityEngine_Quaternion_o *rodRot;
		MethodInfo *in_x6;
		bool bVar8;
		UnityEngine_Matrix4x4_StaticFields *pUVar9;
		UnityEngine_Transform_array *pUVar10;
		UnityEngine_Object_o *pUVar11;
		int iVar12;
		ulong uVar13;
		undefined8 *puVar14;
		undefined8 *puVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		undefined8 uVar20;
		undefined8 uVar21;
		undefined8 uVar22;
		undefined8 uVar23;
		undefined8 uVar24;
		undefined8 uVar25;
		undefined8 uVar26;
		undefined8 uVar27;
		undefined8 uVar28;
		undefined8 uVar29;
		undefined8 uVar30;
		undefined8 uVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Quaternion_o UVar33;
		UnityEngine_Matrix4x4_o UStack_4a0;
		UnityEngine_Matrix4x4_o UStack_460;
		UnityEngine_Matrix4x4_o UStack_420;
		UnityEngine_Matrix4x4_o UStack_3e0;
		UnityEngine_Matrix4x4_o UStack_3a0;
		UnityEngine_Matrix4x4_o UStack_360;
		UnityEngine_Matrix4x4_o UStack_320;
		UnityEngine_Matrix4x4_o UStack_2e0;
		UnityEngine_Matrix4x4_o UStack_2a0;
		UnityEngine_Matrix4x4_o UStack_260;
		UnityEngine_Matrix4x4_o UStack_220;
		UnityEngine_Matrix4x4_o UStack_1e0;
		UnityEngine_Matrix4x4_o UStack_1a0;
		UnityEngine_Matrix4x4_o UStack_160;
		UnityEngine_Quaternion_o UStack_120;
		UnityEngine_Vector3_o UStack_110;
		UnityEngine_Quaternion_o UStack_100;
		UnityEngine_Vector3_o UStack_f0;
		UnityEngine_Matrix4x4_o UStack_e0;

		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_100.w = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		UStack_110.z = 0.0;
		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		UStack_e0.m23 = 0.0;
		UStack_e0.m33 = 0.0;
		UStack_e0.m03 = 0.0;
		UStack_e0.m13 = 0.0;
		UStack_e0.m21 = 0.0;
		UStack_e0.m31 = 0.0;
		UStack_e0.m01 = 0.0;
		UStack_e0.m11 = 0.0;
		UStack_e0.m22 = 0.0;
		UStack_e0.m32 = 0.0;
		UStack_e0.m02 = 0.0;
		UStack_e0.m12 = 0.0;
		UStack_e0.m20 = 0.0;
		UStack_e0.m30 = 0.0;
		UStack_e0.m00 = 0.0;
		UStack_e0.m10 = 0.0;
		UStack_120.z = 0.0;
		UStack_120.w = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		this.posed = true;
		if (this.ramp != null) {
			UVar33 = UnityEngine_Transform.get_rotation(this.ramp);
			pUVar4 = this.ramp;
			(this.lastRot).x = UVar33.x;
			(this.lastRot).y = UVar33.y;
			(this.lastRot).z = UVar33.z;
			(this.lastRot).w = UVar33.w;
			if (pUVar4 != null) {
				UVar32 = UnityEngine_Transform.get_position(pUVar4);
				iVar12 = this._Poses_k__BackingField;
				(this.lastPos).x = UVar32.x;
				(this.lastPos).y = UVar32.y;
				(this.lastPos).z = UVar32.z;
				pUVar11 = this.armsFilter;
				this._Poses_k__BackingField = iVar12 + 1;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar3) {
					if ((this.armsFilter == null) || (pUVar4 = UnityEngine_Component.get_transform(this.armsFilter), pUVar4 == null)) goto LAB_02cd8c18;
					UnityEngine_Transform.get_worldToLocalMatrix(&UStack_1a0,pUVar4);
					UStack_160.m20 = UStack_1a0.m20;
					UStack_160.m30 = UStack_1a0.m30;
					UStack_160.m00 = UStack_1a0.m00;
					UStack_160.m10 = UStack_1a0.m10;
					UStack_160.m21 = UStack_1a0.m21;
					UStack_160.m31 = UStack_1a0.m31;
					UStack_160.m01 = UStack_1a0.m01;
					UStack_160.m11 = UStack_1a0.m11;
					UStack_160.m22 = UStack_1a0.m22;
					UStack_160.m32 = UStack_1a0.m32;
					UStack_160.m02 = UStack_1a0.m02;
					UStack_160.m12 = UStack_1a0.m12;
					UStack_160.m23 = UStack_1a0.m23;
					UStack_160.m33 = UStack_1a0.m33;
					UStack_160.m03 = UStack_1a0.m03;
					UStack_160.m13 = UStack_1a0.m13;
				}
				else {
					pUVar9 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
					UStack_160.m22 = (pUVar9.identityMatrix).m22;
					UStack_160.m32 = (pUVar9.identityMatrix).m32;
					UStack_160.m02 = (pUVar9.identityMatrix).m02;
					UStack_160.m12 = (pUVar9.identityMatrix).m12;
					UStack_160.m23 = (pUVar9.identityMatrix).m23;
					UStack_160.m33 = (pUVar9.identityMatrix).m33;
					UStack_160.m03 = (pUVar9.identityMatrix).m03;
					UStack_160.m13 = (pUVar9.identityMatrix).m13;
					UStack_160.m20 = (pUVar9.identityMatrix).m20;
					UStack_160.m30 = (pUVar9.identityMatrix).m30;
					UStack_160.m00 = (pUVar9.identityMatrix).m00;
					UStack_160.m10 = (pUVar9.identityMatrix).m10;
					UStack_160.m21 = (pUVar9.identityMatrix).m21;
					UStack_160.m31 = (pUVar9.identityMatrix).m31;
					UStack_160.m01 = (pUVar9.identityMatrix).m01;
					UStack_160.m11 = (pUVar9.identityMatrix).m11;
				}
				UStack_e0.m20 = UStack_160.m20;
				UStack_e0.m30 = UStack_160.m30;
				UStack_e0.m00 = UStack_160.m00;
				UStack_e0.m10 = UStack_160.m10;
				UStack_e0.m21 = UStack_160.m21;
				UStack_e0.m31 = UStack_160.m31;
				UStack_e0.m01 = UStack_160.m01;
				UStack_e0.m11 = UStack_160.m11;
				UStack_e0.m22 = UStack_160.m22;
				UStack_e0.m32 = UStack_160.m32;
				UStack_e0.m02 = UStack_160.m02;
				UStack_e0.m12 = UStack_160.m12;
				UStack_e0.m23 = UStack_160.m23;
				UStack_e0.m33 = UStack_160.m33;
				UStack_e0.m03 = UStack_160.m03;
				UStack_e0.m13 = UStack_160.m13;
				lVar5 = func_0x02600adc(UnityEngine_Matrix4x4___TypeInfo,2);
				lVar6 = func_0x02600adc(UnityEngine_Matrix4x4___TypeInfo,2);
				uVar13 = 0;
				puVar14 = (undefined8 *)(lVar5 + 0x20);
				puVar15 = (undefined8 *)(lVar6 + 0x20);
				uVar17 = UStack_420._0_8_;
				uVar19 = UStack_420._8_8_;
				uVar21 = UStack_420._16_8_;
				uVar23 = UStack_420._24_8_;
				uVar25 = UStack_420._32_8_;
				uVar27 = UStack_420._40_8_;
				uVar29 = UStack_420._48_8_;
				uVar31 = UStack_420._56_8_;
				uVar16 = UStack_320._0_8_;
				uVar18 = UStack_320._8_8_;
				uVar20 = UStack_320._16_8_;
				uVar22 = UStack_320._24_8_;
				uVar24 = UStack_320._32_8_;
				uVar26 = UStack_320._40_8_;
				uVar28 = UStack_320._48_8_;
				uVar30 = UStack_320._56_8_;
				do {
					UStack_320._56_8_ = uVar30;
					UStack_320._48_8_ = uVar28;
					UStack_320._40_8_ = uVar26;
					UStack_320._32_8_ = uVar24;
					UStack_320._24_8_ = uVar22;
					UStack_320._16_8_ = uVar20;
					UStack_320._8_8_ = uVar18;
					UStack_320._0_8_ = uVar16;
					UStack_420._56_8_ = uVar31;
					UStack_420._48_8_ = uVar29;
					UStack_420._40_8_ = uVar27;
					UStack_420._32_8_ = uVar25;
					UStack_420._24_8_ = uVar23;
					UStack_420._16_8_ = uVar21;
					UStack_420._8_8_ = uVar19;
					UStack_420._0_8_ = uVar17;
					rodRot = &UStack_120;
					Wardraft_CargoPlane_RampDressing.PieceFrames(this,(int)uVar13,&UStack_f0,&UStack_100,&UStack_110,rodRot,in_x6);
					pUVar10 = this.bodyHolders;
					if ((pUVar10 != null) && (uVar2 = (uint)pUVar10.Length, (long)uVar13 < (long)(int)uVar2)) {
						if (uVar2 <= uVar13) goto LAB_02cd8c14;
						pUVar4 = pUVar10[uVar13];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar3) {
							pUVar10 = this.bodyHolders;
							if (pUVar10 == null) goto LAB_02cd8c18;
							if ((uint)pUVar10.Length <= uVar13) goto LAB_02cd8c14;
							if (pUVar10[uVar13] == null) goto LAB_02cd8c18;
							UVar33.z = UStack_100.z;
							UVar33.w = UStack_100.w;
							UVar33.x = UStack_100.x;
							UVar33.y = UStack_100.y;
							UVar32.z = UStack_f0.z;
							UVar32.x = UStack_f0.x;
							UVar32.y = UStack_f0.y;
							UnityEngine_Transform.SetPositionAndRotation(pUVar10[uVar13],UVar32,UVar33);
						}
					}
					pUVar10 = this.rodHolders;
					if ((pUVar10 != null) && (uVar2 = (uint)pUVar10.Length, (long)uVar13 < (long)(int)uVar2)) {
						if (uVar2 <= uVar13) goto LAB_02cd8c14;
						pUVar4 = pUVar10[uVar13];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar3) {
							pUVar10 = this.rodHolders;
							if (pUVar10 == null) goto LAB_02cd8c18;
							if ((uint)pUVar10.Length <= uVar13) goto LAB_02cd8c14;
							if (pUVar10[uVar13] == null) goto LAB_02cd8c18;
							rotation.z = UStack_120.z;
							rotation.w = UStack_120.w;
							rotation.x = UStack_120.x;
							rotation.y = UStack_120.y;
							position.z = UStack_110.z;
							position.x = UStack_110.x;
							position.y = UStack_110.y;
							UnityEngine_Transform.SetPositionAndRotation(pUVar10[uVar13],position,rotation);
						}
					}
					pos_00.z = UStack_f0.z;
					pos_00.x = UStack_f0.x;
					pos_00.y = UStack_f0.y;
					q_00.z = UStack_100.z;
					q_00.w = UStack_100.w;
					q_00.x = UStack_100.x;
					q_00.y = UStack_100.y;
					UStack_1a0.m20 = UStack_e0.m20;
					UStack_1a0.m30 = UStack_e0.m30;
					UStack_1a0.m00 = UStack_e0.m00;
					UStack_1a0.m10 = UStack_e0.m10;
					UStack_1a0.m21 = UStack_e0.m21;
					UStack_1a0.m31 = UStack_e0.m31;
					UStack_1a0.m01 = UStack_e0.m01;
					UStack_1a0.m11 = UStack_e0.m11;
					UStack_1a0.m22 = UStack_e0.m22;
					UStack_1a0.m32 = UStack_e0.m32;
					UStack_1a0.m02 = UStack_e0.m02;
					UStack_1a0.m12 = UStack_e0.m12;
					UStack_1a0.m23 = UStack_e0.m23;
					UStack_1a0.m33 = UStack_e0.m33;
					UStack_1a0.m03 = UStack_e0.m03;
					UStack_1a0.m13 = UStack_e0.m13;
					UnityEngine_Matrix4x4.TRS(&UStack_1e0,pos_00,q_00,UnityEngine_Vector3.oneVector);
					UStack_2a0.m20 = UStack_1e0.m20;
					UStack_2a0.m30 = UStack_1e0.m30;
					UStack_2a0.m00 = UStack_1e0.m00;
					UStack_2a0.m10 = UStack_1e0.m10;
					UStack_2a0.m21 = UStack_1e0.m21;
					UStack_2a0.m31 = UStack_1e0.m31;
					UStack_2a0.m01 = UStack_1e0.m01;
					UStack_2a0.m11 = UStack_1e0.m11;
					UStack_2a0.m22 = UStack_1e0.m22;
					UStack_2a0.m32 = UStack_1e0.m32;
					UStack_2a0.m02 = UStack_1e0.m02;
					UStack_2a0.m12 = UStack_1e0.m12;
					UStack_2a0.m23 = UStack_1e0.m23;
					UStack_2a0.m33 = UStack_1e0.m33;
					UStack_2a0.m03 = UStack_1e0.m03;
					UStack_2a0.m13 = UStack_1e0.m13;
					UStack_260.m20 = UStack_1a0.m20;
					UStack_260.m30 = UStack_1a0.m30;
					UStack_260.m00 = UStack_1a0.m00;
					UStack_260.m10 = UStack_1a0.m10;
					UStack_260.m21 = UStack_1a0.m21;
					UStack_260.m31 = UStack_1a0.m31;
					UStack_260.m01 = UStack_1a0.m01;
					UStack_260.m11 = UStack_1a0.m11;
					UStack_260.m22 = UStack_1a0.m22;
					UStack_260.m32 = UStack_1a0.m32;
					UStack_260.m02 = UStack_1a0.m02;
					UStack_260.m12 = UStack_1a0.m12;
					UStack_260.m23 = UStack_1a0.m23;
					UStack_260.m33 = UStack_1a0.m33;
					UStack_260.m03 = UStack_1a0.m03;
					UStack_260.m13 = UStack_1a0.m13;
					UnityEngine_Matrix4x4.op_Multiply(&UStack_220,&UStack_260,&UStack_2a0);
					UStack_1e0.m20 = UStack_220.m20;
					UStack_1e0.m30 = UStack_220.m30;
					UStack_1e0.m00 = UStack_220.m00;
					UStack_1e0.m10 = UStack_220.m10;
					UStack_1e0.m21 = UStack_220.m21;
					UStack_1e0.m31 = UStack_220.m31;
					UStack_1e0.m01 = UStack_220.m01;
					UStack_1e0.m11 = UStack_220.m11;
					UStack_1e0.m22 = UStack_220.m22;
					UStack_1e0.m32 = UStack_220.m32;
					UStack_1e0.m02 = UStack_220.m02;
					UStack_1e0.m12 = UStack_220.m12;
					UStack_1e0.m23 = UStack_220.m23;
					UStack_1e0.m33 = UStack_220.m33;
					UStack_1e0.m03 = UStack_220.m03;
					UStack_1e0.m13 = UStack_220.m13;
					if (lVar5 == 0) goto LAB_02cd8c18;
					UStack_2e0.m20 = UStack_220.m20;
					UStack_2e0.m30 = UStack_220.m30;
					UStack_2e0.m00 = UStack_220.m00;
					UStack_2e0.m10 = UStack_220.m10;
					UStack_2e0.m21 = UStack_220.m21;
					UStack_2e0.m31 = UStack_220.m31;
					UStack_2e0.m01 = UStack_220.m01;
					UStack_2e0.m11 = UStack_220.m11;
					UStack_2e0.m22 = UStack_220.m22;
					UStack_2e0.m32 = UStack_220.m32;
					UStack_2e0.m02 = UStack_220.m02;
					UStack_2e0.m12 = UStack_220.m12;
					UStack_2e0.m23 = UStack_220.m23;
					UStack_2e0.m33 = UStack_220.m33;
					UStack_2e0.m03 = UStack_220.m03;
					UStack_2e0.m13 = UStack_220.m13;
					if (*(uint *)(lVar5 + 0x18) <= uVar13) goto LAB_02cd8c14;
					puVar14[5] = UStack_220._40_8_;
					puVar14[4] = UStack_220._32_8_;
					puVar14[7] = UStack_220._56_8_;
					puVar14[6] = UStack_220._48_8_;
					puVar14[1] = UStack_220._8_8_;
					*puVar14 = UStack_220._0_8_;
					puVar14[3] = UStack_220._24_8_;
					puVar14[2] = UStack_220._16_8_;
					pos.z = UStack_110.z;
					pos.x = UStack_110.x;
					pos.y = UStack_110.y;
					q.z = UStack_120.z;
					q.w = UStack_120.w;
					q.x = UStack_120.x;
					q.y = UStack_120.y;
					UStack_220.m20 = UStack_e0.m20;
					UStack_220.m30 = UStack_e0.m30;
					UStack_220.m00 = UStack_e0.m00;
					UStack_220.m10 = UStack_e0.m10;
					UStack_220.m21 = UStack_e0.m21;
					UStack_220.m31 = UStack_e0.m31;
					UStack_220.m01 = UStack_e0.m01;
					UStack_220.m11 = UStack_e0.m11;
					UStack_220.m22 = UStack_e0.m22;
					UStack_220.m32 = UStack_e0.m32;
					UStack_220.m02 = UStack_e0.m02;
					UStack_220.m12 = UStack_e0.m12;
					UStack_220.m23 = UStack_e0.m23;
					UStack_220.m33 = UStack_e0.m33;
					UStack_220.m03 = UStack_e0.m03;
					UStack_220.m13 = UStack_e0.m13;
					UnityEngine_Matrix4x4.TRS(&UStack_320,pos,q,UnityEngine_Vector3.oneVector);
					UStack_3e0.m20 = UStack_320.m20;
					UStack_3e0.m30 = UStack_320.m30;
					UStack_3e0.m00 = UStack_320.m00;
					UStack_3e0.m10 = UStack_320.m10;
					UStack_3e0.m21 = UStack_320.m21;
					UStack_3e0.m31 = UStack_320.m31;
					UStack_3e0.m01 = UStack_320.m01;
					UStack_3e0.m11 = UStack_320.m11;
					UStack_3e0.m22 = UStack_320.m22;
					UStack_3e0.m32 = UStack_320.m32;
					UStack_3e0.m02 = UStack_320.m02;
					UStack_3e0.m12 = UStack_320.m12;
					UStack_3e0.m23 = UStack_320.m23;
					UStack_3e0.m33 = UStack_320.m33;
					UStack_3e0.m03 = UStack_320.m03;
					UStack_3e0.m13 = UStack_320.m13;
					UStack_3a0.m20 = UStack_220.m20;
					UStack_3a0.m30 = UStack_220.m30;
					UStack_3a0.m00 = UStack_220.m00;
					UStack_3a0.m10 = UStack_220.m10;
					UStack_3a0.m21 = UStack_220.m21;
					UStack_3a0.m31 = UStack_220.m31;
					UStack_3a0.m01 = UStack_220.m01;
					UStack_3a0.m11 = UStack_220.m11;
					UStack_3a0.m22 = UStack_220.m22;
					UStack_3a0.m32 = UStack_220.m32;
					UStack_3a0.m02 = UStack_220.m02;
					UStack_3a0.m12 = UStack_220.m12;
					UStack_3a0.m23 = UStack_220.m23;
					UStack_3a0.m33 = UStack_220.m33;
					UStack_3a0.m03 = UStack_220.m03;
					UStack_3a0.m13 = UStack_220.m13;
					UnityEngine_Matrix4x4.op_Multiply(&UStack_360,&UStack_3a0,&UStack_3e0);
					uVar18._0_4_ = UStack_360.m20;
					uVar18._4_4_ = UStack_360.m30;
					uVar16._0_4_ = UStack_360.m00;
					uVar16._4_4_ = UStack_360.m10;
					uVar22._0_4_ = UStack_360.m21;
					uVar22._4_4_ = UStack_360.m31;
					uVar20._0_4_ = UStack_360.m01;
					uVar20._4_4_ = UStack_360.m11;
					uVar26._0_4_ = UStack_360.m22;
					uVar26._4_4_ = UStack_360.m32;
					uVar24._0_4_ = UStack_360.m02;
					uVar24._4_4_ = UStack_360.m12;
					uVar30._0_4_ = UStack_360.m23;
					uVar30._4_4_ = UStack_360.m33;
					uVar28._0_4_ = UStack_360.m03;
					uVar28._4_4_ = UStack_360.m13;
					UStack_320.m20 = UStack_360.m20;
					UStack_320.m30 = UStack_360.m30;
					UStack_320.m00 = UStack_360.m00;
					UStack_320.m10 = UStack_360.m10;
					UStack_320.m21 = UStack_360.m21;
					UStack_320.m31 = UStack_360.m31;
					UStack_320.m01 = UStack_360.m01;
					UStack_320.m11 = UStack_360.m11;
					UStack_320.m22 = UStack_360.m22;
					UStack_320.m32 = UStack_360.m32;
					UStack_320.m02 = UStack_360.m02;
					UStack_320.m12 = UStack_360.m12;
					UStack_320.m23 = UStack_360.m23;
					UStack_320.m33 = UStack_360.m33;
					UStack_320.m03 = UStack_360.m03;
					UStack_320.m13 = UStack_360.m13;
					if (lVar6 == 0) goto LAB_02cd8c18;
					uVar19._0_4_ = UStack_360.m20;
					uVar19._4_4_ = UStack_360.m30;
					uVar17._0_4_ = UStack_360.m00;
					uVar17._4_4_ = UStack_360.m10;
					uVar23._0_4_ = UStack_360.m21;
					uVar23._4_4_ = UStack_360.m31;
					uVar21._0_4_ = UStack_360.m01;
					uVar21._4_4_ = UStack_360.m11;
					uVar27._0_4_ = UStack_360.m22;
					uVar27._4_4_ = UStack_360.m32;
					uVar25._0_4_ = UStack_360.m02;
					uVar25._4_4_ = UStack_360.m12;
					uVar31._0_4_ = UStack_360.m23;
					uVar31._4_4_ = UStack_360.m33;
					uVar29._0_4_ = UStack_360.m03;
					uVar29._4_4_ = UStack_360.m13;
					UStack_420.m20 = UStack_360.m20;
					UStack_420.m30 = UStack_360.m30;
					UStack_420.m00 = UStack_360.m00;
					UStack_420.m10 = UStack_360.m10;
					UStack_420.m21 = UStack_360.m21;
					UStack_420.m31 = UStack_360.m31;
					UStack_420.m01 = UStack_360.m01;
					UStack_420.m11 = UStack_360.m11;
					UStack_420.m22 = UStack_360.m22;
					UStack_420.m32 = UStack_360.m32;
					UStack_420.m02 = UStack_360.m02;
					UStack_420.m12 = UStack_360.m12;
					UStack_420.m23 = UStack_360.m23;
					UStack_420.m33 = UStack_360.m33;
					UStack_420.m03 = UStack_360.m03;
					UStack_420.m13 = UStack_360.m13;
					if (*(uint *)(lVar6 + 0x18) <= uVar13) goto LAB_02cd8c14;
					uVar13 = uVar13 + 1;
					puVar14 = puVar14 + 8;
					puVar15[5] = UStack_360._40_8_;
					puVar15[4] = UStack_360._32_8_;
					puVar15[7] = UStack_360._56_8_;
					puVar15[6] = UStack_360._48_8_;
					puVar15[1] = UStack_360._8_8_;
					*puVar15 = UStack_360._0_8_;
					puVar15[3] = UStack_360._24_8_;
					puVar15[2] = UStack_360._16_8_;
					puVar15 = puVar15 + 8;
				} while (uVar13 != 2);
				pUVar11 = this.armsMesh;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
				if (bVar3) {
					return;
				}
				pUVar7 = this.bodyV;
				uVar13 = 0;
				iVar12 = 0;
				bVar3 = true;
				do {
					bVar8 = bVar3;
					if (*(uint *)(lVar5 + 0x18) <= uVar13) goto LAB_02cd8c14;
					lVar1 = lVar5 + uVar13 * 0x40;
					UStack_460._40_8_ = *(undefined8 *)(lVar1 + 0x48);
					UStack_460._32_8_ = *(undefined8 *)(lVar1 + 0x40);
					UStack_460._56_8_ = *(undefined8 *)(lVar1 + 0x58);
					UStack_460._48_8_ = *(undefined8 *)(lVar1 + 0x50);
					UStack_460._8_8_ = *(undefined8 *)(lVar1 + 0x28);
					UStack_460._0_8_ = *(undefined8 *)(lVar1 + 0x20);
					UStack_460._24_8_ = *(undefined8 *)(lVar1 + 0x38);
					UStack_460._16_8_ = *(undefined8 *)(lVar1 + 0x30);
					Wardraft_CargoPlane_RampDressing.Xf(this,pUVar7,this.bodyN,&UStack_460,iVar12,rodRot);
					pUVar7 = this.bodyV;
					if (pUVar7 == null) goto LAB_02cd8c18;
					iVar12 = iVar12 + (int)pUVar7.Length;
					uVar13 = 1;
					bVar3 = false;
				} while (bVar8);
				pUVar7 = this.rodV;
				uVar13 = 0;
				bVar3 = true;
				do {
					bVar8 = bVar3;
					if (*(uint *)(lVar6 + 0x18) <= uVar13) {
		LAB_02cd8c14:
						ThrowIndexOutOfRangeException();
					}
					lVar5 = lVar6 + uVar13 * 0x40;
					UStack_4a0._40_8_ = *(undefined8 *)(lVar5 + 0x48);
					UStack_4a0._32_8_ = *(undefined8 *)(lVar5 + 0x40);
					UStack_4a0._56_8_ = *(undefined8 *)(lVar5 + 0x58);
					UStack_4a0._48_8_ = *(undefined8 *)(lVar5 + 0x50);
					UStack_4a0._8_8_ = *(undefined8 *)(lVar5 + 0x28);
					UStack_4a0._0_8_ = *(undefined8 *)(lVar5 + 0x20);
					UStack_4a0._24_8_ = *(undefined8 *)(lVar5 + 0x38);
					UStack_4a0._16_8_ = *(undefined8 *)(lVar5 + 0x30);
					Wardraft_CargoPlane_RampDressing.Xf(this,pUVar7,this.rodN,&UStack_4a0,iVar12,rodRot);
					pUVar7 = this.rodV;
					if (pUVar7 == null) goto LAB_02cd8c18;
					iVar12 = iVar12 + (int)pUVar7.Length;
					uVar13 = 1;
					bVar3 = false;
				} while (bVar8);
				if (this.armsMesh != null) {
					UnityEngine_Mesh.set_vertices(this.armsMesh,this.outV);
					if (this.armsMesh != null) {
						UnityEngine_Mesh.set_normals(this.armsMesh,this.outN);
						if (this.armsMesh != null) {
							UnityEngine_Mesh.RecalculateBounds(this.armsMesh);
							return;
						}
					}
				}
			}
		}
		LAB_02cd8c18:
		ThrowNullReferenceException();
	}

	private void Xf(Vector3[] v, Vector3[] n, Matrix4x4 m, int o)
	{
		uint uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;
		float *pfVar9;
		float *pfVar10;
		UnityEngine_Vector3_array *pUVar11;
		long lVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o vector;

		if (v != null) {
			if (0 < (int)v.Length) {
				uVar7 = 0;
				uVar6 = v.Length & 0xffffffff;
				pfVar9 = &v[0].z;
				pfVar10 = &n[0].z;
				lVar12 = (ulong)(uint)o << 0x20;
				do {
					if (uVar6 <= uVar7) {
		LAB_02cd93a8:
						ThrowIndexOutOfRangeException();
					}
					uVar2 = ((pfVar9 + -2)).x;
					uVar3 = ((pfVar9 + -2)).y;
					UVar13.y = (float)uVar3;
					UVar13.x = (float)uVar2;
					UVar13.z = *pfVar9;
					pUVar11 = this.outV;
					UVar13 = UnityEngine_Matrix4x4.MultiplyPoint3x4(m,UVar13);
					if (pUVar11 == null) goto LAB_02cd93ac;
					uVar6 = (uint)o + uVar7;
					if ((uint)pUVar11.Length <= uVar6) goto LAB_02cd93a8;
					lVar8 = lVar12 >> 0x20;
					pUVar11[lVar8].x = UVar13.x;
					pUVar11[lVar8].y = UVar13.y;
					pUVar11[lVar8].z = UVar13.z;
					if (n == null) goto LAB_02cd93ac;
					if ((uint)n.Length <= uVar7) goto LAB_02cd93a8;
					uVar4 = ((pfVar10 + -2)).x;
					uVar5 = ((pfVar10 + -2)).y;
					vector.y = (float)uVar5;
					vector.x = (float)uVar4;
					vector.z = *pfVar10;
					pUVar11 = this.outN;
					UVar13 = UnityEngine_Matrix4x4.MultiplyVector(m,vector);
					if (pUVar11 == null) goto LAB_02cd93ac;
					if ((uint)pUVar11.Length <= uVar6) goto LAB_02cd93a8;
					pUVar11[lVar8].x = UVar13.x;
					pUVar11[lVar8].y = UVar13.y;
					pUVar11[lVar8].z = UVar13.z;
					uVar1 = (uint)v.Length;
					uVar6 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
					lVar12 = lVar12 + 0x100000000;
					pfVar9 = pfVar9 + 3;
					pfVar10 = pfVar10 + 3;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02cd93ac:
		ThrowNullReferenceException();
	}

	private void FadeGlow(float g)
	{
		bool bVar1;
		UnityEngine_Color_array *value;
		UnityEngine_Mesh_array *pUVar2;
		System_Int32_array_array *pSVar3;
		System_Int32_array *pSVar4;
		UnityEngine_Color_array_array *pUVar5;
		System_Single_array *pSVar6;
		uint uVar7;
		System_Single_array_array *pSVar8;
		long lVar9;
		uint uVar11;
		UnityEngine_Object_o *x;
		ulong uVar12;
		long lVar10;

		pUVar2 = this.glowMeshes;
		this.lastGlow = g;
		this._GlowNow_k__BackingField = g;
		if (pUVar2 == null) {
			return;
		}
		uVar12 = 0;
		do {
			uVar11 = (uint)pUVar2.Length;
			if ((long)(int)uVar11 <= (long)uVar12) {
				return;
			}
			if (uVar11 <= uVar12) goto LAB_02cd8dbc;
			x = pUVar2[uVar12];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				pUVar5 = this.glowCols;
				if (pUVar5 == null) break;
				if ((uint)pUVar5.Length <= uVar12) {
		LAB_02cd8dbc:
					ThrowIndexOutOfRangeException();
				}
				pSVar3 = this.glowIdx;
				if (pSVar3 == null) break;
				if ((uint)pSVar3.Length <= uVar12) goto LAB_02cd8dbc;
				pSVar8 = this.glowBase;
				if (pSVar8 == null) break;
				if ((uint)pSVar8.Length <= uVar12) goto LAB_02cd8dbc;
				pSVar4 = pSVar3[uVar12];
				if (pSVar4 == null) break;
				uVar11 = (uint)pSVar4.Length;
				value = pUVar5[uVar12];
				if (0 < (int)uVar11) {
					pSVar6 = pSVar8[uVar12];
					uVar7 = 0;
					do {
						if (uVar11 <= uVar7) goto LAB_02cd8dbc;
						if (value == null) goto LAB_02cd8da4;
						lVar9 = (long)(int)uVar7;
						if ((uint)value.Length <= (uint)pSVar4[lVar9]) goto LAB_02cd8dbc;
						if (pSVar6 == null) goto LAB_02cd8da4;
						if ((uint)pSVar6.Length <= uVar7) goto LAB_02cd8dbc;
						lVar10 = (long)(int)uVar7;
						uVar7 = uVar7 + 1;
						value[pSVar4[lVar9]].a = pSVar6[lVar10] * g;
						uVar11 = (uint)pSVar4.Length;
					} while ((int)uVar7 < (int)uVar11);
				}
				pUVar2 = this.glowMeshes;
				if (pUVar2 == null) break;
				if ((uint)pUVar2.Length <= uVar12) goto LAB_02cd8dbc;
				if (pUVar2[uVar12] == null) break;
				UnityEngine_Mesh.set_colors(pUVar2[uVar12],value);
			}
			pUVar2 = this.glowMeshes;
			uVar12 = uVar12 + 1;
		} while (pUVar2 != null);
		LAB_02cd8da4:
		ThrowNullReferenceException();
	}

	private void IgnorePlayer()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *extraout_x1;
		ulong uVar5;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Collider_o *pUVar7;
		UnityEngine_Collider_array *pUVar8;
		ulong uVar9;

		x = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar4) && (pUVar8 = this.noBodyPush, pUVar8 != null)) {
			if (0 < (int)pUVar8.Length) {
				uVar9 = 0;
				uVar5 = pUVar8.Length & 0xffffffff;
				do {
					x_00 = pUVar8[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(x_00,null);
					if (!bVar4) {
						pUVar6 = x.headCollider;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (bVar4) {
							pUVar7 = x.headCollider;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Physics.IgnoreCollision(x_00,pUVar7,true);
						}
						pUVar6 = x.bodyCollider;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (bVar4) {
							pUVar7 = x.bodyCollider;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Physics.IgnoreCollision(x_00,pUVar7,true);
						}
					}
					uVar2 = (uint)pUVar8.Length;
					uVar5 = (ulong)uVar2;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar2);
			}
			this.ignoredFor = x;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)&this.ignoredFor >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar3 = '\x01';
					bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar4) {
						*puVar1 = *puVar1 | 1L << ((ulong)&this.ignoredFor >> 0xc & 0x3f);
						cVar3 = ExclusiveMonitorsStatus();
					}
				} while (cVar3 != '\0');
			}
			return;
		}
		return;
	}

	public bool IgnoresPlayer(Collider c)
	{
		bool bVar1;
		undefined1 uVar2;
		GorillaLocomotion_Player_o *x;
		UnityEngine_CapsuleCollider_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Collider_o *collider2;

		x = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(c,null);
			if (!bVar1) {
				pUVar4 = x.headCollider;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
				if (!bVar1) {
					collider2 = x.headCollider;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Physics.GetIgnoreCollision(c,collider2);
					if (!bVar1) {
						return false;
					}
				}
				pUVar4 = x.bodyCollider;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
				if (!bVar1) {
					pUVar3 = x.bodyCollider;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pcRam0000000005e1c308 == (code *)0x0) {
						pcRam0000000005e1c308 = (code *)func_0x026009d0(&UNK_0115ff76 /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
					}
					uVar2 = (*pcRam0000000005e1c308)(c,pUVar3);
					return (bool)uVar2;
				}
				return true;
			}
		}
		return false;
	}

	public void .ctor()
	{
		UnityEngine_Vector3_array *pUVar1;
		UnityEngine_Transform_array *pUVar2;
		UnityEngine_MeshFilter_array *pUVar3;
		UnityEngine_Collider_array *pUVar4;

		pUVar1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,2);
		this.armTop = pUVar1;
		func_0x026009b8();
		pUVar1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,2);
		this.armBottom = pUVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Transform___TypeInfo,2);
		this.bodyHolders = pUVar2;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Transform___TypeInfo,2);
		this.rodHolders = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_MeshFilter___TypeInfo,0);
		this.glowFilters = pUVar3;
		func_0x026009b8();
		this.glowGoneAt = 0.2;
		(this.glowColor).b = 0.8;
		(this.glowColor).a = 0.55;
		(this.glowColor).r = 0.5;
		(this.glowColor).g = 0.62;
		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0);
		this.noBodyPush = pUVar4;
		func_0x026009b8();
		this.lastGlow = -1.0;
		this._GlowNow_k__BackingField = 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

