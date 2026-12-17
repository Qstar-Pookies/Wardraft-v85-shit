// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class PlaneMirror : MonoBehaviour // TypeDefIndex: 304
{
	// Fields
	[Tooltip("The glass renderer (WARDRAFT/PlaneMirror material; a quad in this transform's XY plane, UV 0..1). This transform's forward = the glass normal, pointing INTO the cabin.")]
	public Renderer glass; // 0x20
	[Tooltip("Glass size (m), width x height.")]
	public Vector2 glassSize; // 0x28
	[Tooltip("Per-eye texture size (px). The aspect should match the glass.")]
	public int textureWidth; // 0x30
	[Tooltip("Per-eye texture size (px). The aspect should match the glass.")]
	public int textureHeight; // 0x34
	[Range(1, 8)]
	public int msaa; // 0x38
	[Tooltip("Don't render when the viewer is farther than this (m).")]
	public float renderDistance; // 0x3C
	[Tooltip("Extra degrees round the view cone in which the glass is already rendered.")]
	public float viewMargin; // 0x40
	[Tooltip("Half the diagonal field of view of the headset (deg).")]
	public float halfViewDiagonal; // 0x44
	[Tooltip("The mirror camera's far clip (m): the cabin only.")]
	public float farClip; // 0x48
	[Tooltip("What the mirror shows past the far clip / through the portholes (the haze colour).")]
	public Color clearColor; // 0x4C
	[Tooltip("Renderers switched off while the mirror renders (the outside view).")]
	public Renderer[] hideWhileRendering; // 0x60
	private static readonly string[] OutsideRoots; // 0x0
	public const float MaxFarClip = 18;
	private Camera cam; // 0x68
	private RenderTexture rtL; // 0x70
	private RenderTexture rtR; // 0x78
	private Material mat; // 0x80
	private float scale; // 0x88
	private float ipd; // 0x8C
	private bool everRendered; // 0x90
	private static readonly int LId; // 0x8
	private static readonly int RId; // 0xC
	private static readonly int ScaleId; // 0x10
	private static readonly int FlipId; // 0x14
	public static int TestMask; // 0x18
	public static float Supersample; // 0x1C
	public static int TestEyes; // 0x20
	public static int TestMode; // 0x24
	[CompilerGenerated]
	private int <RenderedFrames>k__BackingField; // 0x94
	private static bool inRender; // 0x28
	private int renderedFrame; // 0x98

	// Properties
	public int HiddenWhileRendering { get; }
	public int RenderedFrames { get; set; }

	// Methods

	public int get_HiddenWhileRendering()
	{
		if (this.hideWhileRendering != null) {
			return (int)this.hideWhileRendering.Length;
		}
		return 0;
	}

	[CompilerGenerated]
	public int get_RenderedFrames()
	{
		return this._RenderedFrames_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RenderedFrames(int value)
	{
		this._RenderedFrames_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_RenderTexture_o *pUVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *parent;
		UnityEngine_Camera_o *pUVar7;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_GameObject_array *pUVar9;
		System_Object_array *pSVar10;
		UnityEngine_Material_o *pUVar11;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		ulong uVar12;
		ulong uVar13;
		ulong uVar14;
		System_Object_array *pSVar15;
		ulong uVar16;
		UnityEngine_RenderTexture_o **ppUVar17;
		UnityEngine_Camera_o **ppUVar18;
		System_String_array *pSVar19;
		UnityEngine_Material_o **ppUVar20;
		UnityEngine_Renderer_array *pUVar21;
		System_String_o *n;
		Il2CppObject *item;
		float value;
		UnityEngine_SceneManagement_Scene_o aUStack_68 [2];

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar3 = UnityEngine_Application.get_isPlaying();
		if (!bVar3) {
			return;
		}
		this.msaa = 1;
		pUVar4 = Wardraft_CargoPlane_PlaneMirror.MakeRt(this,"MirrorL",in_x2);
		this.rtL = pUVar4;
		func_0x026009b8();
		pUVar4 = Wardraft_CargoPlane_PlaneMirror.MakeRt(this,"MirrorR",in_x2);
		ppUVar17 = &this.rtR;
		*ppUVar17 = pUVar4;
		func_0x026009b8(ppUVar17,pUVar4);
		pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar5,"[MirrorCamera]");
		if (pUVar5 != null) {
			UnityEngine_Object.set_hideFlags(pUVar5,0x34);
			pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar6 != null) {
				UnityEngine_Transform.SetParent(pUVar6,parent,false);
				pUVar7 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<Camera>__);
				ppUVar18 = &this.cam;
				*ppUVar18 = pUVar7;
				func_0x026009b8(ppUVar18,pUVar7);
				if (*ppUVar18 != null) {
					UnityEngine_Behaviour.set_enabled(*ppUVar18,false);
					if (*ppUVar18 != null) {
						UnityEngine_Camera.set_stereoTargetEye(*ppUVar18,0);
						if (*ppUVar18 != null) {
							UnityEngine_Camera.set_clearFlags(*ppUVar18,2);
							if (*ppUVar18 != null) {
								UnityEngine_Camera.set_backgroundColor(*ppUVar18,this.clearColor);
								if (this.cam != null) {
									UnityEngine_Camera.set_allowHDR(this.cam,false);
									if (*ppUVar18 != null) {
										UnityEngine_Camera.set_allowMSAA(*ppUVar18,1 < this.msaa);
										if (this.cam != null) {
											UnityEngine_Camera.set_useOcclusionCulling(this.cam,false);
											if (*ppUVar18 != null) {
												UnityEngine_Camera.set_renderingPath(*ppUVar18,1);
												value = (float)NEON_fminnm(this.farClip,0x41900000);
												this.farClip = value;
												if (this.cam != null) {
													UnityEngine_Camera.set_farClipPlane(this.cam,value);
													if (*ppUVar18 != null) {
														UnityEngine_Camera.set_layerCullSpherical(*ppUVar18,false);
														pUVar21 = this.hideWhileRendering;
														__this_00 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
														System_Collections_Generic_List<object>.ctor(__this_00, pUVar21,  Method_System_Collections_Generic_List<Renderer>__ctor__);
														pUVar8 = UnityEngine_Component.get_gameObject(this);
														if (pUVar8 != null) {
															aUStack_68[0] = UnityEngine_GameObject.get_scene(pUVar8);
															pUVar9 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(aUStack_68);
															if (pUVar9 != null) {
																if (0 < (int)pUVar9.Length) {
																	uVar16 = 0;
																	uVar12 = pUVar9.Length & 0xffffffff;
																	do {
																		if (uVar12 <= uVar16) {
		LAB_02ccc258:
																			ThrowIndexOutOfRangeException();
																		}
																		pUVar8 = pUVar9[uVar16];
																		if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		pSVar19 = Wardraft_CargoPlane_PlaneMirror_TypeInfo.static_fields .OutsideRoots;
																		if (pSVar19 == null) goto LAB_02ccc254;
																		if (0 < (int)pSVar19.Length) {
																			uVar12 = 0;
																			uVar13 = pSVar19.Length & 0xffffffff;
																			do {
																				if (uVar13 <= uVar12) goto LAB_02ccc258;
																				if (pUVar8 == null) goto LAB_02ccc254;
																				n = pSVar19[uVar12];
																				pUVar6 = UnityEngine_GameObject.get_transform(pUVar8);
																				if (pUVar6 == null) goto LAB_02ccc254;
																				pUVar6 = UnityEngine_Transform.Find(pUVar6,n);
																				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c(UnityEngine_Object_TypeInfo);
																				}
																				bVar3 = UnityEngine_Object.op_Equality(pUVar6, 0x0);
																				if (!bVar3) {
																					if ((pUVar6 == null) || (pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar6,true, 

																										Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar10 == null)) goto LAB_02ccc254;
																					if (0 < (int)pSVar10.Length) {
																						uVar13 = 0;
																						uVar14 = pSVar10.Length & 0xffffffff;
																						do {
																							if (uVar14 <= uVar13) goto LAB_02ccc258;
																							if (__this_00 == null) goto LAB_02ccc254;
																							item = pSVar10[uVar13];
																							bVar3 = System_Collections_Generic_List<object>.Contains(__this_00,item, 

																										Method_System_Collections_Generic_List<Renderer>_Contains__);
																							pMVar2 = Method_System_Collections_Generic_List<Renderer>_Add__;
																							if (!bVar3) {
																								pSVar15 = __this_00._items;
																								__this_00._version = __this_00._version + 1;
																								if (pSVar15 == null) goto LAB_02ccc254;
																								uVar1 = __this_00._size;
																								if (uVar1 < (uint)pSVar15.Length) {
																									__this_00._size = uVar1 + 1;
																									pSVar15[(int)uVar1] = item;
																									func_0x026009b8(pSVar15.m_Items + (int)uVar1,item);
																								}
																								else {
																									System_Collections_Generic_List<object>.AddWithResize(__this_00,item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																								}
																							}
																							uVar1 = (uint)pSVar10.Length;
																							uVar14 = (ulong)uVar1;
																							uVar13 = uVar13 + 1;
																						} while ((long)uVar13 < (long)(int)uVar1);
																					}
																				}
																				uVar1 = (uint)pSVar19.Length;
																				uVar13 = (ulong)uVar1;
																				uVar12 = uVar12 + 1;
																			} while ((long)uVar12 < (long)(int)uVar1);
																		}
																		uVar1 = (uint)pUVar9.Length;
																		uVar12 = (ulong)uVar1;
																		uVar16 = uVar16 + 1;
																	} while ((long)uVar16 < (long)(int)uVar1);
																}
																if (__this_00 != null) {
																	pUVar21 =  System_Collections_Generic_List<object>.ToArray(__this_00, 

																										Method_System_Collections_Generic_List<Renderer>_ToArray__);
																	this.hideWhileRendering = pUVar21;
																	func_0x026009b8();
																	if (*ppUVar18 != null) {
																		UnityEngine_Camera.set_targetTexture(*ppUVar18,this.rtL);
																		pUVar5 = this.glass;
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
																		if (!bVar3) {
																			return;
																		}
																		if (this.glass != null) {
																			pUVar11 = UnityEngine_Renderer.get_material(this.glass);
																			ppUVar20 = &this.mat;
																			*ppUVar20 = pUVar11;
																			func_0x026009b8(ppUVar20,pUVar11);
																			pUVar11 = *ppUVar20;
																			if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			if (pUVar11 != null) {
																				UnityEngine_Material.SetTexture(pUVar11,Wardraft_CargoPlane_PlaneMirror_TypeInfo. static_fields.LId, this.rtL);
																				if (*ppUVar20 != null) {
																					UnityEngine_Material.SetTexture(*ppUVar20, Wardraft_CargoPlane_PlaneMirror_TypeInfo. static_fields.RId, *ppUVar17);
																					if (*ppUVar20 != null) {
																						UnityEngine_Material.SetVector(*ppUVar20, Wardraft_CargoPlane_PlaneMirror_TypeInfo. static_fields.ScaleId, (UnityEngine_Vector4_o) ZEXT816(0x3f8000003f800000));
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
		}
		LAB_02ccc254:
		ThrowNullReferenceException();
	}

	private RenderTexture MakeRt(string name)
	{
		int iVar1;
		UnityEngine_Texture_o *__this_00;
		UnityEngine_RenderTextureDescriptor_o UStack_f0;
		UnityEngine_RenderTextureDescriptor_o UStack_b0;
		UnityEngine_RenderTextureDescriptor_o UStack_70;

		UStack_70._memoryless_k__BackingField = 0;
		UStack_70._stencilFormat_k__BackingField = 0;
		UStack_70._depthStencilFormat_k__BackingField = 0;
		UStack_70._mipCount_k__BackingField = 0;
		UStack_70._graphicsFormat = 0;
		UStack_70._vrUsage_k__BackingField = 0;
		UStack_70._flags = 0;
		UStack_70._dimension_k__BackingField = 0;
		UStack_70._shadowSamplingMode_k__BackingField = 0;
		UStack_70._msaaSamples_k__BackingField = 0;
		UStack_70._volumeDepth_k__BackingField = 0;
		UStack_70._width_k__BackingField = 0;
		UStack_70._height_k__BackingField = 0;
		UnityEngine_RenderTextureDescriptor.ctor(&UStack_70,this.textureWidth,this.textureHeight,0,0x18);
		iVar1 = UnityEngine_QualitySettings.get_activeColorSpace();
		UnityEngine_RenderTextureDescriptor.set_sRGB(&UStack_70,iVar1 == 1);
		iVar1 = this.msaa;
		if (iVar1 < 2) {
			iVar1 = 1;
		}
		UStack_70._msaaSamples_k__BackingField = iVar1;
		UnityEngine_RenderTextureDescriptor.set_useMipMap(&UStack_70,false);
		UnityEngine_RenderTextureDescriptor.set_autoGenerateMips(&UStack_70,false);
		UStack_b0._msaaSamples_k__BackingField = UStack_70._msaaSamples_k__BackingField;
		UStack_b0._volumeDepth_k__BackingField = UStack_70._volumeDepth_k__BackingField;
		UStack_b0._width_k__BackingField = UStack_70._width_k__BackingField;
		UStack_b0._height_k__BackingField = UStack_70._height_k__BackingField;
		UStack_b0._stencilFormat_k__BackingField = UStack_70._stencilFormat_k__BackingField;
		UStack_b0._depthStencilFormat_k__BackingField = UStack_70._depthStencilFormat_k__BackingField;
		UStack_b0._mipCount_k__BackingField = UStack_70._mipCount_k__BackingField;
		UStack_b0._graphicsFormat = UStack_70._graphicsFormat;
		UStack_b0._vrUsage_k__BackingField = UStack_70._vrUsage_k__BackingField;
		UStack_b0._flags = UStack_70._flags;
		UStack_b0._dimension_k__BackingField = UStack_70._dimension_k__BackingField;
		UStack_b0._shadowSamplingMode_k__BackingField = UStack_70._shadowSamplingMode_k__BackingField;
		UStack_b0._memoryless_k__BackingField = UStack_70._memoryless_k__BackingField;
		__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
		UStack_f0._msaaSamples_k__BackingField = UStack_b0._msaaSamples_k__BackingField;
		UStack_f0._volumeDepth_k__BackingField = UStack_b0._volumeDepth_k__BackingField;
		UStack_f0._width_k__BackingField = UStack_b0._width_k__BackingField;
		UStack_f0._height_k__BackingField = UStack_b0._height_k__BackingField;
		UStack_f0._stencilFormat_k__BackingField = UStack_b0._stencilFormat_k__BackingField;
		UStack_f0._depthStencilFormat_k__BackingField = UStack_b0._depthStencilFormat_k__BackingField;
		UStack_f0._mipCount_k__BackingField = UStack_b0._mipCount_k__BackingField;
		UStack_f0._graphicsFormat = UStack_b0._graphicsFormat;
		UStack_f0._vrUsage_k__BackingField = UStack_b0._vrUsage_k__BackingField;
		UStack_f0._flags = UStack_b0._flags;
		UStack_f0._dimension_k__BackingField = UStack_b0._dimension_k__BackingField;
		UStack_f0._shadowSamplingMode_k__BackingField = UStack_b0._shadowSamplingMode_k__BackingField;
		UStack_f0._memoryless_k__BackingField = UStack_b0._memoryless_k__BackingField;
		UnityEngine_RenderTexture.ctor(__this_00,&UStack_f0);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			UnityEngine_Texture.set_wrapMode(__this_00,1);
			UnityEngine_Texture.set_filterMode(__this_00,1);
			UnityEngine_RenderTexture.Create(__this_00);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void OnWillRenderObject()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Camera_o *pUVar4;
		UnityEngine_Camera_o *pUVar5;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isPlaying();
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_PlaneMirror.inRender == false) {
				pUVar4 = this.cam;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
				if (!bVar1) {
					if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_CargoPlane_PlaneMirror.TestMode != 1) {
						pUVar4 = UnityEngine_Camera.get_current();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
						if (!bVar1) {
							pUVar5 = this.cam;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(pUVar4,pUVar5);
							if (!bVar1) {
								pUVar5 = UnityEngine_Camera.get_main();
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								method_00 = 0x0;
								bVar1 = UnityEngine_Object.op_Inequality(pUVar4,pUVar5);
								if ((!bVar1) && (iVar3 = this.renderedFrame, iVar2 = UnityEngine_Time.get_frameCount(), iVar3 != iVar2)) {
									iVar3 = UnityEngine_Time.get_frameCount();
									this.renderedFrame = iVar3;
									if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_CargoPlane_PlaneMirror.inRender = true;
									Wardraft_CargoPlane_PlaneMirror.RenderMirror(this,pUVar4,method_00);
									if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_CargoPlane_PlaneMirror.inRender = false;
								}
							}
						}
					}
				}
			}
		}
		return;
	}

	private void OnEnable()
	{
		bool bVar1;
		uint uVar2;
		int iVar3;
		uint uVar4;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar6;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar7;
		Il2CppObject *obj;
		int iVar8;
		undefined1 auVar9 [16];
		System_Delegate_o *pSStack_68;
		ulong uStack_60;
		System_Delegate_o *apSStack_58 [2];
		bool abStack_44 [4];

		if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneMirror_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (Wardraft_CargoPlane_PlaneMirror.TestMode == 1) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo);
				UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_PlaneMirror_BeforeRender__);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar6 = 0;
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar6 = extraout_x1_02;
				}
				uStack_60 = 0;
				apSStack_58[0] = 0x0;
				pSStack_68 = 0x0;
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar2 = FUN_0543fdf8(__this_00);
				obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				abStack_44[0] = false;
				System_Threading_Monitor.Enter(obj,abStack_44);
				iVar8 = 0;
				do {
					if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
					}
					pSVar7 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
					if (*(int *)(pSVar7 + 0x18) <= iVar8) {
		LAB_05434f38:
						apSStack_58[0] = 0x0;
						uStack_60 = (ulong)uVar2;
						pSVar5 = System_Delegate.Combine(0x0,__this_00);
						if (pSVar5 != null) {
							if (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo) {
								ThrowInvalidCastException(pSVar5);
							}
							if (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo) {
								apSStack_58[0] = pSVar5;
								ThrowInvalidCastException(pSVar5);
							}
						}
						apSStack_58[0] = pSVar5;
						func_0x026009b8(apSStack_58,pSVar5);
						if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar7 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
						FUN_036e7ce8(pSVar7,iVar8,uStack_60,apSStack_58[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
						goto LAB_05435074;
					}
					if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
						pSVar7 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
					}
					iVar3 = FUN_036e6bd4(pSVar7,iVar8, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
					if ((int)uVar2 < iVar3) goto LAB_05434f38;
					if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
					uVar4 = FUN_036e6bd4(pSVar7,iVar8, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
					if (uVar2 == uVar4) {
						if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar7 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
						auVar9 = FUN_036e6bd4(pSVar7,iVar8, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
						pSStack_68 = auVar9._8_8_;
						pSVar5 = System_Delegate.Combine(pSStack_68,__this_00);
						if (pSVar5 != null) {
							if (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo) {
								ThrowInvalidCastException(pSVar5);
							}
							if (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo) {
								pSStack_68 = pSVar5;
								ThrowInvalidCastException(pSVar5);
							}
						}
						pSStack_68 = pSVar5;
						func_0x026009b8(&pSStack_68,pSVar5);
						pSVar7 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
						FUN_036e6c2c(pSVar7,iVar8,auVar9._0_8_,pSStack_68, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		LAB_05435074:
						if (abStack_44[0] != false) {
							System_Threading_Monitor.Exit(obj);
						}
						return;
					}
					iVar8 = iVar8 + 1;
				} while( true );
			}
		}
		return;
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
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_PlaneMirror_BeforeRender__);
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

	[BeforeRenderOrder(1000)]
	private void BeforeRender()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Camera_o *main;
		MethodInfo *method_00;
		UnityEngine_Camera_o *x;
		UnityEngine_Object_o *x_00;

		main = UnityEngine_Camera.get_main();
		x = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(main,null);
			if ((!bVar1) && (iVar3 = this.renderedFrame, iVar2 = UnityEngine_Time.get_frameCount(), iVar3 != iVar2)) {
				x_00 = this.glass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar1) {
					bVar1 = UnityEngine_Renderer.get_isVisible(this.glass);
					if (bVar1) {
						iVar3 = UnityEngine_Time.get_frameCount();
						this.renderedFrame = iVar3;
						if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_PlaneMirror.inRender = true;
						Wardraft_CargoPlane_PlaneMirror.RenderMirror(this,main,method_00);
						if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_PlaneMirror.inRender = false;
					}
				}
			}
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *pUVar2;
		UnityEngine_RenderTexture_o *pUVar3;
		UnityEngine_Object_o *x;

		pUVar3 = this.rtL;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.rtL == null) goto LAB_02ccd0d0;
			UnityEngine_RenderTexture.Release(this.rtL);
			pUVar3 = this.rtL;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		pUVar3 = this.rtR;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.rtR == null) {
		LAB_02ccd0d0:
				ThrowNullReferenceException();
			}
			UnityEngine_RenderTexture.Release(this.rtR);
			pUVar3 = this.rtR;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		x = this.mat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.mat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar2);
			return;
		}
		return;
	}

	private bool Needed(Transform head, out float dist)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		double dVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			UVar13 = UnityEngine_Transform.get_position(pUVar2);
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar14 = UnityEngine_Transform.get_forward(pUVar2);
				if (head != null) {
					UVar15 = UnityEngine_Transform.get_position(head);
					fVar11 = UVar13.x - UVar15.x;
					fVar12 = UVar13.y - UVar15.y;
					fVar9 = UVar13.z - UVar15.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar10 = fVar9 * fVar9 + fVar11 * fVar11 + fVar12 * fVar12;
					fVar3 = SQRT(fVar10);
					*dist = fVar3;
					if ((this.renderDistance < fVar3) || (UVar15 = UnityEngine_Transform.get_position(head), UVar14.z * (UVar15.z - UVar13.z) + UVar14.x * (UVar15.x - UVar13.x) + UVar14.y * (UVar15.y - UVar13.y) <= 0.005)) {
						bVar1 = false;
					}
					else {
						fVar8 = (this.glassSize).x;
						fVar3 = (this.glassSize).y;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar3 = SQRT(fVar8 * fVar8 + fVar3 * fVar3) * 0.5 + 0.15;
						if (*dist <= fVar3) {
							bVar1 = true;
						}
						else {
							fVar3 = fVar3 / *dist;
							if (fVar3 < 0.0) {
								fVar3 = 0.0;
							}
							fVar3 = (float)func_0x05699bc0(fVar3);
							UVar13 = UnityEngine_Transform.get_forward(head);
							fVar7 = UVar13.z;
							fVar5 = UVar13.y;
							fVar8 = UVar13.x;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar10 = SQRT(fVar10 * (fVar7 * fVar7 + fVar8 * fVar8 + fVar5 * fVar5));
							fVar6 = 0.0;
							if (1e-15 <= fVar10) {
								fVar10 = (fVar9 * fVar7 + fVar11 * fVar8 + fVar12 * fVar5) / fVar10;
								if (fVar10 < -1.0) {
									fVar10 = -1.0;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar4 = (double)FUN_05699c10((double)fVar10);
								fVar6 = (float)dVar4 * 57.29578;
							}
							bVar1 = fVar6 - fVar3 * 57.29578 < this.halfViewDiagonal + this.viewMargin;
						}
					}
					return bVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void RenderMirror(Camera main)
	{
		uint uVar1;
		undefined1 auVar2 [16];
		Wardraft_CargoPlane_PlaneMirror_o *pWVar3;
		bool bVar4;
		int iVar5;
		UnityEngine_Transform_o *head;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		UnityEngine_Renderer_array *pUVar7;
		UnityEngine_Camera_o *pUVar8;
		UnityEngine_Object_o *pUVar9;
		long lVar10;
		ulong uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		undefined1 auStack_118 [16];
		int *piStack_108;
		undefined4 *puStack_100;
		Wardraft_CargoPlane_PlaneMirror_o **ppWStack_f8;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		undefined4 uStack_d4;
		UnityEngine_Matrix4x4_o UStack_d0;
		int iStack_8c;
		undefined1 auStack_88 [4];
		float fStack_84;
		Wardraft_CargoPlane_PlaneMirror_o *pWStack_48;

		pWStack_48 = this;
		fStack_84 = 0.0;
		auStack_88[0] = 0;
		iStack_8c = 0;
		UStack_d0.m22 = 0.0;
		UStack_d0.m32 = 0.0;
		UStack_d0.m02 = 0.0;
		UStack_d0.m12 = 0.0;
		UStack_d0.m23 = 0.0;
		UStack_d0.m33 = 0.0;
		UStack_d0.m03 = 0.0;
		UStack_d0.m13 = 0.0;
		UStack_d0.m20 = 0.0;
		UStack_d0.m30 = 0.0;
		UStack_d0.m00 = 0.0;
		UStack_d0.m10 = 0.0;
		UStack_d0.m21 = 0.0;
		UStack_d0.m31 = 0.0;
		UStack_d0.m01 = 0.0;
		UStack_d0.m11 = 0.0;
		uStack_d4 = 0;
		pUVar8 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (!bVar4) {
			pUVar9 = this.glass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (!bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(main,null);
				if (!bVar4) {
					if (main != null) {
						head = UnityEngine_Component.get_transform(main);
						pMVar6 = &fStack_84;
						bVar4 = Wardraft_CargoPlane_PlaneMirror.Needed(this,head,(float *)pMVar6,in_x3);
						if ((!bVar4) && (pWStack_48.everRendered != false)) {
							return;
						}
						bVar4 = UnityEngine_Camera.get_stereoEnabled(main);
						if (bVar4) {
							UnityEngine_Camera.GetStereoViewMatrix(auStack_118,main,0);
							UStack_d0.m20 = (float)auStack_118._8_4_;
							UStack_d0.m30 = (float)auStack_118._12_4_;
							UStack_d0.m00 = (float)auStack_118._0_4_;
							UStack_d0.m10 = (float)auStack_118._4_4_;
							UStack_d0._24_8_ = puStack_100;
							UStack_d0._16_8_ = piStack_108;
							UStack_d0.m22 = fStack_f0;
							UStack_d0.m32 = fStack_ec;
							UStack_d0._32_8_ = ppWStack_f8;
							UStack_d0.m23 = fStack_e0;
							UStack_d0.m33 = fStack_dc;
							UStack_d0.m03 = fStack_e8;
							UStack_d0.m13 = fStack_e4;
							UnityEngine_Matrix4x4.get_inverse(auStack_118,&UStack_d0);
							UStack_d0.m20 = (float)auStack_118._8_4_;
							UStack_d0.m30 = (float)auStack_118._12_4_;
							UStack_d0.m00 = (float)auStack_118._0_4_;
							UStack_d0.m10 = (float)auStack_118._4_4_;
							UStack_d0._24_8_ = puStack_100;
							UStack_d0._16_8_ = piStack_108;
							UStack_d0.m22 = fStack_f0;
							UStack_d0.m32 = fStack_ec;
							UStack_d0._32_8_ = ppWStack_f8;
							UStack_d0.m23 = fStack_e0;
							UStack_d0.m33 = fStack_dc;
							UStack_d0.m03 = fStack_e8;
							UStack_d0.m13 = fStack_e4;
							UVar18 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_d0,UnityEngine_Vector3.zeroVector);
							pMVar6 = 0x0;
							UnityEngine_Camera.GetStereoViewMatrix(auStack_118,main,1);
							UStack_d0.m20 = (float)auStack_118._8_4_;
							UStack_d0.m30 = (float)auStack_118._12_4_;
							UStack_d0.m00 = (float)auStack_118._0_4_;
							UStack_d0.m10 = (float)auStack_118._4_4_;
							UStack_d0._24_8_ = puStack_100;
							UStack_d0._16_8_ = piStack_108;
							UStack_d0.m22 = fStack_f0;
							UStack_d0.m32 = fStack_ec;
							UStack_d0._32_8_ = ppWStack_f8;
							UStack_d0.m23 = fStack_e0;
							UStack_d0.m33 = fStack_dc;
							UStack_d0.m03 = fStack_e8;
							UStack_d0.m13 = fStack_e4;
							UnityEngine_Matrix4x4.get_inverse(auStack_118,&UStack_d0);
							UStack_d0.m20 = (float)auStack_118._8_4_;
							UStack_d0.m30 = (float)auStack_118._12_4_;
							UStack_d0.m00 = (float)auStack_118._0_4_;
							UStack_d0.m10 = (float)auStack_118._4_4_;
							UStack_d0._24_8_ = puStack_100;
							UStack_d0._16_8_ = piStack_108;
							UStack_d0.m22 = fStack_f0;
							UStack_d0.m32 = fStack_ec;
							UStack_d0._32_8_ = ppWStack_f8;
							UStack_d0.m23 = fStack_e0;
							UStack_d0.m33 = fStack_dc;
							UStack_d0.m03 = fStack_e8;
							UStack_d0.m13 = fStack_e4;
							UVar19 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_d0,UnityEngine_Vector3.zeroVector);
							fVar17 = UVar18.x - UVar19.x;
							fVar16 = UVar18.y - UVar19.y;
							fVar15 = UVar18.z - UVar19.z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar15 = SQRT(fVar15 * fVar15 + fVar17 * fVar17 + fVar16 * fVar16);
							if ((0.045 < fVar15) && (fVar15 < 0.085)) {
								pWStack_48.ipd = fVar15;
							}
						}
						Wardraft_CargoPlane_PlaneMirror.UpdateScale(pWStack_48,main,fStack_84,pMVar6);
						pUVar8 = pWStack_48.cam;
						if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar5 = Wardraft_CargoPlane_PlaneMirror.TestMask;
						if (iVar5 == -2) {
							iVar5 = UnityEngine_Camera.get_cullingMask(main);
							iVar5 = Wardraft_Player_FirstPersonVisibility.MirrorCullingMask(iVar5);
						}
						else if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							iVar5 = Wardraft_CargoPlane_PlaneMirror.TestMask;
						}
						if (pUVar8 != null) {
							pMVar6 = 0x0;
							UnityEngine_Camera.set_cullingMask(pUVar8,iVar5);
							if (pWStack_48.cam != null) {
								auVar2._4_4_ = pWStack_48.scale;
								auVar2._0_4_ = pWStack_48.scale;
								auVar2._8_8_ = 0;
								UnityEngine_Camera.set_rect(pWStack_48.cam,(UnityEngine_Rect_o)(auVar2 << 0x40));
								pUVar7 = pWStack_48.hideWhileRendering;
								if (pUVar7 != null) {
									lVar10 = 4;
									do {
										uVar1 = (uint)pUVar7.Length;
										uVar11 = lVar10 - 4;
										if ((long)(int)uVar1 <= (long)uVar11) {
											auStack_88[0] = UnityEngine_RenderSettings.get_fog();
											UnityEngine_RenderSettings.set_fog(false);
											iStack_8c = UnityEngine_QualitySettings.get_shadows();
											UnityEngine_QualitySettings.set_shadows(0);
											auStack_118._8_8_ = auStack_88;
											piStack_108 = &iStack_8c;
											puStack_100 = &uStack_d4;
											ppWStack_f8 = &pWStack_48;
											auStack_118._0_4_ = 0.0;
											auStack_118._4_4_ = 0.0;
											bVar4 = UnityEngine_Camera.get_stereoEnabled(main);
											UVar18 = UnityEngine_Transform.get_right(head);
											pWVar3 = pWStack_48;
											fVar17 = pWStack_48.ipd * 0.5;
											fVar15 = UVar18.x * fVar17;
											fVar16 = UVar18.y * fVar17;
											fVar17 = UVar18.z * fVar17;
											if (bVar4) {
												UVar18 = UnityEngine_Transform.get_position(head);
												fVar12 = UVar18.x - fVar15;
												fVar13 = UVar18.y - fVar16;
												fVar14 = UVar18.z - fVar17;
											}
											else {
												UVar18 = UnityEngine_Transform.get_position(head);
												fVar14 = UVar18.z;
												fVar13 = UVar18.y;
												fVar12 = UVar18.x;
											}
											UVar18.y = fVar13;
											UVar18.x = fVar12;
											UVar18.z = fVar14;
											Wardraft_CargoPlane_PlaneMirror.RenderEye(pWVar3,UVar18,pWStack_48.rtL,pMVar6);
											if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pWVar3 = pWStack_48;
											if (Wardraft_CargoPlane_PlaneMirror.TestEyes == 0) {
												if (bVar4) {
													UVar18 = UnityEngine_Transform.get_position(head);
													fVar15 = fVar15 + UVar18.x;
													fVar16 = fVar16 + UVar18.y;
													fVar17 = fVar17 + UVar18.z;
												}
												else {
													UVar18 = UnityEngine_Transform.get_position(head);
													fVar17 = UVar18.z;
													fVar16 = UVar18.y;
													fVar15 = UVar18.x;
												}
												UVar19.y = fVar16;
												UVar19.x = fVar15;
												UVar19.z = fVar17;
												Wardraft_CargoPlane_PlaneMirror.RenderEye(pWVar3,UVar19,pWStack_48.rtR,pMVar6);
											}
											func_0x02294870(auStack_118);
											pWStack_48.everRendered = true;
											pWStack_48._RenderedFrames_k__BackingField = pWStack_48._RenderedFrames_k__BackingField + 1;
											return;
										}
										if (uVar1 <= uVar11) {
		LAB_02cccbb8:
											ThrowIndexOutOfRangeException();
										}
										pUVar9 = pUVar7[lVar10 + -4];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar6 = 0x0;
										bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
										if (bVar4) {
											pUVar7 = pWStack_48.hideWhileRendering;
											if (pUVar7 == null) break;
											if ((uint)pUVar7.Length <= uVar11) goto LAB_02cccbb8;
											if (pUVar7[lVar10 + -4] == null) break;
											pMVar6 = 0x0;
											UnityEngine_Renderer.set_forceRenderingOff(pUVar7[lVar10 + -4],true);
										}
										lVar10 = lVar10 + 1;
										pUVar7 = pWStack_48.hideWhileRendering;
									} while (pUVar7 != null);
								}
							}
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void RenderEye(Vector3 eye, RenderTexture target)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Camera_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *__this_01;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float top;
		undefined4 uVar9;
		undefined4 uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Matrix4x4_o UStack_f0;
		UnityEngine_Matrix4x4_o UStack_b0;
		float fVar8;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			UVar16 = UnityEngine_Transform.get_position(pUVar2);
			fVar7 = UVar16.z;
			fVar8 = UVar16.y;
			fVar4 = UVar16.x;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar16 = UnityEngine_Transform.get_forward(pUVar2);
				if (this.cam != null) {
					pUVar2 = UnityEngine_Component.get_transform(this.cam);
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (pUVar3 != null) {
						UVar17 = UnityEngine_Transform.get_up(pUVar3);
						rotation = UnityEngine_Quaternion.LookRotation(UVar16,UVar17);
						if (pUVar2 != null) {
							fVar5 = (eye.z - fVar7) * UVar16.z + (eye.x - fVar4) * UVar16.x + (eye.y - fVar8) * UVar16.y;
							if (fVar5 <= 0.01) {
								fVar5 = 0.01;
							}
							fVar5 = fVar5 + fVar5;
							UVar17.x = eye.x - UVar16.x * fVar5;
							UVar17.y = eye.y - UVar16.y * fVar5;
							UVar17.z = eye.z - UVar16.z * fVar5;
							UnityEngine_Transform.SetPositionAndRotation(pUVar2,UVar17,rotation);
							pUVar3 = UnityEngine_Component.get_transform(this);
							if (pUVar3 != null) {
								UVar16 = UnityEngine_Transform.get_right(pUVar3);
								fVar5 = (this.glassSize).x;
								pUVar3 = UnityEngine_Component.get_transform(this);
								if (pUVar3 != null) {
									fVar5 = fVar5 * 0.5;
									fVar12 = UVar16.x * fVar5;
									fVar14 = UVar16.z * fVar5;
									fVar5 = UVar16.y * fVar5;
									UVar16 = UnityEngine_Transform.get_up(pUVar3);
									fVar11 = (this.glassSize).y * 0.5;
									fVar13 = UVar16.x * fVar11;
									fVar15 = UVar16.y * fVar11;
									fVar11 = UVar16.z * fVar11;
									UVar16.x = (fVar4 - fVar12) - fVar13;
									UVar16.y = (fVar8 - fVar5) - fVar15;
									UVar16.z = (fVar7 - fVar14) - fVar11;
									UVar16 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar16);
									top = UVar16.y;
									fVar6 = UVar16.x;
									position.x = fVar4 + fVar12 + fVar13;
									position.y = fVar8 + fVar5 + fVar15;
									position.z = fVar7 + fVar14 + fVar11;
									uVar10 = 0;
									uVar9 = 0;
									UVar17 = UnityEngine_Transform.InverseTransformPoint(pUVar2,position);
									fVar7 = UVar17.y;
									fVar8 = UVar17.x;
									x = this.mat;
									fVar4 = fVar6;
									if (fVar8 <= fVar6) {
										fVar4 = fVar8;
									}
									fVar5 = fVar6;
									if (fVar6 <= fVar8) {
										fVar5 = fVar8;
									}
									fVar11 = top;
									if (fVar7 <= top) {
										fVar11 = fVar7;
									}
									if (top <= fVar7) {
										top = fVar7;
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(fVar8,CONCAT44(uVar9,fVar7),CONCAT44(uVar10,UVar17.z));
									}
									bVar1 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar1) {
										__this_01 = this.mat;
										if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (__this_01 == null) goto LAB_02ccd99c;
										fVar7 = 1.0;
										if (fVar6 <= fVar8) {
											fVar7 = 0.0;
										}
										UnityEngine_Material.SetFloat(__this_01, Wardraft_CargoPlane_PlaneMirror.FlipId,fVar7);
									}
									if (this.cam != null) {
										UnityEngine_Camera.set_targetTexture(this.cam,target);
										if (this.cam != null) {
											fVar8 = UVar16.z;
											if (UVar16.z <= 0.01) {
												fVar8 = 0.01;
											}
											UnityEngine_Camera.set_nearClipPlane(this.cam,fVar8);
											if (this.cam != null) {
												fVar7 = fVar8 + 1.0;
												if (fVar8 + 1.0 <= this.farClip) {
													fVar7 = this.farClip;
												}
												UnityEngine_Camera.set_farClipPlane(this.cam,fVar7);
												__this_00 = this.cam;
												if (__this_00 != null) {
													fVar7 = UnityEngine_Camera.get_farClipPlane(__this_00);
													UnityEngine_Matrix4x4.Frustum(&UStack_b0,fVar4,fVar5,fVar11,top,fVar8,fVar7);
													UStack_f0.m20 = UStack_b0.m20;
													UStack_f0.m30 = UStack_b0.m30;
													UStack_f0.m00 = UStack_b0.m00;
													UStack_f0.m10 = UStack_b0.m10;
													UStack_f0.m21 = UStack_b0.m21;
													UStack_f0.m31 = UStack_b0.m31;
													UStack_f0.m01 = UStack_b0.m01;
													UStack_f0.m11 = UStack_b0.m11;
													UStack_f0.m22 = UStack_b0.m22;
													UStack_f0.m32 = UStack_b0.m32;
													UStack_f0.m02 = UStack_b0.m02;
													UStack_f0.m12 = UStack_b0.m12;
													UStack_f0.m23 = UStack_b0.m23;
													UStack_f0.m33 = UStack_b0.m33;
													UStack_f0.m03 = UStack_b0.m03;
													UStack_f0.m13 = UStack_b0.m13;
													UnityEngine_Camera.set_projectionMatrix(__this_00,&UStack_f0);
													if (this.cam != null) {
														UnityEngine_Camera.Render(this.cam);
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
		LAB_02ccd99c:
		ThrowNullReferenceException();
	}

	private void UpdateScale(Camera main, float dist)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *pUVar3;
		float fVar4;
		float fVar5;

		bVar1 = UnityEngine_XR_XRSettings.get_enabled();
		if ((bVar1) && (iVar2 = UnityEngine_XR_XRSettings.get_eyeTextureHeight(), 0 < iVar2)) {
			iVar2 = UnityEngine_XR_XRSettings.get_eyeTextureHeight();
		}
		else {
			iVar2 = UnityEngine_Screen.get_height();
		}
		if (main == null) {
		LAB_02ccd5e0:
			ThrowNullReferenceException();
		}
		fVar4 = UnityEngine_Camera.get_fieldOfView(main);
		fVar5 = fVar4 * 0.017453292 * 0.5;
		if (fVar4 < 40.0) {
			fVar5 = 0.34906584;
		}
		fVar5 = (float)func_0x05699b60(0x430c0000,fVar5);
		if (dist <= 0.05) {
			dist = 0.05;
		}
		fVar4 = (float)func_0x05699be0(((this.glassSize).y * 0.5) / dist);
		if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar5 = (((float)iVar2 / (fVar5 + fVar5)) * (fVar4 + fVar4) * Wardraft_CargoPlane_PlaneMirror.Supersample) / (float)this.textureHeight;
		bVar1 = fVar5 < 0.375;
		if (1.0 < fVar5) {
			fVar5 = 1.0;
		}
		fVar5 = fVar5 * 8.0;
		if (bVar1) {
			fVar5 = 3.0;
		}
		fVar5 = (float)(int)fVar5 * 0.125;
		if ((this.scale < fVar5) || (fVar5 < this.scale + -0.2)) {
			this.scale = fVar5;
			x = this.mat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				pUVar3 = this.mat;
				if ((Wardraft_CargoPlane_PlaneMirror_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar3 != null) {
					iVar2 = Wardraft_CargoPlane_PlaneMirror.ScaleId;
					if (pcRam0000000005e1a4e8 == (code *)0x0) {
						pcRam0000000005e1a4e8 = (code *)func_0x026009d0(&UNK_0117e585 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */,iVar2,0);
					}
					(*pcRam0000000005e1a4e8)(pUVar3,iVar2,&stack0xffffffffffffffd0);
					return;
				}
				goto LAB_02ccd5e0;
			}
		}
		return;
	}

	public void .ctor()
	{
		UnityEngine_Renderer_array *pUVar1;

		this.msaa = 4;
		this.textureWidth = 0x400;
		this.textureHeight = 0x800;
		(this.glassSize).x = 0.8;
		(this.glassSize).y = 1.6;
		this.halfViewDiagonal = 64.0;
		this.farClip = 32.0;
		this.renderDistance = 20.0;
		this.viewMargin = 40.0;
		(this.clearColor).b = 0.68;
		(this.clearColor).a = 1.0;
		(this.clearColor).r = 0.55;
		(this.clearColor).g = 0.6;
		pUVar1 = func_0x02600adc(UnityEngine_Renderer___TypeInfo,0);
		this.hideWhileRendering = pUVar1;
		func_0x026009b8();
		this.renderedFrame = -1;
		this.scale = 1.0;
		this.ipd = 0.064;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		System_String_array *pSVar2;
		Wardraft_CargoPlane_PlaneMirror_StaticFields *pWVar3;

		pSVar2 = func_0x02600adc(string___TypeInfo,3);
		if (pSVar2 != null) {
			if ((int)pSVar2.Length != 0) {
				pSVar2[0] = "FlightView";
				func_0x026009b8(pSVar2.m_Items);
				if (1 < (uint)pSVar2.Length) {
					pSVar2[1] = "Exterior";
					func_0x026009b8(pSVar2.m_Items + 1);
					if (2 < (uint)pSVar2.Length) {
						pSVar2[2] = "JumpClouds";
						func_0x026009b8();
						Wardraft_CargoPlane_PlaneMirror.OutsideRoots = pSVar2;
						func_0x026009b8(Wardraft_CargoPlane_PlaneMirror_TypeInfo.static_fields,pSVar2);
						iVar1 = UnityEngine_Shader.PropertyToID("_MirrorL");
						Wardraft_CargoPlane_PlaneMirror.LId = iVar1;
						iVar1 = UnityEngine_Shader.PropertyToID("_MirrorR");
						Wardraft_CargoPlane_PlaneMirror.RId = iVar1;
						iVar1 = UnityEngine_Shader.PropertyToID("_MirrorScale");
						Wardraft_CargoPlane_PlaneMirror.ScaleId = iVar1;
						iVar1 = UnityEngine_Shader.PropertyToID("_FlipU");
						pWVar3 = Wardraft_CargoPlane_PlaneMirror_TypeInfo.static_fields;
						pWVar3.FlipId = iVar1;
						pWVar3.TestMask = -2;
						pWVar3.Supersample = 1.6;
						return;
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

