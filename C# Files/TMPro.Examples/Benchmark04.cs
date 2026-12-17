// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro.Examples
public class Benchmark04 : MonoBehaviour // TypeDefIndex: 40
{
	// Fields
	public int SpawnType; // 0x20
	public int MinPointSize; // 0x24
	public int MaxPointSize; // 0x28
	public int Steps; // 0x2C
	private Transform m_Transform; // 0x30

	// Methods

	private void Start()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Camera_o *__this_00;
		System_String_o *pSVar5;
		UnityEngine_GameObject_o *__this_01;
		TMPro_TMP_Text_o *__this_02;
		UnityEngine_RectTransform_o *__this_03;
		UnityEngine_Transform_o **ppUVar6;
		float value;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o value_00;
		int iStack_74;

		pUVar4 = UnityEngine_Component.get_transform(this);
		ppUVar6 = &this.m_Transform;
		*ppUVar6 = pUVar4;
		func_0x026009b8(ppUVar6,pUVar4);
		__this_00 = UnityEngine_Camera.get_main();
		iVar1 = UnityEngine_Screen.get_height();
		if (iVar1 < 0) {
			iVar1 = iVar1 + 1;
		}
		if (__this_00 != null) {
			value = (float)(iVar1 >> 1);
			UnityEngine_Camera.set_orthographicSize(__this_00,value);
			iVar2 = UnityEngine_Screen.get_width();
			iVar3 = UnityEngine_Screen.get_height();
			iStack_74 = this.MinPointSize;
			iVar1 = this.MaxPointSize;
			if (iStack_74 <= iVar1) {
				fVar7 = 0.0;
				do {
					if (this.SpawnType == 0) {
						pSVar5 = System_Int32.ToString((int)&iStack_74);
						pSVar5 = System_String.Concat("Text - ",pSVar5," Pts");
						__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(__this_01,pSVar5);
						if (value + value < fVar7) {
							return;
						}
						if (__this_01 == null) goto LAB_026b5400;
						pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
						if (*ppUVar6 == null) goto LAB_026b5400;
						UVar8 = UnityEngine_Transform.get_position(*ppUVar6);
						if (pUVar4 == null) goto LAB_026b5400;
						value_00.z = UVar8.z + 0.0;
						value_00.y = (value * 0.975 - fVar7) + UVar8.y;
						value_00.x = ((float)iVar2 / (float)iVar3) * -value * 0.975 + UVar8.x;
						UnityEngine_Transform.set_position(pUVar4,value_00);
						__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
						if ((__this_02 == null) || (__this_03 = TMPro_TMP_Text.get_rectTransform(__this_02), __this_03 == null)) goto LAB_026b5400;
						UnityEngine_RectTransform.set_pivot(__this_03,(UnityEngine_Vector2_o)0x3f00000000000000);
						TMPro_TMP_Text.set_enableWordWrapping(__this_02,false);
						TMPro_TMP_Text.set_extraPadding(__this_02,true);
						TMPro_TMP_Text.set_isOrthographic(__this_02,true);
						TMPro_TMP_Text.set_fontSize(__this_02,(float)iStack_74);
						pSVar5 = System_Int32.ToString((int)&iStack_74);
						pSVar5 = System_String.Concat(pSVar5," pts - Lorem ipsum dolor sit...");
						(*(__this_02.klass.vtable)._66_set_text.methodPtr) (__this_02,pSVar5,(__this_02.klass.vtable)._66_set_text.method);
						(*(__this_02.klass.vtable)._23_set_color.methodPtr) (0x3f800000,0x3f800000,0x3f800000,0x3f800000,__this_02, (__this_02.klass.vtable)._23_set_color.method);
						iVar1 = this.MaxPointSize;
						fVar7 = fVar7 + (float)iStack_74;
					}
					iStack_74 = this.Steps + iStack_74;
				} while (iStack_74 <= iVar1);
			}
			return;
		}
		LAB_026b5400:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.Steps = 4;
		this.MinPointSize = 0xc;
		this.MaxPointSize = 0x40;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

