// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro.Examples
public class TextMeshSpawner : MonoBehaviour // TypeDefIndex: 58
{
	// Fields
	public int SpawnType; // 0x20
	public int NumberOfNPC; // 0x24
	public Font TheFont; // 0x28
	private TextMeshProFloatingText floatingText_Script; // 0x30

	// Methods

	private void Awake()
	{
		return;
	}

	private void Start()
	{
		TMPro_Examples_TextMeshProFloatingText_o **ppTVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Component_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Material_o *value;
		TMPro_Examples_TextMeshProFloatingText_o *pTVar2;
		TMPro_TMP_Text_o *__this_04;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar3;
		int iVar4;
		float fVar5;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Color_o value_02;

		if (0 < this.NumberOfNPC) {
			iVar4 = 0;
			ppTVar1 = &this.floatingText_Script;
			do {
				iVar3 = this.SpawnType;
				__this_00 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
				UnityEngine_GameObject.ctor(__this_00);
				if (__this_00 == null) goto LAB_026b9a24;
				__this_01 = UnityEngine_GameObject.get_transform(__this_00);
				value_00.x = UnityEngine_Random.Range(-95.0,95.0);
				fVar5 = UnityEngine_Random.Range(-95.0,95.0);
				if (iVar3 == 0) {
					if (__this_01 == null) goto LAB_026b9a24;
					value_01.y = 0.5;
					value_01.x = value_00.x;
					value_01.z = fVar5;
					UnityEngine_Transform.set_position(__this_01,value_01);
					__this_04 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
					if (__this_04 == null) goto LAB_026b9a24;
					TMPro_TMP_Text.set_fontSize(__this_04,96.0);
					(*(__this_04.klass.vtable)._66_set_text.methodPtr) (__this_04,"!",(__this_04.klass.vtable)._66_set_text.method);
					(*(__this_04.klass.vtable)._23_set_color.methodPtr) (0x3f800000,0x3f800000,0,0x3f800000,__this_04, (__this_04.klass.vtable)._23_set_color.method);
					pTVar2 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshProFloatingText>__);
					*ppTVar1 = pTVar2;
					func_0x026009b8(ppTVar1,pTVar2);
					pTVar2 = *ppTVar1;
					if (pTVar2 == null) goto LAB_026b9a24;
					iVar3 = 0;
					method = extraout_x1_01;
				}
				else {
					if (__this_01 == null) {
		LAB_026b9a24:
						ThrowNullReferenceException();
					}
					value_00.y = 0.5;
					value_00.z = fVar5;
					UnityEngine_Transform.set_position(__this_01,value_00);
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMesh>__);
					if (__this_02 == null) goto LAB_026b9a24;
					__this_03 =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<Renderer>__);
					if ((this.TheFont == null) || (value = UnityEngine_Font.get_material(this.TheFont), __this_03 == null)) goto LAB_026b9a24;
					UnityEngine_Renderer.set_sharedMaterial(__this_03,value);
					UnityEngine_TextMesh.set_font(__this_02,this.TheFont);
					UnityEngine_TextMesh.set_anchor(__this_02,7);
					UnityEngine_TextMesh.set_fontSize(__this_02,0x60);
					value_02.b = 0.0;
					value_02.a = 1.0;
					value_02.r = 1.0;
					value_02.g = 1.0;
					UnityEngine_TextMesh.set_color(__this_02,value_02);
					UnityEngine_TextMesh.set_text(__this_02,"!");
					pTVar2 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshProFloatingText>__);
					this.floatingText_Script = pTVar2;
					func_0x026009b8(ppTVar1,pTVar2);
					pTVar2 = this.floatingText_Script;
					if (pTVar2 == null) goto LAB_026b9a24;
					iVar3 = 1;
					method = extraout_x1_00;
				}
				pTVar2.SpawnType = iVar3;
				iVar4 = iVar4 + 1;
			} while (iVar4 < this.NumberOfNPC);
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

