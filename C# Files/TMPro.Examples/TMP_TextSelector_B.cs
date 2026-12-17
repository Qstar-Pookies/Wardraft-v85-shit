// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro.Examples
public class TMP_TextSelector_B : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerUpHandler // TypeDefIndex: 68
{
	// Fields
	public RectTransform TextPopup_Prefab_01; // 0x20
	private RectTransform m_TextPopup_RectTransform; // 0x28
	private TextMeshProUGUI m_TextPopup_TMPComponent; // 0x30
	private const string k_LinkText = "You have selected link <#ffff00>";
	private const string k_WordText = "Word Index: <#ffff00>";
	private TextMeshProUGUI m_TextMeshPro; // 0x38
	private Canvas m_Canvas; // 0x40
	private Camera m_Camera; // 0x48
	private bool isHoveringObject; // 0x50
	private int m_selectedWord; // 0x54
	private int m_selectedLink; // 0x58
	private int m_lastIndex; // 0x5C
	private Matrix4x4 m_matrix; // 0x60
	private TMP_MeshInfo[] m_cachedMeshInfoVertexData; // 0xA0

	// Methods

	private void Awake()
	{
		int iVar1;
		UnityEngine_GameObject_o *pUVar2;
		TMPro_TextMeshProUGUI_o *pTVar3;
		UnityEngine_Canvas_o *pUVar4;
		UnityEngine_Camera_o *pUVar5;
		UnityEngine_Transform_o *parent;
		UnityEngine_Canvas_o **ppUVar6;
		UnityEngine_RectTransform_o *pUVar7;
		UnityEngine_RectTransform_o **ppUVar8;

		pUVar2 = UnityEngine_Component.get_gameObject(this);
		if (pUVar2 != null) {
			pTVar3 =  UnityEngine_GameObject.GetComponent<object>(pUVar2, Method_UnityEngine_GameObject_GetComponent<TextMeshProUGUI>__);
			this.m_TextMeshPro = pTVar3;
			func_0x026009b8();
			pUVar2 = UnityEngine_Component.get_gameObject(this);
			if (pUVar2 != null) {
				pUVar4 =  UnityEngine_GameObject.GetComponentInParent<object>(pUVar2, Method_UnityEngine_GameObject_GetComponentInParent<Canvas>__);
				ppUVar6 = &this.m_Canvas;
				*ppUVar6 = pUVar4;
				func_0x026009b8(ppUVar6,pUVar4);
				if (*ppUVar6 != null) {
					iVar1 = UnityEngine_Canvas.get_renderMode(*ppUVar6);
					if (iVar1 == 0) {
						this.m_Camera = 0x0;
						pUVar5 = 0x0;
					}
					else {
						if (*ppUVar6 == null) goto LAB_026bbf7c;
						pUVar5 = UnityEngine_Canvas.get_worldCamera(*ppUVar6);
						this.m_Camera = pUVar5;
					}
					func_0x026009b8(&this.m_Camera,pUVar5);
					pUVar7 = this.TextPopup_Prefab_01;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar7 =  UnityEngine_Object.Instantiate<object>(pUVar7,  Method_UnityEngine_Object_Instantiate<RectTransform>__);
					ppUVar8 = &this.m_TextPopup_RectTransform;
					*ppUVar8 = pUVar7;
					func_0x026009b8(ppUVar8,pUVar7);
					if (this.m_Canvas != null) {
						pUVar7 = *ppUVar8;
						parent = UnityEngine_Component.get_transform(this.m_Canvas);
						if (pUVar7 != null) {
							UnityEngine_Transform.SetParent(pUVar7,parent,false);
							if (*ppUVar8 != null) {
								pTVar3 =  UnityEngine_Component.GetComponentInChildren<object>(*ppUVar8,  Method_UnityEngine_Component_GetComponentInChildren<TextMeshProUGUI>__);
								this.m_TextPopup_TMPComponent = pTVar3;
								func_0x026009b8(&this.m_TextPopup_TMPComponent,pTVar3);
								if ((this.m_TextPopup_RectTransform != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.m_TextPopup_RectTransform), pUVar2 != null)) {
									if (pcRam0000000005e1ae08 == (code *)0x0) {
										pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
									}
									(*pcRam0000000005e1ae08)(pUVar2,0);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_026bbf7c:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		System_Action_object__o *__this_00;
		undefined8 *puVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		long lVar8;
		uint uVar9;
		long lVar10;
		undefined8 uVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		uint uVar15;
		TMPro_FastAction_Object__o *pTVar16;
		long lVar17;
		long *plVar18;
		long lVar19;
		int *piVar20;
		int iVar21;

		if ((TMPro_TMPro_EventManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(TMPro_TMPro_EventManager_TypeInfo,method);
		}
		pTVar16 = TMPro_TMPro_EventManager.TEXT_CHANGED_EVENT;
		__this_00 = func_0x02600c80(System_Action<Object>_TypeInfo);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_TMP_TextSelector_B_ON_TEXT_CHANGED__, 0x0);
		pMVar2 = Method_TMPro_FastAction<Object>_Add__;
		if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar16 + 0x18) == null) {
		LAB_045ec030:
			ThrowNullReferenceException();
		}
		bVar3 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar16 + 0x18), __this_00, *(MethodInfo_4229CF8 **) (*(long *)(*(long *)(Method_TMPro_FastAction<Object>_Add__ + 0x20) + 0xc0) + 0x18));
		if (bVar3) {
			return;
		}
		if (*(long *)(pTVar16 + 0x10) == 0) goto LAB_045ec030;
		lVar17 = *(long *)(pTVar16 + 0x18);
		uVar6 = FUN_034aa6e8(*(long *)(pTVar16 + 0x10),__this_00, *(undefined8 *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x28));
		if (lVar17 == 0) goto LAB_045ec030;
		lVar8 = *(long *)(*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x38) + 0x20) + 0xc0) + 0x100);
		if (__this_00 == null) {
			FUN_04b6142c(5);
		}
		*(int *)(lVar17 + 0x2c) = *(int *)(lVar17 + 0x2c) + 1;
		if (*(long *)(lVar17 + 0x10) == 0) {
			FUN_0432a4a8(lVar17,0,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x10));
		}
		plVar18 = *(long **)(lVar17 + 0x30);
		lVar19 = *(long *)(lVar17 + 0x18);
		if (plVar18 == (long *)0x0) {
			if (__this_00 == null) goto LAB_0432a9fc;
			uVar4 = (**(code **)(__this_00.klass + 0x158)) (__this_00,*(undefined8 *)(__this_00.klass + 0x160));
		}
		else {
			lVar7 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4(lVar7);
			}
			lVar10 = *plVar18;
			uVar13 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar13 != 0) {
				piVar20 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(long *)(piVar20 + -2) == lVar7) {
						puVar5 = (undefined8 *)(lVar10 + (long)(*piVar20 + 1) * 0x10 + 0x138);
						goto LAB_0432a680;
					}
					uVar13 = uVar13 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar13 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar18,lVar7,1);
		LAB_0432a680:
			uVar4 = (*(code *)*puVar5)(plVar18,__this_00,puVar5[1]);
		}
		lVar7 = *(long *)(lVar17 + 0x10);
		if (lVar7 == 0) goto LAB_0432a9fc;
		uVar15 = *(uint *)(lVar7 + 0x18);
		uVar4 = uVar4 & 0x7fffffff;
		iVar21 = 0;
		if (uVar15 != 0) {
			iVar21 = (int)uVar4 / (int)uVar15;
		}
		uVar9 = uVar4 - iVar21 * uVar15;
		if (uVar9 < uVar15) {
			piVar20 = (int *)(lVar7 + (ulong)uVar9 * 4 + 0x20);
			uVar15 = *piVar20 - 1;
			if (plVar18 == (long *)0x0) {
				plVar18 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x18));
				if (lVar19 == 0) goto LAB_0432a9fc;
				uVar11 = *(undefined8 *)(lVar19 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar15 < uVar9) {
					iVar21 = 0;
					do {
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar15;
						if (*(uint *)(lVar19 + (long)(int)uVar15 * 0x18 + 0x20) == uVar4) {
							if (plVar18 == (long *)0x0) goto LAB_0432a9fc;
							uVar13 = (**(code **)(*plVar18 + 0x1b8)) (plVar18,*(undefined8 *)(lVar19 + lVar7 * 0x18 + 0x28),__this_00, *(undefined8 *)(*plVar18 + 0x1c0));
							if ((uVar13 & 1) != 0) {
								if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
								puVar5 = (undefined8 *)(lVar19 + lVar7 * 0x18 + 0x30);
								*puVar5 = uVar6;
								goto LAB_0432a9dc;
							}
							uVar9 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar9 <= uVar15) goto LAB_0432a9f8;
						uVar15 = *(uint *)(lVar19 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar15 < uVar9);
				}
			}
			else {
				if (lVar19 == 0) goto LAB_0432a9fc;
				uVar11 = *(undefined8 *)(lVar19 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar15 < uVar9) {
					iVar21 = 0;
					do {
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar15;
						if (*(uint *)(lVar19 + (long)(int)uVar15 * 0x18 + 0x20) == uVar4) {
							lVar10 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
							uVar11 = *(undefined8 *)(lVar19 + lVar7 * 0x18 + 0x28);
							if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
								lVar10 = func_0x025e34b4(lVar10);
							}
							lVar12 = *plVar18;
							uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar13 != 0) {
								piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								do {
									if (*(long *)(piVar14 + -2) == lVar10) {
										puVar5 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
										goto LAB_0432a768;
									}
									uVar13 = uVar13 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar13 != 0);
							}
							puVar5 = (undefined8 *)func_0x025e35b8(plVar18,lVar10,0);
		LAB_0432a768:
							uVar13 = (*(code *)*puVar5)(plVar18,uVar11,__this_00,puVar5[1]);
							if ((uVar13 & 1) != 0) {
								if (uVar15 < *(uint *)(lVar19 + 0x18)) {
									puVar5 = (undefined8 *)(lVar19 + lVar7 * 0x18 + 0x30);
									*puVar5 = uVar6;
		LAB_0432a9dc:
									func_0x026009b8(puVar5,uVar6);
									return;
								}
								goto LAB_0432a9f8;
							}
							uVar9 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar9 <= uVar15) goto LAB_0432a9f8;
						uVar15 = *(uint *)(lVar19 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar15 < uVar9);
				}
			}
			if (*(int *)(lVar17 + 0x28) < 1) {
				uVar15 = *(uint *)(lVar17 + 0x20);
				if (uVar15 == uVar9) {
					FUN_0432adb4(lVar17,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x1a0));
					lVar8 = *(long *)(lVar17 + 0x10);
					*(uint *)(lVar17 + 0x20) = uVar15 + 1;
					if (lVar8 == 0) goto LAB_0432a9fc;
					uVar9 = *(uint *)(lVar8 + 0x18);
					iVar21 = 0;
					if (uVar9 != 0) {
						iVar21 = (int)uVar4 / (int)uVar9;
					}
					uVar1 = uVar4 - iVar21 * uVar9;
					if (uVar9 <= uVar1) goto LAB_0432a9f8;
					lVar19 = *(long *)(lVar17 + 0x18);
					piVar20 = (int *)(lVar8 + (ulong)uVar1 * 4 + 0x20);
				}
				else {
					lVar19 = *(long *)(lVar17 + 0x18);
					*(uint *)(lVar17 + 0x20) = uVar15 + 1;
				}
				if (lVar19 == 0) {
		LAB_0432a9fc:
					ThrowNullReferenceException();
				}
				if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
				lVar8 = (long)(int)uVar15;
			}
			else {
				*(int *)(lVar17 + 0x28) = *(int *)(lVar17 + 0x28) + -1;
				uVar15 = *(uint *)(lVar17 + 0x24);
				if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
				lVar8 = (long)(int)uVar15;
				*(undefined4 *)(lVar17 + 0x24) = *(undefined4 *)(lVar19 + lVar8 * 0x18 + 0x24);
			}
			lVar19 = lVar19 + lVar8 * 0x18;
			*(uint *)(lVar19 + 0x20) = uVar4;
			*(int *)(lVar19 + 0x24) = *piVar20 + -1;
			*(undefined8 *)(lVar19 + 0x28) = __this_00;
			func_0x026009b8((undefined8 *)(lVar19 + 0x28),__this_00);
			*(undefined8 *)(lVar19 + 0x30) = uVar6;
			func_0x026009b8((undefined8 *)(lVar19 + 0x30),uVar6);
			*piVar20 = uVar15 + 1;
			return;
		}
		LAB_0432a9f8:
		ThrowIndexOutOfRangeException();
	}

	private void OnDisable()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		TMPro_FastAction_Object__o *pTVar3;
		Il2CppObject *pIStack_28;

		if ((TMPro_TMPro_EventManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(TMPro_TMPro_EventManager_TypeInfo,method);
		}
		pTVar3 = TMPro_TMPro_EventManager.TEXT_CHANGED_EVENT;
		__this_00 = func_0x02600c80(System_Action<Object>_TypeInfo);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_TMP_TextSelector_B_ON_TEXT_CHANGED__, 0x0);
		pMVar1 = Method_TMPro_FastAction<Object>_Remove__;
		if (pTVar3 != null) {
			pIStack_28 = 0x0;
			if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18) != null) {
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(*(System_Collections_Generic_Dictionary_object__object__o **) (pTVar3 + 0x18),__this_00,&pIStack_28, *(MethodInfo_422B638 **) (*(long *)(*(long *)(Method_TMPro_FastAction<Object>_Remove__ + 0x20) + 0xc0) + 0x40));
				if (!bVar2) {
					return;
				}
				if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18) != null) {
					System_Collections_Generic_Dictionary<object,_object>.Remove(*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18), __this_00, *(MethodInfo_422B000 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x50));
					if (*(long *)(pTVar3 + 0x10) != 0) {
						FUN_034aabc4(*(long *)(pTVar3 + 0x10),pIStack_28, *(undefined8 *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x58));
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void ON_TEXT_CHANGED(Object obj)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_TextInfo_o *__this_00;
		TMPro_TMP_MeshInfo_array *pTVar4;
		TMPro_TMP_MeshInfo_array **ppTVar5;
		TMPro_TextMeshProUGUI_o *y;

		y = this.m_TextMeshPro;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(obj,y);
		if (bVar3) {
			if ((this.m_TextMeshPro != null) && (__this_00 = *(TMPro_TMP_TextInfo_o **)&(this.m_TextMeshPro.m_margin).z, __this_00 != null)) {
				pTVar4 = TMPro_TMP_TextInfo.CopyMeshInfoVertexData(__this_00);
				ppTVar5 = &this.m_cachedMeshInfoVertexData;
				*ppTVar5 = pTVar4;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppTVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppTVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void LateUpdate()
	{
		uint uVar1;
		uint uVar2;
		float *pfVar3;
		UnityEngine_Matrix4x4_o *__this_00;
		float *pfVar4;
		int iVar5;
		UnityEngine_Quaternion_o q;
		UnityEngine_Vector3_o s;
		UnityEngine_Vector3_o value;
		bool bVar6;
		uint uVar7;
		uint uVar8;
		uint uVar9;
		UnityEngine_Color32_o UVar10;
		UnityEngine_Color32_o c1;
		UnityEngine_GameObject_o *pUVar11;
		System_String_o *a;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		long lVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		TMPro_TextMeshProUGUI_c *pTVar14;
		System_String_o **ppSVar15;
		long lVar16;
		float *pfVar17;
		TMPro_TextMeshProUGUI_o *pTVar18;
		UnityEngine_Camera_o *pUVar19;
		UnityEngine_RectTransform_o *pUVar20;
		ulong uVar21;
		uint uVar22;
		long lVar23;
		UnityEngine_Vector3_o *pUVar24;
		long lVar25;
		UnityEngine_Vector3_o *pUVar26;
		long lVar27;
		uint *puVar28;
		long lVar29;
		UnityEngine_Vector3_o *pUVar30;
		UnityEngine_Vector3_o *pUVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar39;
		undefined4 uVar40;
		TMPro_TMP_Text_o *pTVar38;
		undefined4 uVar41;
		float fVar42;
		undefined8 in_d2;
		float fVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		float fVar51;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Matrix4x4_o UStack_1b0;
		UnityEngine_Matrix4x4_o UStack_170;
		UnityEngine_Vector3_o UStack_130;
		TMPro_TMP_LinkInfo_o TStack_120;
		TMPro_TMP_MeshInfo_o TStack_f0;

		uVar8 = (uint)((ulong)in_d2 >> 0x20);
		TStack_120.linkID = 0x0;
		UStack_130.z = 0.0;
		TStack_f0.colors32 = 0x0;
		TStack_f0.uvs2 = 0x0;
		TStack_f0.material = 0x0;
		TStack_f0.triangles = 0x0;
		TStack_f0.normals = 0x0;
		TStack_f0.vertices = 0x0;
		TStack_f0.uvs0 = 0x0;
		TStack_f0.tangents = 0x0;
		TStack_f0.vertexCount = 0;
		TStack_f0._12_4_ = 0;
		TStack_f0.mesh = 0x0;
		TStack_120.hashCode = 0;
		TStack_120.linkIdFirstCharacterIndex = 0;
		TStack_120.textComponent = 0x0;
		TStack_120.linkTextLength = 0;
		TStack_120._28_4_ = 0;
		TStack_120.linkIdLength = 0;
		TStack_120.linkTextfirstCharacterIndex = 0;
		UStack_130.x = 0.0;
		UStack_130.y = 0.0;
		if (this.isHoveringObject == false) {
			if (this.m_lastIndex == -1) {
				return;
			}
			TMPro_Examples_TMP_TextSelector_B.RestoreCachedVertexAttributes(this,this.m_lastIndex,in_x2);
			this.m_lastIndex = -1;
			return;
		}
		pTVar18 = this.m_TextMeshPro;
		UVar52 = UnityEngine_Input.get_mousePosition();
		pUVar19 = this.m_Camera;
		if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x1;
		uVar7 = TMPro_TMP_TextUtilities.FindIntersectingCharacter(pTVar18,UVar52,pUVar19,true);
		uVar22 = this.m_lastIndex;
		if (uVar7 == 0xffffffff) {
			TMPro_Examples_TMP_TextSelector_B.RestoreCachedVertexAttributes(this,uVar22,method_00);
			this.m_lastIndex = -1;
		}
		else if (uVar7 != uVar22) {
			TMPro_Examples_TMP_TextSelector_B.RestoreCachedVertexAttributes(this,uVar22,method_00);
			this.m_lastIndex = -1;
			bVar6 = UnityEngine_Input.GetKey(0x130);
			if ((bVar6) || (bVar6 = UnityEngine_Input.GetKey(0x12f), bVar6)) {
				this.m_lastIndex = uVar7;
				if ((this.m_TextMeshPro == null) || ((lVar12 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar12 == 0 || (lVar16 = *(long *)(lVar12 + 0x38), lVar16 == 0)))) goto LAB_026bce3c;
				if (*(uint *)(lVar16 + 0x18) <= uVar7) goto LAB_026bce38;
				lVar12 = *(long *)(lVar12 + 0x60);
				if (lVar12 == 0) goto LAB_026bce3c;
				lVar16 = lVar16 + (long)(int)uVar7 * 0x178;
				uVar22 = *(uint *)(lVar16 + 0x58);
				lVar27 = (long)(int)uVar22;
				if (*(uint *)(lVar12 + 0x18) <= uVar22) goto LAB_026bce38;
				lVar12 = *(long *)(lVar12 + lVar27 * 0x50 + 0x30);
				if (lVar12 == 0) goto LAB_026bce3c;
				uVar7 = *(uint *)(lVar16 + 0x6c);
				if (*(uint *)(lVar12 + 0x18) <= uVar7) goto LAB_026bce38;
				lVar16 = lVar12 + (long)(int)uVar7 * 0xc;
				pUVar31 = (lVar16 + 0x20);
				uVar36 = pUVar31.x;
				uVar39 = pUVar31.y;
				uVar9 = uVar7 + 2;
				if (*(uint *)(lVar12 + 0x18) <= uVar9) goto LAB_026bce38;
				lVar29 = lVar12 + (long)(int)uVar9 * 0xc;
				pUVar30 = (lVar29 + 0x20);
				uVar32 = pUVar30.x;
				uVar34 = pUVar30.y;
				uVar1 = uVar7 + 1;
				fVar42 = ((float)uVar36 + (float)uVar32) * 0.5;
				fVar43 = ((float)uVar39 + (float)uVar34) * 0.5;
				pUVar31.x = (float)uVar36 - fVar42;
				pUVar31.y = (float)uVar39 - fVar43;
				if (*(uint *)(lVar12 + 0x18) <= uVar1) goto LAB_026bce38;
				lVar25 = lVar12 + (long)(int)uVar1 * 0xc;
				pUVar26 = (lVar25 + 0x20);
				uVar37 = pUVar26.x;
				uVar40 = pUVar26.y;
				pfVar17 = (float *)(lVar25 + 0x28);
				pUVar26.x = (float)uVar37 - fVar42;
				pUVar26.y = (float)uVar40 - fVar43;
				if (*(uint *)(lVar12 + 0x18) <= uVar9) goto LAB_026bce38;
				pUVar30.x = (float)uVar32 - fVar42;
				pUVar30.y = (float)uVar34 - fVar43;
				uVar2 = uVar7 + 3;
				if (*(uint *)(lVar12 + 0x18) <= uVar2) goto LAB_026bce38;
				lVar23 = lVar12 + (long)(int)uVar2 * 0xc;
				pUVar24 = (lVar23 + 0x20);
				uVar33 = pUVar24.x;
				uVar35 = pUVar24.y;
				pUVar24.x = (float)uVar33 - fVar42;
				pUVar24.y = (float)uVar35 - fVar43;
				UVar52 = UnityEngine_Vector3.zeroVector;
				q = UnityEngine_Quaternion.identityQuaternion;
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				s.y = (pUVar13.oneVector).y * 1.5;
				s.x = (pUVar13.oneVector).x * 1.5;
				s.z = (pUVar13.oneVector).z * 1.5;
				UnityEngine_Matrix4x4.TRS(&UStack_1b0,UVar52,q,s);
				UStack_170.m22 = UStack_1b0.m22;
				UStack_170.m32 = UStack_1b0.m32;
				UStack_170.m02 = UStack_1b0.m02;
				UStack_170.m12 = UStack_1b0.m12;
				UStack_170.m23 = UStack_1b0.m23;
				UStack_170.m33 = UStack_1b0.m33;
				UStack_170.m03 = UStack_1b0.m03;
				UStack_170.m13 = UStack_1b0.m13;
				UStack_170.m20 = UStack_1b0.m20;
				UStack_170.m30 = UStack_1b0.m30;
				UStack_170.m00 = UStack_1b0.m00;
				UStack_170.m10 = UStack_1b0.m10;
				UStack_170.m21 = UStack_1b0.m21;
				UStack_170.m31 = UStack_1b0.m31;
				UStack_170.m01 = UStack_1b0.m01;
				UStack_170.m11 = UStack_1b0.m11;
				(this.m_matrix).m22 = UStack_1b0.m22;
				(this.m_matrix).m32 = UStack_1b0.m32;
				(this.m_matrix).m02 = UStack_1b0.m02;
				(this.m_matrix).m12 = UStack_1b0.m12;
				(this.m_matrix).m23 = UStack_1b0.m23;
				(this.m_matrix).m33 = UStack_1b0.m33;
				(this.m_matrix).m03 = UStack_1b0.m03;
				(this.m_matrix).m13 = UStack_1b0.m13;
				(this.m_matrix).m20 = UStack_1b0.m20;
				(this.m_matrix).m30 = UStack_1b0.m30;
				(this.m_matrix).m00 = UStack_1b0.m00;
				(this.m_matrix).m10 = UStack_1b0.m10;
				(this.m_matrix).m21 = UStack_1b0.m21;
				(this.m_matrix).m31 = UStack_1b0.m31;
				(this.m_matrix).m01 = UStack_1b0.m01;
				(this.m_matrix).m11 = UStack_1b0.m11;
				if (*(uint *)(lVar12 + 0x18) <= uVar7) goto LAB_026bce38;
				pfVar3 = (float *)(lVar16 + 0x28);
				__this_00 = &this.m_matrix;
				UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(__this_00,*pUVar31);
				if (*(uint *)(lVar12 + 0x18) <= uVar7) goto LAB_026bce38;
				pUVar31.x = UVar52.x;
				*(float *)(lVar16 + 0x24) = UVar52.y;
				*pfVar3 = UVar52.z;
				if (*(uint *)(lVar12 + 0x18) <= uVar1) goto LAB_026bce38;
				UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(__this_00,*pUVar26);
				if (*(uint *)(lVar12 + 0x18) <= uVar1) goto LAB_026bce38;
				pUVar26.x = UVar52.x;
				*(float *)(lVar25 + 0x24) = UVar52.y;
				*pfVar17 = UVar52.z;
				if (*(uint *)(lVar12 + 0x18) <= uVar9) goto LAB_026bce38;
				pfVar4 = (float *)(lVar29 + 0x28);
				UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(__this_00,*pUVar30);
				if (*(uint *)(lVar12 + 0x18) <= uVar9) goto LAB_026bce38;
				pUVar30.x = UVar52.x;
				*(float *)(lVar29 + 0x24) = UVar52.y;
				*pfVar4 = UVar52.z;
				if (*(uint *)(lVar12 + 0x18) <= uVar2) goto LAB_026bce38;
				UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(__this_00,*pUVar24);
				if (*(uint *)(lVar12 + 0x18) <= uVar2) goto LAB_026bce38;
				pUVar24.x = UVar52.x;
				*(float *)(lVar23 + 0x24) = UVar52.y;
				*(float *)(lVar23 + 0x28) = UVar52.z;
				if (*(uint *)(lVar12 + 0x18) <= uVar7) goto LAB_026bce38;
				uVar45 = pUVar31.x;
				uVar48 = pUVar31.y;
				fVar51 = *pfVar3;
				pUVar31.x = fVar42 + (float)uVar45;
				pUVar31.y = fVar43 + (float)uVar48;
				*pfVar3 = fVar51 + 0.0;
				if (*(uint *)(lVar12 + 0x18) <= uVar1) goto LAB_026bce38;
				uVar46 = pUVar26.x;
				uVar49 = pUVar26.y;
				fVar51 = *pfVar17;
				pUVar26.x = fVar42 + (float)uVar46;
				pUVar26.y = fVar43 + (float)uVar49;
				*pfVar17 = fVar51 + 0.0;
				if (*(uint *)(lVar12 + 0x18) <= uVar9) goto LAB_026bce38;
				uVar47 = pUVar30.x;
				uVar50 = pUVar30.y;
				fVar51 = *pfVar4;
				pUVar30.x = fVar42 + (float)uVar47;
				pUVar30.y = fVar43 + (float)uVar50;
				*pfVar4 = fVar51 + 0.0;
				if (*(uint *)(lVar12 + 0x18) <= uVar2) goto LAB_026bce38;
				uVar8 = 0;
				pUVar24.x = fVar42 + UVar52.x;
				*(float *)(lVar23 + 0x24) = fVar43 + UVar52.y;
				*(float *)(lVar23 + 0x28) = UVar52.z + 0.0;
				if (((this.m_TextMeshPro == null) || (lVar16 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar16 == 0)) || (lVar16 = *(long *)(lVar16 + 0x60), lVar16 == 0)) goto LAB_026bce3c;
				if (*(uint *)(lVar16 + 0x18) <= uVar22) goto LAB_026bce38;
				lVar16 = *(long *)(lVar16 + lVar27 * 0x50 + 0x58);
				if (lVar16 == 0) goto LAB_026bce3c;
				if (((*(uint *)(lVar16 + 0x18) <= uVar7) || (*(undefined4 *)(lVar16 + (long)(int)uVar7 * 4 + 0x20) = 0xffc0ffff, *(uint *)(lVar16 + 0x18) <= uVar1)) || ((*(undefined4 *)(lVar16 + (long)(int)uVar1 * 4 + 0x20) = 0xffc0ffff, *(uint *)(lVar16 + 0x18) <= uVar9 || (*(undefined4 *)(lVar16 + (long)(int)uVar9 * 4 + 0x20) = 0xffc0ffff, *(uint *)(lVar16 + 0x18) <= uVar2)))) goto LAB_026bce38;
				*(undefined4 *)(lVar16 + (long)(int)uVar2 * 4 + 0x20) = 0xffc0ffff;
				if (((this.m_TextMeshPro == null) || (lVar16 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar16 == 0)) || (lVar16 = *(long *)(lVar16 + 0x60), lVar16 == 0)) goto LAB_026bce3c;
				if (*(uint *)(lVar16 + 0x18) <= uVar22) goto LAB_026bce38;
				func_0x05699b30(&TStack_f0,lVar16 + lVar27 * 0x50 + 0x20,0x50);
				iVar5 = *(int *)(lVar12 + 0x18);
				if ((TMPro_TMP_MeshInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				TMPro_TMP_MeshInfo.SwapVertexData(&TStack_f0,uVar7,iVar5 + -4);
				pTVar18 = this.m_TextMeshPro;
				if (pTVar18 == null) goto LAB_026bce3c;
				(*(pTVar18.klass.vtable)._108_UpdateVertexData.methodPtr) (pTVar18,0xff,(pTVar18.klass.vtable)._108_UpdateVertexData.method);
			}
		}
		pTVar18 = this.m_TextMeshPro;
		UVar52 = UnityEngine_Input.get_mousePosition();
		pUVar19 = this.m_Camera;
		if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar12 = (ulong)uVar8 << 0x20;
		uVar8 = TMPro_TMP_TextUtilities.FindIntersectingWord(pTVar18,UVar52,pUVar19);
		pUVar20 = this.m_TextPopup_RectTransform;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(pUVar20,null);
		uVar44 = (undefined4)((ulong)lVar12 >> 0x20);
		if (bVar6) {
			uVar22 = this.m_selectedWord;
			if (uVar22 == 0xffffffff) goto LAB_026bca80;
			if ((uVar8 == 0xffffffff) || (uVar8 != uVar22)) {
				pTVar18 = this.m_TextMeshPro;
				if ((pTVar18 == null) || ((lVar16 = *(long *)&(pTVar18.m_margin).z, lVar16 == 0 || (lVar16 = *(long *)(lVar16 + 0x40), lVar16 == 0)))) goto LAB_026bce3c;
				if (*(uint *)(lVar16 + 0x18) <= uVar22) goto LAB_026bce38;
				lVar16 = lVar16 + (long)(int)uVar22 * 0x18;
				uVar22 = *(uint *)(lVar16 + 0x30);
				uVar21 = (ulong)uVar22;
				if (0 < (int)uVar22) {
					uVar22 = *(uint *)(lVar16 + 0x28);
					do {
						if (((pTVar18 == null) || (lVar16 = *(long *)&(pTVar18.m_margin).z, lVar16 == 0)) || (lVar27 = *(long *)(lVar16 + 0x38), lVar27 == 0)) goto LAB_026bce3c;
						if (*(uint *)(lVar27 + 0x18) <= uVar22) goto LAB_026bce38;
						lVar16 = *(long *)(lVar16 + 0x60);
						if (lVar16 == 0) goto LAB_026bce3c;
						lVar27 = lVar27 + (long)(int)uVar22 * 0x178;
						uVar7 = *(uint *)(lVar27 + 0x58);
						if (*(uint *)(lVar16 + 0x18) <= uVar7) goto LAB_026bce38;
						lVar16 = *(long *)(lVar16 + (long)(int)uVar7 * 0x50 + 0x58);
						if (lVar16 == 0) goto LAB_026bce3c;
						uVar7 = *(uint *)(lVar27 + 0x6c);
						if (*(uint *)(lVar16 + 0x18) <= uVar7) goto LAB_026bce38;
						puVar28 = (uint *)(lVar16 + (long)(int)uVar7 * 4 + 0x20);
						UVar10.r = 0;
						UVar10.g = 0;
						UVar10.b = 0;
						UVar10.a = 0;
						UVar10.rgba = *puVar28;
						UVar10 = TMPro_TMPro_ExtensionMethods.Tint(UVar10,1.33333);
						if (*(uint *)(lVar16 + 0x18) <= uVar7) goto LAB_026bce38;
						uVar9 = UVar10.rgba;
						*puVar28 = uVar9;
						if (*(uint *)(lVar16 + 0x18) <= uVar7 + 1) goto LAB_026bce38;
						*(uint *)(lVar16 + (long)(int)(uVar7 + 1) * 4 + 0x20) = uVar9;
						if (*(uint *)(lVar16 + 0x18) <= uVar7 + 2) goto LAB_026bce38;
						*(uint *)(lVar16 + (long)(int)(uVar7 + 2) * 4 + 0x20) = uVar9;
						if (*(uint *)(lVar16 + 0x18) <= uVar7 + 3) goto LAB_026bce38;
						*(uint *)(lVar16 + (long)(int)(uVar7 + 3) * 4 + 0x20) = uVar9;
						pTVar18 = this.m_TextMeshPro;
						uVar21 = uVar21 - 1;
						uVar22 = uVar22 + 1;
					} while (uVar21 != 0);
					if (pTVar18 == null) goto LAB_026bce3c;
				}
				(*(pTVar18.klass.vtable)._108_UpdateVertexData.methodPtr) (pTVar18,0xff,(pTVar18.klass.vtable)._108_UpdateVertexData.method);
				this.m_selectedWord = -1;
				goto LAB_026bca80;
			}
		}
		else {
		LAB_026bca80:
			uVar44 = (undefined4)((ulong)lVar12 >> 0x20);
			if ((uVar8 != 0xffffffff) && (uVar8 != this.m_selectedWord)) {
				bVar6 = UnityEngine_Input.GetKey(0x130);
				uVar44 = (undefined4)((ulong)lVar12 >> 0x20);
				if (!bVar6) {
					bVar6 = UnityEngine_Input.GetKey(0x12f);
					uVar44 = (undefined4)((ulong)lVar12 >> 0x20);
					if (!bVar6) {
						pTVar18 = this.m_TextMeshPro;
						this.m_selectedWord = uVar8;
						if (((pTVar18 == null) || (lVar16 = *(long *)&(pTVar18.m_margin).z, lVar16 == 0)) || (lVar16 = *(long *)(lVar16 + 0x40), lVar16 == 0)) goto LAB_026bce3c;
						if (*(uint *)(lVar16 + 0x18) <= uVar8) goto LAB_026bce38;
						lVar16 = lVar16 + (long)(int)uVar8 * 0x18;
						uVar8 = *(uint *)(lVar16 + 0x30);
						uVar21 = (ulong)uVar8;
						if (0 < (int)uVar8) {
							uVar8 = *(uint *)(lVar16 + 0x28);
							do {
								if (((pTVar18 == null) || (lVar16 = *(long *)&(pTVar18.m_margin).z, lVar16 == 0)) || (lVar27 = *(long *)(lVar16 + 0x38), lVar27 == 0)) goto LAB_026bce3c;
								if (*(uint *)(lVar27 + 0x18) <= uVar8) goto LAB_026bce38;
								lVar16 = *(long *)(lVar16 + 0x60);
								if (lVar16 == 0) goto LAB_026bce3c;
								lVar27 = lVar27 + (long)(int)uVar8 * 0x178;
								uVar22 = *(uint *)(lVar27 + 0x58);
								if (*(uint *)(lVar16 + 0x18) <= uVar22) goto LAB_026bce38;
								lVar16 = *(long *)(lVar16 + (long)(int)uVar22 * 0x50 + 0x58);
								if (lVar16 == 0) goto LAB_026bce3c;
								uVar22 = *(uint *)(lVar27 + 0x6c);
								if (*(uint *)(lVar16 + 0x18) <= uVar22) goto LAB_026bce38;
								puVar28 = (uint *)(lVar16 + (long)(int)uVar22 * 4 + 0x20);
								c1.r = 0;
								c1.g = 0;
								c1.b = 0;
								c1.a = 0;
								c1.rgba = *puVar28;
								UVar10 = TMPro_TMPro_ExtensionMethods.Tint(c1,0.75);
								uVar44 = (undefined4)((ulong)lVar12 >> 0x20);
								if (*(uint *)(lVar16 + 0x18) <= uVar22) goto LAB_026bce38;
								uVar7 = UVar10.rgba;
								*puVar28 = uVar7;
								if (*(uint *)(lVar16 + 0x18) <= uVar22 + 1) goto LAB_026bce38;
								*(uint *)(lVar16 + (long)(int)(uVar22 + 1) * 4 + 0x20) = uVar7;
								if (*(uint *)(lVar16 + 0x18) <= uVar22 + 2) goto LAB_026bce38;
								*(uint *)(lVar16 + (long)(int)(uVar22 + 2) * 4 + 0x20) = uVar7;
								if (*(uint *)(lVar16 + 0x18) <= uVar22 + 3) goto LAB_026bce38;
								*(uint *)(lVar16 + (long)(int)(uVar22 + 3) * 4 + 0x20) = uVar7;
								pTVar18 = this.m_TextMeshPro;
								uVar21 = uVar21 - 1;
								uVar8 = uVar8 + 1;
							} while (uVar21 != 0);
							if (pTVar18 == null) goto LAB_026bce3c;
						}
						(*(pTVar18.klass.vtable)._108_UpdateVertexData.methodPtr) (pTVar18,0xff,(pTVar18.klass.vtable)._108_UpdateVertexData.method);
					}
				}
			}
		}
		pTVar18 = this.m_TextMeshPro;
		UVar52 = UnityEngine_Input.get_mousePosition();
		pUVar19 = this.m_Camera;
		if ((TMPro_TMP_TextUtilities_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar8 = TMPro_TMP_TextUtilities.FindIntersectingLink(pTVar18,UVar52,pUVar19);
		if (uVar8 == 0xffffffff) {
			if (this.m_selectedLink == 0xffffffff) {
				return;
			}
		}
		else if (uVar8 == this.m_selectedLink) {
			return;
		}
		if ((this.m_TextPopup_RectTransform == null) || (pUVar11 = UnityEngine_Component.get_gameObject(this.m_TextPopup_RectTransform), pUVar11 == null)) goto LAB_026bce3c;
		UnityEngine_GameObject.SetActive(pUVar11,false);
		this.m_selectedLink = -1;
		if (uVar8 != 0xffffffff) {
			pTVar18 = this.m_TextMeshPro;
			this.m_selectedLink = uVar8;
			if (((pTVar18 == null) || (lVar12 = *(long *)&(pTVar18.m_margin).z, lVar12 == 0)) || (lVar12 = *(long *)(lVar12 + 0x48), lVar12 == 0)) goto LAB_026bce3c;
			if (*(uint *)(lVar12 + 0x18) <= uVar8) {
		LAB_026bce38:
				ThrowIndexOutOfRangeException();
			}
			lVar12 = lVar12 + (long)(int)uVar8 * 0x28;
			TStack_120.linkID = *(System_Char_array **)(lVar12 + 0x40);
			TStack_120._8_8_ = *(undefined8 *)(lVar12 + 0x28);
			pTVar38 = *(TMPro_TMP_Text_o **)(lVar12 + 0x20);
			TStack_120._24_8_ = *(undefined8 *)(lVar12 + 0x38);
			TStack_120._16_8_ = *(undefined8 *)(lVar12 + 0x30);
			TStack_120.textComponent = pTVar38;
			pUVar20 = TMPro_TMP_Text.get_rectTransform(pTVar18);
			uVar41 = (undefined4)((ulong)pTVar38 >> 0x20);
			UVar52 = UnityEngine_Input.get_mousePosition();
			pUVar19 = this.m_Camera;
			if ((UnityEngine_RectTransformUtility_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar52.x,CONCAT44(uVar41,UVar52.y),CONCAT44(uVar44,UVar52.z));
			}
			UnityEngine_RectTransformUtility.ScreenPointToWorldPointInRectangle(pUVar20,UVar52._0_8_,pUVar19,&UStack_130);
			a = TMPro_TMP_LinkInfo.GetLinkID(&TStack_120);
			bVar6 = System_String.op_Equality(a,"id_01");
			if (bVar6) {
				if (this.m_TextPopup_RectTransform == null) {
		LAB_026bce3c:
					ThrowNullReferenceException();
				}
				value.z = UStack_130.z;
				value.x = UStack_130.x;
				value.y = UStack_130.y;
				UnityEngine_Transform.set_position(this.m_TextPopup_RectTransform,value);
				if ((this.m_TextPopup_RectTransform == null) || (pUVar11 = UnityEngine_Component.get_gameObject(this.m_TextPopup_RectTransform), pUVar11 == null)) goto LAB_026bce3c;
				UnityEngine_GameObject.SetActive(pUVar11,true);
				pTVar18 = this.m_TextPopup_TMPComponent;
				if (pTVar18 == null) goto LAB_026bce3c;
				pTVar14 = pTVar18.klass;
				ppSVar15 = &"You have selected link <#ffff00> ID 01";
			}
			else {
				bVar6 = System_String.op_Equality(a,"id_02");
				if (!bVar6) {
					return;
				}
				if (this.m_TextPopup_RectTransform == null) goto LAB_026bce3c;
				UVar52.z = UStack_130.z;
				UVar52.x = UStack_130.x;
				UVar52.y = UStack_130.y;
				UnityEngine_Transform.set_position(this.m_TextPopup_RectTransform,UVar52);
				if ((this.m_TextPopup_RectTransform == null) || (pUVar11 = UnityEngine_Component.get_gameObject(this.m_TextPopup_RectTransform), pUVar11 == null)) goto LAB_026bce3c;
				UnityEngine_GameObject.SetActive(pUVar11,true);
				pTVar18 = this.m_TextPopup_TMPComponent;
				if (pTVar18 == null) goto LAB_026bce3c;
				pTVar14 = pTVar18.klass;
				ppSVar15 = &"You have selected link <#ffff00> ID 02";
			}
			(*(pTVar14.vtable)._66_set_text.methodPtr) (pTVar18,*ppSVar15,(pTVar14.vtable)._66_set_text.method);
		}
		return;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		this.isHoveringObject = true;
		return;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		this.isHoveringObject = false;
		return;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		return;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		return;
	}

	private void RestoreCachedVertexAttributes(int index)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		TMPro_TextMeshProUGUI_o *pTVar6;
		long lVar7;
		long lVar8;
		long lVar9;
		UnityEngine_Vector3_array *pUVar10;
		TMPro_TMP_MeshInfo_array *pTVar11;
		long lVar12;
		long lVar13;
		long lVar14;
		long lVar15;
		UnityEngine_Color32_array *pUVar16;
		UnityEngine_Vector2_array *pUVar17;
		float fVar18;

		if (index == -1) {
			return;
		}
		if ((this.m_TextMeshPro != null) && (lVar9 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar9 != 0)) {
			if (*(int *)(lVar9 + 0x18) + -1 < index) {
				return;
			}
			lVar7 = *(long *)(lVar9 + 0x38);
			if (lVar7 != 0) {
				if ((uint)index < *(uint *)(lVar7 + 0x18)) {
					pTVar11 = this.m_cachedMeshInfoVertexData;
					if (pTVar11 == null) goto LAB_026bd6c0;
					lVar7 = lVar7 + (long)index * 0x178;
					uVar4 = *(uint *)(lVar7 + 0x58);
					lVar8 = (long)(int)uVar4;
					if (uVar4 < (uint)pTVar11.Length) {
						lVar9 = *(long *)(lVar9 + 0x60);
						if (lVar9 == 0) goto LAB_026bd6c0;
						if (uVar4 < *(uint *)(lVar9 + 0x18)) {
							pUVar10 = pTVar11[lVar8].vertices;
							if (pUVar10 == null) goto LAB_026bd6c0;
							uVar5 = *(uint *)(lVar7 + 0x6c);
							lVar7 = (long)(int)uVar5;
							if (uVar5 < (uint)pUVar10.Length) {
								lVar9 = *(long *)(lVar9 + lVar8 * 0x50 + 0x30);
								if (lVar9 == 0) goto LAB_026bd6c0;
								if (uVar5 < *(uint *)(lVar9 + 0x18)) {
									fVar18 = pUVar10[lVar7].z;
									lVar12 = lVar9 + lVar7 * 0xc;
									*(undefined8 *)(lVar12 + 0x20) = *(undefined8 *)(pUVar10.m_Items + lVar7);
									*(float *)(lVar12 + 0x28) = fVar18;
									uVar1 = uVar5 + 1;
									if ((uVar1 < (uint)pUVar10.Length) && (lVar12 = (long)(int)uVar1, uVar1 < *(uint *)(lVar9 + 0x18))) {
										fVar18 = pUVar10[lVar12].z;
										lVar13 = lVar9 + lVar12 * 0xc;
										*(undefined8 *)(lVar13 + 0x20) = *(undefined8 *)(pUVar10.m_Items + lVar12);
										*(float *)(lVar13 + 0x28) = fVar18;
										uVar2 = uVar5 + 2;
										if ((uVar2 < (uint)pUVar10.Length) && (lVar13 = (long)(int)uVar2, uVar2 < *(uint *)(lVar9 + 0x18))) {
											fVar18 = pUVar10[lVar13].z;
											lVar14 = lVar9 + lVar13 * 0xc;
											*(undefined8 *)(lVar14 + 0x20) = *(undefined8 *)(pUVar10.m_Items + lVar13);
											*(float *)(lVar14 + 0x28) = fVar18;
											uVar3 = uVar5 + 3;
											if ((uVar3 < (uint)pUVar10.Length) && (lVar14 = (long)(int)uVar3, uVar3 < *(uint *)(lVar9 + 0x18))) {
												fVar18 = pUVar10[lVar14].z;
												lVar15 = lVar9 + lVar14 * 0xc;
												*(undefined8 *)(lVar15 + 0x20) = *(undefined8 *)(pUVar10.m_Items + lVar14);
												*(float *)(lVar15 + 0x28) = fVar18;
												if ((this.m_TextMeshPro == null) || ((lVar15 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar15 == 0 || (lVar15 = *(long *)(lVar15 + 0x60), lVar15 == 0)))) goto LAB_026bd6c0;
												if (uVar4 < *(uint *)(lVar15 + 0x18)) {
													pTVar11 = this.m_cachedMeshInfoVertexData;
													if (pTVar11 == null) goto LAB_026bd6c0;
													if (uVar4 < (uint)pTVar11.Length) {
														pUVar16 = pTVar11[lVar8].colors32;
														if (pUVar16 == null) goto LAB_026bd6c0;
														if (uVar5 < (uint)pUVar16.Length) {
															lVar15 = *(long *)(lVar15 + lVar8 * 0x50 + 0x58);
															if (lVar15 == 0) goto LAB_026bd6c0;
															if ((((((uVar5 < *(uint *)(lVar15 + 0x18)) && (*(int *)(lVar15 + lVar7 * 4 + 0x20) = (&pUVar16[0].rgba)[lVar7], uVar1 < (uint)pUVar16.Length)) && (uVar1 < *(uint *)(lVar15 + 0x18))) && ((*(int *)(lVar15 + lVar12 * 4 + 0x20) = (&pUVar16[0].rgba)[lVar12], uVar2 < (uint)pUVar16.Length && (uVar2 < *(uint *)(lVar15 + 0x18))))) && (*(int *)(lVar15 + lVar13 * 4 + 0x20) = (&pUVar16[0].rgba)[lVar13], uVar3 < (uint)pUVar16.Length)) && (uVar3 < *(uint *)(lVar15 + 0x18))) {
																*(int *)(lVar15 + lVar14 * 4 + 0x20) = (&pUVar16[0].rgba)[lVar14];
																pTVar11 = this.m_cachedMeshInfoVertexData;
																if (pTVar11 == null) goto LAB_026bd6c0;
																if (uVar4 < (uint)pTVar11.Length) {
																	if (((this.m_TextMeshPro == null) || (lVar15 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar15 == 0)) || (lVar15 = *(long *)(lVar15 + 0x60), lVar15 == 0)) goto LAB_026bd6c0;
																	if (uVar4 < *(uint *)(lVar15 + 0x18)) {
																		pUVar17 = pTVar11[lVar8].uvs0;
																		if (pUVar17 == null) goto LAB_026bd6c0;
																		if (uVar5 < (uint)pUVar17.Length) {
																			lVar15 = *(long *)(lVar15 + lVar8 * 0x50 + 0x48);
																			if (lVar15 == 0) goto LAB_026bd6c0;
																			if ((((uVar5 < *(uint *)(lVar15 + 0x18)) && (*(lVar15 + lVar7 * 8 + 0x20) = pUVar17[lVar7], uVar1 < (uint)pUVar17.Length)) && (uVar1 < *(uint *)(lVar15 + 0x18))) && (((*(lVar15 + lVar12 * 8 + 0x20) = pUVar17[lVar12], uVar2 < (uint)pUVar17.Length && (uVar2 < *(uint *)(lVar15 + 0x18))) && ((*(lVar15 + lVar13 * 8 + 0x20) = pUVar17[lVar13], uVar3 < (uint)pUVar17.Length && (uVar3 < *(uint *)(lVar15 + 0x18))))))) {
																				*(lVar15 + lVar14 * 8 + 0x20) = pUVar17[lVar14];
																				pTVar11 = this.m_cachedMeshInfoVertexData;
																				if (pTVar11 == null) goto LAB_026bd6c0;
																				if (uVar4 < (uint)pTVar11.Length) {
																					if (((this.m_TextMeshPro == null) || (lVar15 = *(long *)&(this.m_TextMeshPro.m_margin).z, lVar15 == 0)) || (lVar15 = *(long *)(lVar15 + 0x60), lVar15 == 0)) goto LAB_026bd6c0;
																					if (uVar4 < *(uint *)(lVar15 + 0x18)) {
																						pUVar17 = pTVar11[lVar8].uvs2;
																						if (pUVar17 == null) goto LAB_026bd6c0;
																						if (uVar5 < (uint)pUVar17.Length) {
																							lVar15 = *(long *)(lVar15 + lVar8 * 0x50 + 0x50);
																							if (lVar15 == 0) goto LAB_026bd6c0;
																							if ((((uVar5 < *(uint *)(lVar15 + 0x18)) && (* (lVar15 + lVar7 * 8 + 0x20) = pUVar17[lVar7], uVar1 < (uint)pUVar17.Length)) && (uVar1 < *(uint *)(lVar15 + 0x18))) && (((* (lVar15 + lVar12 * 8 + 0x20) = pUVar17[lVar12], uVar2 < (uint)pUVar17.Length && (uVar2 < *(uint *)(lVar15 + 0x18))) && ((* (lVar15 + lVar13 * 8 + 0x20) = pUVar17[lVar13], uVar3 < (uint)pUVar17.Length && (uVar3 < *(uint *)(lVar15 + 0x18))))))) {
																								*(lVar15 + lVar14 * 8 + 0x20) = pUVar17[lVar14];
																								uVar1 = (uint)pUVar10.Length;
																								uVar5 = uVar1 + 3;
																								if (-1 < (int)uVar1) {
																									uVar5 = uVar1;
																								}
																								uVar5 = uVar5 & 0xfffffffc;
																								uVar2 = uVar5 - 4;
																								if ((uVar2 < uVar1) && (lVar7 = (long)(int)uVar2, uVar2 < *(uint *)(lVar9 + 0x18))) {
																									fVar18 = pUVar10[lVar7].z;
																									lVar12 = lVar9 + lVar7 * 0xc;
																									*(undefined8 *)(lVar12 + 0x20) = *(undefined8 *)(pUVar10.m_Items + lVar7);
																									*(float *)(lVar12 + 0x28) = fVar18;
																									uVar1 = uVar5 - 3;
																									if ((uVar1 < (uint)pUVar10.Length) && (lVar12 = (long)(int)uVar1, uVar1 < *(uint *)(lVar9 + 0x18))) {
																										fVar18 = pUVar10[lVar12].z;
																										lVar13 = lVar9 + lVar12 * 0xc;
																										*(undefined8 *)(lVar13 + 0x20) = *(undefined8 *)(pUVar10.m_Items + lVar12);
																										*(float *)(lVar13 + 0x28) = fVar18;
																										uVar3 = uVar5 - 2;
																										if ((uVar3 < (uint)pUVar10.Length) && (lVar13 = (long)(int)uVar3, uVar3 < *(uint *)(lVar9 + 0x18))) {
																											fVar18 = pUVar10[lVar13].z;
																											lVar14 = lVar9 + lVar13 * 0xc;
																											uVar5 = uVar5 - 1;
																											*(undefined8 *)(lVar14 + 0x20) = *(undefined8 *)(pUVar10.m_Items + lVar13);
																											*(float *)(lVar14 + 0x28) = fVar18;
																											if ((uVar5 < (uint)pUVar10.Length) && (lVar14 = (long)(int)uVar5, uVar5 < *(uint *)(lVar9 + 0x18))) {
																												fVar18 = pUVar10[lVar14].z;
																												lVar9 = lVar9 + lVar14 * 0xc;
																												*(undefined8 *)(lVar9 + 0x20) = *(undefined8 *) (pUVar10.m_Items + lVar14);
																												*(float *)(lVar9 + 0x28) = fVar18;
																												pTVar11 = this.m_cachedMeshInfoVertexData;
																												if (pTVar11 != null) {
																													if ((uint)pTVar11.Length <= uVar4) goto LAB_026bd6bc;
																													if (((this.m_TextMeshPro != null) && (lVar9 = *(long *)&(this. m_TextMeshPro.m_margin).z, lVar9 != 0)) && (lVar9 = *(long *)(lVar9 + 0x60), lVar9 != 0)) {
																											if (*(uint *)(lVar9 + 0x18) <= uVar4) goto LAB_026bd6bc;
																											pUVar16 = pTVar11[lVar8].colors32;
																											if (pUVar16 != null)
																											{
																												if ((uint)pUVar16.Length <= uVar2) goto LAB_026bd6bc;
																												lVar9 = *(long *)(lVar9 + lVar8 * 0x50 + 0x58);
																												if (lVar9 != 0) {
																													if ((((*(uint *)(lVar9 + 0x18) <= uVar2) || (*(int *)(lVar9 + lVar7 * 4 + 0x20) = (&pUVar16[0].rgba) [lVar7], (uint)pUVar16.Length <= uVar1)) || ((*(uint *)(lVar9 + 0x18) <= uVar1 || ((*(int *)(lVar9 + lVar12 * 4 + 0x20) = (&pUVar16[0].rgba) [lVar12], (uint)pUVar16.Length <= uVar3 || (*(uint *)(lVar9 + 0x18) <= uVar3)))))) || ((*(int *)(lVar9 + lVar13 * 4 + 0x20) = (&pUVar16[0].rgba) [lVar13], (uint)pUVar16.Length <= uVar5 || (*(uint *)(lVar9 + 0x18) <= uVar5)))) goto LAB_026bd6bc;
																													*(int *)(lVar9 + lVar14 * 4 + 0x20) = (&pUVar16[0].rgba)[lVar14];
																													pTVar11 = this.m_cachedMeshInfoVertexData;
																													if (pTVar11 != null) {
																														if ((uint)pTVar11.Length <= uVar4) goto LAB_026bd6bc;
																														if (((this.m_TextMeshPro != null) && (lVar9 = *(long *)&(this. m_TextMeshPro.m_margin).z, lVar9 != 0)) && (lVar9 = *(long *)(lVar9 + 0x60), lVar9 != 0)) {
																											if (*(uint *)(lVar9 + 0x18) <= uVar4) goto LAB_026bd6bc;
																											pUVar17 = pTVar11[lVar8].uvs0;
																											if (pUVar17 != null)
																											{
																												if ((uint)pUVar17.Length <= uVar2) goto LAB_026bd6bc;
																												lVar9 = *(long *)(lVar9 + lVar8 * 0x50 + 0x48);
																												if (lVar9 != 0) {
																													if (((*(uint *)(lVar9 + 0x18) <= uVar2) || (* (lVar9 + lVar7 * 8 + 0x20) = pUVar17[lVar7], (uint)pUVar17.Length <= uVar1)) || ((((*(uint *)(lVar9 + 0x18) <= uVar1 || ((* (lVar9 + lVar12 * 8 + 0x20) = pUVar17[lVar12], (uint)pUVar17.Length <= uVar3 || (*(uint *)(lVar9 + 0x18) <= uVar3)))) || (* (lVar9 + lVar13 * 8 + 0x20) = pUVar17[lVar13], (uint)pUVar17.Length <= uVar5)) || (*(uint *)(lVar9 + 0x18) <= uVar5)))) goto LAB_026bd6bc;
																													* (lVar9 + lVar14 * 8 + 0x20) = pUVar17[lVar14];
																													pTVar11 = this.m_cachedMeshInfoVertexData;
																													if (pTVar11 != null) {
																														if ((uint)pTVar11.Length <= uVar4) goto LAB_026bd6bc;
																														if (((this.m_TextMeshPro != null) && (lVar9 = *(long *)&(this. m_TextMeshPro.m_margin).z, lVar9 != 0)) && (lVar9 = *(long *)(lVar9 + 0x60), lVar9 != 0)) {
																											if (*(uint *)(lVar9 + 0x18) <= uVar4) goto LAB_026bd6bc;
																											pUVar17 = pTVar11[lVar8].uvs2;
																											if (pUVar17 != null)
																											{
																												if ((uint)pUVar17.Length <= uVar2) goto LAB_026bd6bc;
																												lVar9 = *(long *)(lVar9 + lVar8 * 0x50 + 0x50);
																												if (lVar9 != 0) {
																													if (((((*(uint *)(lVar9 + 0x18) <= uVar2) || (* (lVar9 + lVar7 * 8 + 0x20) = pUVar17[lVar7], (uint)pUVar17.Length <= uVar1)) || ((*(uint *)(lVar9 + 0x18) <= uVar1 || ((* (lVar9 + lVar12 * 8 + 0x20) = pUVar17[lVar12], (uint)pUVar17.Length <= uVar3 || (*(uint *)(lVar9 + 0x18) <= uVar3)))))) || (* (lVar9 + lVar13 * 8 + 0x20) = pUVar17[lVar13], (uint)pUVar17.Length <= uVar5)) || (*(uint *)(lVar9 + 0x18) <= uVar5)) goto LAB_026bd6bc;
																										* (lVar9 + lVar14 * 8 + 0x20) = pUVar17[lVar14];
																										pTVar6 = this.m_TextMeshPro;
																										if (pTVar6 != null) {
																											(*(pTVar6.klass.vtable)._108_UpdateVertexData. methodPtr)(pTVar6,0xff, (pTVar6.klass.vtable). _108_UpdateVertexData.method);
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
																										}
																										}
																										goto LAB_026bd6c0;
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
					}
				}
		LAB_026bd6bc:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_026bd6c0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.m_selectedWord = -1;
		this.m_selectedLink = -1;
		this.m_lastIndex = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

