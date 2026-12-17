// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class ArsenalMirror : MonoBehaviour // TypeDefIndex: 255
{
	// Fields
	public ArsenalMirrorPanel panel; // 0x20
	public static bool TestOnPlatform; // 0x0
	public ArsenalPlatform platform; // 0x28
	public ConsoleButton button; // 0x30
	[Tooltip("The state icon: the ring (always) and its core (only while open).")]
	public Renderer iconRing; // 0x38
	[Tooltip("The state icon: the ring (always) and its core (only while open).")]
	public Renderer iconCore; // 0x40
	public AudioSource sfx; // 0x48
	public AudioClip deniedClip; // 0x50
	private MaterialPropertyBlock mpb; // 0x58
	private float pressAt; // 0x60
	private float shownAlpha; // 0x64
	private float nextLifeFind; // 0x68
	private int respawns; // 0x6C
	private bool coreShown; // 0x70
	private LocalPlayerLife life; // 0x78
	private static readonly int AlphaId; // 0x4
	private TextMeshPro sign; // 0x80
	private Material signMat; // 0x88
	private AudioSource signSfx; // 0x90
	private float signTarget; // 0x98
	private float signValue; // 0x9C
	private float signChangedAt; // 0xA0
	private static readonly int FaceId; // 0x8
	private static readonly int OutlineId; // 0xC
	private static readonly int OutlineWidthId; // 0x10
	private static readonly Color SignColor; // 0x14

	// Properties
	public TextMeshPro Sign { get; }
	public float SignAlpha { get; }

	// Methods

	private void Start()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		System_Action_o *pSVar3;
		System_Action_bool__o *__this_01;
		UnityEngine_GameObject_o *__this_02;
		UnityEngine_GameObject_o *__this_03;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshPro_o *pTVar5;
		UnityEngine_Object_o *__this_04;
		UnityEngine_RectTransform_o *__this_05;
		UnityEngine_Renderer_o *__this_06;
		UnityEngine_AudioSource_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar7;
		Wardraft_CargoPlane_ArsenalMirror_StaticFields *pWVar8;
		Wardraft_CargoPlane_ConsoleButton_o *pWVar9;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar10;
		TMPro_TMP_FontAsset_o *pTVar11;
		UnityEngine_AudioSource_o **ppUVar12;
		TMPro_TextMeshPro_o **ppTVar13;
		UnityEngine_Material_o *pUVar14;
		UnityEngine_Material_o **ppUVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;

		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		func_0x026009b8(&this.mpb,__this_00);
		pSVar3 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirror_OnLeftPlatform__);
		pMVar7 = extraout_x1_00;
		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar7 = extraout_x1_01;
		}
		Wardraft_CargoPlane_ArsenalPlatform.add_Left(pSVar3,pMVar7);
		pWVar9 = this.button;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar1) {
			pWVar9 = this.button;
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			pMVar7 = Method_Wardraft_CargoPlane_ArsenalMirror_OnPress__;
			System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirror_OnPress__);
			Wardraft_CargoPlane_ConsoleButton.add_Pressed(pWVar9,pSVar3,pMVar7);
		}
		__this_01 = func_0x02600c80(System_Action<bool>_TypeInfo);
		System_Action<bool>.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirror_OnPanelShown__, 0x0);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.add_ShownChanged(__this_01);
		pWVar10 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (!bVar1) {
			if (this.panel == null) goto LAB_02ca90d4;
			pTVar11 = this.panel.font;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pTVar11,null);
			if (!bVar1) {
				pWVar9 = this.button;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
				if (!bVar1) {
					__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_02,"LockerSign");
					if (((this.panel != null) && (__this_03 = UnityEngine_Component.get_gameObject(this.panel), __this_03 != null)) && (iVar2 = UnityEngine_GameObject.get_layer(__this_03), __this_02 != null)) {
						UnityEngine_GameObject.set_layer(__this_02,iVar2);
						pUVar4 = UnityEngine_GameObject.get_transform(__this_02);
						if ((this.panel != null) && (parent = UnityEngine_Component.get_transform(this.panel), pUVar4 != null)) {
							UnityEngine_Transform.SetParent(pUVar4,parent,false);
							pUVar4 = UnityEngine_GameObject.get_transform(__this_02);
							pWVar10 = this.panel;
							if ((pWVar10 != null) && (pUVar4 != null)) {
								value.x = (pWVar10.buttonLocal).x;
								value.y = (pWVar10.buttonLocal).y + 0.115;
								value.z = -0.012;
								UnityEngine_Transform.set_localPosition(pUVar4,value);
								pUVar4 = UnityEngine_GameObject.get_transform(__this_02);
								if (pUVar4 != null) {
									UnityEngine_Transform.set_localRotation(pUVar4,UnityEngine_Quaternion.identityQuaternion);
									pTVar5 =  UnityEngine_GameObject.AddComponent<object>(__this_02,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
									ppTVar13 = &this.sign;
									*ppTVar13 = pTVar5;
									func_0x026009b8(ppTVar13,pTVar5);
									if ((this.panel != null) && (*ppTVar13 != null)) {
										TMPro_TMP_Text.set_font(*ppTVar13,this.panel.font);
										if ((this.panel != null) && (pTVar11 = this.panel.font, pTVar11 != null)) {
											pUVar14 = pTVar11.material;
											__this_04 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
											UnityEngine_Material.ctor(__this_04,pUVar14);
											if (__this_04 != null) {
												UnityEngine_Object.set_name(__this_04,"LockerSign");
												UnityEngine_Material.set_renderQueue(__this_04,0xbbd);
												ppUVar15 = &this.signMat;
												*ppUVar15 = __this_04;
												func_0x026009b8(ppUVar15,__this_04);
												pUVar14 = *ppUVar15;
												if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if (pUVar14 != null) {
													value_00.b = 0.18;
													value_00.a = 1.0;
													value_00.r = 0.05;
													value_00.g = 0.35;
													UnityEngine_Material.SetColor(pUVar14,Wardraft_CargoPlane_ArsenalMirror_TypeInfo.static_fields .OutlineId,value_00);
													if (*ppUVar15 != null) {
														UnityEngine_Material.SetFloat(*ppUVar15, Wardraft_CargoPlane_ArsenalMirror. OutlineWidthId,0.18);
														pTVar5 = *ppTVar13;
														if (pTVar5 != null) {
															(*(pTVar5.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar5,*ppUVar15, (pTVar5.klass.vtable)._68_set_fontSharedMaterial.method);
															pTVar5 = *ppTVar13;
															if (pTVar5 != null) {
																(*(pTVar5.klass.vtable)._66_set_text.methodPtr) (pTVar5,"[ LOCKER ]", (pTVar5.klass.vtable)._66_set_text.method);
																if (*ppTVar13 != null) {
																	TMPro_TMP_Text.set_alignment(*ppTVar13,0x202);
																	if (*ppTVar13 != null) {
																		TMPro_TMP_Text.set_enableWordWrapping(*ppTVar13,false);
																		if (*ppTVar13 != null) {
																			TMPro_TMP_Text.set_fontSize(*ppTVar13,0.62);
																			if (*ppTVar13 != null) {
																				TMPro_TMP_Text.set_characterSpacing(*ppTVar13,8.0);
																				pTVar5 = *ppTVar13;
																				if (pTVar5 != null) {
																					pWVar8 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo. static_fields;
																					(*(pTVar5.klass.vtable)._23_set_color.methodPtr) ((pWVar8.SignColor).r,(pWVar8.SignColor).g, (pWVar8.SignColor).b,(pWVar8.SignColor).a, pTVar5,(pTVar5.klass.vtable)._23_set_color. method);
																					if ((*ppTVar13 != null) && (__this_05 = TMPro_TMP_Text.get_rectTransform(*ppTVar13), __this_05 != null)) {
																						UnityEngine_RectTransform.set_sizeDelta(__this_05, (UnityEngine_Vector2_o)0x3df5c28f3f19999a);
																						if ((*ppTVar13 != null) && (__this_06 = 

																										UnityEngine_Component.GetComponent<object>(*ppTVar13, 

																										Method_UnityEngine_Component_GetComponent<MeshRenderer>__), __this_06 != null)) {
																							UnityEngine_Renderer.set_shadowCastingMode(__this_06,0);
																							UnityEngine_Renderer.set_receiveShadows(__this_06,false);
																							UnityEngine_Renderer.set_lightProbeUsage(__this_06,0);
																							UnityEngine_Renderer.set_reflectionProbeUsage(__this_06,0);
																							pUVar6 =  UnityEngine_GameObject.AddComponent<object>(__this_02, 

																										Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
																							ppUVar12 = &this.signSfx;
																							*ppUVar12 = pUVar6;
																							func_0x026009b8(ppUVar12,pUVar6);
																							if (*ppUVar12 != null) {
																								UnityEngine_AudioSource.set_playOnAwake(*ppUVar12,false);
																								if (*ppUVar12 != null) {
																									UnityEngine_AudioSource.set_spatialBlend(*ppUVar12,1.0);
																									if (*ppUVar12 != null) {
																										UnityEngine_AudioSource.set_dopplerLevel(*ppUVar12,0.0);
																										if (*ppUVar12 != null)
																										{
																											UnityEngine_AudioSource.set_minDistance(*ppUVar12,0.6);
																											if (*ppUVar12 != null) {
																												UnityEngine_AudioSource.set_maxDistance(*ppUVar12,6.0);
																												if (*ppUVar12 != null) {
																													UnityEngine_AudioSource.set_rolloffMode(*ppUVar12,1);
																													pUVar6 = *ppUVar12;
																													if ((Wardraft_Audio_AudioMix_TypeInfo._2). cctor_finished == 0) {
																														func_0x02600b6c();
																													}
																													Wardraft_Audio_AudioMix.Route(pUVar6,2);
																													if ((bRam0000000005e0b69e & 1) == 0) {
																														func_0x02600a0c(& Wardraft_CargoPlane_ArsenalMirror_TypeInfo);
																										bRam0000000005e0b69e = 1;
																										}
																										this.signValue = 1.0;
																										if (this.sign != null) {
																											bVar1 = UnityEngine_Behaviour.get_enabled( this.sign);
																											if (!bVar1) {
																												if (this.sign == null) goto LAB_02ca9588;
																												UnityEngine_Behaviour.set_enabled( this.sign,true);
																											}
																											pUVar14 = this.signMat;
																											if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo ._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											if (pUVar14 != null) {
																												value_01.b = 1.0;
																												value_01.a = 1.0;
																												value_01.r = 1.0;
																												value_01.g = 1.0;
																												UnityEngine_Material.SetColor(pUVar14, Wardraft_CargoPlane_ArsenalMirror_TypeInfo. static_fields.FaceId,value_01);
																										pUVar14 = this.signMat;
																										if (pUVar14 != null) {
																											iVar2 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo. static_fields.OutlineId;
																										if (pcRam0000000005e1a4e8 == (code *)0x0) {
																											pcRam0000000005e1a4e8 = (code *)func_0x026009d0(&UNK_0117e585 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */,iVar2,0);
																										}
																										(*pcRam0000000005e1a4e8) (pUVar14,iVar2,&stack0xffffffffffffffd0);
																										return;
																										}
																										}
																										}
		LAB_02ca9588:
																										ThrowNullReferenceException();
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
		LAB_02ca90d4:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		System_Action_o *pSVar2;
		System_Action_bool__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar3;
		UnityEngine_Material_o *pUVar4;
		Wardraft_CargoPlane_ConsoleButton_o *pWVar5;
		UnityEngine_Object_o *x;

		pSVar2 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirror_OnLeftPlatform__);
		pMVar3 = extraout_x1_00;
		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_01;
		}
		Wardraft_CargoPlane_ArsenalPlatform.remove_Left(pSVar2,pMVar3);
		pWVar5 = this.button;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			pWVar5 = this.button;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			pMVar3 = Method_Wardraft_CargoPlane_ArsenalMirror_OnPress__;
			System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirror_OnPress__);
			Wardraft_CargoPlane_ConsoleButton.remove_Pressed(pWVar5,pSVar2,pMVar3);
		}
		__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
		System_Action<bool>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirror_OnPanelShown__, 0x0);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.remove_ShownChanged(__this_00);
		x = this.signMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar4 = this.signMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar4);
			return;
		}
		return;
	}

	public TextMeshPro get_Sign()
	{
		return this.sign;
	}

	public float get_SignAlpha()
	{
		return this.signValue;
	}

	private void BuildSign()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshPro_o *pTVar4;
		UnityEngine_Object_o *__this_02;
		UnityEngine_RectTransform_o *__this_03;
		UnityEngine_Renderer_o *__this_04;
		UnityEngine_AudioSource_o *pUVar5;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_ArsenalMirror_StaticFields *pWVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar7;
		TMPro_TMP_FontAsset_o *pTVar8;
		Wardraft_CargoPlane_ConsoleButton_o *x;
		UnityEngine_AudioSource_o **ppUVar9;
		TMPro_TextMeshPro_o **ppTVar10;
		UnityEngine_Material_o *pUVar11;
		UnityEngine_Material_o **ppUVar12;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;

		pWVar7 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (!bVar1) {
			if (this.panel == null) goto LAB_02ca90d4;
			pTVar8 = this.panel.font;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pTVar8,null);
			if (!bVar1) {
				x = this.button;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_00,"LockerSign");
					if (((this.panel != null) && (__this_01 = UnityEngine_Component.get_gameObject(this.panel), __this_01 != null)) && (iVar2 = UnityEngine_GameObject.get_layer(__this_01), __this_00 != null)) {
						UnityEngine_GameObject.set_layer(__this_00,iVar2);
						pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
						if ((this.panel != null) && (parent = UnityEngine_Component.get_transform(this.panel), pUVar3 != null)) {
							UnityEngine_Transform.SetParent(pUVar3,parent,false);
							pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
							pWVar7 = this.panel;
							if ((pWVar7 != null) && (pUVar3 != null)) {
								value.x = (pWVar7.buttonLocal).x;
								value.y = (pWVar7.buttonLocal).y + 0.115;
								value.z = -0.012;
								UnityEngine_Transform.set_localPosition(pUVar3,value);
								pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
								if (pUVar3 != null) {
									UnityEngine_Transform.set_localRotation(pUVar3,UnityEngine_Quaternion.identityQuaternion);
									pTVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
									ppTVar10 = &this.sign;
									*ppTVar10 = pTVar4;
									func_0x026009b8(ppTVar10,pTVar4);
									if ((this.panel != null) && (*ppTVar10 != null)) {
										TMPro_TMP_Text.set_font(*ppTVar10,this.panel.font);
										if ((this.panel != null) && (pTVar8 = this.panel.font, pTVar8 != null)) {
											pUVar11 = pTVar8.material;
											__this_02 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
											UnityEngine_Material.ctor(__this_02,pUVar11);
											if (__this_02 != null) {
												UnityEngine_Object.set_name(__this_02,"LockerSign");
												UnityEngine_Material.set_renderQueue(__this_02,0xbbd);
												ppUVar12 = &this.signMat;
												*ppUVar12 = __this_02;
												func_0x026009b8(ppUVar12,__this_02);
												pUVar11 = *ppUVar12;
												if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if (pUVar11 != null) {
													value_00.b = 0.18;
													value_00.a = 1.0;
													value_00.r = 0.05;
													value_00.g = 0.35;
													UnityEngine_Material.SetColor(pUVar11,Wardraft_CargoPlane_ArsenalMirror_TypeInfo.static_fields .OutlineId,value_00);
													if (*ppUVar12 != null) {
														UnityEngine_Material.SetFloat(*ppUVar12, Wardraft_CargoPlane_ArsenalMirror. OutlineWidthId,0.18);
														pTVar4 = *ppTVar10;
														if (pTVar4 != null) {
															(*(pTVar4.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar4,*ppUVar12, (pTVar4.klass.vtable)._68_set_fontSharedMaterial.method);
															pTVar4 = *ppTVar10;
															if (pTVar4 != null) {
																(*(pTVar4.klass.vtable)._66_set_text.methodPtr) (pTVar4,"[ LOCKER ]", (pTVar4.klass.vtable)._66_set_text.method);
																if (*ppTVar10 != null) {
																	TMPro_TMP_Text.set_alignment(*ppTVar10,0x202);
																	if (*ppTVar10 != null) {
																		TMPro_TMP_Text.set_enableWordWrapping(*ppTVar10,false);
																		if (*ppTVar10 != null) {
																			TMPro_TMP_Text.set_fontSize(*ppTVar10,0.62);
																			if (*ppTVar10 != null) {
																				TMPro_TMP_Text.set_characterSpacing(*ppTVar10,8.0);
																				pTVar4 = *ppTVar10;
																				if (pTVar4 != null) {
																					pWVar6 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo. static_fields;
																					(*(pTVar4.klass.vtable)._23_set_color.methodPtr) ((pWVar6.SignColor).r,(pWVar6.SignColor).g, (pWVar6.SignColor).b,(pWVar6.SignColor).a, pTVar4,(pTVar4.klass.vtable)._23_set_color. method);
																					if ((*ppTVar10 != null) && (__this_03 = TMPro_TMP_Text.get_rectTransform(*ppTVar10), __this_03 != null)) {
																						UnityEngine_RectTransform.set_sizeDelta(__this_03, (UnityEngine_Vector2_o)0x3df5c28f3f19999a);
																						if ((*ppTVar10 != null) && (__this_04 = 

																										UnityEngine_Component.GetComponent<object>(*ppTVar10, 

																										Method_UnityEngine_Component_GetComponent<MeshRenderer>__), __this_04 != null)) {
																							UnityEngine_Renderer.set_shadowCastingMode(__this_04,0);
																							UnityEngine_Renderer.set_receiveShadows(__this_04,false);
																							UnityEngine_Renderer.set_lightProbeUsage(__this_04,0);
																							UnityEngine_Renderer.set_reflectionProbeUsage(__this_04,0);
																							pUVar5 =  UnityEngine_GameObject.AddComponent<object>(__this_00, 

																										Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
																							ppUVar9 = &this.signSfx;
																							*ppUVar9 = pUVar5;
																							func_0x026009b8(ppUVar9,pUVar5);
																							if (*ppUVar9 != null) {
																								UnityEngine_AudioSource.set_playOnAwake(*ppUVar9,false);
																								if (*ppUVar9 != null) {
																									UnityEngine_AudioSource.set_spatialBlend(*ppUVar9,1.0);
																									if (*ppUVar9 != null) {
																										UnityEngine_AudioSource.set_dopplerLevel(*ppUVar9,0.0);
																										if (*ppUVar9 != null)
																										{
																											UnityEngine_AudioSource.set_minDistance(*ppUVar9,0.6);
																											if (*ppUVar9 != null) {
																												UnityEngine_AudioSource.set_maxDistance(*ppUVar9,6.0);
																												if (*ppUVar9 != null) {
																													UnityEngine_AudioSource.set_rolloffMode(*ppUVar9,1);
																													pUVar5 = *ppUVar9;
																													if ((Wardraft_Audio_AudioMix_TypeInfo._2). cctor_finished == 0) {
																														func_0x02600b6c();
																													}
																													Wardraft_Audio_AudioMix.Route(pUVar5,2);
																													if ((bRam0000000005e0b69e & 1) == 0) {
																														func_0x02600a0c(& Wardraft_CargoPlane_ArsenalMirror_TypeInfo);
																										bRam0000000005e0b69e = 1;
																										}
																										this.signValue = 1.0;
																										if (this.sign != null) {
																											bVar1 = UnityEngine_Behaviour.get_enabled( this.sign);
																											if (!bVar1) {
																												if (this.sign == null) goto LAB_02ca9588;
																												UnityEngine_Behaviour.set_enabled( this.sign,true);
																											}
																											pUVar11 = this.signMat;
																											if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo ._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											if (pUVar11 != null) {
																												value_01.b = 1.0;
																												value_01.a = 1.0;
																												value_01.r = 1.0;
																												value_01.g = 1.0;
																												UnityEngine_Material.SetColor(pUVar11, Wardraft_CargoPlane_ArsenalMirror_TypeInfo. static_fields.FaceId,value_01);
																										pUVar11 = this.signMat;
																										if (pUVar11 != null) {
																											iVar2 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo. static_fields.OutlineId;
																										if (pcRam0000000005e1a4e8 == (code *)0x0) {
																											pcRam0000000005e1a4e8 = (code *)func_0x026009d0(&UNK_0117e585 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */,iVar2,0);
																										}
																										(*pcRam0000000005e1a4e8) (pUVar11,iVar2,&stack0xffffffffffffffd0);
																										return;
																										}
																										}
																										}
		LAB_02ca9588:
																										ThrowNullReferenceException();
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
		LAB_02ca90d4:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	public Vector3 SignSpot()
	{
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar1;
		UnityEngine_Vector3_o UVar2;

		pWVar1 = this.panel;
		if (pWVar1 != null) {
			UVar2.x = (pWVar1.buttonLocal).x;
			UVar2.y = (pWVar1.buttonLocal).y + 0.115;
			UVar2.z = -0.012;
			return UVar2;
		}
		ThrowNullReferenceException();
	}

	private void OnPanelShown(bool shown)
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_AudioClip_o *x;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_AudioSource_o *pUVar8;
		UnityEngine_ILogger_o *pUVar9;
		UnityEngine_Object_o *x_00;
		float fVar10;

		if (this != null) {
			fVar10 = 0.0;
			if (!shown) {
				fVar10 = 1.0;
			}
			this.signTarget = fVar10;
			fVar10 = UnityEngine_Time.get_unscaledTime();
			this.signChangedAt = fVar10;
			x_00 = this.signSfx;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar2) {
				return;
			}
			pUVar8 = this.signSfx;
			if (shown) {
				x = Wardraft_CargoPlane_HoloSfx.get_PowerDown((ulong)bVar2);
			}
			else {
				x = Wardraft_CargoPlane_HoloSfx.get_PowerUp((ulong)bVar2);
			}
			if (pUVar8 != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (pcRam0000000005e19730 == (code *)0x0) {
						pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19730)(0x3ee66666,pUVar8,x);
					return;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "PlayOneShot was called with a null AudioClip.";
				uVar4 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar4 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar9 = UnityEngine_Debug.s_Logger;
				lVar5 = *(long *)pUVar9;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
							goto LAB_05439808;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar3 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
				(*(code *)*puVar3)(pUVar9,2,pSVar1,puVar3[1]);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void UpdateSign(float now)
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *pUVar3;
		TMPro_TextMeshPro_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Color_o value;

		x = this.sign;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			fVar7 = now - this.signChangedAt;
			if (0.4 <= fVar7) {
				fVar5 = this.signTarget;
				fVar4 = fVar5;
			}
			else {
				fVar8 = fVar7 / 0.4;
				fVar4 = (float)func_0x05699af0((float)(int)(now * 30.0) * 12.9898);
				fVar5 = this.signTarget;
				fVar4 = fVar4 * 43758.55 - (float)(int)(fVar4 * 43758.55);
				bVar2 = fVar4 < 0.0;
				if (1.0 < fVar4) {
					fVar4 = 1.0;
				}
				if (bVar2) {
					fVar4 = 0.0;
				}
				bVar2 = fVar8 < 0.0;
				if (1.0 < fVar8) {
					fVar8 = 1.0;
				}
				if (bVar2) {
					fVar8 = 0.0;
				}
				fVar6 = 1.0;
				if (fVar4 <= 0.35) {
					fVar6 = 0.25;
				}
				fVar4 = fVar6 * ((1.0 - fVar5) + fVar8 * (fVar5 - (1.0 - fVar5)));
			}
			if ((0.4 <= fVar7) && (0.5 < fVar5)) {
				fVar7 = (float)func_0x05699af0(now * 2.1);
				fVar4 = (float)func_0x05699af0(now * 5.3);
				fVar4 = fVar4 * fVar7 * 0.1 + 0.9;
			}
			if (0.004 < ABS(fVar4 - this.signValue)) {
				this.signValue = fVar4;
				if (this.sign != null) {
					bVar2 = UnityEngine_Behaviour.get_enabled(this.sign);
					if (0.01 < fVar4 != bVar2) {
						if (this.sign == null) goto LAB_02ca9588;
						UnityEngine_Behaviour.set_enabled(this.sign,0.01 < fVar4);
					}
					pUVar3 = this.signMat;
					if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar3 != null) {
						value.a = fVar4;
						value.b = 1.0;
						value.r = 1.0;
						value.g = 1.0;
						UnityEngine_Material.SetColor(pUVar3,Wardraft_CargoPlane_ArsenalMirror.FaceId,value);
						pUVar3 = this.signMat;
						if (pUVar3 != null) {
							iVar1 = Wardraft_CargoPlane_ArsenalMirror.OutlineId;
							if (pcRam0000000005e1a4e8 == (code *)0x0) {
								pcRam0000000005e1a4e8 = (code *)func_0x026009d0(&UNK_0117e585 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */,iVar1,0);
							}
							(*pcRam0000000005e1a4e8)(pUVar3,iVar1,&stack0xffffffffffffffd0);
							return;
						}
					}
				}
		LAB_02ca9588:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void ApplySign(float v)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Material_o *pUVar3;
		UnityEngine_Color_o value;

		this.signValue = v;
		if (this.sign != null) {
			bVar2 = UnityEngine_Behaviour.get_enabled(this.sign);
			if (0.01 < v != bVar2) {
				if (this.sign == null) goto LAB_02ca9588;
				UnityEngine_Behaviour.set_enabled(this.sign,0.01 < v);
			}
			pUVar3 = this.signMat;
			if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar3 != null) {
				value.a = v;
				value.b = 1.0;
				value.r = 1.0;
				value.g = 1.0;
				UnityEngine_Material.SetColor(pUVar3,Wardraft_CargoPlane_ArsenalMirror.FaceId,value);
				pUVar3 = this.signMat;
				if (pUVar3 != null) {
					iVar1 = Wardraft_CargoPlane_ArsenalMirror.OutlineId;
					if (pcRam0000000005e1a4e8 == (code *)0x0) {
						pcRam0000000005e1a4e8 = (code *)func_0x026009d0(&UNK_0117e585 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */,iVar1,0);
					}
					(*pcRam0000000005e1a4e8)(pUVar3,iVar1,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_02ca9588:
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Action_bool__o *pSVar3;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar4;

		pWVar4 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar2) {
			pWVar4 = this.panel;
			if (pWVar4 != null) {
				Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(pWVar4,false,method_00);
				if (pWVar4.built != false) {
					iVar1 = pWVar4._Current_k__BackingField;
					pWVar4._Current_k__BackingField = 0;
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetLive(pWVar4,false,method_00);
					if (iVar1 - 1U < 2) {
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
						if (pSVar3 != null) {
							(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,0,pSVar3.method);
						}
					}
				}
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void OnLeftPlatform()
	{
		bool bVar1;
		UnityEngine_AudioClip_o *c;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Action_bool__o *pSVar2;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar3;
		float fVar4;
		float fVar5;

		pWVar3 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return;
		}
		if (this.panel != null) {
			bVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.get_IsShown(this.panel);
			if (!bVar1) {
				return;
			}
			pWVar3 = this.panel;
			if (pWVar3 != null) {
				if ((pWVar3.built != false) && (pWVar3._Current_k__BackingField - 1U < 2)) {
					fVar4 = 1.0;
					if (pWVar3._Current_k__BackingField == 1) {
						fVar4 = UnityEngine_Time.get_unscaledTime();
						fVar5 = (fVar4 - pWVar3.stateAt) * 4.0;
						fVar4 = 0.0;
						if ((0.0 <= fVar5) && (fVar4 = fVar5, 1.0 < fVar5)) {
							fVar4 = 1.0;
						}
					}
					pWVar3._Current_k__BackingField = 3;
					fVar5 = UnityEngine_Time.get_unscaledTime();
					pWVar3.stateAt = fVar5 + (1.0 - fVar4) * -0.25;
					pWVar3.hovered = -1;
					Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(pWVar3,method_00);
					Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(pWVar3,false,method_01);
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(pWVar3,pWVar3.closeClip,0.8,method_01);
					c = Wardraft_CargoPlane_HoloSfx.get_PowerDown();
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(pWVar3,c,0.3,method_01);
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
					if (pSVar2 != null) {
						(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,0,pSVar2.method);
					}
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool Blocked()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		Wardraft_Combat_CombatNetwork_o *pWVar2;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar3;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pWVar2 == null) || (pWVar2._LocalDead_k__BackingField == false)) {
			method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy(method_00);
			if (!bVar1) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar1) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
					bVar1 = pWVar3.jumping != false;
				}
				else {
					bVar1 = false;
				}
				return bVar1;
			}
		}
		return true;
	}

	private void OnPress()
	{
		bool bVar1;
		UnityEngine_AudioClip_o *pUVar2;
		Wardraft_CargoPlane_ArsenalMirror_c *pWVar3;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *method_04;
		System_Action_bool__o *pSVar4;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar5;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_ArsenalPlatform_o *pWVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o at;

		pWVar3 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo;
		if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
			pWVar3 =  func_0x02600b6c(Wardraft_CargoPlane_ArsenalMirror_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_ArsenalMirror.Blocked(pWVar3);
		if (!bVar1) {
			pWVar5 = this.panel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_04 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
			if (!bVar1) {
				fVar8 = UnityEngine_Time.get_unscaledTime();
				this.pressAt = fVar8;
				if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_ArsenalPlatform. _LocalOnPlatform_k__BackingField == false) {
					x = this.sfx;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						pUVar2 = this.deniedClip;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
						if (bVar1) {
							if (this.sfx == null) goto LAB_02caa170;
							UnityEngine_AudioSource.PlayOneShot(this.sfx,this.deniedClip,0.6);
						}
					}
					if ((this.button != null) && (__this_00 = UnityEngine_Component.get_transform(this.button), __this_00 != null)) {
						at = UnityEngine_Transform.get_position(__this_00);
						pWVar3 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo;
						if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
							pWVar3 = func_0x02600b6c();
						}
						Wardraft_CargoPlane_ArsenalMirror.Haptic(at,0.6,0.12,pWVar3);
						pWVar6 = this.platform;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (!bVar1) {
							return;
						}
						pWVar6 = this.platform;
						if (pWVar6 != null) {
							fVar8 = UnityEngine_Time.get_unscaledTime();
							pWVar6.flashAt = fVar8;
							return;
						}
					}
				}
				else if (this.panel != null) {
					bVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.get_IsShown(this.panel);
					pWVar5 = this.panel;
					if (pWVar5 != null) {
						if (!bVar1) {
							if ((pWVar5.built != false) && (1 < pWVar5._Current_k__BackingField - 1U)) {
								pWVar5._Current_k__BackingField = 1;
								fVar8 = UnityEngine_Time.get_unscaledTime();
								pWVar5.stateAt = fVar8;
								pWVar5.view = 0;
								pWVar5.sub = 0;
								pWVar5.hovered = -1;
								pWVar5.scroll = 0.0;
								pWVar5.velocity = 0.0;
								pWVar5.stickVel = 0.0;
								Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(pWVar5,method_00);
								pWVar5.status = 0x0;
								func_0x026009b8(&pWVar5.status,0);
								pWVar5.selected = 0x0;
								func_0x026009b8(&pWVar5.selected,0);
								pWVar5.popOpen = false;
								pWVar5.popItem = 0x0;
								func_0x026009b8(&pWVar5.popItem,0);
								Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(pWVar5,method_01);
								Wardraft_CargoPlane_ArsenalMirrorPanel.SetLive(pWVar5,true,method_04);
								Wardraft_CargoPlane_ArsenalMirrorPanel.Apply(pWVar5,0.0,0.0,1.0,1.0,method_02);
								if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Arsenal_StorePrices.RequestRefresh();
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Arsenal_Economy.RefreshSoon();
								Wardraft_CargoPlane_ArsenalMirrorPanel.Play(pWVar5,pWVar5.openClip,0.8,method_04);
								pUVar2 = Wardraft_CargoPlane_HoloSfx.get_PowerUp();
								Wardraft_CargoPlane_ArsenalMirrorPanel.Play(pWVar5,pUVar2,0.35,method_04);
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
								if (pSVar4 != null) {
									(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,1,pSVar4.method);
								}
							}
							return;
						}
						if ((pWVar5.built != false) && (pWVar5._Current_k__BackingField - 1U < 2)) {
							fVar8 = 1.0;
							if (pWVar5._Current_k__BackingField == 1) {
								fVar8 = UnityEngine_Time.get_unscaledTime();
								fVar7 = (fVar8 - pWVar5.stateAt) * 4.0;
								fVar8 = 0.0;
								if ((0.0 <= fVar7) && (fVar8 = fVar7, 1.0 < fVar7)) {
									fVar8 = 1.0;
								}
							}
							pWVar5._Current_k__BackingField = 3;
							fVar7 = UnityEngine_Time.get_unscaledTime();
							pWVar5.stateAt = fVar7 + (1.0 - fVar8) * -0.25;
							pWVar5.hovered = -1;
							Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(pWVar5,method_03);
							Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(pWVar5,false,method_04);
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(pWVar5,pWVar5.closeClip,0.8,method_04);
							pUVar2 = Wardraft_CargoPlane_HoloSfx.get_PowerDown();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(pWVar5,pUVar2,0.3,method_04);
							if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
							if (pSVar4 != null) {
								(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,0,pSVar4.method);
							}
						}
						return;
					}
				}
		LAB_02caa170:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static void Haptic(Vector3 at, float amplitude, float duration)
	{
		Il2CppObject *x;
		bool bVar1;
		System_Collections_Generic_List_HandGrabber__o *this;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Interaction_HandGrabber.All;
		if (this != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			fVar2 = 3.4028235e+38;
			__this_01 = 0x0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_80._current, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					__this_00 = UnityEngine_Component.get_transform(x);
					UVar6 = UnityEngine_Transform.get_position(__this_00);
					fVar3 = UVar6.x - at.x;
					fVar4 = UVar6.y - at.y;
					fVar5 = UVar6.z - at.z;
					fVar3 = fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4;
					if (fVar3 < fVar2) {
						fVar2 = fVar3;
						__this_01 = x;
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar1) {
				if (__this_01 == null) goto LAB_02caa370;
				Wardraft_Interaction_HandGrabber.Haptic(__this_01,amplitude,duration);
			}
			return;
		}
		LAB_02caa370:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		Wardraft_CargoPlane_ArsenalMirror_c *method_00;
		UnityEngine_Renderer_o *pUVar3;
		MethodInfo *method_01;
		Wardraft_Combat_LocalPlayerLife_o **ppWVar4;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar5;
		UnityEngine_MaterialPropertyBlock_o *pUVar6;
		Wardraft_Combat_LocalPlayerLife_o *pWVar7;
		UnityEngine_Object_o *pUVar8;
		Wardraft_CargoPlane_ConsoleButton_o *x;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;

		fVar9 = UnityEngine_Time.get_unscaledTime();
		Wardraft_CargoPlane_ArsenalMirror.UpdateSign(this,fVar9,method_01);
		ppWVar4 = &this.life;
		pWVar7 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar7,null);
		if ((bVar1) && (this.nextLifeFind <= fVar9)) {
			this.nextLifeFind = fVar9 + 2.0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LocalPlayerLife>__);
			*ppWVar4 = pWVar7;
			func_0x026009b8(ppWVar4,pWVar7);
		}
		pWVar7 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar1) {
			pWVar7 = this.life;
			if (this.respawns < 0) {
				if (pWVar7 == null) goto LAB_02caa8a0;
				bVar1 = false;
			}
			else {
				if (pWVar7 == null) goto LAB_02caa8a0;
				bVar1 = pWVar7._Respawns_k__BackingField != this.respawns;
			}
			this.respawns = pWVar7._Respawns_k__BackingField;
		}
		else {
			bVar1 = false;
		}
		pWVar5 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar2) {
			if (this.panel == null) goto LAB_02caa8a0;
			bVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.get_IsShown(this.panel);
			if (bVar2) {
				method_00 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo;
				if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_ArsenalMirror.Blocked(method_00);
				if (bVar1 || bVar2) {
		LAB_02caa5bc:
					if (this.panel == null) goto LAB_02caa8a0;
					Wardraft_CargoPlane_ArsenalMirrorPanel.Close(this.panel);
				}
				else {
					if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_CargoPlane_ArsenalPlatform. _LocalOnPlatform_k__BackingField == false) {
						if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_ArsenalMirror.TestOnPlatform == false) goto LAB_02caa5bc;
					}
				}
			}
		}
		pWVar5 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			if (this.panel == null) goto LAB_02caa8a0;
			bVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.get_IsShown(this.panel);
		}
		else {
			bVar1 = false;
		}
		pUVar8 = this.iconCore;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if ((bVar2) && (bVar1 != this.coreShown)) {
			this.coreShown = bVar1;
			if (this.iconCore == null) goto LAB_02caa8a0;
			UnityEngine_Renderer.set_enabled(this.iconCore,bVar1);
		}
		pUVar8 = this.iconRing;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (!bVar2) {
			fVar11 = this.pressAt;
			x = this.button;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			fVar10 = 0.0;
			if (bVar2) {
				if (this.button == null) goto LAB_02caa8a0;
				fVar10 = this.button._Depth01_k__BackingField * 0.3;
			}
			fVar12 = (fVar9 - fVar11) * -4.0 + 1.0;
			fVar11 = fVar12;
			if (1.0 < fVar12) {
				fVar11 = 1.0;
			}
			fVar13 = 1.25;
			if (bVar1 == false) {
				fVar13 = 0.55;
			}
			fVar9 = (float)func_0x05699af0(fVar9 * 2.4);
			fVar11 = fVar11 * 0.8;
			if (fVar12 < 0.0) {
				fVar11 = 0.0;
			}
			fVar11 = fVar11 + fVar9 * 0.06 + fVar13 + fVar10;
			if (0.01 < ABS(fVar11 - this.shownAlpha)) {
				this.shownAlpha = fVar11;
				if (this.mpb != null) {
					UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
					pUVar6 = this.mpb;
					if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar6 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar6,Wardraft_CargoPlane_ArsenalMirror.AlphaId, fVar11);
						if (this.iconRing != null) {
							UnityEngine_Renderer.SetPropertyBlock(this.iconRing,this.mpb);
							pUVar8 = this.iconCore;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (!bVar1) {
								return;
							}
							pUVar3 = this.iconCore;
							if (pUVar3 != null) {
								pUVar6 = this.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar3,pUVar6);
								return;
							}
						}
					}
				}
		LAB_02caa8a0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		undefined8 uVar1;

		uVar1 = NEON_fmov(0x3f800000,4);
		this.respawns = -1;
		this.coreShown = true;
		this.signTarget = (float)(int)uVar1;
		this.signValue = (float)(int)((ulong)uVar1 >> 0x20);
		this.pressAt = -10.0;
		this.shownAlpha = -1.0;
		this.signChangedAt = -10.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_CargoPlane_ArsenalMirror_StaticFields *pWVar2;

		iVar1 = UnityEngine_Shader.PropertyToID("_Alpha");
		Wardraft_CargoPlane_ArsenalMirror.AlphaId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_FaceColor");
		Wardraft_CargoPlane_ArsenalMirror.FaceId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_OutlineColor");
		Wardraft_CargoPlane_ArsenalMirror.OutlineId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_OutlineWidth");
		pWVar2 = Wardraft_CargoPlane_ArsenalMirror_TypeInfo.static_fields;
		pWVar2.OutlineWidthId = iVar1;
		(pWVar2.SignColor).b = 0.78;
		(pWVar2.SignColor).a = 1.0;
		(pWVar2.SignColor).r = 0.62;
		(pWVar2.SignColor).g = 1.0;
		return;
	}
}

