// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public class ScorchMark : MonoBehaviour // TypeDefIndex: 721
{
	// Fields
	private MeshRenderer r; // 0x20
	private MaterialPropertyBlock block; // 0x28
	private float startedAt; // 0x30
	private static Mesh quad; // 0x0
	private static readonly int TintId; // 0x8
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x34

	// Properties
	public float Alpha { get; set; }
	public float StartedAt { get; }

	// Methods

	public static ScorchMark Create(Transform parent)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Effects_ScorchMark_o *pWVar3;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_MeshRenderer_o *pUVar4;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar5;
		UnityEngine_MaterialPropertyBlock_o *__this_02;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Mesh_o *pUVar7;
		UnityEngine_MeshRenderer_o **ppUVar8;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Vector2_o UVar9;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(this,"Scorch");
		if ((this == null) || (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 == null)) goto LAB_0288f5bc;
		UnityEngine_Transform.SetParent(__this_00,parent,false);
		pWVar3 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<ScorchMark>__);
		if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ScorchMark_TypeInfo);
		}
		pUVar6 = Wardraft_Effects_ScorchMark.quad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar2) {
			pUVar6 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(pUVar6);
			if (pUVar6 == null) goto LAB_0288f5bc;
			UnityEngine_Object.set_name(pUVar6,"ScorchQuad");
			if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Effects_ScorchMark.quad = pUVar6;
			func_0x026009b8(Wardraft_Effects_ScorchMark_TypeInfo.static_fields,pUVar6);
			pUVar7 = Wardraft_Effects_ScorchMark.quad;
			value = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			if (value == null) goto LAB_0288f5bc;
			uVar1 = (uint)value.Length;
			if (uVar1 == 0) {
		LAB_0288f5c0:
				ThrowIndexOutOfRangeException();
			}
			value[0].z = -0.5;
			value[0].x = -0.5;
			value[0].y = 0.0;
			if (uVar1 == 1) goto LAB_0288f5c0;
			value[1].z = -0.5;
			value[1].x = 0.5;
			value[1].y = 0.0;
			if (uVar1 < 3) goto LAB_0288f5c0;
			value[2].x = 0.5;
			value[2].y = 0.0;
			value[2].z = 0.5;
			if (uVar1 == 3) goto LAB_0288f5c0;
			value[3].x = -0.5;
			value[3].y = 0.0;
			value[3].z = 0.5;
			if (pUVar7 == null) goto LAB_0288f5bc;
			UnityEngine_Mesh.set_vertices(pUVar7,value);
			pUVar7 = Wardraft_Effects_ScorchMark.quad;
			value_00 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
			if (value_00 == null) goto LAB_0288f5bc;
			uVar1 = (uint)value_00.Length;
			if ((uVar1 == 0) || (value_00[0].x = 0.0, value_00[0].y = 0.0, uVar1 == 1)) goto LAB_0288f5c0;
			value_00[1].x = 1.0;
			value_00[1].y = 0.0;
			if (uVar1 < 3) goto LAB_0288f5c0;
			UVar9 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
			value_00[2] = UVar9;
			if (uVar1 == 3) goto LAB_0288f5c0;
			value_00[3].x = 0.0;
			value_00[3].y = 1.0;
			if (pUVar7 == null) goto LAB_0288f5bc;
			UnityEngine_Mesh.set_uv(pUVar7,value_00);
			pUVar7 = Wardraft_Effects_ScorchMark.quad;
			value_01 = func_0x02600adc(int___TypeInfo,6);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(value_01, _Field_<PrivateImplementationDetails>_0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567);
			if (pUVar7 == null) goto LAB_0288f5bc;
			UnityEngine_Mesh.set_triangles(pUVar7,value_01);
			pUVar7 = Wardraft_Effects_ScorchMark.quad;
			if (pUVar7 == null) goto LAB_0288f5bc;
			UnityEngine_Mesh.RecalculateNormals(pUVar7);
			pUVar7 = Wardraft_Effects_ScorchMark.quad;
			if (pUVar7 == null) goto LAB_0288f5bc;
			UnityEngine_Mesh.RecalculateBounds(pUVar7);
		}
		__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
		if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ScorchMark_TypeInfo);
		}
		if (__this_01 != null) {
			UnityEngine_MeshFilter.set_sharedMesh(__this_01,Wardraft_Effects_ScorchMark.quad);
			pUVar4 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			if (pWVar3 != null) {
				ppUVar8 = &pWVar3.r;
				*ppUVar8 = pUVar4;
				func_0x026009b8(ppUVar8,pUVar4);
				__this_03 = *ppUVar8;
				pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get();
				if ((pWVar5 != null) && (__this_03 != null)) {
					UnityEngine_Renderer.set_sharedMaterial(__this_03,pWVar5.scorchMaterial);
					if (*ppUVar8 != null) {
						UnityEngine_Renderer.set_shadowCastingMode(*ppUVar8,0);
						if (*ppUVar8 != null) {
							UnityEngine_Renderer.set_receiveShadows(*ppUVar8,false);
							__this_02 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
							UnityEngine_MaterialPropertyBlock.ctor(__this_02);
							pWVar3.block = __this_02;
							func_0x026009b8(&pWVar3.block,__this_02);
							UnityEngine_GameObject.SetActive(this,false);
							return pWVar3;
						}
					}
				}
			}
		}
		LAB_0288f5bc:
		ThrowNullReferenceException();
	}

	public void Place(Vector3 point, Vector3 normal, float size)
	{
		undefined1 auVar1 [12];
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_MaterialPropertyBlock_o *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Color_o value_00;

		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			UnityEngine_GameObject.SetActive(__this_00,true);
			pUVar2 = UnityEngine_Component.get_transform(this);
			UVar14 = UnityEngine_Quaternion.FromToRotation(UnityEngine_Vector3.upVector,normal);
			fVar12 = UVar14.w;
			fVar10 = UVar14.z;
			fVar8 = UVar14.y;
			fVar7 = UVar14.x;
			fVar6 = UnityEngine_Random.Range(0.0,360.0);
			auVar1._4_8_ = 0;
			auVar1._0_4_ = fVar6 * 0.017453292;
			UVar14 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
			fVar13 = UVar14.w;
			fVar11 = UVar14.z;
			fVar9 = UVar14.y;
			fVar6 = UVar14.x;
			if (pUVar2 != null) {
				UVar14.z = (fVar7 * fVar9 + fVar12 * fVar11 + fVar10 * fVar13) - fVar8 * fVar6;
				position.x = point.x + normal.x * 0.015;
				UVar14.w = ((fVar12 * fVar13 - fVar7 * fVar6) - fVar8 * fVar9) - fVar10 * fVar11;
				position.y = point.y + normal.y * 0.015;
				UVar14.y = (fVar10 * fVar6 + fVar12 * fVar9 + fVar8 * fVar13) - fVar7 * fVar11;
				position.z = point.z + normal.z * 0.015;
				UVar14.x = (fVar8 * fVar11 + fVar12 * fVar6 + fVar7 * fVar13) - fVar10 * fVar9;
				UnityEngine_Transform.SetPositionAndRotation(pUVar2,position,UVar14);
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					value.z = (pUVar4.oneVector).z * size;
					value.y = (pUVar4.oneVector).y * size;
					value.x = (pUVar4.oneVector).x * size;
					UnityEngine_Transform.set_localScale(pUVar2,value);
					fVar7 = UnityEngine_Time.get_time();
					this.startedAt = fVar7;
					pUVar5 = this.block;
					if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar5 != null) {
						value_00.b = 0.5;
						value_00.a = 0.5;
						value_00.r = 0.5;
						value_00.g = 0.5;
						UnityEngine_MaterialPropertyBlock.SetColor(pUVar5,Wardraft_Effects_ScorchMark.TintId,value_00);
						pUVar3 = this.r;
						if (pUVar3 != null) {
							pUVar5 = this.block;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar3,pUVar5);
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SetAlpha(float a)
	{
		UnityEngine_MeshRenderer_o *pUVar1;
		MethodInfo *extraout_x1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_Color_o value;

		pUVar2 = this.block;
		if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ScorchMark_TypeInfo,method);
		}
		if (pUVar2 != null) {
			value.a = a * 0.5;
			value.b = 0.5;
			value.r = 0.5;
			value.g = 0.5;
			UnityEngine_MaterialPropertyBlock.SetColor(pUVar2,Wardraft_Effects_ScorchMark.TintId,value);
			pUVar1 = this.r;
			if (pUVar1 != null) {
				pUVar2 = this.block;
				if (pcRam0000000005e1a1c0 == (code *)0x0) {
					pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1c0)(pUVar1,pUVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public float get_Alpha()
	{
		return this._Alpha_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Alpha(float value)
	{
		this._Alpha_k__BackingField = value;
		return;
	}

	private void Update()
	{
		UnityEngine_MeshRenderer_o *pUVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o value;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar2 != null) {
			fVar7 = pWVar2.scorchFadeSeconds;
			fVar5 = UnityEngine_Time.get_time();
			fVar6 = 1.0;
			if (fVar7 <= 1.0) {
				fVar7 = 1.0;
			}
			fVar7 = (fVar5 - this.startedAt) / fVar7;
			if (fVar7 < 1.0) {
				if (0.6 <= fVar7) {
					fVar6 = (fVar7 + -0.6) / -0.4 + 1.0;
				}
				if (0.01 < ABS(fVar6 - this._Alpha_k__BackingField)) {
					this._Alpha_k__BackingField = fVar6;
					pUVar4 = this.block;
					if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar4 != null) {
						value.a = fVar6 * 0.5;
						value.b = 0.5;
						value.r = 0.5;
						value.g = 0.5;
						UnityEngine_MaterialPropertyBlock.SetColor(pUVar4,Wardraft_Effects_ScorchMark.TintId,value);
						pUVar1 = this.r;
						if (pUVar1 != null) {
							pUVar4 = this.block;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar1,pUVar4);
							return;
						}
					}
					ThrowNullReferenceException();
				}
				return;
			}
			pUVar3 = UnityEngine_Component.get_gameObject(this);
			if (pUVar3 != null) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar3,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public float get_StartedAt()
	{
		return this.startedAt;
	}

	public void .ctor()
	{
		this._Alpha_k__BackingField = 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_TintColor");
		Wardraft_Effects_ScorchMark.TintId = iVar1;
		return;
	}
}

