// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro.Examples
public class TMP_TextSelector_A : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler // TypeDefIndex: 67
{
	// Fields
	private TextMeshPro m_TextMeshPro; // 0x20
	private Camera m_Camera; // 0x28
	private bool m_isHoveringObject; // 0x30
	private int m_selectedLink; // 0x34
	private int m_lastCharIndex; // 0x38
	private int m_lastWordIndex; // 0x3C

	// Methods

	private void Awake()
	{
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshPro_o *pTVar1;
		UnityEngine_Camera_o *pUVar2;
		TMPro_TextMeshPro_o **ppTVar3;

		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			pTVar1 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<TextMeshPro>__);
			ppTVar3 = &this.m_TextMeshPro;
			*ppTVar3 = pTVar1;
			func_0x026009b8(ppTVar3,pTVar1);
			pUVar2 = UnityEngine_Camera.get_main();
			this.m_Camera = pUVar2;
			func_0x026009b8(&this.m_Camera,pUVar2);
			pTVar1 = *ppTVar3;
			if (pTVar1 != null) {
				(*(pTVar1.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar1,0,0,(pTVar1.klass.vtable)._106_ForceMeshUpdate.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		bool bVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		int iVar6;
		UnityEngine_RectTransform_o *pUVar7;
		UnityEngine_Camera_o *pUVar8;
		UnityEngine_Mesh_o *pUVar9;
		System_String_o *a;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Color32_array *pUVar10;
		long lVar11;
		ulong uVar12;
		TMPro_TextMeshPro_o *pTVar13;
		TMPro_TMP_Text_o *pTVar14;
		undefined4 uVar15;
		undefined8 in_d2;
		undefined4 uVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UStack_90;
		TMPro_TMP_LinkInfo_o TStack_80;

		uVar16 = (undefined4)((ulong)in_d2 >> 0x20);
		TStack_80.linkID = 0x0;
		UStack_90.z = 0.0;
		TStack_80.hashCode = 0;
		TStack_80.linkIdFirstCharacterIndex = 0;
		TStack_80.textComponent = 0x0;
		TStack_80.linkTextLength = 0;
		TStack_80._28_4_ = 0;
		TStack_80.linkIdLength = 0;
		TStack_80.linkTextfirstCharacterIndex = 0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		this.m_isHoveringObject = false;
		if (this.m_TextMeshPro != null) {
			pUVar7 = TMPro_TMP_Text.get_rectTransform(this.m_TextMeshPro);
			UVar17 = UnityEngine_Input.get_mousePosition();
			pUVar8 = UnityEngine_Camera.get_main();
			if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_TMP_TextUtilities_TypeInfo);
			}
			bVar2 = TMPro_TMP_TextUtilities.IsIntersectingRectTransform(pUVar7,UVar17,pUVar8);
			if (bVar2) {
				this.m_isHoveringObject = true;
			}
			else if (this.m_isHoveringObject == false) {
				return;
			}
			pTVar13 = this.m_TextMeshPro;
			UVar17 = UnityEngine_Input.get_mousePosition();
			pUVar8 = UnityEngine_Camera.get_main();
			if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_TMP_TextUtilities_TypeInfo);
			}
			uVar3 = TMPro_TMP_TextUtilities.FindIntersectingCharacter(pTVar13,UVar17,pUVar8,true);
			if (((uVar3 != 0xffffffff) && (uVar3 != this.m_lastCharIndex)) && ((bVar2 = UnityEngine_Input.GetKey(0x130), bVar2 || (bVar2 = UnityEngine_Input.GetKey(0x12f), bVar2)))) {
				this.m_lastCharIndex = uVar3;
				if (((this.m_TextMeshPro == null) || (lVar11 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar11 == 0)) || (lVar11 = *(long *)(lVar11 + 0x38), lVar11 == 0)) goto LAB_026bbcb0;
				if (*(uint *)(lVar11 + 0x18) <= uVar3) goto LAB_026bbcac;
				lVar11 = lVar11 + (long)(int)uVar3 * 0x178;
				uVar3 = *(uint *)(lVar11 + 0x58);
				uVar1 = *(uint *)(lVar11 + 0x6c);
				uVar4 = UnityEngine_Random.Range(0,0xff);
				uVar5 = UnityEngine_Random.Range(0,0xff);
				iVar6 = UnityEngine_Random.Range(0,0xff);
				if (((this.m_TextMeshPro == null) || (lVar11 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar11 == 0)) || (lVar11 = *(long *)(lVar11 + 0x60), lVar11 == 0)) goto LAB_026bbcb0;
				if (*(uint *)(lVar11 + 0x18) <= uVar3) goto LAB_026bbcac;
				pUVar10 = *(UnityEngine_Color32_array **)(lVar11 + (long)(int)uVar3 * 0x50 + 0x58);
				if (pUVar10 == null) goto LAB_026bbcb0;
				if ((uint)pUVar10.Length <= uVar1) goto LAB_026bbcac;
				uVar4 = uVar4 & 0xff | (uVar5 & 0xff) << 8 | iVar6 << 0x10 | 0xff000000;
				(&pUVar10[0].rgba)[(int)uVar1] = uVar4;
				if ((uint)pUVar10.Length <= uVar1 + 1) goto LAB_026bbcac;
				(&pUVar10[0].rgba)[(int)(uVar1 + 1)] = uVar4;
				if ((uint)pUVar10.Length <= uVar1 + 2) goto LAB_026bbcac;
				(&pUVar10[0].rgba)[(int)(uVar1 + 2)] = uVar4;
				if ((uint)pUVar10.Length <= uVar1 + 3) goto LAB_026bbcac;
				(&pUVar10[0].rgba)[(int)(uVar1 + 3)] = uVar4;
				if (((this.m_TextMeshPro == null) || (lVar11 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar11 == 0)) || (lVar11 = *(long *)(lVar11 + 0x60), lVar11 == 0)) goto LAB_026bbcb0;
				if (*(uint *)(lVar11 + 0x18) <= uVar3) goto LAB_026bbcac;
				pUVar9 = *(UnityEngine_Mesh_o **)(lVar11 + (long)(int)uVar3 * 0x50 + 0x20);
				if (pUVar9 == null) goto LAB_026bbcb0;
				UnityEngine_Mesh.set_colors32(pUVar9,pUVar10);
			}
			pTVar13 = this.m_TextMeshPro;
			UVar17 = UnityEngine_Input.get_mousePosition();
			pUVar8 = this.m_Camera;
			if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar3 = TMPro_TMP_TextUtilities.FindIntersectingLink(pTVar13,UVar17,pUVar8);
			if (uVar3 == 0xffffffff) {
				if (this.m_selectedLink != 0xffffffff) {
					this.m_selectedLink = -1;
				}
			}
			else if (uVar3 != this.m_selectedLink) {
				pTVar13 = this.m_TextMeshPro;
				this.m_selectedLink = uVar3;
				if (((pTVar13 == null) || (lVar11 = *(long *)&(pTVar13.m_margin).z, lVar11 == 0)) || (lVar11 = *(long *)(lVar11 + 0x48), lVar11 == 0)) goto LAB_026bbcb0;
				if (*(uint *)(lVar11 + 0x18) <= uVar3) goto LAB_026bbcac;
				lVar11 = lVar11 + (long)(int)uVar3 * 0x28;
				TStack_80.linkID = *(System_Char_array **)(lVar11 + 0x40);
				TStack_80._8_8_ = *(undefined8 *)(lVar11 + 0x28);
				pTVar14 = *(TMPro_TMP_Text_o **)(lVar11 + 0x20);
				TStack_80._24_8_ = *(undefined8 *)(lVar11 + 0x38);
				TStack_80._16_8_ = *(undefined8 *)(lVar11 + 0x30);
				TStack_80.textComponent = pTVar14;
				pUVar7 = TMPro_TMP_Text.get_rectTransform(pTVar13);
				uVar15 = (undefined4)((ulong)pTVar14 >> 0x20);
				UVar17 = UnityEngine_Input.get_mousePosition();
				pUVar8 = this.m_Camera;
				if ((UnityEngine_RectTransformUtility_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UVar17.x,CONCAT44(uVar15,UVar17.y),CONCAT44(uVar16,UVar17.z));
				}
				UnityEngine_RectTransformUtility.ScreenPointToWorldPointInRectangle(pUVar7,UVar17._0_8_,pUVar8,&UStack_90);
				a = TMPro_TMP_LinkInfo.GetLinkID(&TStack_80);
				bVar2 = System_String.op_Equality(a,"id_01");
				if (!bVar2) {
					System_String.op_Equality(a,"id_02");
				}
			}
			pTVar13 = this.m_TextMeshPro;
			UVar17 = UnityEngine_Input.get_mousePosition();
			pUVar8 = UnityEngine_Camera.get_main();
			if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_TMP_TextUtilities_TypeInfo);
			}
			uVar3 = TMPro_TMP_TextUtilities.FindIntersectingWord(pTVar13,UVar17,pUVar8);
			if ((uVar3 == 0xffffffff) || (uVar3 == this.m_lastWordIndex)) {
				return;
			}
			pTVar13 = this.m_TextMeshPro;
			this.m_lastWordIndex = uVar3;
			if (((pTVar13 != null) && (lVar11 = *(long *)&(pTVar13.m_margin).z, lVar11 != 0)) && (lVar11 = *(long *)(lVar11 + 0x40), lVar11 != 0)) {
				if (*(uint *)(lVar11 + 0x18) <= uVar3) {
		LAB_026bbcac:
					ThrowIndexOutOfRangeException();
				}
				lVar11 = lVar11 + (long)(int)uVar3 * 0x18;
				uVar3 = *(uint *)(lVar11 + 0x28);
				uVar1 = *(uint *)(lVar11 + 0x30);
				__this_00 = TMPro_TextMeshPro.get_transform(pTVar13);
				if (((this.m_TextMeshPro != null) && (lVar11 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar11 != 0)) && (lVar11 = *(long *)(lVar11 + 0x38), lVar11 != 0)) {
					if (*(uint *)(lVar11 + 0x18) <= uVar3) goto LAB_026bbcac;
					if (__this_00 != null) {
						lVar11 = lVar11 + (long)(int)uVar3 * 0x178;
						UVar17 = UnityEngine_Transform.TransformPoint(__this_00,*(float *)(lVar11 + 0x11c),*(float *)(lVar11 + 0x120), *(float *)(lVar11 + 0x124));
						pUVar8 = UnityEngine_Camera.get_main();
						if (pUVar8 != null) {
							UnityEngine_Camera.WorldToScreenPoint(pUVar8,UVar17);
							if (((this.m_TextMeshPro != null) && (lVar11 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar11 != 0)) && (lVar11 = *(long *)(lVar11 + 0x60), lVar11 != 0)) {
								if (*(int *)(lVar11 + 0x18) == 0) goto LAB_026bbcac;
								pUVar10 = *(UnityEngine_Color32_array **)(lVar11 + 0x58);
								uVar4 = UnityEngine_Random.Range(0,0xff);
								uVar5 = UnityEngine_Random.Range(0,0xff);
								iVar6 = UnityEngine_Random.Range(0,0xff);
								pTVar13 = this.m_TextMeshPro;
								if (pTVar13 != null) {
									uVar12 = (ulong)(uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU));
									uVar1 = uVar4 & 0xff | (uVar5 & 0xff) << 8 | iVar6 << 0x10 | 0xff000000;
									while (uVar12 != 0) {
										lVar11 = *(long *)&(pTVar13.m_margin).z;
										if ((lVar11 == 0) || (lVar11 = *(long *)(lVar11 + 0x38), lVar11 == 0)) goto LAB_026bbcb0;
										if (*(uint *)(lVar11 + 0x18) <= uVar3) goto LAB_026bbcac;
										if (pUVar10 == null) goto LAB_026bbcb0;
										uVar4 = *(uint *)(lVar11 + (long)(int)uVar3 * 0x178 + 0x6c);
										if ((uint)pUVar10.Length <= uVar4) goto LAB_026bbcac;
										(&pUVar10[0].rgba)[(int)uVar4] = uVar1;
										if ((uint)pUVar10.Length <= uVar4 + 1) goto LAB_026bbcac;
										(&pUVar10[0].rgba)[(int)(uVar4 + 1)] = uVar1;
										if ((uint)pUVar10.Length <= uVar4 + 2) goto LAB_026bbcac;
										(&pUVar10[0].rgba)[(int)(uVar4 + 2)] = uVar1;
										if ((uint)pUVar10.Length <= uVar4 + 3) goto LAB_026bbcac;
										(&pUVar10[0].rgba)[(int)(uVar4 + 3)] = uVar1;
										pTVar13 = this.m_TextMeshPro;
										uVar12 = uVar12 - 1;
										uVar3 = uVar3 + 1;
										if (pTVar13 == null) goto LAB_026bbcb0;
									}
									pUVar9 =  (*(pTVar13.klass.vtable)._77_get_mesh.methodPtr) (pTVar13,(pTVar13.klass.vtable)._77_get_mesh.method);
									if (pUVar9 != null) {
										UnityEngine_Mesh.set_colors32(pUVar9,pUVar10);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_026bbcb0:
		ThrowNullReferenceException();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		UnityEngine_EventSystems_PointerEventData_o *extraout_x1;

		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo,eventData);
		}
		UnityEngine_Debug.Log("OnPointerEnter()");
		this.m_isHoveringObject = true;
		return;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		UnityEngine_EventSystems_PointerEventData_o *extraout_x1;

		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo,eventData);
		}
		UnityEngine_Debug.Log("OnPointerExit()");
		this.m_isHoveringObject = false;
		return;
	}

	public void .ctor()
	{
		this.m_selectedLink = -1;
		this.m_lastCharIndex = -1;
		this.m_lastWordIndex = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

