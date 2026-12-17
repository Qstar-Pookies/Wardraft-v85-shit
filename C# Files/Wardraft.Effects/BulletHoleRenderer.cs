// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct BulletHoleRenderer.Mark // TypeDefIndex: 715
{
	// Fields
	public bool used; // 0x0
	public bool hidden; // 0x1
	public Transform anchor; // 0x8
	public Matrix4x4 lastMatrix; // 0x10
	public Vector3 l0; // 0x50
	public Vector3 l1; // 0x5C
	public Vector3 l2; // 0x68
	public Vector3 l3; // 0x74
	public Vector3 ln; // 0x80
	public IImpactMarkCarrier carrier; // 0x90
	public float phase; // 0x98
	public Vector3 w0; // 0x9C
	public Vector3 w1; // 0xA8
	public Vector3 w2; // 0xB4
	public Vector3 w3; // 0xC0
	public Vector3 wn; // 0xCC
	public Vector3 wc; // 0xD8
	public Vector3 lastShift; // 0xE4
	public int cell; // 0xF0
	public float size; // 0xF4
}

// Namespace: Wardraft.Effects
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BulletHoleRenderer : MonoBehaviour // TypeDefIndex: 716
{
	// Fields
	[SerializeField]
	private int maxHoles; // 0x20
	[SerializeField]
	[Tooltip("Pushes holes off the surface a little so they don't flicker.")]
	private float surfaceOffset; // 0x24
	[SerializeField]
	[Tooltip("(2026-11-19) false = the ORIGINAL single bullet-hole texture (BulletHole.png, whole UV, tinted by the vertex colour); true = the visuals_1118 4 x 2 atlas (cell per surface).")]
	private bool useAtlas; // 0x28
	public const int Columns = 4;
	public const int Rows = 2;
	private Mesh mesh; // 0x30
	private Vector3[] vertices; // 0x38
	private Vector3[] normals; // 0x40
	private Vector2[] uvs; // 0x48
	private Color32[] colors; // 0x50
	private int next; // 0x58
	private bool dirty; // 0x5C
	private BulletHoleRenderer.Mark[] marks; // 0x60
	[CompilerGenerated]
	private int <Added>k__BackingField; // 0x68

	// Properties
	public int Added { get; set; }
	public int Capacity { get; }
	public int Count { get; }
	public int NextSlot { get; }

	// Methods

	[CompilerGenerated]
	public int get_Added()
	{
		return this._Added_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Added(int value)
	{
		this._Added_k__BackingField = value;
		return;
	}

	public int get_Capacity()
	{
		return this.maxHoles;
	}

	public int get_Count()
	{
		Wardraft_Effects_BulletHoleRenderer_Mark_o *pWVar1;
		bool bVar2;
		int iVar3;
		ulong uVar4;
		int iVar5;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar6;
		bool *pbVar7;

		pWVar6 = this.marks;
		if (pWVar6 != null) {
			iVar5 = (int)pWVar6.Length;
			if (0 < iVar5) {
				uVar4 = 0;
				iVar3 = 0;
				pbVar7 = &pWVar6[0].hidden;
				do {
					bVar2 = *pbVar7;
					pWVar1 = (pbVar7 + -1);
					uVar4 = uVar4 + 1;
					pbVar7 = pbVar7 + 0xf8;
					iVar3 = iVar3 + (uint)(byte)(pWVar1.used & (bVar2 & 1U) == 0);
				} while ((long)uVar4 < (long)iVar5);
				return iVar3;
			}
		}
		return 0;
	}

	public bool TryGet(int i, out Vector3 centre, out Vector3 normal, out int cell, out float size)
	{
		uint uVar1;
		uint uVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar4;
		ulong uVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Vector3_o *pUVar7;
		UnityEngine_Vector3_o *pUVar8;
		UnityEngine_Vector3_o *pUVar9;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar17;
		undefined8 uVar16;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;

		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar10 = (pUVar3.zeroVector).x;
		fVar11 = (pUVar3.zeroVector).y;
		fVar14 = (pUVar3.zeroVector).z;
		normal.x = fVar10;
		normal.y = fVar11;
		normal.z = fVar14;
		centre.x = fVar10;
		centre.y = fVar11;
		centre.z = fVar14;
		*cell = -1;
		*size = 0.0;
		if (((-1 < i) && (pWVar4 = this.marks, pWVar4 != null)) && (uVar1 = (uint)pWVar4.Length, i < (int)uVar1)) {
			if (uVar1 <= (uint)i) goto LAB_02888814;
			if ((pWVar4[(uint)i].used != false) && (pWVar4[(uint)i].hidden == false)) {
				pUVar6 = this.vertices;
				if (pUVar6 == null) goto LAB_02888818;
				uVar1 = (uint)pUVar6.Length;
				uVar2 = i << 2;
				if (uVar2 < uVar1) {
					uVar5 = (ulong)(int)uVar2;
					if ((((uint)(uVar5 | 1) < uVar1) && ((uint)(uVar5 | 2) < uVar1)) && ((uint)(uVar5 | 3) < uVar1)) {
						pUVar9 = pUVar6.m_Items + uVar5;
						pUVar7 = pUVar6.m_Items + (uVar5 | 1);
						pUVar8 = pUVar6.m_Items + (uVar5 | 2);
						fVar10 = pUVar9.z;
						fVar11 = pUVar7.z;
						uVar15 = pUVar9.x;
						uVar17 = pUVar9.y;
						uVar18 = pUVar7.x;
						uVar20 = pUVar7.y;
						fVar14 = pUVar8.z;
						pUVar7 = pUVar6.m_Items + (uVar5 | 3);
						uVar12 = pUVar8.x;
						uVar13 = pUVar8.y;
						uVar19 = pUVar7.x;
						uVar21 = pUVar7.y;
						fVar22 = pUVar7.z;
						uVar16 = NEON_fmov(0x3e800000,4);
						centre.x = ((float)uVar15 + (float)uVar18 + (float)uVar12 + (float)uVar19) * (float)uVar16;
						centre.y = ((float)uVar17 + (float)uVar20 + (float)uVar13 + (float)uVar21) * (float)((ulong)uVar16 >> 0x20);
						centre.z = (fVar10 + fVar11 + fVar14 + fVar22) * 0.25;
						pUVar6 = this.normals;
						if (pUVar6 == null) {
		LAB_02888818:
							ThrowNullReferenceException();
						}
						if (uVar2 < (uint)pUVar6.Length) {
							fVar10 = pUVar6[uVar5].y;
							fVar11 = pUVar6[uVar5].z;
							normal.x = pUVar6[uVar5].x;
							normal.y = fVar10;
							normal.z = fVar11;
							pWVar4 = this.marks;
							if (pWVar4 == null) goto LAB_02888818;
							if ((uint)i < (uint)pWVar4.Length) {
								*cell = pWVar4[(uint)i].cell;
								*size = pWVar4[(uint)i].size;
								return true;
							}
						}
					}
				}
		LAB_02888814:
				ThrowIndexOutOfRangeException();
			}
		}
		return false;
	}

	public int get_NextSlot()
	{
		return this.next;
	}

	private void Awake()
	{
		uint uVar1;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_array *pUVar2;
		UnityEngine_Vector2_array *pUVar3;
		UnityEngine_Color32_array *pUVar4;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar5;
		System_Int32_array *value;
		UnityEngine_Object_o *__this_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Transform_o *pUVar6;
		long lVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		uint uVar9;
		int iVar10;
		UnityEngine_Vector3_array **ppUVar11;
		UnityEngine_Vector3_array **ppUVar12;
		UnityEngine_Mesh_o *__this_02;
		UnityEngine_Vector2_array **ppUVar13;
		UnityEngine_Color32_array **ppUVar14;
		UnityEngine_Mesh_o **ppUVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		undefined8 uVar19;
		UnityEngine_Bounds_o UStack_78;

		iVar10 = this.maxHoles << 2;
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,iVar10);
		ppUVar11 = &this.vertices;
		*ppUVar11 = pUVar2;
		func_0x026009b8(ppUVar11,pUVar2);
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,iVar10);
		ppUVar12 = &this.normals;
		*ppUVar12 = pUVar2;
		func_0x026009b8(ppUVar12,pUVar2);
		pUVar3 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,iVar10);
		ppUVar13 = &this.uvs;
		*ppUVar13 = pUVar3;
		func_0x026009b8(ppUVar13,pUVar3);
		pUVar4 = func_0x02600adc(UnityEngine_Color32___TypeInfo,iVar10);
		ppUVar14 = &this.colors;
		*ppUVar14 = pUVar4;
		func_0x026009b8(ppUVar14);
		pWVar5 =  func_0x02600adc(Wardraft_Effects_BulletHoleRenderer_Mark___TypeInfo,this.maxHoles);
		this.marks = pWVar5;
		func_0x026009b8();
		value = func_0x02600adc(int___TypeInfo,this.maxHoles * 6);
		if (0 < this.maxHoles) {
			if (value == null) goto LAB_02888cf8;
			uVar1 = (uint)value.Length;
			lVar7 = 0;
			uVar9 = 5;
			iVar10 = 3;
			do {
				if (uVar1 <= uVar9 - 5) {
		LAB_02888cf4:
					ThrowIndexOutOfRangeException();
				}
				value[(int)(uVar9 - 5)] = iVar10 + -3;
				if (uVar1 <= uVar9 - 4) goto LAB_02888cf4;
				value[(int)(uVar9 - 4)] = iVar10 + -1;
				if (uVar1 <= uVar9 - 3) goto LAB_02888cf4;
				value[(int)(uVar9 - 3)] = iVar10 + -2;
				if (uVar1 <= uVar9 - 2) goto LAB_02888cf4;
				value[(int)(uVar9 - 2)] = iVar10 + -3;
				if ((uVar1 <= uVar9 - 1) || (value[(int)(uVar9 - 1)] = iVar10, uVar1 <= uVar9)) goto LAB_02888cf4;
				value[(int)uVar9] = iVar10 + -1;
				lVar7 = lVar7 + 1;
				uVar9 = uVar9 + 6;
				iVar10 = iVar10 + 4;
			} while (lVar7 < this.maxHoles);
		}
		__this_00 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(__this_00);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,"BulletHoles");
			ppUVar15 = &this.mesh;
			*ppUVar15 = __this_00;
			func_0x026009b8(ppUVar15,__this_00);
			if (*ppUVar15 != null) {
				UnityEngine_Mesh.MarkDynamic(*ppUVar15);
				if (*ppUVar15 != null) {
					UnityEngine_Mesh.set_vertices(*ppUVar15,*ppUVar11);
					if (*ppUVar15 != null) {
						UnityEngine_Mesh.set_normals(*ppUVar15,*ppUVar12);
						if (*ppUVar15 != null) {
							UnityEngine_Mesh.set_uv(*ppUVar15,*ppUVar13);
							if (*ppUVar15 != null) {
								UnityEngine_Mesh.set_colors32(*ppUVar15,*ppUVar14);
								if (*ppUVar15 != null) {
									UnityEngine_Mesh.set_triangles(*ppUVar15,value);
									__this_02 = *ppUVar15;
									pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar19._0_4_ = (pUVar8.zeroVector).x;
									uVar19._4_4_ = (pUVar8.zeroVector).y;
									fVar18 = (pUVar8.zeroVector).z;
									if (cRam0000000005e09063 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09063 = '\x01';
										pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									if (__this_02 != null) {
										uVar16 = (pUVar8.oneVector).x;
										uVar17 = (pUVar8.oneVector).y;
										UStack_78.m_Extents.x = (float)uVar16 * 100000.0 * 0.5;
										UStack_78.m_Extents.y = (float)uVar17 * 100000.0 * 0.5;
										UStack_78.m_Extents.z = (pUVar8.oneVector).z * 100000.0 * 0.5;
										UStack_78.m_Center._0_8_ = uVar19;
										UStack_78.m_Center.z = fVar18;
										UnityEngine_Mesh.set_bounds(__this_02,&UStack_78);
										__this_01 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
										if (__this_01 != null) {
											UnityEngine_MeshFilter.set_sharedMesh(__this_01,this.mesh);
											pUVar6 = UnityEngine_Component.get_transform(this);
											position = UnityEngine_Vector3.zeroVector;
											if (pUVar6 != null) {
												UnityEngine_Transform.SetPositionAndRotation(pUVar6,position, UnityEngine_Quaternion.identityQuaternion);
												pUVar6 = UnityEngine_Component.get_transform(this);
												if (pUVar6 != null) {
													UnityEngine_Transform.set_localScale(pUVar6,UnityEngine_Vector3.oneVector);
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
		LAB_02888cf8:
		ThrowNullReferenceException();
	}

	public void Add(Vector3 point, Vector3 normal, float size, Color32 tint)
	{
		UnityEngine_Vector2_o *pUVar1;
		uint i;
		int iVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		System_Math_c *method_00;
		UnityEngine_Transform_o **ppUVar5;
		MethodInfo *method_01;
		uint uVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		UnityEngine_Vector3_o *pUVar8;
		ulong uVar9;
		UnityEngine_Vector2_array *pUVar10;
		long lVar11;
		ulong uVar12;
		int iVar13;
		long lVar14;
		UnityEngine_Vector3_o *pUVar15;
		UnityEngine_Vector3_array *pUVar16;
		UnityEngine_Color32_array *pUVar17;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar18;
		UnityEngine_Vector3_o *pUVar19;
		UnityEngine_Vector3_o *pUVar20;
		UnityEngine_Vector2_o UVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Quaternion_o UVar39;
		UnityEngine_Quaternion_o rotation;

		fVar29 = normal.z;
		fVar28 = normal.y;
		fVar27 = normal.x;
		method_00 = this;
		if (this.marks == null) {
			return;
		}
		fVar30 = fVar29 * fVar29 + fVar27 * fVar27 + fVar28 * fVar28;
		if (fVar30 <= 1e-08) {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar27 = (pUVar7.upVector).x;
			fVar28 = (pUVar7.upVector).y;
			fVar29 = (pUVar7.upVector).z;
		}
		else {
			method_00 = System_Math_TypeInfo;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar30 = SQRT(fVar30);
			if (fVar30 <= 1e-05) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar27 = (pUVar7.zeroVector).x;
				fVar28 = (pUVar7.zeroVector).y;
				fVar29 = (pUVar7.zeroVector).z;
			}
			else {
				fVar27 = fVar27 / fVar30;
				fVar28 = fVar28 / fVar30;
				fVar29 = fVar29 / fVar30;
			}
		}
		fVar30 = Wardraft_Effects_BulletHoleRenderer.Hash(point,method_00);
		UVar37.y = -fVar28;
		UVar37.z = -fVar29;
		UVar37.x = -fVar27;
		UVar39 = UnityEngine_Quaternion.LookRotation(UVar37);
		fVar32 = UVar39.w;
		fVar36 = UVar39.z;
		fVar23 = UVar39.y;
		fVar22 = UVar39.x;
		auVar3._4_8_ = 0;
		auVar3._0_4_ = fVar30 * 360.0 * 0.017453292;
		UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar3 << 0x40));
		fVar26 = UVar39.w;
		fVar25 = UVar39.z;
		fVar24 = UVar39.y;
		fVar30 = UVar39.x;
		fVar33 = (fVar22 * fVar24 + fVar32 * fVar25 + fVar36 * fVar26) - fVar23 * fVar30;
		fVar31 = (fVar23 * fVar25 + fVar32 * fVar30 + fVar22 * fVar26) - fVar36 * fVar24;
		fVar34 = (fVar36 * fVar30 + fVar32 * fVar24 + fVar23 * fVar26) - fVar22 * fVar25;
		fVar30 = ((fVar32 * fVar26 - fVar22 * fVar30) - fVar23 * fVar24) - fVar36 * fVar25;
		UVar39.y = fVar34;
		UVar39.x = fVar31;
		UVar39.w = fVar30;
		UVar39.z = fVar33;
		UVar37 = UnityEngine_Quaternion.op_Multiply(UVar39,UnityEngine_Vector3.rightVector);
		rotation.y = fVar34;
		rotation.x = fVar31;
		rotation.w = fVar30;
		rotation.z = fVar33;
		UVar38 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.upVector);
		i = this.next;
		iVar13 = this.maxHoles;
		fVar30 = this.surfaceOffset;
		pWVar18 = this.marks;
		iVar2 = 0;
		if (iVar13 != 0) {
			iVar2 = (int)(i + 1) / iVar13;
		}
		this.next = (i + 1) - iVar2 * iVar13;
		this._Added_k__BackingField = this._Added_k__BackingField + 1;
		if (pWVar18 != null) {
			if ((uint)pWVar18.Length <= i) goto LAB_0288964c;
			fVar26 = point.x + fVar27 * fVar30;
			fVar31 = point.y + fVar28 * fVar30;
			fVar24 = point.z + fVar29 * fVar30;
			fVar25 = size * 0.5;
			fVar36 = fVar25 * UVar37.x;
			fVar32 = fVar25 * UVar37.y;
			fVar33 = fVar25 * UVar37.z;
			fVar34 = fVar25 * UVar38.x;
			fVar35 = fVar25 * UVar38.y;
			fVar25 = fVar25 * UVar38.z;
			func_0x05699bf0(&pWVar18[(int)i].hidden,0,0xf7);
			fVar30 = fVar26 - fVar36;
			fVar22 = fVar31 - fVar32;
			fVar23 = fVar24 - fVar33;
			fVar36 = fVar36 + fVar26;
			fVar32 = fVar32 + fVar31;
			fVar33 = fVar33 + fVar24;
			pUVar19 = &pWVar18[(int)i].w0;
			pUVar19.x = fVar30 - fVar34;
			pWVar18[(int)i].used = true;
			pWVar18[(int)i].cell = 2;
			pWVar18[(int)i].size = size;
			pWVar18[(int)i].w0.y = fVar22 - fVar35;
			pWVar18[(int)i].w0.z = fVar23 - fVar25;
			pUVar20 = &pWVar18[(int)i].w1;
			pUVar20.x = fVar36 - fVar34;
			pWVar18[(int)i].w1.y = fVar32 - fVar35;
			pWVar18[(int)i].w1.z = fVar33 - fVar25;
			pUVar15 = &pWVar18[(int)i].w2;
			pUVar15.x = fVar34 + fVar36;
			pWVar18[(int)i].w2.y = fVar35 + fVar32;
			pWVar18[(int)i].w2.z = fVar25 + fVar33;
			pUVar8 = &pWVar18[(int)i].w3;
			pUVar8.x = fVar34 + fVar30;
			pWVar18[(int)i].w3.y = fVar35 + fVar22;
			pWVar18[(int)i].w3.z = fVar25 + fVar23;
			pWVar18[(int)i].wn.x = fVar27;
			pWVar18[(int)i].wn.y = fVar28;
			pWVar18[(int)i].wn.z = fVar29;
			pWVar18[(int)i].wc.x = fVar26;
			pWVar18[(int)i].wc.y = fVar31;
			pWVar18[(int)i].wc.z = fVar24;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(0x0,null);
			if (bVar4) {
				ppUVar5 = &pWVar18[(int)i].anchor;
				*ppUVar5 = 0x0;
				func_0x026009b8(ppUVar5,0);
			}
			else {
				uVar6 = i << 2;
				if (this.useAtlas == false) {
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					if ((uint)pUVar10.Length <= uVar6) goto LAB_0288964c;
					uVar9 = (ulong)(int)uVar6;
					pUVar10[uVar9].x = 0.0;
					pUVar10[uVar9].y = 0.0;
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					if ((uint)pUVar10.Length <= (uint)(uVar9 | 1)) goto LAB_0288964c;
					pUVar10[uVar9 | 1].x = 1.0;
					pUVar10[uVar9 | 1].y = 0.0;
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					if ((uint)pUVar10.Length <= (uint)(uVar9 | 2)) goto LAB_0288964c;
					UVar21 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
					pUVar10[uVar9 | 2] = UVar21;
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					if ((uint)pUVar10.Length <= (uint)(uVar9 | 3)) goto LAB_0288964c;
					pUVar1 = pUVar10.m_Items + ((uVar9 | 3) - 4);
					fVar30 = 1.0;
					pUVar1[4].x = 0.0;
				}
				else {
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					if ((uint)pUVar10.Length <= uVar6) {
		LAB_0288964c:
						ThrowIndexOutOfRangeException();
					}
					uVar9 = (ulong)(int)uVar6;
					pUVar10[uVar9].x = 0.504;
					pUVar10[uVar9].y = 0.004;
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					uVar12 = uVar9 | 1;
					if ((uint)pUVar10.Length <= (uint)uVar12) goto LAB_0288964c;
					pUVar10[uVar12].x = 0.746;
					pUVar10[uVar12].y = 0.004;
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					uVar12 = uVar9 | 2;
					if ((uint)pUVar10.Length <= (uint)uVar12) goto LAB_0288964c;
					fVar30 = 0.496;
					pUVar10[uVar12].x = 0.746;
					pUVar10[uVar12].y = 0.496;
					pUVar10 = this.uvs;
					if (pUVar10 == null) goto LAB_02889650;
					if ((uint)pUVar10.Length <= (uint)(uVar9 | 3)) goto LAB_0288964c;
					pUVar1 = pUVar10.m_Items + ((uVar9 | 3) - 4);
					pUVar1[4].x = 0.504;
				}
				uVar12 = (ulong)(int)uVar6;
				pUVar1[4].y = fVar30;
				lVar11 = 0;
				lVar14 = uVar12 * 4 + 0x20;
				iVar13 = tint.rgba;
				uVar9 = uVar12;
				if (this.useAtlas != false) {
					iVar13 = -1;
				}
				do {
					pUVar16 = this.normals;
					if (pUVar16 == null) goto LAB_02889650;
					uVar6 = (uint)uVar9;
					if ((uint)pUVar16.Length <= uVar6) goto LAB_0288964c;
					*(float *)((long)&pUVar16[uVar12].x + lVar11) = fVar27;
					*(float *)((long)&pUVar16[uVar12].y + lVar11) = fVar28;
					*(float *)((long)&pUVar16[uVar12].z + lVar11) = fVar29;
					pUVar17 = this.colors;
					if (pUVar17 == null) goto LAB_02889650;
					if ((uint)pUVar17.Length <= uVar6) goto LAB_0288964c;
					lVar11 = lVar11 + 0xc;
					*(int *)((long)&(((pUVar17.m_Items + -4)).obj).klass + lVar14) = iVar13;
					lVar14 = lVar14 + 4;
					uVar9 = (ulong)(uVar6 + 1);
				} while (lVar11 != 0x30);
				UVar38.y = fVar28;
				UVar38.x = fVar27;
				UVar38.z = fVar29;
				Wardraft_Effects_BulletHoleRenderer.Write(this,i,*pUVar19,*pUVar20,*pUVar15,*pUVar8,UVar38,method_01);
				if (this.mesh != null) {
					UnityEngine_Mesh.set_uv(this.mesh,this.uvs);
					if (this.mesh != null) {
						UnityEngine_Mesh.set_colors32(this.mesh,this.colors);
						this.dirty = true;
						return;
					}
				}
			}
		}
		LAB_02889650:
		ThrowNullReferenceException();
	}

	public void Add(Vector3 point, Vector3 normal, float size, int cell, Transform anchor)
	{
		UnityEngine_Vector2_o *pUVar1;
		uint uVar2;
		int iVar3;
		uint i;
		int iVar4;
		undefined1 auVar5 [12];
		UnityEngine_Vector3_o n;
		bool bVar6;
		System_Math_c *method_00;
		UnityEngine_Transform_o **ppUVar7;
		Wardraft_Effects_IImpactMarkCarrier_o *pWVar8;
		MethodInfo *method_01;
		uint uVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		UnityEngine_Vector3_o *pUVar11;
		Wardraft_Effects_IImpactMarkCarrier_c *pWVar12;
		ulong uVar13;
		UnityEngine_Vector2_array *pUVar14;
		long lVar15;
		int *piVar16;
		ulong uVar17;
		long lVar18;
		UnityEngine_Vector3_o *pUVar19;
		UnityEngine_Vector3_array *pUVar20;
		UnityEngine_Color32_array *pUVar21;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar22;
		Wardraft_Effects_IImpactMarkCarrier_o **ppWVar23;
		UnityEngine_Vector3_o *pUVar24;
		UnityEngine_Vector3_o *pUVar25;
		UnityEngine_Vector2_o UVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Quaternion_o UVar42;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;

		fVar34 = normal.z;
		fVar33 = normal.y;
		fVar32 = normal.x;
		method_00 = this;
		if (this.marks == null) {
			return;
		}
		fVar35 = fVar34 * fVar34 + fVar32 * fVar32 + fVar33 * fVar33;
		if (fVar35 <= 1e-08) {
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar32 = (pUVar10.upVector).x;
			fVar33 = (pUVar10.upVector).y;
			fVar34 = (pUVar10.upVector).z;
		}
		else {
			method_00 = System_Math_TypeInfo;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar35 = SQRT(fVar35);
			if (fVar35 <= 1e-05) {
				pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar32 = (pUVar10.zeroVector).x;
				fVar33 = (pUVar10.zeroVector).y;
				fVar34 = (pUVar10.zeroVector).z;
			}
			else {
				fVar32 = fVar32 / fVar35;
				fVar33 = fVar33 / fVar35;
				fVar34 = fVar34 / fVar35;
			}
		}
		fVar35 = Wardraft_Effects_BulletHoleRenderer.Hash(point,method_00);
		UVar43.y = -fVar33;
		UVar43.z = -fVar34;
		UVar43.x = -fVar32;
		UVar42 = UnityEngine_Quaternion.LookRotation(UVar43);
		fVar37 = UVar42.w;
		fVar41 = UVar42.z;
		fVar28 = UVar42.y;
		fVar27 = UVar42.x;
		auVar5._4_8_ = 0;
		auVar5._0_4_ = fVar35 * 360.0 * 0.017453292;
		UVar42 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar5 << 0x40));
		fVar31 = UVar42.w;
		fVar30 = UVar42.z;
		fVar29 = UVar42.y;
		fVar35 = UVar42.x;
		fVar38 = (fVar27 * fVar29 + fVar37 * fVar30 + fVar41 * fVar31) - fVar28 * fVar35;
		fVar36 = (fVar28 * fVar30 + fVar37 * fVar35 + fVar27 * fVar31) - fVar41 * fVar29;
		fVar39 = (fVar41 * fVar35 + fVar37 * fVar29 + fVar28 * fVar31) - fVar27 * fVar30;
		fVar35 = ((fVar37 * fVar31 - fVar27 * fVar35) - fVar28 * fVar29) - fVar41 * fVar30;
		UVar42.y = fVar39;
		UVar42.x = fVar36;
		UVar42.w = fVar35;
		UVar42.z = fVar38;
		UVar43 = UnityEngine_Quaternion.op_Multiply(UVar42,UnityEngine_Vector3.rightVector);
		rotation.y = fVar39;
		rotation.x = fVar36;
		rotation.w = fVar35;
		rotation.z = fVar38;
		UVar44 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.upVector);
		i = this.next;
		iVar3 = this.maxHoles;
		fVar35 = this.surfaceOffset;
		pWVar22 = this.marks;
		iVar4 = 0;
		if (iVar3 != 0) {
			iVar4 = (int)(i + 1) / iVar3;
		}
		this.next = (i + 1) - iVar4 * iVar3;
		this._Added_k__BackingField = this._Added_k__BackingField + 1;
		if (pWVar22 == null) goto LAB_02889650;
		if ((uint)pWVar22.Length <= i) goto LAB_0288964c;
		fVar31 = point.x + fVar32 * fVar35;
		fVar36 = point.y + fVar33 * fVar35;
		fVar29 = point.z + fVar34 * fVar35;
		fVar30 = size * 0.5;
		fVar41 = fVar30 * UVar43.x;
		fVar37 = fVar30 * UVar43.y;
		fVar38 = fVar30 * UVar43.z;
		fVar39 = fVar30 * UVar44.x;
		fVar40 = fVar30 * UVar44.y;
		fVar30 = fVar30 * UVar44.z;
		func_0x05699bf0(&pWVar22[(int)i].hidden,0,0xf7);
		fVar35 = fVar31 - fVar41;
		fVar27 = fVar36 - fVar37;
		fVar28 = fVar29 - fVar38;
		fVar41 = fVar41 + fVar31;
		fVar37 = fVar37 + fVar36;
		fVar38 = fVar38 + fVar29;
		pUVar24 = &pWVar22[(int)i].w0;
		pUVar24.x = fVar35 - fVar39;
		pWVar22[(int)i].used = true;
		pWVar22[(int)i].cell = cell;
		pWVar22[(int)i].size = size;
		pWVar22[(int)i].w0.y = fVar27 - fVar40;
		pWVar22[(int)i].w0.z = fVar28 - fVar30;
		pUVar25 = &pWVar22[(int)i].w1;
		pUVar25.x = fVar41 - fVar39;
		pWVar22[(int)i].w1.y = fVar37 - fVar40;
		pWVar22[(int)i].w1.z = fVar38 - fVar30;
		pUVar19 = &pWVar22[(int)i].w2;
		pUVar19.x = fVar39 + fVar41;
		pWVar22[(int)i].w2.y = fVar40 + fVar37;
		pWVar22[(int)i].w2.z = fVar30 + fVar38;
		pUVar11 = &pWVar22[(int)i].w3;
		pUVar11.x = fVar39 + fVar35;
		pWVar22[(int)i].w3.y = fVar40 + fVar27;
		pWVar22[(int)i].w3.z = fVar30 + fVar28;
		pWVar22[(int)i].wn.x = fVar32;
		pWVar22[(int)i].wn.y = fVar33;
		pWVar22[(int)i].wn.z = fVar34;
		pWVar22[(int)i].wc.x = fVar31;
		pWVar22[(int)i].wc.y = fVar36;
		pWVar22[(int)i].wc.z = fVar29;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar6 = UnityEngine_Object.op_Inequality(anchor,null);
		if (bVar6) {
			ppUVar7 = &pWVar22[(int)i].anchor;
			*ppUVar7 = anchor;
			func_0x026009b8(ppUVar7,anchor);
			if (anchor == null) goto LAB_02889650;
			UnityEngine_Transform.get_localToWorldMatrix(&UStack_120,anchor);
			UStack_e0.m22 = UStack_120.m22;
			UStack_e0.m32 = UStack_120.m32;
			UStack_e0.m02 = UStack_120.m02;
			UStack_e0.m12 = UStack_120.m12;
			UStack_e0.m23 = UStack_120.m23;
			UStack_e0.m33 = UStack_120.m33;
			UStack_e0.m03 = UStack_120.m03;
			UStack_e0.m13 = UStack_120.m13;
			UStack_e0.m20 = UStack_120.m20;
			UStack_e0.m30 = UStack_120.m30;
			UStack_e0.m00 = UStack_120.m00;
			UStack_e0.m10 = UStack_120.m10;
			UStack_e0.m21 = UStack_120.m21;
			UStack_e0.m31 = UStack_120.m31;
			UStack_e0.m01 = UStack_120.m01;
			UStack_e0.m11 = UStack_120.m11;
			pWVar22[(int)i].lastMatrix.m22 = UStack_120.m22;
			pWVar22[(int)i].lastMatrix.m32 = UStack_120.m32;
			pWVar22[(int)i].lastMatrix.m02 = UStack_120.m02;
			pWVar22[(int)i].lastMatrix.m12 = UStack_120.m12;
			pWVar22[(int)i].lastMatrix.m23 = UStack_120.m23;
			pWVar22[(int)i].lastMatrix.m33 = UStack_120.m33;
			pWVar22[(int)i].lastMatrix.m03 = UStack_120.m03;
			pWVar22[(int)i].lastMatrix.m13 = UStack_120.m13;
			pWVar22[(int)i].lastMatrix.m20 = UStack_120.m20;
			pWVar22[(int)i].lastMatrix.m30 = UStack_120.m30;
			pWVar22[(int)i].lastMatrix.m00 = UStack_120.m00;
			pWVar22[(int)i].lastMatrix.m10 = UStack_120.m10;
			pWVar22[(int)i].lastMatrix.m21 = UStack_120.m21;
			pWVar22[(int)i].lastMatrix.m31 = UStack_120.m31;
			pWVar22[(int)i].lastMatrix.m01 = UStack_120.m01;
			pWVar22[(int)i].lastMatrix.m11 = UStack_120.m11;
			UVar43 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar24);
			pWVar22[(int)i].l0.x = UVar43.x;
			pWVar22[(int)i].l0.y = UVar43.y;
			pWVar22[(int)i].l0.z = UVar43.z;
			UVar43 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar25);
			pWVar22[(int)i].l1.x = UVar43.x;
			pWVar22[(int)i].l1.y = UVar43.y;
			pWVar22[(int)i].l1.z = UVar43.z;
			UVar43 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar19);
			pWVar22[(int)i].l2.x = UVar43.x;
			pWVar22[(int)i].l2.y = UVar43.y;
			pWVar22[(int)i].l2.z = UVar43.z;
			UVar43 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar11);
			pWVar22[(int)i].l3.x = UVar43.x;
			pWVar22[(int)i].l3.y = UVar43.y;
			pWVar22[(int)i].l3.z = UVar43.z;
			UVar44.y = fVar33;
			UVar44.x = fVar32;
			UVar44.z = fVar34;
			UVar43 = UnityEngine_Transform.InverseTransformDirection(anchor,UVar44);
			pWVar22[(int)i].ln.x = UVar43.x;
			pWVar22[(int)i].ln.y = UVar43.y;
			pWVar22[(int)i].ln.z = UVar43.z;
			pWVar8 =  UnityEngine_Component.GetComponentInParent<object>(anchor,  Method_UnityEngine_Component_GetComponentInParent<IImpactMarkCarrier>__);
			ppWVar23 = &pWVar22[(int)i].carrier;
			*ppWVar23 = pWVar8;
			func_0x026009b8(ppWVar23,pWVar8);
			pWVar8 = *ppWVar23;
			if (pWVar8 != null) {
				pWVar12 = pWVar8.klass;
				uVar13 = (ulong)*(ushort *)(pWVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar16 = (int *)(*(long *)(pWVar12 + 0xb0) + 8);
					do {
						if (*(Wardraft_Effects_IImpactMarkCarrier_c **)(piVar16 + -2) == Wardraft_Effects_IImpactMarkCarrier_TypeInfo) {
							pWVar12 = pWVar12 + (long)*piVar16 * 0x10 + 0x138;
							goto LAB_02889350;
						}
						uVar13 = uVar13 - 1;
						piVar16 = piVar16 + 4;
					} while (uVar13 != 0);
				}
				method_01 = 0x0;
				pWVar12 = func_0x025e35b8(pWVar8);
		LAB_02889350:
				fVar35 = (float)(**(code **)pWVar12)(pWVar8,*(undefined8 *)(pWVar12 + 8));
				pWVar22[(int)i].phase = fVar35;
			}
		}
		uVar9 = i << 2;
		if (this.useAtlas == false) {
			pUVar14 = this.uvs;
			if (pUVar14 == null) goto LAB_02889650;
			if ((uint)pUVar14.Length <= uVar9) goto LAB_0288964c;
			uVar13 = (ulong)(int)uVar9;
			pUVar14[uVar13].x = 0.0;
			pUVar14[uVar13].y = 0.0;
			pUVar14 = this.uvs;
			if (pUVar14 == null) goto LAB_02889650;
			if ((uint)pUVar14.Length <= (uint)(uVar13 | 1)) goto LAB_0288964c;
			pUVar14[uVar13 | 1].x = 1.0;
			pUVar14[uVar13 | 1].y = 0.0;
			pUVar14 = this.uvs;
			if (pUVar14 == null) goto LAB_02889650;
			if ((uint)pUVar14.Length <= (uint)(uVar13 | 2)) goto LAB_0288964c;
			UVar26 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
			pUVar14[uVar13 | 2] = UVar26;
			pUVar14 = this.uvs;
			if (pUVar14 == null) goto LAB_02889650;
			if ((uint)pUVar14.Length <= (uint)(uVar13 | 3)) goto LAB_0288964c;
			pUVar1 = pUVar14.m_Items + ((uVar13 | 3) - 4);
			fVar35 = 1.0;
			pUVar1[4].x = 0.0;
		}
		else {
			pUVar14 = this.uvs;
			uVar2 = cell + 3;
			if (-1 < cell) {
				uVar2 = cell;
			}
			if (pUVar14 == null) goto LAB_02889650;
			if ((uint)pUVar14.Length <= uVar9) {
		LAB_0288964c:
				ThrowIndexOutOfRangeException();
			}
			fVar28 = (float)(int)(cell - (uVar2 & 0xfffffffc)) * 0.25;
			uVar13 = (ulong)(int)uVar9;
			fVar35 = (float)(((int)uVar2 >> 2) % 2) * 0.5;
			fVar27 = fVar28 + 0.004;
			fVar29 = fVar35 + 0.004;
			pUVar14[uVar13].x = fVar27;
			pUVar14[uVar13].y = fVar29;
			pUVar14 = this.uvs;
			if (pUVar14 == null) goto LAB_02889650;
			uVar17 = uVar13 | 1;
			if ((uint)pUVar14.Length <= (uint)uVar17) goto LAB_0288964c;
			fVar28 = fVar28 + 0.25 + -0.004;
			pUVar14[uVar17].x = fVar28;
			pUVar14[uVar17].y = fVar29;
			pUVar14 = this.uvs;
			if (pUVar14 == null) goto LAB_02889650;
			uVar17 = uVar13 | 2;
			if ((uint)pUVar14.Length <= (uint)uVar17) goto LAB_0288964c;
			fVar35 = fVar35 + 0.5 + -0.004;
			pUVar14[uVar17].x = fVar28;
			pUVar14[uVar17].y = fVar35;
			pUVar14 = this.uvs;
			if (pUVar14 == null) goto LAB_02889650;
			if ((uint)pUVar14.Length <= (uint)(uVar13 | 3)) goto LAB_0288964c;
			pUVar1 = pUVar14.m_Items + ((uVar13 | 3) - 4);
			pUVar1[4].x = fVar27;
		}
		uVar17 = (ulong)(int)uVar9;
		pUVar1[4].y = fVar35;
		lVar15 = 0;
		lVar18 = uVar17 * 4 + 0x20;
		uVar13 = uVar17;
		do {
			pUVar20 = this.normals;
			if (pUVar20 == null) goto LAB_02889650;
			uVar9 = (uint)uVar13;
			if ((uint)pUVar20.Length <= uVar9) goto LAB_0288964c;
			*(float *)((long)&pUVar20[uVar17].x + lVar15) = fVar32;
			*(float *)((long)&pUVar20[uVar17].y + lVar15) = fVar33;
			*(float *)((long)&pUVar20[uVar17].z + lVar15) = fVar34;
			pUVar21 = this.colors;
			if (pUVar21 == null) goto LAB_02889650;
			if ((uint)pUVar21.Length <= uVar9) goto LAB_0288964c;
			lVar15 = lVar15 + 0xc;
			*(undefined4 *) ((long)&(((pUVar21.m_Items + -4)).obj).klass + lVar18) = 0xffffffff;
			lVar18 = lVar18 + 4;
			uVar13 = (ulong)(uVar9 + 1);
		} while (lVar15 != 0x30);
		n.y = fVar33;
		n.x = fVar32;
		n.z = fVar34;
		Wardraft_Effects_BulletHoleRenderer.Write(this,i,*pUVar24,*pUVar25,*pUVar19,*pUVar11,n,method_01);
		if (this.mesh != null) {
			UnityEngine_Mesh.set_uv(this.mesh,this.uvs);
			if (this.mesh != null) {
				UnityEngine_Mesh.set_colors32(this.mesh,this.colors);
				this.dirty = true;
				return;
			}
		}
		LAB_02889650:
		ThrowNullReferenceException();
	}

	public void Add(Vector3 point, Vector3 normal, float size, int cell, Transform anchor, Color32 tint)
	{
		UnityEngine_Vector2_o *pUVar1;
		uint uVar2;
		uint i;
		int iVar3;
		undefined1 auVar4 [12];
		UnityEngine_Vector3_o n;
		bool bVar5;
		System_Math_c *method_00;
		UnityEngine_Transform_o **ppUVar6;
		Wardraft_Effects_IImpactMarkCarrier_o *pWVar7;
		MethodInfo *method_01;
		uint uVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Vector3_o *pUVar10;
		Wardraft_Effects_IImpactMarkCarrier_c *pWVar11;
		ulong uVar12;
		UnityEngine_Vector2_array *pUVar13;
		long lVar14;
		int *piVar15;
		ulong uVar16;
		int iVar17;
		long lVar18;
		UnityEngine_Vector3_o *pUVar19;
		UnityEngine_Vector3_array *pUVar20;
		UnityEngine_Color32_array *pUVar21;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar22;
		Wardraft_Effects_IImpactMarkCarrier_o **ppWVar23;
		UnityEngine_Vector3_o *pUVar24;
		UnityEngine_Vector3_o *pUVar25;
		UnityEngine_Vector2_o UVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Quaternion_o UVar44;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;

		fVar34 = normal.z;
		fVar33 = normal.y;
		fVar32 = normal.x;
		method_00 = this;
		if (this.marks == null) {
			return;
		}
		fVar35 = fVar34 * fVar34 + fVar32 * fVar32 + fVar33 * fVar33;
		if (fVar35 <= 1e-08) {
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar32 = (pUVar9.upVector).x;
			fVar33 = (pUVar9.upVector).y;
			fVar34 = (pUVar9.upVector).z;
		}
		else {
			method_00 = System_Math_TypeInfo;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar35 = SQRT(fVar35);
			if (fVar35 <= 1e-05) {
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar32 = (pUVar9.zeroVector).x;
				fVar33 = (pUVar9.zeroVector).y;
				fVar34 = (pUVar9.zeroVector).z;
			}
			else {
				fVar32 = fVar32 / fVar35;
				fVar33 = fVar33 / fVar35;
				fVar34 = fVar34 / fVar35;
			}
		}
		fVar35 = Wardraft_Effects_BulletHoleRenderer.Hash(point,method_00);
		UVar42.y = -fVar33;
		UVar42.z = -fVar34;
		UVar42.x = -fVar32;
		UVar44 = UnityEngine_Quaternion.LookRotation(UVar42);
		fVar37 = UVar44.w;
		fVar41 = UVar44.z;
		fVar28 = UVar44.y;
		fVar27 = UVar44.x;
		auVar4._4_8_ = 0;
		auVar4._0_4_ = fVar35 * 360.0 * 0.017453292;
		UVar44 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar4 << 0x40));
		fVar31 = UVar44.w;
		fVar30 = UVar44.z;
		fVar29 = UVar44.y;
		fVar35 = UVar44.x;
		fVar38 = (fVar27 * fVar29 + fVar37 * fVar30 + fVar41 * fVar31) - fVar28 * fVar35;
		fVar36 = (fVar28 * fVar30 + fVar37 * fVar35 + fVar27 * fVar31) - fVar41 * fVar29;
		fVar39 = (fVar41 * fVar35 + fVar37 * fVar29 + fVar28 * fVar31) - fVar27 * fVar30;
		fVar35 = ((fVar37 * fVar31 - fVar27 * fVar35) - fVar28 * fVar29) - fVar41 * fVar30;
		UVar44.y = fVar39;
		UVar44.x = fVar36;
		UVar44.w = fVar35;
		UVar44.z = fVar38;
		UVar42 = UnityEngine_Quaternion.op_Multiply(UVar44,UnityEngine_Vector3.rightVector);
		rotation.y = fVar39;
		rotation.x = fVar36;
		rotation.w = fVar35;
		rotation.z = fVar38;
		UVar43 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.upVector);
		i = this.next;
		iVar17 = this.maxHoles;
		fVar35 = this.surfaceOffset;
		pWVar22 = this.marks;
		iVar3 = 0;
		if (iVar17 != 0) {
			iVar3 = (int)(i + 1) / iVar17;
		}
		this.next = (i + 1) - iVar3 * iVar17;
		this._Added_k__BackingField = this._Added_k__BackingField + 1;
		if (pWVar22 == null) goto LAB_02889650;
		if ((uint)pWVar22.Length <= i) goto LAB_0288964c;
		fVar31 = point.x + fVar32 * fVar35;
		fVar36 = point.y + fVar33 * fVar35;
		fVar29 = point.z + fVar34 * fVar35;
		fVar30 = size * 0.5;
		fVar41 = fVar30 * UVar42.x;
		fVar37 = fVar30 * UVar42.y;
		fVar38 = fVar30 * UVar42.z;
		fVar39 = fVar30 * UVar43.x;
		fVar40 = fVar30 * UVar43.y;
		fVar30 = fVar30 * UVar43.z;
		func_0x05699bf0(&pWVar22[(int)i].hidden,0,0xf7);
		fVar35 = fVar31 - fVar41;
		fVar27 = fVar36 - fVar37;
		fVar28 = fVar29 - fVar38;
		fVar41 = fVar41 + fVar31;
		fVar37 = fVar37 + fVar36;
		fVar38 = fVar38 + fVar29;
		pUVar24 = &pWVar22[(int)i].w0;
		pUVar24.x = fVar35 - fVar39;
		pWVar22[(int)i].used = true;
		pWVar22[(int)i].cell = cell;
		pWVar22[(int)i].size = size;
		pWVar22[(int)i].w0.y = fVar27 - fVar40;
		pWVar22[(int)i].w0.z = fVar28 - fVar30;
		pUVar25 = &pWVar22[(int)i].w1;
		pUVar25.x = fVar41 - fVar39;
		pWVar22[(int)i].w1.y = fVar37 - fVar40;
		pWVar22[(int)i].w1.z = fVar38 - fVar30;
		pUVar19 = &pWVar22[(int)i].w2;
		pUVar19.x = fVar39 + fVar41;
		pWVar22[(int)i].w2.y = fVar40 + fVar37;
		pWVar22[(int)i].w2.z = fVar30 + fVar38;
		pUVar10 = &pWVar22[(int)i].w3;
		pUVar10.x = fVar39 + fVar35;
		pWVar22[(int)i].w3.y = fVar40 + fVar27;
		pWVar22[(int)i].w3.z = fVar30 + fVar28;
		pWVar22[(int)i].wn.x = fVar32;
		pWVar22[(int)i].wn.y = fVar33;
		pWVar22[(int)i].wn.z = fVar34;
		pWVar22[(int)i].wc.x = fVar31;
		pWVar22[(int)i].wc.y = fVar36;
		pWVar22[(int)i].wc.z = fVar29;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar5 = UnityEngine_Object.op_Inequality(anchor,null);
		if (bVar5) {
			ppUVar6 = &pWVar22[(int)i].anchor;
			*ppUVar6 = anchor;
			func_0x026009b8(ppUVar6,anchor);
			if (anchor == null) goto LAB_02889650;
			UnityEngine_Transform.get_localToWorldMatrix(&UStack_120,anchor);
			UStack_e0.m22 = UStack_120.m22;
			UStack_e0.m32 = UStack_120.m32;
			UStack_e0.m02 = UStack_120.m02;
			UStack_e0.m12 = UStack_120.m12;
			UStack_e0.m23 = UStack_120.m23;
			UStack_e0.m33 = UStack_120.m33;
			UStack_e0.m03 = UStack_120.m03;
			UStack_e0.m13 = UStack_120.m13;
			UStack_e0.m20 = UStack_120.m20;
			UStack_e0.m30 = UStack_120.m30;
			UStack_e0.m00 = UStack_120.m00;
			UStack_e0.m10 = UStack_120.m10;
			UStack_e0.m21 = UStack_120.m21;
			UStack_e0.m31 = UStack_120.m31;
			UStack_e0.m01 = UStack_120.m01;
			UStack_e0.m11 = UStack_120.m11;
			pWVar22[(int)i].lastMatrix.m22 = UStack_120.m22;
			pWVar22[(int)i].lastMatrix.m32 = UStack_120.m32;
			pWVar22[(int)i].lastMatrix.m02 = UStack_120.m02;
			pWVar22[(int)i].lastMatrix.m12 = UStack_120.m12;
			pWVar22[(int)i].lastMatrix.m23 = UStack_120.m23;
			pWVar22[(int)i].lastMatrix.m33 = UStack_120.m33;
			pWVar22[(int)i].lastMatrix.m03 = UStack_120.m03;
			pWVar22[(int)i].lastMatrix.m13 = UStack_120.m13;
			pWVar22[(int)i].lastMatrix.m20 = UStack_120.m20;
			pWVar22[(int)i].lastMatrix.m30 = UStack_120.m30;
			pWVar22[(int)i].lastMatrix.m00 = UStack_120.m00;
			pWVar22[(int)i].lastMatrix.m10 = UStack_120.m10;
			pWVar22[(int)i].lastMatrix.m21 = UStack_120.m21;
			pWVar22[(int)i].lastMatrix.m31 = UStack_120.m31;
			pWVar22[(int)i].lastMatrix.m01 = UStack_120.m01;
			pWVar22[(int)i].lastMatrix.m11 = UStack_120.m11;
			UVar42 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar24);
			pWVar22[(int)i].l0.x = UVar42.x;
			pWVar22[(int)i].l0.y = UVar42.y;
			pWVar22[(int)i].l0.z = UVar42.z;
			UVar42 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar25);
			pWVar22[(int)i].l1.x = UVar42.x;
			pWVar22[(int)i].l1.y = UVar42.y;
			pWVar22[(int)i].l1.z = UVar42.z;
			UVar42 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar19);
			pWVar22[(int)i].l2.x = UVar42.x;
			pWVar22[(int)i].l2.y = UVar42.y;
			pWVar22[(int)i].l2.z = UVar42.z;
			UVar42 = UnityEngine_Transform.InverseTransformPoint(anchor,*pUVar10);
			pWVar22[(int)i].l3.x = UVar42.x;
			pWVar22[(int)i].l3.y = UVar42.y;
			pWVar22[(int)i].l3.z = UVar42.z;
			UVar43.y = fVar33;
			UVar43.x = fVar32;
			UVar43.z = fVar34;
			UVar42 = UnityEngine_Transform.InverseTransformDirection(anchor,UVar43);
			pWVar22[(int)i].ln.x = UVar42.x;
			pWVar22[(int)i].ln.y = UVar42.y;
			pWVar22[(int)i].ln.z = UVar42.z;
			pWVar7 =  UnityEngine_Component.GetComponentInParent<object>(anchor,  Method_UnityEngine_Component_GetComponentInParent<IImpactMarkCarrier>__);
			ppWVar23 = &pWVar22[(int)i].carrier;
			*ppWVar23 = pWVar7;
			func_0x026009b8(ppWVar23,pWVar7);
			pWVar7 = *ppWVar23;
			if (pWVar7 != null) {
				pWVar11 = pWVar7.klass;
				uVar12 = (ulong)*(ushort *)(pWVar11 + 0x12e);
				if (uVar12 != 0) {
					piVar15 = (int *)(*(long *)(pWVar11 + 0xb0) + 8);
					do {
						if (*(Wardraft_Effects_IImpactMarkCarrier_c **)(piVar15 + -2) == Wardraft_Effects_IImpactMarkCarrier_TypeInfo) {
							pWVar11 = pWVar11 + (long)*piVar15 * 0x10 + 0x138;
							goto LAB_02889350;
						}
						uVar12 = uVar12 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar12 != 0);
				}
				method_01 = 0x0;
				pWVar11 = func_0x025e35b8(pWVar7);
		LAB_02889350:
				fVar35 = (float)(**(code **)pWVar11)(pWVar7,*(undefined8 *)(pWVar11 + 8));
				pWVar22[(int)i].phase = fVar35;
			}
		}
		uVar8 = i << 2;
		if (this.useAtlas == false) {
			pUVar13 = this.uvs;
			if (pUVar13 == null) goto LAB_02889650;
			if ((uint)pUVar13.Length <= uVar8) goto LAB_0288964c;
			uVar12 = (ulong)(int)uVar8;
			pUVar13[uVar12].x = 0.0;
			pUVar13[uVar12].y = 0.0;
			pUVar13 = this.uvs;
			if (pUVar13 == null) goto LAB_02889650;
			if ((uint)pUVar13.Length <= (uint)(uVar12 | 1)) goto LAB_0288964c;
			pUVar13[uVar12 | 1].x = 1.0;
			pUVar13[uVar12 | 1].y = 0.0;
			pUVar13 = this.uvs;
			if (pUVar13 == null) goto LAB_02889650;
			if ((uint)pUVar13.Length <= (uint)(uVar12 | 2)) goto LAB_0288964c;
			UVar26 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
			pUVar13[uVar12 | 2] = UVar26;
			pUVar13 = this.uvs;
			if (pUVar13 == null) goto LAB_02889650;
			if ((uint)pUVar13.Length <= (uint)(uVar12 | 3)) goto LAB_0288964c;
			pUVar1 = pUVar13.m_Items + ((uVar12 | 3) - 4);
			fVar35 = 1.0;
			pUVar1[4].x = 0.0;
		}
		else {
			pUVar13 = this.uvs;
			uVar2 = cell + 3;
			if (-1 < cell) {
				uVar2 = cell;
			}
			if (pUVar13 == null) goto LAB_02889650;
			if ((uint)pUVar13.Length <= uVar8) {
		LAB_0288964c:
				ThrowIndexOutOfRangeException();
			}
			fVar28 = (float)(int)(cell - (uVar2 & 0xfffffffc)) * 0.25;
			uVar12 = (ulong)(int)uVar8;
			fVar35 = (float)(((int)uVar2 >> 2) % 2) * 0.5;
			fVar27 = fVar28 + 0.004;
			fVar29 = fVar35 + 0.004;
			pUVar13[uVar12].x = fVar27;
			pUVar13[uVar12].y = fVar29;
			pUVar13 = this.uvs;
			if (pUVar13 == null) goto LAB_02889650;
			uVar16 = uVar12 | 1;
			if ((uint)pUVar13.Length <= (uint)uVar16) goto LAB_0288964c;
			fVar28 = fVar28 + 0.25 + -0.004;
			pUVar13[uVar16].x = fVar28;
			pUVar13[uVar16].y = fVar29;
			pUVar13 = this.uvs;
			if (pUVar13 == null) goto LAB_02889650;
			uVar16 = uVar12 | 2;
			if ((uint)pUVar13.Length <= (uint)uVar16) goto LAB_0288964c;
			fVar35 = fVar35 + 0.5 + -0.004;
			pUVar13[uVar16].x = fVar28;
			pUVar13[uVar16].y = fVar35;
			pUVar13 = this.uvs;
			if (pUVar13 == null) goto LAB_02889650;
			if ((uint)pUVar13.Length <= (uint)(uVar12 | 3)) goto LAB_0288964c;
			pUVar1 = pUVar13.m_Items + ((uVar12 | 3) - 4);
			pUVar1[4].x = fVar27;
		}
		uVar16 = (ulong)(int)uVar8;
		pUVar1[4].y = fVar35;
		lVar14 = 0;
		lVar18 = uVar16 * 4 + 0x20;
		iVar17 = tint.rgba;
		uVar12 = uVar16;
		if (this.useAtlas != false) {
			iVar17 = -1;
		}
		do {
			pUVar20 = this.normals;
			if (pUVar20 == null) goto LAB_02889650;
			uVar8 = (uint)uVar12;
			if ((uint)pUVar20.Length <= uVar8) goto LAB_0288964c;
			*(float *)((long)&pUVar20[uVar16].x + lVar14) = fVar32;
			*(float *)((long)&pUVar20[uVar16].y + lVar14) = fVar33;
			*(float *)((long)&pUVar20[uVar16].z + lVar14) = fVar34;
			pUVar21 = this.colors;
			if (pUVar21 == null) goto LAB_02889650;
			if ((uint)pUVar21.Length <= uVar8) goto LAB_0288964c;
			lVar14 = lVar14 + 0xc;
			*(int *)((long)&(((pUVar21.m_Items + -4)).obj).klass + lVar18) = iVar17;
			lVar18 = lVar18 + 4;
			uVar12 = (ulong)(uVar8 + 1);
		} while (lVar14 != 0x30);
		n.y = fVar33;
		n.x = fVar32;
		n.z = fVar34;
		Wardraft_Effects_BulletHoleRenderer.Write(this,i,*pUVar24,*pUVar25,*pUVar19,*pUVar10,n,method_01);
		if (this.mesh != null) {
			UnityEngine_Mesh.set_uv(this.mesh,this.uvs);
			if (this.mesh != null) {
				UnityEngine_Mesh.set_colors32(this.mesh,this.colors);
				this.dirty = true;
				return;
			}
		}
		LAB_02889650:
		ThrowNullReferenceException();
	}

	private void Write(int i, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n)
	{
		uint uVar1;
		ulong uVar2;
		UnityEngine_Vector3_array *pUVar3;
		ulong uVar4;
		ulong uVar5;
		ulong uVar6;

		pUVar3 = this.vertices;
		if (pUVar3 != null) {
			uVar1 = i << 2;
			if (uVar1 < (uint)pUVar3.Length) {
				uVar2 = (ulong)(int)uVar1;
				pUVar3[uVar2].x = a.x;
				pUVar3[uVar2].y = a.y;
				pUVar3[uVar2].z = a.z;
				pUVar3 = this.vertices;
				if (pUVar3 == null) goto LAB_02889a4c;
				uVar4 = uVar2 | 1;
				if ((uint)uVar4 < (uint)pUVar3.Length) {
					pUVar3[uVar4].x = b.x;
					pUVar3[uVar4].y = b.y;
					pUVar3[uVar4].z = b.z;
					pUVar3 = this.vertices;
					if (pUVar3 == null) goto LAB_02889a4c;
					uVar5 = uVar2 | 2;
					if ((uint)uVar5 < (uint)pUVar3.Length) {
						pUVar3[uVar5].x = c.x;
						pUVar3[uVar5].y = c.y;
						pUVar3[uVar5].z = c.z;
						pUVar3 = this.vertices;
						if (pUVar3 == null) goto LAB_02889a4c;
						uVar6 = uVar2 | 3;
						if ((uint)uVar6 < (uint)pUVar3.Length) {
							pUVar3[uVar6].x = d.x;
							pUVar3[uVar6].y = d.y;
							pUVar3[uVar6].z = d.z;
							pUVar3 = this.normals;
							if (pUVar3 == null) goto LAB_02889a4c;
							if ((uint)uVar6 < (uint)pUVar3.Length) {
								pUVar3[uVar6].x = n.x;
								pUVar3[uVar6].y = n.y;
								pUVar3[uVar6].z = n.z;
								if ((uint)uVar5 < (uint)pUVar3.Length) {
									pUVar3[uVar5].x = n.x;
									pUVar3[uVar5].y = n.y;
									pUVar3[uVar5].z = n.z;
									if ((uint)uVar4 < (uint)pUVar3.Length) {
										pUVar3[uVar4].x = n.x;
										pUVar3[uVar4].y = n.y;
										pUVar3[uVar4].z = n.z;
										if (uVar1 < (uint)pUVar3.Length) {
											pUVar3[uVar2].x = n.x;
											pUVar3[uVar2].y = n.y;
											pUVar3[uVar2].z = n.z;
											return;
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
		LAB_02889a4c:
		ThrowNullReferenceException();
	}

	private void Hide(int i)
	{
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar1;
		ulong uVar2;
		ulong uVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Vector3_array *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		pWVar1 = this.marks;
		if (pWVar1 != null) {
			if ((uint)i < (uint)pWVar1.Length) {
				pWVar1[i].hidden = true;
				pUVar5 = this.vertices;
				if (pUVar5 == null) goto LAB_02889b64;
				uVar2 = (ulong)(i << 2);
				uVar3 = uVar2 | 3;
				if ((uint)uVar3 < (uint)pUVar5.Length) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar6 = (pUVar4.zeroVector).x;
					fVar7 = (pUVar4.zeroVector).y;
					fVar8 = (pUVar4.zeroVector).z;
					pUVar5[uVar3].x = fVar6;
					pUVar5[uVar3].y = fVar7;
					pUVar5[uVar3].z = fVar8;
					uVar3 = uVar2 | 2;
					if ((uint)uVar3 < (uint)pUVar5.Length) {
						pUVar5[uVar3].x = fVar6;
						pUVar5[uVar3].y = fVar7;
						pUVar5[uVar3].z = fVar8;
						uVar3 = uVar2 | 1;
						if ((uint)uVar3 < (uint)pUVar5.Length) {
							pUVar5[uVar3].x = fVar6;
							pUVar5[uVar3].y = fVar7;
							pUVar5[uVar3].z = fVar8;
							if ((uint)(i << 2) < (uint)pUVar5.Length) {
								pUVar5[uVar2].x = fVar6;
								pUVar5[uVar2].y = fVar7;
								pUVar5[uVar2].z = fVar8;
								this.dirty = true;
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02889b64:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		bool bVar10;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *pMVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		Wardraft_Effects_IImpactMarkCarrier_c *pWVar13;
		ulong uVar14;
		int *piVar15;
		ulong uVar16;
		UnityEngine_Transform_o *x;
		Wardraft_Effects_IImpactMarkCarrier_o *pWVar17;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar18;
		UnityEngine_Transform_o **ppUVar19;
		undefined4 uVar20;
		float fVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o b;
		UnityEngine_Matrix4x4_o UStack_1f0;
		UnityEngine_Matrix4x4_o UStack_1b0;
		UnityEngine_Matrix4x4_o UStack_170;
		UnityEngine_Matrix4x4_o UStack_130;
		UnityEngine_Matrix4x4_o UStack_f0;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;

		fStack_a8 = 0.0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		UStack_f0.m22 = 0.0;
		UStack_f0.m32 = 0.0;
		UStack_f0.m02 = 0.0;
		UStack_f0.m12 = 0.0;
		UStack_f0.m23 = 0.0;
		UStack_f0.m33 = 0.0;
		UStack_f0.m03 = 0.0;
		UStack_f0.m13 = 0.0;
		UStack_f0.m20 = 0.0;
		UStack_f0.m30 = 0.0;
		UStack_f0.m00 = 0.0;
		UStack_f0.m10 = 0.0;
		UStack_f0.m21 = 0.0;
		UStack_f0.m31 = 0.0;
		UStack_f0.m01 = 0.0;
		UStack_f0.m11 = 0.0;
		pWVar18 = this.marks;
		if (pWVar18 == null) {
			return;
		}
		uVar16 = 0;
		while (uVar1 = (uint)pWVar18.Length, (long)uVar16 < (long)(int)uVar1) {
			if ((pWVar18[uVar16].used != false) && (pWVar18[uVar16].hidden == false)) {
				ppUVar19 = &pWVar18[uVar16].anchor;
				x = *ppUVar19;
				if (x != null) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar11 = 0x0;
					bVar10 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar10) {
						if ((*ppUVar19 == null) || (__this_00 = UnityEngine_Component.get_gameObject(*ppUVar19), __this_00 == null)) goto LAB_0288a0ac;
						bVar10 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
						if (bVar10) {
							pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar20 = (pUVar12.zeroVector).x;
							uVar22 = (pUVar12.zeroVector).y;
							fStack_a8 = (pUVar12.zeroVector).z;
							pWVar17 = pWVar18[uVar16].carrier;
							fStack_b0 = (float)uVar20;
							fStack_ac = (float)uVar22;
							if (pWVar17 != null) {
								pWVar13 = pWVar17.klass;
								fVar30 = pWVar18[uVar16].wc.x;
								fVar28 = pWVar18[uVar16].wc.y;
								fVar29 = pWVar18[uVar16].wc.z;
								fVar27 = pWVar18[uVar16].phase;
								uVar14 = (ulong)*(ushort *)(pWVar13 + 0x12e);
								if (uVar14 != 0) {
									piVar15 = (int *)(*(long *)(pWVar13 + 0xb0) + 8);
									do {
										if (*(Wardraft_Effects_IImpactMarkCarrier_c **)(piVar15 + -2) == Wardraft_Effects_IImpactMarkCarrier_TypeInfo) {
											pWVar13 = pWVar13 + (long)(*piVar15 + 1) * 0x10 + 0x138;
											goto LAB_02889d40;
										}
										uVar14 = uVar14 - 1;
										piVar15 = piVar15 + 4;
									} while (uVar14 != 0);
								}
								pWVar13 =  func_0x025e35b8(pWVar17,Wardraft_Effects_IImpactMarkCarrier_TypeInfo,1);
		LAB_02889d40:
								pMVar11 = *(MethodInfo **)(pWVar13 + 8);
								uVar14 = (**(code **)pWVar13)(fVar30,fVar28,fVar29,fVar27,pWVar17,&fStack_b0);
								if ((uVar14 & 1) == 0) goto LAB_02889f84;
							}
							if (*ppUVar19 != null) {
								UnityEngine_Transform.get_localToWorldMatrix(&UStack_130,*ppUVar19);
								UStack_f0.m20 = UStack_130.m20;
								UStack_f0.m30 = UStack_130.m30;
								UStack_f0.m00 = UStack_130.m00;
								UStack_f0.m10 = UStack_130.m10;
								UStack_f0.m21 = UStack_130.m21;
								UStack_f0.m31 = UStack_130.m31;
								UStack_f0.m01 = UStack_130.m01;
								UStack_f0.m11 = UStack_130.m11;
								UStack_f0.m22 = UStack_130.m22;
								UStack_f0.m32 = UStack_130.m32;
								UStack_f0.m02 = UStack_130.m02;
								UStack_f0.m12 = UStack_130.m12;
								UStack_f0.m23 = UStack_130.m23;
								UStack_f0.m33 = UStack_130.m33;
								UStack_f0.m03 = UStack_130.m03;
								UStack_f0.m13 = UStack_130.m13;
								UStack_1f0.m20 = pWVar18[uVar16].lastMatrix.m20;
								UStack_1f0.m30 = pWVar18[uVar16].lastMatrix.m30;
								UStack_1f0.m00 = pWVar18[uVar16].lastMatrix.m00;
								UStack_1f0.m10 = pWVar18[uVar16].lastMatrix.m10;
								UStack_1f0.m21 = pWVar18[uVar16].lastMatrix.m21;
								UStack_1f0.m31 = pWVar18[uVar16].lastMatrix.m31;
								UStack_1f0.m01 = pWVar18[uVar16].lastMatrix.m01;
								UStack_1f0.m11 = pWVar18[uVar16].lastMatrix.m11;
								UStack_1f0.m22 = pWVar18[uVar16].lastMatrix.m22;
								UStack_1f0.m32 = pWVar18[uVar16].lastMatrix.m32;
								UStack_1f0.m02 = pWVar18[uVar16].lastMatrix.m02;
								UStack_1f0.m12 = pWVar18[uVar16].lastMatrix.m12;
								UStack_1f0.m23 = pWVar18[uVar16].lastMatrix.m23;
								UStack_1f0.m33 = pWVar18[uVar16].lastMatrix.m33;
								UStack_1f0.m03 = pWVar18[uVar16].lastMatrix.m03;
								UStack_1f0.m13 = pWVar18[uVar16].lastMatrix.m13;
								UStack_1b0.m20 = UStack_130.m20;
								UStack_1b0.m30 = UStack_130.m30;
								UStack_1b0.m00 = UStack_130.m00;
								UStack_1b0.m10 = UStack_130.m10;
								UStack_1b0.m21 = UStack_130.m21;
								UStack_1b0.m31 = UStack_130.m31;
								UStack_1b0.m01 = UStack_130.m01;
								UStack_1b0.m11 = UStack_130.m11;
								pMVar11 = 0x0;
								UStack_1b0.m22 = UStack_130.m22;
								UStack_1b0.m32 = UStack_130.m32;
								UStack_1b0.m02 = UStack_130.m02;
								UStack_1b0.m12 = UStack_130.m12;
								UStack_1b0.m23 = UStack_130.m23;
								UStack_1b0.m33 = UStack_130.m33;
								UStack_1b0.m03 = UStack_130.m03;
								UStack_1b0.m13 = UStack_130.m13;
								UStack_170._0_8_ = UStack_1f0._0_8_;
								UStack_170._8_8_ = UStack_1f0._8_8_;
								UStack_170._16_8_ = UStack_1f0._16_8_;
								UStack_170._24_8_ = UStack_1f0._24_8_;
								UStack_170._32_8_ = UStack_1f0._32_8_;
								UStack_170._40_8_ = UStack_1f0._40_8_;
								UStack_170._48_8_ = UStack_1f0._48_8_;
								UStack_170._56_8_ = UStack_1f0._56_8_;
								bVar10 = UnityEngine_Matrix4x4.op_Equality(&UStack_1b0,&UStack_1f0);
								if ((!bVar10) || (uVar23 = pWVar18[uVar16].lastShift.y, uVar24 = pWVar18[uVar16].lastShift.z, fVar27 = fStack_b0 - pWVar18[uVar16].lastShift.x, 9.9999994e-11 <= (fStack_a8 - (float)uVar24) * (fStack_a8 - (float)uVar24) + fVar27 * fVar27 + (fStack_ac - (float)uVar23) * (fStack_ac - (float)uVar23))) {
									pWVar18[uVar16].lastMatrix.m22 = UStack_f0.m22;
									pWVar18[uVar16].lastMatrix.m32 = UStack_f0.m32;
									pWVar18[uVar16].lastMatrix.m02 = UStack_f0.m02;
									pWVar18[uVar16].lastMatrix.m12 = UStack_f0.m12;
									pWVar18[uVar16].lastMatrix.m23 = UStack_f0.m23;
									pWVar18[uVar16].lastMatrix.m33 = UStack_f0.m33;
									pWVar18[uVar16].lastMatrix.m03 = UStack_f0.m03;
									pWVar18[uVar16].lastMatrix.m13 = UStack_f0.m13;
									pWVar18[uVar16].lastMatrix.m20 = UStack_f0.m20;
									pWVar18[uVar16].lastMatrix.m30 = UStack_f0.m30;
									pWVar18[uVar16].lastMatrix.m00 = UStack_f0.m00;
									pWVar18[uVar16].lastMatrix.m10 = UStack_f0.m10;
									pWVar18[uVar16].lastMatrix.m21 = UStack_f0.m21;
									pWVar18[uVar16].lastMatrix.m31 = UStack_f0.m31;
									pWVar18[uVar16].lastMatrix.m01 = UStack_f0.m01;
									pWVar18[uVar16].lastMatrix.m11 = UStack_f0.m11;
									pWVar18[uVar16].lastShift.x = fStack_b0;
									pWVar18[uVar16].lastShift.y = fStack_ac;
									UVar32 = pWVar18[uVar16].l0;
									pWVar18[uVar16].lastShift.z = fStack_a8;
									UVar32 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_f0,UVar32);
									fVar6 = fStack_a8;
									fVar2 = fStack_ac;
									fVar27 = fStack_b0;
									UVar33 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_f0,pWVar18[uVar16].l1);
									fVar7 = fStack_a8;
									fVar3 = fStack_ac;
									fVar28 = fStack_b0;
									UVar34 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_f0,pWVar18[uVar16].l2);
									fVar8 = fStack_a8;
									fVar4 = fStack_ac;
									fVar29 = fStack_b0;
									UVar35 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_f0,pWVar18[uVar16].l3);
									fVar9 = fStack_a8;
									fVar5 = fStack_ac;
									fVar30 = fStack_b0;
									UVar36 = UnityEngine_Matrix4x4.MultiplyVector(&UStack_f0,pWVar18[uVar16].ln);
									fVar31 = UVar36.z;
									fVar26 = UVar36.y;
									fVar25 = UVar36.x;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar21 = SQRT(fVar31 * fVar31 + fVar25 * fVar25 + fVar26 * fVar26);
									if (fVar21 <= 1e-05) {
										pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar25 = (pUVar12.zeroVector).x;
										fVar26 = (pUVar12.zeroVector).y;
										fVar31 = (pUVar12.zeroVector).z;
									}
									else {
										fVar25 = fVar25 / fVar21;
										fVar26 = fVar26 / fVar21;
										fVar31 = fVar31 / fVar21;
									}
									UVar36.x = UVar32.x + fVar27;
									UVar36.y = UVar32.y + fVar2;
									UVar36.z = UVar32.z + fVar6;
									b.x = UVar33.x + fVar28;
									b.y = UVar33.y + fVar3;
									b.z = UVar33.z + fVar7;
									UVar32.y = UVar34.y + fVar4;
									UVar32.x = UVar34.x + fVar29;
									UVar32.z = UVar34.z + fVar8;
									UVar33.y = UVar35.y + fVar5;
									UVar33.x = UVar35.x + fVar30;
									UVar33.z = UVar35.z + fVar9;
									UVar34.y = fVar26;
									UVar34.x = fVar25;
									UVar34.z = fVar31;
									Wardraft_Effects_BulletHoleRenderer.Write(this,(int)uVar16,UVar36,b,UVar32,UVar33,UVar34,pMVar11);
									this.dirty = true;
								}
								goto LAB_02889f90;
							}
							goto LAB_0288a0ac;
						}
					}
		LAB_02889f84:
					Wardraft_Effects_BulletHoleRenderer.Hide(this,(int)uVar16,pMVar11);
				}
			}
		LAB_02889f90:
			pWVar18 = this.marks;
			uVar16 = uVar16 + 1;
			if (pWVar18 == null) goto LAB_0288a0ac;
		}
		if (this.dirty == false) {
			return;
		}
		this.dirty = false;
		if (this.mesh != null) {
			UnityEngine_Mesh.set_vertices(this.mesh,this.vertices);
			if (this.mesh != null) {
				UnityEngine_Mesh.set_normals(this.mesh,this.normals);
				return;
			}
		}
		LAB_0288a0ac:
		ThrowNullReferenceException();
	}

	public void Clear()
	{
		uint uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		UnityEngine_Mesh_o *pUVar4;
		Wardraft_Effects_BulletHoleRenderer_Mark_array *pWVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		undefined8 unaff_x19;
		undefined8 unaff_x20;
		undefined8 unaff_x21;
		ulong uVar7;
		undefined8 unaff_x22;
		undefined8 unaff_x23;
		long lVar8;
		uint uVar9;
		undefined8 unaff_x26;
		UnityEngine_Vector3_array *pUVar10;
		undefined8 unaff_x30;
		float fVar11;
		float fVar12;
		float fVar13;
		undefined1 auVar14 [16];
		uint uVar15;

		auVar14._8_8_ = method;
		auVar14._0_8_ = this;
		pWVar5 = this.marks;
		if (pWVar5 == null) {
			return;
		}
		uVar7 = 0;
		lVar8 = 0x20;
		uVar9 = 1;
		do {
			uVar15 = (uint)((ulong)unaff_x26 >> 0x20);
			uVar1 = (uint)pWVar5.Length;
			if ((long)(int)uVar1 <= (long)uVar7) {
				pUVar4 = this.mesh;
				this.next = 0;
				if (pUVar4 != null) {
					pUVar10 = this.vertices;
					uVar2 = FUN_054652b8(pUVar10,0,pUVar10,0, Method_UnityEngine_Mesh_SetArrayForChannel<Vector3>__);
					uVar3 = FUN_05449034(0,0);
					FUN_054490d0(pUVar4,0,0,uVar3,pUVar10,uVar2,0,uVar2,(ulong)uVar15 << 0x20,0,unaff_x30, unaff_x23,unaff_x22,unaff_x21,unaff_x20,unaff_x19);
					return;
				}
				break;
			}
			if (uVar1 <= uVar7) {
		LAB_0288a21c:
				ThrowIndexOutOfRangeException(auVar14._0_8_,auVar14._8_8_);
			}
			auVar14 = func_0x05699bf0((long)pWVar5.m_Items + lVar8 + -0x20,0,0xf8);
			pUVar10 = this.vertices;
			if (pUVar10 == null) break;
			uVar1 = uVar9 + 2;
			if ((uint)pUVar10.Length <= uVar1) goto LAB_0288a21c;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar13 = (pUVar6.zeroVector).x;
			fVar12 = (pUVar6.zeroVector).y;
			fVar11 = (pUVar6.zeroVector).z;
			pUVar10[(int)uVar1].x = fVar13;
			pUVar10[(int)uVar1].y = fVar12;
			pUVar10[(int)uVar1].z = fVar11;
			uVar1 = uVar9 + 1;
			if ((uint)pUVar10.Length <= uVar1) goto LAB_0288a21c;
			pUVar10[(int)uVar1].x = fVar13;
			pUVar10[(int)uVar1].y = fVar12;
			pUVar10[(int)uVar1].z = fVar11;
			if ((uint)pUVar10.Length <= uVar9) goto LAB_0288a21c;
			pUVar10[(int)uVar9].x = fVar13;
			pUVar10[(int)uVar9].y = fVar12;
			pUVar10[(int)uVar9].z = fVar11;
			uVar1 = uVar9 - 1;
			if ((uint)pUVar10.Length <= uVar1) goto LAB_0288a21c;
			pUVar10[(int)uVar1].x = fVar13;
			pUVar10[(int)uVar1].y = fVar12;
			pUVar10[(int)uVar1].z = fVar11;
			pWVar5 = this.marks;
			uVar7 = uVar7 + 1;
			lVar8 = lVar8 + 0xf8;
			uVar9 = uVar9 + 4;
		} while (pWVar5 != null);
		ThrowNullReferenceException();
	}

	private static float Hash(Vector3 p)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		double dVar4;
		double dVar5;
		double dVar6;
		double dVar7;
		float fVar8;
		double dStack_18;

		fVar8 = p.x * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar7 = (double)fVar8;
		dVar4 = (double)func_0x05699b50(dVar7,&dStack_18);
		if (0.0 <= fVar8) {
			if (dVar4 == 0.5) {
				dVar4 = 1.0;
				goto LAB_02889700;
			}
			dVar7 = (double)(long)(dVar7 + 0.5);
		}
		else if (dVar4 == -0.5) {
			dVar4 = -1.0;
		LAB_02889700:
			dVar7 = dStack_18;
			if (((long)dStack_18 & 1U) != 0) {
				dVar7 = dStack_18 + dVar4;
			}
		}
		else {
			dVar7 = (double)(long)(dVar7 + -0.5);
		}
		fVar8 = p.y * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar6 = (double)fVar8;
		dVar4 = (double)func_0x05699b50(dVar6,&dStack_18);
		if (0.0 <= fVar8) {
			if (dVar4 == 0.5) {
				dVar4 = 1.0;
				goto LAB_028897a4;
			}
			dVar6 = (double)(long)(dVar6 + 0.5);
		}
		else if (dVar4 == -0.5) {
			dVar4 = -1.0;
		LAB_028897a4:
			dVar6 = dStack_18;
			if (((long)dStack_18 & 1U) != 0) {
				dVar6 = dStack_18 + dVar4;
			}
		}
		else {
			dVar6 = (double)(long)(dVar6 + -0.5);
		}
		fVar8 = p.z * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)fVar8;
		dVar4 = (double)func_0x05699b50(dVar5,&dStack_18);
		if (0.0 <= fVar8) {
			if (dVar4 != 0.5) {
				dStack_18 = (double)(long)(dVar5 + 0.5);
				goto LAB_02889870;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_18 = (double)(long)(dVar5 + -0.5);
				goto LAB_02889870;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar4;
		}
		LAB_02889870:
		uVar3 = 0x80000000;
		if (dVar7 != INFINITY) {
			uVar3 = (int)dVar7 * 0x466f45d;
		}
		uVar1 = 0x80000000;
		if (dVar6 != INFINITY) {
			uVar1 = (int)dVar6 * 0x127409f;
		}
		uVar2 = 0x80000000;
		if (dStack_18 != INFINITY) {
			uVar2 = (int)dStack_18 * 0x4f9ffb7;
		}
		uVar2 = uVar1 ^ uVar3 ^ uVar2;
		uVar3 = (uVar2 ^ uVar2 >> 0xd) * 0x5bd1e995;
		return (float)(uVar3 & 0xffffff ^ uVar3 >> 0xf) * 5.9604645e-08;
	}

	public void .ctor()
	{
		this.maxHoles = 0xa0;
		this.surfaceOffset = 0.002;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

