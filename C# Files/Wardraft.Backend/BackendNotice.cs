// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public sealed class BackendNotice : MonoBehaviour // TypeDefIndex: 1802
{
	// Fields
	private static BackendNotice current; // 0x0
	private TextMeshPro text; // 0x20
	private Transform shell; // 0x28

	// Properties
	public static bool Showing { get; }
	public static string Message { get; }

	// Methods

	public static bool get_Showing()
	{
		byte bVar1;
		Wardraft_Backend_BackendNotice_o *pWVar2;

		pWVar2 = Wardraft_Backend_BackendNotice.current;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(pWVar2,0);
		return (bool)(~bVar1 & 1);
	}

	public static string get_Message()
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_Backend_BackendNotice_o *pWVar3;
		TMPro_TextMeshPro_o *pTVar4;

		pWVar3 = Wardraft_Backend_BackendNotice.current;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return "";
		}
		pWVar3 = Wardraft_Backend_BackendNotice.current;
		if (pWVar3 != null) {
			pTVar4 = pWVar3.text;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar4,null);
			if (!bVar1) {
				return "";
			}
			pWVar3 = Wardraft_Backend_BackendNotice.current;
			if ((pWVar3 != null) && (pTVar4 = pWVar3.text, pTVar4 != null)) {
				pSVar2 =  (*(pTVar4.klass.vtable)._65_get_text.methodPtr) (pTVar4,(pTVar4.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public static void Show(string message)
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		TMPro_TextMeshPro_o *pTVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Backend_BackendNotice_o *pWVar9;
		UnityEngine_ILogger_o *pUVar10;

		pWVar9 = Wardraft_Backend_BackendNotice.current;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar1) {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[BackendNotice]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target == null) goto LAB_02c4f61c;
			pWVar9 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<BackendNotice>__);
			Wardraft_Backend_BackendNotice.current = pWVar9;
			func_0x026009b8(Wardraft_Backend_BackendNotice_TypeInfo.static_fields,pWVar9);
			pWVar9 = Wardraft_Backend_BackendNotice.current;
			if (pWVar9 == null) goto LAB_02c4f61c;
			Wardraft_Backend_BackendNotice.Build(pWVar9,method_00);
		}
		pWVar9 = Wardraft_Backend_BackendNotice.current;
		if ((pWVar9 != null) && (pTVar2 = pWVar9.text, pTVar2 != null)) {
			(*(pTVar2.klass.vtable)._66_set_text.methodPtr) (pTVar2,message,(pTVar2.klass.vtable)._66_set_text.method);
			pSVar3 = System_String.Concat("[Backend] Notice: ",message);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			uVar5 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar5 = extraout_x1_01;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar10 = UnityEngine_Debug.s_Logger;
			lVar6 = *(long *)pUVar10;
			uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
			if (uVar7 != 0) {
				piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
						goto LAB_05438b74;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
			(*(code *)*puVar4)(pUVar10,3,pSVar3,puVar4[1]);
			return;
		}
		LAB_02c4f61c:
		ThrowNullReferenceException();
	}

	public static void Hide()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *obj;
		Wardraft_Backend_BackendNotice_StaticFields *pWVar4;
		Wardraft_Backend_BackendNotice_o *pWVar5;

		pWVar5 = Wardraft_Backend_BackendNotice.current;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			pWVar5 = Wardraft_Backend_BackendNotice.current;
			obj =  UnityEngine_Component.get_gameObject(pWVar5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
		}
		Wardraft_Backend_BackendNotice.current = 0x0;
		pWVar4 = Wardraft_Backend_BackendNotice_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Build()
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Mesh_o *pUVar9;
		System_Int32_array *value;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *pUVar10;
		UnityEngine_Renderer_o *pUVar11;
		UnityEngine_GameObject_o *__this_01;
		TMPro_TextMeshPro_o *pTVar12;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Material_o *__this_03;
		UnityEngine_Vector3_StaticFields *pUVar13;
		uint uVar14;
		TMPro_TextMeshPro_o **ppTVar15;
		UnityEngine_Vector3_o value_00;

		pUVar5 = UnityEngine_GameObject.CreatePrimitive(0);
		if (pUVar5 != null) {
			pUVar6 =  UnityEngine_GameObject.GetComponent<object>(pUVar5, Method_UnityEngine_GameObject_GetComponent<Collider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar6);
			UnityEngine_Object.set_name(pUVar5,"Black");
			pUVar7 = UnityEngine_GameObject.get_transform(pUVar5);
			pUVar8 = UnityEngine_Component.get_transform(this);
			if (pUVar7 != null) {
				UnityEngine_Transform.SetParent(pUVar7,pUVar8,false);
				pUVar7 = UnityEngine_GameObject.get_transform(pUVar5);
				if (pUVar7 != null) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					value_00.z = (pUVar13.oneVector).z * 1.6;
					value_00.y = (pUVar13.oneVector).y * 1.6;
					value_00.x = (pUVar13.oneVector).x * 1.6;
					UnityEngine_Transform.set_localScale(pUVar7,value_00);
					__this_00 =  UnityEngine_GameObject.GetComponent<object>(pUVar5,  Method_UnityEngine_GameObject_GetComponent<MeshFilter>__);
					if (__this_00 != null) {
						pUVar9 = UnityEngine_MeshFilter.get_sharedMesh(__this_00);
						pUVar9 =  UnityEngine_Object.Instantiate<object>(pUVar9, Method_UnityEngine_Object_Instantiate<Mesh>__);
						if ((pUVar9 != null) && (value = UnityEngine_Mesh.get_triangles(pUVar9), value != null)) {
							uVar2 = (uint)value.Length;
							if (0 < (int)uVar2) {
								uVar14 = 1;
								do {
									iVar3 = value[(int)(uVar14 - 1)];
									iVar1 = uVar14 + 2;
									value[(int)(uVar14 - 1)] = value[(int)uVar14];
									value[(int)uVar14] = iVar3;
									uVar14 = uVar14 + 3;
								} while (iVar1 < (int)uVar2);
							}
							UnityEngine_Mesh.set_triangles(pUVar9,value);
							UnityEngine_MeshFilter.set_sharedMesh(__this_00,pUVar9);
							shader = UnityEngine_Shader.Find("Hidden/Internal-Colored");
							pUVar10 = func_0x02600c80(UnityEngine_Material_TypeInfo);
							UnityEngine_Material.ctor(pUVar10,shader);
							if (pUVar10 != null) {
								UnityEngine_Material.set_color(pUVar10,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
								UnityEngine_Material.set_renderQueue(pUVar10,0x13e2);
								UnityEngine_Material.SetInt(pUVar10,"_ZTest",8);
								UnityEngine_Material.SetInt(pUVar10,"_ZWrite",0);
								UnityEngine_Material.SetInt(pUVar10,"_Cull",0);
								pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar5,  Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
								if (pUVar11 != null) {
									UnityEngine_Renderer.set_sharedMaterial(pUVar11,pUVar10);
									pUVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar5,  Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
									if (pUVar11 != null) {
										UnityEngine_Renderer.set_sortingOrder(pUVar11,0x7fff);
										pUVar7 = UnityEngine_GameObject.get_transform(pUVar5);
										this.shell = pUVar7;
										func_0x026009b8();
										__this_01 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(__this_01,"Text");
										if (__this_01 != null) {
											pUVar7 = UnityEngine_GameObject.get_transform(__this_01);
											pUVar8 = UnityEngine_Component.get_transform(this);
											if (pUVar7 != null) {
												UnityEngine_Transform.SetParent(pUVar7,pUVar8,false);
												pUVar7 = UnityEngine_GameObject.get_transform(__this_01);
												if (pUVar7 != null) {
													UnityEngine_Transform.set_localPosition(pUVar7,(UnityEngine_Vector3_o)(ZEXT412(0x3f19999a) << 0x40));
													pTVar12 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
													ppTVar15 = &this.text;
													*ppTVar15 = pTVar12;
													func_0x026009b8(ppTVar15,pTVar12);
													if (*ppTVar15 != null) {
														TMPro_TMP_Text.set_alignment(*ppTVar15,0x202);
														if (*ppTVar15 != null) {
															TMPro_TMP_Text.set_fontSize(*ppTVar15,1.1);
															pTVar12 = *ppTVar15;
															if (pTVar12 != null) {
																(*(pTVar12.klass.vtable)._23_set_color.methodPtr) (0x3f800000,0x3f800000,0x3f800000,0x3f800000,pTVar12, (pTVar12.klass.vtable)._23_set_color.method);
																if ((*ppTVar15 != null) && (__this_02 = TMPro_TMP_Text.get_rectTransform(*ppTVar15), __this_02 != null)) {
																	UnityEngine_RectTransform.set_sizeDelta(__this_02,(UnityEngine_Vector2_o)0x3ecccccd3f666666);
																	if (*ppTVar15 != null) {
																		TMPro_TMP_Text.set_enableWordWrapping(*ppTVar15,true);
																		if (*ppTVar15 != null) {
																			pUVar5 =  UnityEngine_Component.GetComponent<object>(*ppTVar15, 

																										Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c(UnityEngine_Object_TypeInfo);
																			}
																			bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
																			if (!bVar4) {
																				return;
																			}
																			if (pUVar5 != null) {
																				pUVar6 =  UnityEngine_Renderer.get_sharedMaterial(pUVar5);
																				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c(UnityEngine_Object_TypeInfo);
																				}
																				bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
																				if (!bVar4) {
																					return;
																				}
																				pUVar10 = UnityEngine_Renderer.get_sharedMaterial(pUVar5);
																				__this_03 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
																				UnityEngine_Material.ctor(__this_03,pUVar10);
																				if (__this_03 != null) {
																					UnityEngine_Material.set_renderQueue(__this_03,0x13e7);
																					bVar4 = UnityEngine_Material.HasProperty(__this_03,"unity_GUIZTestMode");
																					if (bVar4) {
																						UnityEngine_Material.SetFloat(__this_03,"unity_GUIZTestMode",8.0);
																					}
																					bVar4 = UnityEngine_Material.HasProperty(__this_03,"_ZTestMode");
																					if (bVar4) {
																						UnityEngine_Material.SetFloat(__this_03,"_ZTestMode",8.0);
																					}
																					UnityEngine_Renderer.set_sharedMaterial(pUVar5,__this_03);
																					if (pcRam0000000005e1a260 == (code *)0x0) {
																						pcRam0000000005e1a260 = (code *)func_0x026009d0(&UNK_011731b6 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
																					}
																					(*pcRam0000000005e1a260)(pUVar5,0x7fff);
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
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		pUVar2 = UnityEngine_Component.get_transform(this);
		if ((x != null) && (pUVar3 = UnityEngine_Component.get_transform(x), pUVar3 != null)) {
			UnityEngine_Transform.get_position(pUVar3);
			pUVar3 = UnityEngine_Component.get_transform(x);
			if (pUVar3 != null) {
				UnityEngine_Transform.get_rotation(pUVar3);
				if (pUVar2 != null) {
					if (pcRam0000000005e1b380 == (code *)0x0) {
						pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar6;
		Il2CppObject *obj;
		int iVar7;
		undefined1 auVar8 [16];
		System_Delegate_o *pSStack_68;
		ulong uStack_60;
		System_Delegate_o *apSStack_58 [2];
		bool abStack_44 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Backend_BackendNotice_Follow__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_01;
		}
		uStack_60 = 0;
		apSStack_58[0] = 0x0;
		pSStack_68 = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_44[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_44);
		iVar7 = 0;
		do {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar6 + 0x18) <= iVar7) {
		LAB_05434f38:
				apSStack_58[0] = 0x0;
				uStack_60 = (ulong)uVar1;
				pSVar4 = System_Delegate.Combine(0x0,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						apSStack_58[0] = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				apSStack_58[0] = pSVar4;
				func_0x026009b8(apSStack_58,pSVar4);
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e7ce8(pSVar6,iVar7,uStack_60,apSStack_58[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
				goto LAB_05435074;
			}
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if ((int)uVar1 < iVar2) goto LAB_05434f38;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			uVar3 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (uVar1 == uVar3) {
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				auVar8 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
				pSStack_68 = auVar8._8_8_;
				pSVar4 = System_Delegate.Combine(pSStack_68,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						pSStack_68 = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				pSStack_68 = pSVar4;
				func_0x026009b8(&pSStack_68,pSVar4);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e6c2c(pSVar6,iVar7,auVar8._0_8_,pSStack_68, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		LAB_05435074:
				if (abStack_44[0] != false) {
					System_Threading_Monitor.Exit(obj);
				}
				return;
			}
			iVar7 = iVar7 + 1;
		} while( true );
	}

	private void OnDisable()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar3;
		MethodInfo *extraout_x1;
		undefined8 uVar4;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar5;
		Il2CppObject *obj;
		int iVar6;
		undefined1 auVar7 [16];
		System_Delegate_o *apSStack_48 [2];
		bool abStack_34 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Backend_BackendNotice_Follow__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar4 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_01;
		}
		apSStack_48[0] = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_34[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_34);
		iVar6 = 0;
		while( true ) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar5 + 0x18) <= iVar6) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 < iVar2) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 == iVar2) break;
			iVar6 = iVar6 + 1;
		}
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		auVar7 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
		apSStack_48[0] = auVar7._8_8_;
		pSVar3 = System_Delegate.Remove(apSStack_48[0],__this_00);
		if (pSVar3 != null) {
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				ThrowInvalidCastException(pSVar3);
			}
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				apSStack_48[0] = pSVar3;
				ThrowInvalidCastException(pSVar3);
			}
		}
		apSStack_48[0] = pSVar3;
		func_0x026009b8(apSStack_48,pSVar3);
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		FUN_036e6c2c(pSVar5,iVar6,auVar7._0_8_,apSStack_48[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		if (apSStack_48[0] == null) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			FUN_036e8740(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_RemoveAt__);
		}
		LAB_05435414:
		if (abStack_34[0] != false) {
			System_Threading_Monitor.Exit(obj);
		}
		return;
	}

	private void Follow()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		pUVar2 = UnityEngine_Component.get_transform(this);
		if ((x != null) && (pUVar3 = UnityEngine_Component.get_transform(x), pUVar3 != null)) {
			UnityEngine_Transform.get_position(pUVar3);
			pUVar3 = UnityEngine_Component.get_transform(x);
			if (pUVar3 != null) {
				UnityEngine_Transform.get_rotation(pUVar3);
				if (pUVar2 != null) {
					if (pcRam0000000005e1b380 == (code *)0x0) {
						pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

