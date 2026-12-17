// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum Benchmark03.BenchmarkType // TypeDefIndex: 38
{
	// Fields
	public int value__; // 0x0
	public const Benchmark03.BenchmarkType TMP_SDF_MOBILE = 0;
	public const Benchmark03.BenchmarkType TMP_SDF__MOBILE_SSD = 1;
	public const Benchmark03.BenchmarkType TMP_SDF = 2;
	public const Benchmark03.BenchmarkType TMP_BITMAP_MOBILE = 3;
	public const Benchmark03.BenchmarkType TEXTMESH_BITMAP = 4;
}

// Namespace: TMPro.Examples
public class Benchmark03 : MonoBehaviour // TypeDefIndex: 39
{
	// Fields
	public int NumberOfSamples; // 0x20
	public Benchmark03.BenchmarkType Benchmark; // 0x24
	public Font SourceFont; // 0x28

	// Methods

	private void Awake()
	{
		return;
	}

	private void Start()
	{
		UnityEngine_Shader_o *value;
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Material_o *pUVar3;
		TMPro_TMP_Text_o *__this_02;
		MethodInfo *extraout_x1;
		undefined8 uVar4;
		System_String_o **ppSVar5;
		TMPro_TMP_FontAsset_o *value_00;
		UnityEngine_Font_o *pUVar6;
		int iVar7;
		UnityEngine_Color_o value_01;

		switch(this.Benchmark) {
		case 0:
			pUVar6 = this.SourceFont;
			if ((TMPro_TMP_FontAsset_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_TMP_FontAsset_TypeInfo,method);
			}
			uVar4 = 0x1045;
			break;
		case 1:
			pUVar6 = this.SourceFont;
			if ((TMPro_TMP_FontAsset_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_TMP_FontAsset_TypeInfo,method);
			}
			value_00 = FUN_052e021c(pUVar6,0x5a,9,0x1045,0x100,0x100,1,1,0);
			if (value_00 == null) goto LAB_026b50f8;
			pUVar3 = value_00.material;
			ppSVar5 = &"TextMeshPro/Mobile/Distance Field SSD";
			goto code_r0x026b4e44;
		case 2:
			pUVar6 = this.SourceFont;
			if ((TMPro_TMP_FontAsset_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_TMP_FontAsset_TypeInfo,method);
			}
			value_00 = FUN_052e021c(pUVar6,0x5a,9,0x1045,0x100,0x100,1,1,0);
			if (value_00 == null) goto LAB_026b50f8;
			pUVar3 = value_00.material;
			ppSVar5 = &"TextMeshPro/Distance Field";
		code_r0x026b4e44:
			value = UnityEngine_Shader.Find(*ppSVar5);
			if (pUVar3 == null) {
		LAB_026b50f8:
				ThrowNullReferenceException();
			}
			UnityEngine_Material.set_shader(pUVar3,value);
			goto LAB_026b4eb4;
		case 3:
			pUVar6 = this.SourceFont;
			if ((TMPro_TMP_FontAsset_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_TMP_FontAsset_TypeInfo,method);
			}
			uVar4 = 0x1015;
			break;
		default:
			value_00 = 0x0;
			goto LAB_026b4eb4;
		}
		value_00 = FUN_052e021c(pUVar6,0x5a,9,uVar4,0x100,0x100,1,1,0);
		LAB_026b4eb4:
		if (0 < this.NumberOfSamples) {
			iVar7 = 0;
			do {
				if ((uint)this.Benchmark < 4) {
					pUVar1 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar1);
					if ((pUVar1 == null) || (pUVar2 = UnityEngine_GameObject.get_transform(pUVar1), pUVar2 == null)) goto LAB_026b50f8;
					UnityEngine_Transform.set_position(pUVar2,(UnityEngine_Vector3_o)(ZEXT412(0x3f99999a) << 0x20));
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(pUVar1, Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
					if (__this_02 == null) goto LAB_026b50f8;
					TMPro_TMP_Text.set_font(__this_02,value_00);
					TMPro_TMP_Text.set_fontSize(__this_02,128.0);
					(*(__this_02.klass.vtable)._66_set_text.methodPtr) (__this_02,"@",(__this_02.klass.vtable)._66_set_text.method);
					TMPro_TMP_Text.set_alignment(__this_02,0x202);
					(*(__this_02.klass.vtable)._23_set_color.methodPtr) (0x3f800000,0x3f800000,0,0x3f800000,__this_02, (__this_02.klass.vtable)._23_set_color.method);
					if (this.Benchmark == 3) {
						TMPro_TMP_Text.set_fontSize(__this_02,132.0);
					}
				}
				else if (this.Benchmark == 4) {
					pUVar1 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar1);
					if ((pUVar1 == null) || (pUVar2 = UnityEngine_GameObject.get_transform(pUVar1), pUVar2 == null)) goto LAB_026b50f8;
					UnityEngine_Transform.set_position(pUVar2,(UnityEngine_Vector3_o)(ZEXT412(0x3f99999a) << 0x20));
					__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar1, Method_UnityEngine_GameObject_AddComponent<TextMesh>__);
					if (__this_00 == null) goto LAB_026b50f8;
					__this_01 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<Renderer>__);
					if ((this.SourceFont == null) || (pUVar3 = UnityEngine_Font.get_material(this.SourceFont), __this_01 == null)) goto LAB_026b50f8;
					UnityEngine_Renderer.set_sharedMaterial(__this_01,pUVar3);
					UnityEngine_TextMesh.set_font(__this_00,this.SourceFont);
					UnityEngine_TextMesh.set_anchor(__this_00,4);
					UnityEngine_TextMesh.set_fontSize(__this_00,0x82);
					value_01.b = 0.0;
					value_01.a = 1.0;
					value_01.r = 1.0;
					value_01.g = 1.0;
					UnityEngine_TextMesh.set_color(__this_00,value_01);
					UnityEngine_TextMesh.set_text(__this_00,"@");
				}
				iVar7 = iVar7 + 1;
			} while (iVar7 < this.NumberOfSamples);
		}
		return;
	}

	public void .ctor()
	{
		this.NumberOfSamples = 100;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

