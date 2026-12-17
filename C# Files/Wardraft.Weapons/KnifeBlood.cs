// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct KnifeBlood.Mark // TypeDefIndex: 128
{
	// Fields
	public float z0; // 0x0
	public float z1; // 0x4
	public float y0; // 0x8
	public float y1; // 0xC
	public int side; // 0x10
	public int cell; // 0x14
	public float bornAt; // 0x18
	public bool active; // 0x1C
}

// Namespace: 
[CompilerGenerated]
private struct KnifeBlood.<>c__DisplayClass34_0 // TypeDefIndex: 129
{
	// Fields
	public float sum; // 0x0
	public float wsum; // 0x4
}

// Namespace: Wardraft.Weapons
public sealed class KnifeBlood : MonoBehaviour // TypeDefIndex: 130
{
	// Fields
	public const int MaxStains = 8;
	public const float DrySeconds = 40;
	private const float ZGuard = 0.0075;
	private const float ZTip = 0.178;
	private const float YEdge = -0.0165;
	private const float YSpine = 0.0135;
	private const float Side = 0.0027;
	private readonly KnifeBlood.Mark[] stains; // 0x20
	private int next; // 0x28
	private Mesh mesh; // 0x30
	private MeshRenderer mr; // 0x38
	private Transform blade; // 0x40
	private const int GR = 6;
	private const int GC = 4;
	private const int GV = 24;
	private const int GT = 90;
	private const float Lift = 0.00025;
	private readonly Vector3[] verts; // 0x48
	private readonly Vector2[] uvs; // 0x50
	private readonly Color32[] cols; // 0x58
	private readonly int[] tris; // 0x60
	public const float PZ0 = 0.0075;
	public const float PDZ = 0.004;
	public const float PY0 = -0.0165;
	public const float PDY = 0.001;
	public const int PNZ = 43;
	public const int PNY = 31;
	private static float[] profile; // 0x0
	private float nextColour; // 0x68
	private bool wasDead; // 0x6C
	private Grabbable grab; // 0x70
	[CompilerGenerated]
	private Vector4 <LastSpan>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <LastSide>k__BackingField; // 0x88

	// Properties
	public static bool ProfileLoaded { get; }
	public int Count { get; }
	public Vector4 LastSpan { get; set; }
	public int LastSide { get; set; }

	// Methods

	public static bool get_ProfileLoaded()
	{
		System_Single_array *pSVar1;

		pSVar1 = Wardraft_Weapons_KnifeBlood.Profile(method);
		return pSVar1 != 0x0;
	}

	private static float[] Profile()
	{
		bool bVar1;
		System_Single_array *pSVar2;
		UnityEngine_Object_o *x;
		System_Byte_array *pSVar3;

		pSVar2 = Wardraft_Weapons_KnifeBlood.profile;
		if (pSVar2 == null) {
			x =  UnityEngine_Resources.Load<object>("Gore/KnifeBladeProfile", Method_UnityEngine_Resources_Load<TextAsset>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			pSVar2 = 0x0;
			if (!bVar1) {
				if ((x == null) || (pSVar3 = UnityEngine_TextAsset.get_bytes(x), pSVar3 == null)) {
		LAB_027d77a4:
					ThrowNullReferenceException();
				}
				if ((int)pSVar3.Length < 0x29a8) {
					pSVar2 = 0x0;
				}
				else {
					pSVar2 = func_0x02600adc(float___TypeInfo,0xa6a);
					Wardraft_Weapons_KnifeBlood.profile = pSVar2;
					func_0x026009b8(Wardraft_Weapons_KnifeBlood_TypeInfo.static_fields,pSVar2);
					pSVar3 = UnityEngine_TextAsset.get_bytes(x);
					pSVar2 = Wardraft_Weapons_KnifeBlood.profile;
					if (pSVar2 == null) goto LAB_027d77a4;
					System_Buffer.BlockCopy(pSVar3,0,pSVar2,0, (int)pSVar2.Length << 2);
					pSVar2 = Wardraft_Weapons_KnifeBlood.profile;
				}
			}
		}
		return pSVar2;
	}

	private static float P(int side, int iz, int iy)
	{
		uint uVar1;
		System_Single_array *pSVar2;

		pSVar2 = Wardraft_Weapons_KnifeBlood.Profile((ulong)(uint)side);
		if (0x29 < iz) {
			iz = 0x2a;
		}
		if (0x1d < iy) {
			iy = 0x1e;
		}
		if (pSVar2 != null) {
			uVar1 = ((iz & (iz >> 0x1f ^ 0xffffffffU)) + side * 0x2b) * 0x1f + (iy & (iy >> 0x1f ^ 0xffffffffU));
			if (uVar1 < (uint)pSVar2.Length) {
				return pSVar2[(int)uVar1];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static void Outline(float z, out float edgeY, out float spineY)
	{
		uint uVar1;
		System_Single_array *pSVar2;
		MethodInfo *in_x3;
		int iy;
		int iVar3;
		int iVar4;
		double dVar5;
		double dVar6;
		float fVar7;
		double dStack_38;

		*edgeY = -0.0165;
		*spineY = 0.0135;
		pSVar2 = Wardraft_Weapons_KnifeBlood.Profile(edgeY);
		if (pSVar2 == null) {
			return;
		}
		fVar7 = (z + -0.0075) / 0.004;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar6 = (double)fVar7;
		dVar5 = (double)func_0x05699b50(dVar6,&dStack_38);
		if (0.0 <= fVar7) {
			if (dVar5 != 0.5) {
				dStack_38 = (double)(long)(dVar6 + 0.5);
				goto LAB_027d791c;
			}
			dVar5 = 1.0;
		}
		else {
			if (dVar5 != -0.5) {
				dStack_38 = (double)(long)(dVar6 + -0.5);
				goto LAB_027d791c;
			}
			dVar5 = -1.0;
		}
		if (((long)dStack_38 & 1U) != 0) {
			dStack_38 = dStack_38 + dVar5;
		}
		LAB_027d791c:
		uVar1 = 0x80000000;
		if (dStack_38 != INFINITY) {
			uVar1 = (int)dStack_38;
		}
		if (0x29 < (int)uVar1) {
			uVar1 = 0x2a;
		}
		iy = 0;
		iVar3 = -1;
		uVar1 = uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU);
		iVar4 = -1;
		do {
			fVar7 = Wardraft_Weapons_KnifeBlood.P(0,uVar1,iy,in_x3);
			if (((0.0 <= fVar7) && (fVar7 = Wardraft_Weapons_KnifeBlood.P(1,uVar1,iy,in_x3), 0.0 <= fVar7)) && (iVar4 = iy, iVar3 < 0)) {
				iVar3 = iy;
			}
			iy = iy + 1;
		} while (iy != 0x1f);
		if (iVar3 < 0) {
			*spineY = 0.0;
			*edgeY = 0.0;
		}
		else {
			*edgeY = (float)iVar3 * 0.001 + -0.0165;
			*spineY = (float)iVar4 * 0.001 + -0.0165;
		}
		return;
	}

	public static float HalfThickness(float y, float z, float side = 1)
	{
		int iz;
		int iy;
		bool bVar1;
		System_Single_array *pSVar2;
		MethodInfo *in_x3;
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

		pSVar2 = Wardraft_Weapons_KnifeBlood.Profile(method);
		if (pSVar2 == null) {
			fVar9 = 0.0023;
		}
		else {
			fVar3 = (z + -0.0075) / 0.004;
			fVar9 = (y + 0.0165) / 0.001;
			bVar1 = side < 0.0;
			fVar4 = fVar9;
			if (29.999 < fVar9) {
				fVar4 = 29.999;
			}
			if (fVar3 < 0.0) {
				fVar3 = 0.0;
			}
			if (fVar9 < 0.0) {
				fVar4 = 0.0;
			}
			iz = -0x80000000;
			if (fVar3 != INFINITY) {
				iz = (int)fVar3;
			}
			iy = -0x80000000;
			if (fVar4 != INFINITY) {
				iy = (int)fVar4;
			}
			fVar3 = fVar3 - (float)iz;
			fVar4 = fVar4 - (float)iy;
			fVar5 = Wardraft_Weapons_KnifeBlood.P((uint)bVar1,iz,iy,in_x3);
			fVar6 = Wardraft_Weapons_KnifeBlood.P((uint)bVar1,iz,iy + 1,in_x3);
			fVar7 = Wardraft_Weapons_KnifeBlood.P((uint)bVar1,iz + 1,iy,in_x3);
			fVar8 = Wardraft_Weapons_KnifeBlood.P((uint)bVar1,iz + 1,iy + 1,in_x3);
			fVar12 = fVar4 * (1.0 - fVar3);
			fVar10 = (1.0 - fVar4) * (1.0 - fVar3);
			fVar11 = 0.0;
			if (0.0 <= fVar5) {
				fVar11 = fVar10 + 0.0;
			}
			fVar9 = 0.0;
			if (0.0 <= fVar5) {
				fVar9 = fVar10 * fVar5 + 0.0;
			}
			fVar5 = fVar3 * (1.0 - fVar4);
			if (0.0 <= fVar6) {
				fVar11 = fVar12 + fVar11;
			}
			if (0.0 <= fVar6) {
				fVar9 = fVar12 * fVar6 + fVar9;
			}
			if (0.0 <= fVar7) {
				fVar9 = fVar5 * fVar7 + fVar9;
				fVar11 = fVar5 + fVar11;
			}
			if (0.0 <= fVar8) {
				fVar11 = fVar4 * fVar3 + fVar11;
			}
			if (fVar11 <= 1e-05) {
				fVar9 = 0.0002;
			}
			else {
				if (0.0 <= fVar8) {
					fVar9 = fVar4 * fVar3 * fVar8 + fVar9;
				}
				fVar9 = fVar9 / fVar11;
			}
		}
		return fVar9;
	}

	public int get_Count()
	{
		int iVar1;
		ulong uVar2;
		Wardraft_Weapons_KnifeBlood_Mark_array *pWVar3;
		bool *pbVar4;

		pWVar3 = this.stains;
		uVar2 = 0;
		iVar1 = 0;
		pbVar4 = &pWVar3[0].active;
		do {
			uVar2 = uVar2 + 1;
			iVar1 = iVar1 + (uint)*pbVar4;
			pbVar4 = pbVar4 + 0x20;
		} while (uVar2 != 8);
		return iVar1;
	}

	[CompilerGenerated]
	public Vector4 get_LastSpan()
	{
		return this._LastSpan_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastSpan(Vector4 value)
	{
		(this._LastSpan_k__BackingField).x = value.x;
		(this._LastSpan_k__BackingField).y = value.y;
		(this._LastSpan_k__BackingField).z = value.z;
		(this._LastSpan_k__BackingField).w = value.w;
		return;
	}

	[CompilerGenerated]
	public int get_LastSide()
	{
		return this._LastSide_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastSide(int value)
	{
		this._LastSide_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		bool bVar4;
		int iVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Object_o *__this_02;
		UnityEngine_MeshFilter_o *__this_03;
		UnityEngine_MeshRenderer_o *pUVar8;
		UnityEngine_Material_o *value;
		System_Int32_array *pSVar9;
		int iVar10;
		int iVar11;
		int iVar12;
		int iVar13;
		int iVar14;
		int iVar15;
		UnityEngine_MeshRenderer_o **ppUVar16;
		UnityEngine_Transform_o **ppUVar17;
		UnityEngine_Renderer_o *__this_04;
		UnityEngine_Mesh_o **ppUVar18;

		pUVar6 = UnityEngine_Component.get_transform(this);
		if (pUVar6 != null) {
			pUVar6 = UnityEngine_Transform.Find(pUVar6,"Blade");
			ppUVar17 = &this.blade;
			*ppUVar17 = pUVar6;
			func_0x026009b8(ppUVar17,pUVar6);
			pWVar7 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
			this.grab = pWVar7;
			func_0x026009b8();
			pUVar6 = *ppUVar17;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar6,null);
			if (bVar4) {
				if (pcRam0000000005e1ad28 == (code *)0x0) {
					pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam0000000005e1ad28)(this,0);
				return;
			}
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"KnifeBlood");
			if ((__this_00 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(__this_00), pUVar6 != null)) {
				UnityEngine_Transform.SetParent(pUVar6,*ppUVar17,false);
				if ((*ppUVar17 != null) && (__this_01 = UnityEngine_Component.get_gameObject(*ppUVar17), __this_01 != null)) {
					iVar5 = UnityEngine_GameObject.get_layer(__this_01);
					UnityEngine_GameObject.set_layer(__this_00,iVar5);
					__this_02 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
					UnityEngine_Mesh.ctor(__this_02);
					if (__this_02 != null) {
						UnityEngine_Object.set_name(__this_02,"KnifeBlood");
						ppUVar18 = &this.mesh;
						*ppUVar18 = __this_02;
						func_0x026009b8(ppUVar18,__this_02);
						if (*ppUVar18 != null) {
							UnityEngine_Mesh.MarkDynamic(*ppUVar18);
							__this_03 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
							if (__this_03 != null) {
								UnityEngine_MeshFilter.set_sharedMesh(__this_03,this.mesh);
								pUVar8 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
								ppUVar16 = &this.mr;
								*ppUVar16 = pUVar8;
								func_0x026009b8(ppUVar16,pUVar8);
								__this_04 = *ppUVar16;
								value =  UnityEngine_Resources.Load<object>("Gore/M_KnifeBlood", Method_UnityEngine_Resources_Load<Material>__);
								if (__this_04 != null) {
									UnityEngine_Renderer.set_sharedMaterial(__this_04,value);
									if (*ppUVar16 != null) {
										UnityEngine_Renderer.set_shadowCastingMode(*ppUVar16,0);
										if (*ppUVar16 != null) {
											UnityEngine_Renderer.set_receiveShadows(*ppUVar16,false);
											if (*ppUVar16 != null) {
												UnityEngine_Renderer.set_enabled(*ppUVar16,false);
												pSVar9 = this.tris;
												if (pSVar9 != null) {
													uVar3 = (uint)pSVar9.Length;
													iVar5 = 0;
													iVar10 = 5;
													do {
														iVar11 = 0;
														iVar12 = iVar5 * 0x5a;
														iVar13 = iVar10;
														do {
															iVar14 = 0;
															iVar15 = iVar13;
															do {
																uVar1 = iVar12 + iVar14;
																if (uVar3 <= uVar1) {
		LAB_027d8038:
																	ThrowIndexOutOfRangeException();
																}
																pSVar9[(int)uVar1] = iVar15 + -5;
																if ((uVar3 <= uVar1 + 1) || (pSVar9[(int)(uVar1 + 1)] = iVar15, uVar3 <= uVar1 + 2)) goto LAB_027d8038;
																pSVar9[(int)(uVar1 + 2)] = iVar15 + -4;
																if (uVar3 <= uVar1 + 3) goto LAB_027d8038;
																pSVar9[iVar12 + iVar14 + 3] = iVar15 + -5;
																if (uVar3 <= uVar1 + 4) goto LAB_027d8038;
																pSVar9[iVar12 + iVar14 + 4] = iVar15 + -1;
																if (uVar3 <= uVar1 + 5) goto LAB_027d8038;
																iVar2 = iVar12 + iVar14;
																iVar14 = iVar14 + 6;
																pSVar9[iVar2 + 5] = iVar15;
																iVar15 = iVar15 + 1;
															} while (iVar14 != 0x12);
															iVar11 = iVar11 + 1;
															iVar12 = iVar12 + 0x12;
															iVar13 = iVar13 + 4;
														} while (iVar11 != 5);
														iVar5 = iVar5 + 1;
														iVar10 = iVar10 + 0x18;
														if (iVar5 == 0x10) {
															return;
														}
													} while( true );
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
		ThrowNullReferenceException();
	}

	public void Stain(Vector3 worldPoint, Vector3 worldDir, bool stab, float tipDepth)
	{
		uint uVar1;
		float fVar2;
		bool bVar3;
		int iVar4;
		MethodInfo *method_00;
		int iVar5;
		Wardraft_Weapons_KnifeBlood_Mark_array *pWVar6;
		UnityEngine_Transform_o *x;
		UnityEngine_Object_o *x_00;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;

		x = this.blade;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			x_00 = this.mesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x_00,null);
			if (!bVar3) {
				if (this.blade != null) {
					UVar10 = UnityEngine_Transform.InverseTransformPoint(this.blade,worldPoint);
					if (this.blade != null) {
						UVar11 = UnityEngine_Transform.InverseTransformDirection(this.blade,worldDir);
						fVar7 = UnityEngine_Time.get_time();
						iVar4 = UnityEngine_Random.Range(0,4);
						if (stab) {
							fVar8 = 0.0131;
							fVar9 = 0.177;
							iVar5 = 0;
							fVar2 = 0.178 - tipDepth;
							if (tipDepth < 0.015) {
								fVar2 = 0.163;
							}
						}
						else {
							fVar2 = UVar10.z;
							if (UVar10.z < 0.0275) {
								fVar2 = 0.0275;
							}
							fVar8 = -0.0045;
							fVar9 = fVar2 + 0.035;
							iVar5 = -1;
							fVar2 = fVar2 + -0.035;
							if (0.0 <= UVar11.x) {
								iVar5 = 1;
							}
						}
						pWVar6 = this.stains;
						uVar1 = this.next;
						if (pWVar6 != null) {
							if (uVar1 < (uint)pWVar6.Length) {
								pWVar6[(int)uVar1].z0 = fVar2;
								pWVar6[(int)uVar1].z1 = fVar9;
								pWVar6[(int)uVar1].y0 = -0.0161;
								pWVar6[(int)uVar1].y1 = fVar8;
								pWVar6[(int)uVar1].side = iVar5;
								pWVar6[(int)uVar1].cell = iVar4;
								pWVar6[(int)uVar1].bornAt = fVar7;
								pWVar6[(int)uVar1].active = true;
								pWVar6[(int)uVar1].field_0x1f = 0;
								*(undefined2 *)&pWVar6[(int)uVar1].field_0x1d = 0;
								iVar4 = this.next;
								(this._LastSpan_k__BackingField).z = -0.0161;
								(this._LastSpan_k__BackingField).x = fVar2;
								(this._LastSpan_k__BackingField).y = fVar9;
								(this._LastSpan_k__BackingField).w = fVar8;
								uVar1 = iVar4 + 8;
								if (-1 < iVar4 + 1) {
									uVar1 = iVar4 + 1;
								}
								this.next = (iVar4 + 1) - (uVar1 & 0xfffffff8);
								this._LastSide_k__BackingField = iVar5;
								Wardraft_Weapons_KnifeBlood.Rebuild(this,method_00);
								this.nextColour = 0.0;
								return;
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void Clear()
	{
		ulonglong uVar1;
		bool bVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		ulong uVar4;
		Wardraft_Weapons_KnifeBlood_Mark_array *pWVar5;
		bool *pbVar6;
		UnityEngine_Object_o *x;
		undefined1 auVar7 [16];

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		pWVar5 = this.stains;
		if (pWVar5 != null) {
			uVar1 = pWVar5.Length;
			uVar4 = 0;
			pbVar6 = &pWVar5[0].active;
			do {
				if ((uint)uVar1 <= uVar4) {
					ThrowIndexOutOfRangeException(auVar7._0_8_,auVar7._8_8_);
				}
				uVar4 = uVar4 + 1;
				*pbVar6 = false;
				pbVar6 = pbVar6 + 0x20;
			} while (uVar4 != 8);
			x = this.mr;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar2) {
				return;
			}
			pUVar3 = this.mr;
			if (pUVar3 != null) {
				if (pcRam0000000005e1a1e8 == (code *)0x0) {
					pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1e8)(pUVar3,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Rebuild()
	{
		float fVar1;
		int iVar2;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		char cVar3;
		Wardraft_Weapons_KnifeBlood_Mark_array *pWVar4;
		uint uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		long lVar7;
		int q;
		int iVar8;
		long lVar9;
		ulong uVar10;
		long lVar11;
		UnityEngine_Vector3_array *pUVar12;
		float fVar13;
		UnityEngine_Bounds_o UStack_b0;
		Wardraft_Weapons_KnifeBlood_Mark_o WStack_90;

		lVar9 = 0;
		uVar10 = 0;
		q = 0;
		do {
			pWVar4 = this.stains;
			if (pWVar4 == null) goto LAB_027d826c;
			if ((uint)pWVar4.Length <= uVar10) {
		LAB_027d8268:
				ThrowIndexOutOfRangeException();
			}
			if ((&pWVar4[0].active)[lVar9] != false) {
				WStack_90._8_8_ = *(undefined8 *)((long)&pWVar4[0].y0 + lVar9);
				WStack_90._0_8_ = *(undefined8 *)((long)&pWVar4[0].z0 + lVar9);
				WStack_90._24_8_ = *(undefined8 *)((long)&pWVar4[0].bornAt + lVar9);
				WStack_90._16_8_ = *(undefined8 *)((long)&pWVar4[0].side + lVar9);
				iVar2 = WStack_90.side;
				iVar8 = q;
				if (-1 < WStack_90.side) {
					iVar8 = q + 1;
					Wardraft_Weapons_KnifeBlood.Quad(this,q,&WStack_90,0.0027,in_x3);
					q = iVar8;
					if (iVar2 != 0) goto LAB_027d80ec;
				}
				q = iVar8 + 1;
				Wardraft_Weapons_KnifeBlood.Quad(this,iVar8,&WStack_90,-0.0027,in_x3);
			}
		LAB_027d80ec:
			uVar10 = uVar10 + 1;
			lVar9 = lVar9 + 0x20;
		} while (uVar10 != 8);
		if (q < 0x10) {
			uVar5 = q * 0x18;
			iVar8 = q;
			cVar3 = cRam0000000005e09062;
			do {
				lVar9 = 0;
				lVar11 = (ulong)uVar5 << 0x20;
				do {
					pUVar12 = this.verts;
					if (cVar3 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cVar3 = '\x01';
						cRam0000000005e09062 = '\x01';
					}
					if (pUVar12 == null) goto LAB_027d826c;
					if ((ulong)(uint)pUVar12.Length <= (ulong)uVar5 + lVar9) goto LAB_027d8268;
					lVar7 = lVar11 >> 0x20;
					lVar9 = lVar9 + 1;
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					lVar11 = lVar11 + 0x100000000;
					fVar1 = (pUVar6.zeroVector).y;
					fVar13 = (pUVar6.zeroVector).z;
					pUVar12[lVar7].x = (pUVar6.zeroVector).x;
					pUVar12[lVar7].y = fVar1;
					pUVar12[lVar7].z = fVar13;
				} while (lVar9 != 0x18);
				iVar8 = iVar8 + 1;
				uVar5 = uVar5 + 0x18;
			} while (iVar8 != 0x10);
		}
		if (this.mesh != null) {
			UnityEngine_Mesh.set_vertices(this.mesh,this.verts);
			if (this.mesh != null) {
				UnityEngine_Mesh.set_uv(this.mesh,this.uvs);
				if (this.mesh != null) {
					UnityEngine_Mesh.set_colors32(this.mesh,this.cols);
					if (this.mesh != null) {
						UnityEngine_Mesh.set_triangles(this.mesh,this.tris);
						if (this.mesh != null) {
							UStack_b0.m_Center.z = 0.09275;
							UStack_b0.m_Extents.x = 0.01;
							UStack_b0.m_Center.x = 0.0;
							UStack_b0.m_Center.y = 0.0;
							UStack_b0.m_Extents.y = 0.02;
							UStack_b0.m_Extents.z = 0.09525;
							UnityEngine_Mesh.set_bounds(this.mesh,&UStack_b0);
							if (this.mr != null) {
								UnityEngine_Renderer.set_enabled(this.mr,0 < q);
								Wardraft_Weapons_KnifeBlood.Colour(this,method_00);
								return;
							}
						}
					}
				}
			}
		}
		LAB_027d826c:
		ThrowNullReferenceException();
	}

	private void Quad(int q, in KnifeBlood.Mark s, float x)
	{
		ulong uVar1;
		int iVar2;
		int iVar3;
		float side;
		float fVar4;
		MethodInfo *method_00;
		Wardraft_Weapons_KnifeBlood_Mark_o *method_01;
		uint uVar5;
		long lVar6;
		UnityEngine_Vector2_array *pUVar7;
		long lVar8;
		long lVar9;
		long lVar10;
		UnityEngine_Vector3_array *pUVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float z;
		float fVar15;
		float fVar16;
		float afStack_98 [2];

		afStack_98[0] = 0.0;
		afStack_98[1] = 0.0;
		iVar3 = s.cell;
		side = 1.0;
		if (x < 0.0) {
			side = -1.0;
		}
		iVar2 = iVar3;
		if (iVar3 < 0) {
			iVar2 = iVar3 + 1;
		}
		lVar8 = 0;
		uVar5 = q * 0x18;
		method_01 = s;
		do {
			fVar12 = (float)(int)lVar8 / 5.0;
			fVar4 = fVar12;
			if (fVar12 < 0.0) {
				fVar4 = 0.0;
			}
			lVar9 = 0;
			lVar10 = (ulong)uVar5 << 0x20;
			do {
				fVar16 = (float)(int)lVar9 / 3.0;
				fVar15 = fVar16;
				if (fVar16 < 0.0) {
					fVar15 = 0.0;
				}
				z = s.z0 + fVar15 * (s.z1 - s.z0);
				Wardraft_Weapons_KnifeBlood.Outline(z,afStack_98 + 1,afStack_98,method_01);
				pUVar11 = this.verts;
				fVar15 = s.y0;
				if (s.y0 <= afStack_98[1] + 0.0004) {
					fVar15 = afStack_98[1] + 0.0004;
				}
				fVar13 = s.y1;
				if (afStack_98[0] + -0.0004 <= s.y1) {
					fVar13 = afStack_98[0] + -0.0004;
				}
				fVar14 = fVar15;
				if (fVar15 <= fVar13) {
					fVar14 = fVar13;
				}
				fVar15 = fVar15 + fVar4 * (fVar14 - fVar15);
				fVar13 = Wardraft_Weapons_KnifeBlood.HalfThickness(fVar15,z,side,method_00);
				if (pUVar11 == null) {
		LAB_027d853c:
					ThrowNullReferenceException();
				}
				uVar1 = (ulong)uVar5 + lVar9;
				if ((uint)pUVar11.Length <= uVar1) {
		LAB_027d8540:
					ThrowIndexOutOfRangeException();
				}
				lVar6 = lVar10 >> 0x20;
				pUVar11[lVar6].x = side * (fVar13 + 0.00025);
				pUVar11[lVar6].y = fVar15;
				pUVar11[lVar6].z = z;
				pUVar7 = this.uvs;
				if (pUVar7 == null) goto LAB_027d853c;
				if ((uint)pUVar7.Length <= uVar1) goto LAB_027d8540;
				lVar9 = lVar9 + 1;
				lVar10 = lVar10 + 0x100000000;
				pUVar7[lVar6].x = (float)(iVar3 % 2) * 0.5 + fVar16 * 0.5;
				pUVar7[lVar6].y = (float)(iVar2 >> 1) * 0.5 + fVar12 * 0.5;
			} while (lVar9 != 4);
			lVar8 = lVar8 + 1;
			uVar5 = uVar5 + 4;
			if (lVar8 == 6) {
				return;
			}
		} while( true );
	}

	private void Colour()
	{
		long lVar1;
		int iVar2;
		undefined4 uVar3;
		UnityEngine_Mesh_o *pUVar4;
		Wardraft_Weapons_KnifeBlood_Mark_array *pWVar5;
		uint uVar6;
		long lVar7;
		long lVar8;
		UnityEngine_Color32_array *pUVar9;
		ulong uVar10;
		int iVar11;
		int iVar12;
		undefined8 unaff_x30;
		float fVar13;
		undefined8 unaff_d9;
		float fVar14;
		undefined1 auVar15 [16];

		auVar15._8_8_ = method;
		auVar15._0_8_ = this;
		uVar10 = 0;
		iVar11 = 0;
		do {
			pWVar5 = this.stains;
			if (pWVar5 == null) goto LAB_027d86ac;
			if ((uint)pWVar5.Length <= uVar10) {
		LAB_027d86a8:
				ThrowIndexOutOfRangeException(auVar15._0_8_,auVar15._8_8_);
			}
			iVar12 = iVar11;
			if (pWVar5[uVar10].active != false) {
				iVar2 = pWVar5[uVar10].side;
				fVar14 = pWVar5[uVar10].bornAt;
				fVar13 = UnityEngine_Time.get_time();
				fVar14 = (fVar13 - fVar14) / 40.0;
				fVar13 = fVar14;
				if (1.0 < fVar14) {
					fVar13 = 1.0;
				}
				if (fVar14 < 0.0) {
					fVar13 = 0.0;
				}
				if (fVar13 <= 0.0) {
					fVar13 = 0.0;
				}
				fVar14 = fVar13 * -0.030000001 + 0.07;
				auVar15 = func_0x026bdcf4(CONCAT44(fVar14,fVar13 * -0.55999994 + 0.78),fVar14, fVar13 * -0.020000001 + 0.05,fVar13 * -0.099999964 + 0.95,0);
				iVar12 = 1;
				if (iVar2 == 0) {
					iVar12 = 2;
				}
				iVar12 = iVar11 + iVar12;
				uVar6 = iVar11 * 0x18;
				do {
					lVar7 = 0;
					lVar8 = (ulong)uVar6 << 0x20;
					do {
						pUVar9 = this.cols;
						if (pUVar9 == null) goto LAB_027d86ac;
						if ((ulong)(uint)pUVar9.Length <= (ulong)uVar6 + lVar7) goto LAB_027d86a8;
						lVar7 = lVar7 + 1;
						lVar1 = lVar8 >> 0x1e;
						lVar8 = lVar8 + 0x100000000;
						*(int *)((long)&pUVar9[0].rgba + lVar1) = auVar15._0_4_;
					} while (lVar7 != 0x18);
					iVar11 = iVar11 + 1;
					uVar6 = uVar6 + 0x18;
				} while (iVar11 != iVar12);
			}
			iVar11 = iVar12;
			uVar6 = (uint)((ulong)unaff_d9 >> 0x20);
			uVar10 = uVar10 + 1;
		} while (uVar10 != 8);
		pUVar4 = this.mesh;
		if (pUVar4 != null) {
			pUVar9 = this.cols;
			uVar3 = FUN_054652b8(pUVar9,0,2,4,pUVar9,0,Method_UnityEngine_Mesh_SetArrayForChannel<Color32>__);
			FUN_054490d0(pUVar4,3,2,4,pUVar9,uVar3,0,uVar3,(ulong)uVar6 << 0x20,0,unaff_x30);
			return;
		}
		LAB_027d86ac:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		long lVar1;
		int iVar2;
		ulonglong uVar3;
		bool bVar4;
		undefined4 uVar5;
		UnityEngine_MeshRenderer_o *pUVar6;
		UnityEngine_Mesh_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Weapons_KnifeBlood_Mark_array *pWVar8;
		Wardraft_Combat_CombatNetwork_o *pWVar9;
		uint uVar10;
		long lVar11;
		bool *pbVar12;
		long lVar13;
		UnityEngine_Color32_array *pUVar14;
		ulong uVar15;
		UnityEngine_Object_o *pUVar16;
		Wardraft_Interaction_Grabbable_o *x;
		int iVar17;
		int iVar18;
		undefined8 unaff_x30;
		float fVar19;
		undefined8 unaff_d9;
		float fVar20;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		pWVar9 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (pWVar9 == null) {
			bVar4 = false;
		}
		else {
			bVar4 = pWVar9._LocalDead_k__BackingField;
		}
		if ((bVar4 == false) && (this.wasDead != false)) {
			Wardraft_Weapons_KnifeBlood.Clear(this,method);
		}
		this.wasDead = bVar4;
		pUVar16 = this.mr;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar16,null);
		if (!bVar4) {
			if (this.mr == null) {
		LAB_027d8840:
				ThrowNullReferenceException();
			}
			bVar4 = UnityEngine_Renderer.get_enabled(this.mr);
			if (!bVar4) {
				return;
			}
			x = this.grab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				if (this.grab == null) goto LAB_027d8840;
				if (this.grab._HeldElsewhere_k__BackingField != false) goto code_r0x027d8270;
			}
			bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
			if (!bVar4) {
		code_r0x027d8270:
				pWVar8 = this.stains;
				if (pWVar8 != null) {
					uVar3 = pWVar8.Length;
					uVar15 = 0;
					pbVar12 = &pWVar8[0].active;
					do {
						uVar15 = uVar15 + 1;
						*pbVar12 = false;
						pbVar12 = pbVar12 + 0x20;
					} while (uVar15 != 8);
					pUVar16 = this.mr;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
					if (!bVar4) {
						return;
					}
					pUVar6 = this.mr;
					if (pUVar6 != null) {
						if (pcRam0000000005e1a1e8 == (code *)0x0) {
							pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam0000000005e1a1e8)(pUVar6,0);
						return;
					}
				}
				ThrowNullReferenceException();
			}
			fVar19 = UnityEngine_Time.get_unscaledTime();
			if (this.nextColour <= fVar19) {
				fVar19 = UnityEngine_Time.get_unscaledTime();
				this.nextColour = fVar19 + 0.25;
				uVar15 = 0;
				iVar17 = 0;
				do {
					pWVar8 = this.stains;
					if (pWVar8 == null) goto LAB_027d86ac;
					if ((uint)pWVar8.Length <= uVar15) {
		LAB_027d86a8:
						ThrowIndexOutOfRangeException();
					}
					iVar18 = iVar17;
					if (pWVar8[uVar15].active != false) {
						iVar2 = pWVar8[uVar15].side;
						fVar20 = pWVar8[uVar15].bornAt;
						fVar19 = UnityEngine_Time.get_time();
						fVar20 = (fVar19 - fVar20) / 40.0;
						fVar19 = fVar20;
						if (1.0 < fVar20) {
							fVar19 = 1.0;
						}
						if (fVar20 < 0.0) {
							fVar19 = 0.0;
						}
						if (fVar19 <= 0.0) {
							fVar19 = 0.0;
						}
						fVar20 = fVar19 * -0.030000001 + 0.07;
						uVar5 = func_0x026bdcf4(CONCAT44(fVar20,fVar19 * -0.55999994 + 0.78),fVar20, fVar19 * -0.020000001 + 0.05,fVar19 * -0.099999964 + 0.95,0);
						iVar18 = 1;
						if (iVar2 == 0) {
							iVar18 = 2;
						}
						iVar18 = iVar17 + iVar18;
						uVar10 = iVar17 * 0x18;
						do {
							lVar11 = 0;
							lVar13 = (ulong)uVar10 << 0x20;
							do {
								pUVar14 = this.cols;
								if (pUVar14 == null) goto LAB_027d86ac;
								if ((ulong)(uint)pUVar14.Length <= (ulong)uVar10 + lVar11) goto LAB_027d86a8;
								lVar11 = lVar11 + 1;
								lVar1 = lVar13 >> 0x1e;
								lVar13 = lVar13 + 0x100000000;
								*(undefined4 *)((long)&pUVar14[0].rgba + lVar1) = uVar5;
							} while (lVar11 != 0x18);
							iVar17 = iVar17 + 1;
							uVar10 = uVar10 + 0x18;
						} while (iVar17 != iVar18);
					}
					iVar17 = iVar18;
					uVar10 = (uint)((ulong)unaff_d9 >> 0x20);
					uVar15 = uVar15 + 1;
				} while (uVar15 != 8);
				pUVar7 = this.mesh;
				if (pUVar7 != null) {
					pUVar14 = this.cols;
					uVar5 = FUN_054652b8(pUVar14,0,2,4,pUVar14,0, Method_UnityEngine_Mesh_SetArrayForChannel<Color32>__);
					FUN_054490d0(pUVar7,3,2,4,pUVar14,uVar5,0,uVar5,(ulong)uVar10 << 0x20,0,unaff_x30);
					return;
				}
		LAB_027d86ac:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		Wardraft_Weapons_KnifeBlood_Mark_array *pWVar1;
		UnityEngine_Vector3_array *pUVar2;
		UnityEngine_Vector2_array *pUVar3;
		UnityEngine_Color32_array *pUVar4;
		System_Int32_array *pSVar5;

		pWVar1 =  func_0x02600adc(Wardraft_Weapons_KnifeBlood_Mark___TypeInfo,8);
		this.stains = pWVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x180);
		this.verts = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,0x180);
		this.uvs = pUVar3;
		func_0x026009b8();
		pUVar4 = func_0x02600adc(UnityEngine_Color32___TypeInfo,0x180);
		this.cols = pUVar4;
		func_0x026009b8();
		pSVar5 = func_0x02600adc(int___TypeInfo,0x5a0);
		this.tris = pSVar5;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[CompilerGenerated]
	internal static void <HalfThickness>g__Add|34_0(float v, float w, ref KnifeBlood.<>c__DisplayClass34_0 )
	{
		if (0.0 <= param_1) {
			*param_3 = CONCAT44(param_2 + (float)((ulong)*param_3 >> 0x20), param_1 * param_2 + (float)*param_3);
		}
		return;
	}
}

