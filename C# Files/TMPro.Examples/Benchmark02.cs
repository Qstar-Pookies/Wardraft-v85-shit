// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro.Examples
public class Benchmark02 : MonoBehaviour // TypeDefIndex: 37
{
	// Fields
	public int SpawnType; // 0x20
	public int NumberOfNPC; // 0x24
	public bool IsTextObjectScaleStatic; // 0x28
	private TextMeshProFloatingText floatingText_Script; // 0x30

	// Methods

	private void Start()
	{
		TMPro_Examples_TextMeshProFloatingText_o **ppTVar1;
		int iVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		TMPro_TMP_Text_o *pTVar5;
		UnityEngine_RectTransform_o *pUVar6;
		TMPro_Examples_TextMeshProFloatingText_o *pTVar7;
		UnityEngine_Canvas_o *__this_00;
		UnityEngine_Camera_o *value;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_TextMesh_o *__this_02;
		UnityEngine_Font_o *pUVar8;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Material_o *value_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		int iVar9;
		float fVar10;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Color_o value_05;

		if (0 < this.NumberOfNPC) {
			iVar9 = 0;
			ppTVar1 = &this.floatingText_Script;
			do {
				iVar2 = this.SpawnType;
				if (iVar2 == 2) {
					pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
					UnityEngine_GameObject.ctor(pUVar3);
					if (pUVar3 == null) {
		LAB_026b4c90:
						ThrowNullReferenceException();
					}
					__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<Canvas>__);
					value = UnityEngine_Camera.get_main();
					if (__this_00 == null) goto LAB_026b4c90;
					UnityEngine_Canvas.set_worldCamera(__this_00,value);
					pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
					if (pUVar4 == null) goto LAB_026b4c90;
					value_02.z = 0.1;
					value_02.x = 0.1;
					value_02.y = 0.1;
					UnityEngine_Transform.set_localScale(pUVar4,value_02);
					pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
					value_03.x = UnityEngine_Random.Range(-95.0,95.0);
					fVar10 = UnityEngine_Random.Range(-95.0,95.0);
					if (pUVar4 == null) goto LAB_026b4c90;
					value_03.y = 5.0;
					value_03.z = fVar10;
					UnityEngine_Transform.set_position(pUVar4,value_03);
					__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_01);
					if ((__this_01 == null) || (pTVar5 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__), pTVar5 == null)) goto LAB_026b4c90;
					pUVar6 = TMPro_TMP_Text.get_rectTransform(pTVar5);
					pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
					if (pUVar6 == null) goto LAB_026b4c90;
					UnityEngine_Transform.SetParent(pUVar6,pUVar4,false);
					(*(pTVar5.klass.vtable)._23_set_color.methodPtr) (0x3f800000,0x3f800000,0,0x3f800000,pTVar5, (pTVar5.klass.vtable)._23_set_color.method);
					TMPro_TMP_Text.set_alignment(pTVar5,0x402);
					TMPro_TMP_Text.set_fontSize(pTVar5,96.0);
					(*(pTVar5.klass.vtable)._66_set_text.methodPtr) (pTVar5,"!",(pTVar5.klass.vtable)._66_set_text.method);
					pTVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<TextMeshProFloatingText>__);
					*ppTVar1 = pTVar7;
					func_0x026009b8(ppTVar1,pTVar7);
					if (*ppTVar1 == null) goto LAB_026b4c90;
					(*ppTVar1).SpawnType = 0;
					method = extraout_x1_01;
				}
				else if (iVar2 == 1) {
					pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
					UnityEngine_GameObject.ctor(pUVar3);
					if (pUVar3 == null) goto LAB_026b4c90;
					pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
					value_04.x = UnityEngine_Random.Range(-95.0,95.0);
					fVar10 = UnityEngine_Random.Range(-95.0,95.0);
					if (pUVar4 == null) goto LAB_026b4c90;
					value_04.y = 0.25;
					value_04.z = fVar10;
					UnityEngine_Transform.set_position(pUVar4,value_04);
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<TextMesh>__);
					pUVar8 =  UnityEngine_Resources.Load<object>("Fonts/ARIAL", Method_UnityEngine_Resources_Load<Font>__);
					if (__this_02 == null) goto LAB_026b4c90;
					UnityEngine_TextMesh.set_font(__this_02,pUVar8);
					__this_03 =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<Renderer>__);
					pUVar8 = UnityEngine_TextMesh.get_font(__this_02);
					if ((pUVar8 == null) || (value_00 = UnityEngine_Font.get_material(pUVar8), __this_03 == null)) goto LAB_026b4c90;
					UnityEngine_Renderer.set_sharedMaterial(__this_03,value_00);
					UnityEngine_TextMesh.set_anchor(__this_02,7);
					UnityEngine_TextMesh.set_fontSize(__this_02,0x60);
					value_05.b = 0.0;
					value_05.a = 1.0;
					value_05.r = 1.0;
					value_05.g = 1.0;
					UnityEngine_TextMesh.set_color(__this_02,value_05);
					UnityEngine_TextMesh.set_text(__this_02,"!");
					pTVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<TextMeshProFloatingText>__);
					*ppTVar1 = pTVar7;
					func_0x026009b8(ppTVar1,pTVar7);
					if (*ppTVar1 == null) goto LAB_026b4c90;
					(*ppTVar1).SpawnType = 1;
					method = extraout_x1_02;
				}
				else if (iVar2 == 0) {
					pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
					UnityEngine_GameObject.ctor(pUVar3);
					if (pUVar3 == null) goto LAB_026b4c90;
					pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
					value_01.x = UnityEngine_Random.Range(-95.0,95.0);
					fVar10 = UnityEngine_Random.Range(-95.0,95.0);
					if (pUVar4 == null) goto LAB_026b4c90;
					value_01.y = 0.25;
					value_01.z = fVar10;
					UnityEngine_Transform.set_position(pUVar4,value_01);
					pTVar5 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
					if (pTVar5 == null) goto LAB_026b4c90;
					(*(pTVar5.klass.vtable)._76_set_autoSizeTextContainer.methodPtr) (pTVar5,1,(pTVar5.klass.vtable)._76_set_autoSizeTextContainer.method);
					pUVar6 = TMPro_TMP_Text.get_rectTransform(pTVar5);
					if (pUVar6 == null) goto LAB_026b4c90;
					UnityEngine_RectTransform.set_pivot(pUVar6,(UnityEngine_Vector2_o)0x3f000000);
					TMPro_TMP_Text.set_alignment(pTVar5,0x402);
					TMPro_TMP_Text.set_fontSize(pTVar5,96.0);
					TMPro_TMP_Text.set_enableKerning(pTVar5,false);
					(*(pTVar5.klass.vtable)._23_set_color.methodPtr) (0x3f800000,0x3f800000,0,0x3f800000,pTVar5, (pTVar5.klass.vtable)._23_set_color.method);
					(*(pTVar5.klass.vtable)._66_set_text.methodPtr) (pTVar5,"!",(pTVar5.klass.vtable)._66_set_text.method);
					TMPro_TMP_Text.set_isTextObjectScaleStatic(pTVar5,this.IsTextObjectScaleStatic);
					pTVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<TextMeshProFloatingText>__);
					this.floatingText_Script = pTVar7;
					func_0x026009b8(ppTVar1,pTVar7);
					pTVar7 = this.floatingText_Script;
					if (pTVar7 == null) goto LAB_026b4c90;
					pTVar7.SpawnType = 0;
					pTVar7.IsTextObjectScaleStatic = this.IsTextObjectScaleStatic;
					method = extraout_x1_00;
				}
				iVar9 = iVar9 + 1;
			} while (iVar9 < this.NumberOfNPC);
		}
		return;
	}

	public void .ctor()
	{
		this.NumberOfNPC = 0xc;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

