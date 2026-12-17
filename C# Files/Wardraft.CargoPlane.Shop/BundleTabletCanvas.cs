// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct BundleTabletCanvas.<>c__DisplayClass63_0 // TypeDefIndex: 377
{
	// Fields
	public float ym; // 0x0
	public Color top; // 0x4
	public Color mid; // 0x14
	public float y0; // 0x24
	public Color bottom; // 0x28
	public float y1; // 0x38
	public float cut; // 0x3C
	public float x0; // 0x40
	public float x1; // 0x44
}

// Namespace: Wardraft.CargoPlane.Shop
public sealed class BundleTabletCanvas // TypeDefIndex: 378
{
	// Fields
	public const int UiLayer = 30;
	private const int Layers = 3;
	public readonly int W; // 0x10
	public readonly int H; // 0x14
	public readonly RenderTexture Rt; // 0x18
	private readonly GameObject root; // 0x20
	private readonly Camera cam; // 0x28
	private readonly Material imageMat; // 0x30
	private readonly Mesh[] meshes; // 0x38
	private readonly MeshRenderer[] meshR; // 0x40
	private readonly List<Vector3>[] vs; // 0x48
	private readonly List<Color>[] cs; // 0x50
	private readonly List<int>[] ts; // 0x58
	private readonly List<TextMeshPro> texts; // 0x60
	private readonly List<MeshRenderer> textR; // 0x68
	private int textCount; // 0x70
	private readonly List<MeshRenderer> images; // 0x78
	private int imageCount; // 0x80
	private static Mesh unitQuad; // 0x0
	private MaterialPropertyBlock mpb; // 0x88
	private readonly Dictionary<TMP_FontAsset, Material> fontMats; // 0x90
	[CompilerGenerated]
	private int <Layer>k__BackingField; // 0x98
	public bool SnapText; // 0x9C
	public float SnapMaxPx; // 0xA0
	private bool xf; // 0xA4
	private Vector2 xfC; // 0xA8
	private float xfCos; // 0xB0
	private float xfSin; // 0xB4
	private float xfScale; // 0xB8
	private float xfDeg; // 0xBC
	private readonly List<Vector2> outline; // 0xC0

	// Properties
	public float Cq { get; }
	public int Layer { get; set; }
	private int N { get; }

	// Methods

	public float get_Cq()
	{
		return (float)this.W / 100.0;
	}

	[CompilerGenerated]
	public int get_Layer()
	{
		return this._Layer_k__BackingField;
	}

	[CompilerGenerated]
	public void set_Layer(int value)
	{
		this._Layer_k__BackingField = value;
		return;
	}

	public void .ctor(int w, int h, Material uiMaterial, Material imageMaterial, Vector3 farAway)
	{
		int width;
		int height;
		undefined1 auVar1 [12];
		uint uVar2;
		UnityEngine_Mesh_array *pUVar3;
		UnityEngine_MeshRenderer_array *pUVar4;
		System_Collections_Generic_List_Vector3__array *pSVar5;
		System_Collections_Generic_List_Color__array *pSVar6;
		System_Collections_Generic_List_int__array *pSVar7;
		System_Collections_Generic_List_TextMeshPro__o *__this_00;
		System_Collections_Generic_List_MeshRenderer__o *pSVar8;
		System_Collections_Generic_Dictionary_TMP_FontAsset__Material__o *__this_01;
		System_Collections_Generic_List_Vector2__o *__this_02;
		UnityEngine_Texture_o *__this_03;
		UnityEngine_GameObject_o *pUVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Camera_o *pUVar12;
		System_Collections_Generic_List_Vector3__o *__this_04;
		long lVar13;
		System_Collections_Generic_List_Color__o *__this_05;
		long lVar14;
		System_Collections_Generic_List_int__o *__this_06;
		System_String_o *pSVar15;
		UnityEngine_Object_o *__this_07;
		UnityEngine_MeshFilter_o *__this_08;
		UnityEngine_MeshRenderer_o *pUVar16;
		undefined8 uVar17;
		MethodInfo *method_00;
		UnityEngine_Mesh_array **ppUVar18;
		UnityEngine_MeshRenderer_array **ppUVar19;
		System_Collections_Generic_List_Vector3__array **ppSVar20;
		System_Collections_Generic_List_Color__array **ppSVar21;
		System_Collections_Generic_List_int__array **ppSVar22;
		UnityEngine_GameObject_o **ppUVar23;
		UnityEngine_RenderTexture_o **ppUVar24;
		UnityEngine_Camera_o **ppUVar25;
		uint uStack_74;

		uStack_74 = 0;
		pUVar3 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,3);
		ppUVar18 = &this.meshes;
		*ppUVar18 = pUVar3;
		func_0x026009b8(ppUVar18,pUVar3);
		pUVar4 = func_0x02600adc(UnityEngine_MeshRenderer___TypeInfo,3);
		ppUVar19 = &this.meshR;
		*ppUVar19 = pUVar4;
		func_0x026009b8(ppUVar19,pUVar4);
		pSVar5 =  func_0x02600adc(System_Collections_Generic_List<Vector3>___TypeInfo,3);
		ppSVar20 = &this.vs;
		*ppSVar20 = pSVar5;
		func_0x026009b8(ppSVar20,pSVar5);
		pSVar6 =  func_0x02600adc(System_Collections_Generic_List<Color>___TypeInfo,3);
		ppSVar21 = &this.cs;
		*ppSVar21 = pSVar6;
		func_0x026009b8(ppSVar21,pSVar6);
		pSVar7 =  func_0x02600adc(System_Collections_Generic_List<int>___TypeInfo,3);
		ppSVar22 = &this.ts;
		*ppSVar22 = pSVar7;
		func_0x026009b8(ppSVar22,pSVar7);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<TextMeshPro>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,0x40, Method_System_Collections_Generic_List<TextMeshPro>__ctor__);
		this.texts = __this_00;
		func_0x026009b8(&this.texts,__this_00);
		pSVar8 =  func_0x02600c80(System_Collections_Generic_List<MeshRenderer>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar8,0x40, Method_System_Collections_Generic_List<MeshRenderer>__ctor__);
		this.textR = pSVar8;
		func_0x026009b8(&this.textR,pSVar8);
		pSVar8 =  func_0x02600c80(System_Collections_Generic_List<MeshRenderer>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar8,0x10, Method_System_Collections_Generic_List<MeshRenderer>__ctor__);
		this.images = pSVar8;
		func_0x026009b8(&this.images,pSVar8);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<TMP_FontAsset,_Material>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<TMP_FontAsset,_Material>__ctor__);
		this.fontMats = __this_01;
		func_0x026009b8(&this.fontMats,__this_01);
		this.SnapMaxPx = 26.0;
		this.xfCos = 1.0;
		this.xfScale = 1.0;
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_02,0x40, Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.outline = __this_02;
		func_0x026009b8(&this.outline,__this_02);
		System_Object.ctor(this);
		this.imageMat = imageMaterial;
		this.W = w;
		this.H = h;
		func_0x026009b8(&this.imageMat,imageMaterial);
		width = this.W;
		height = this.H;
		__this_03 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
		UnityEngine_RenderTexture.ctor(__this_03,width,height,0,0,0);
		if (__this_03 != null) {
			UnityEngine_Object.set_name(__this_03,"BundleTabletPage");
			UnityEngine_RenderTexture.set_useMipMap(__this_03,true);
			UnityEngine_RenderTexture.set_autoGenerateMips(__this_03,true);
			UnityEngine_RenderTexture.set_antiAliasing(__this_03,1);
			UnityEngine_Texture.set_filterMode(__this_03,2);
			UnityEngine_Texture.set_anisoLevel(__this_03,4);
			UnityEngine_Texture.set_wrapMode(__this_03,1);
			ppUVar24 = &this.Rt;
			*ppUVar24 = __this_03;
			func_0x026009b8(ppUVar24,__this_03);
			if (*ppUVar24 != null) {
				UnityEngine_RenderTexture.Create(*ppUVar24);
				pUVar9 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar9,"[BundleTabletPage]");
				ppUVar23 = &this.root;
				*ppUVar23 = pUVar9;
				func_0x026009b8(ppUVar23,pUVar9);
				if (*ppUVar23 != null) {
					UnityEngine_Object.set_hideFlags(*ppUVar23,0x34);
					if (*ppUVar23 != null) {
						UnityEngine_GameObject.set_layer(*ppUVar23,0x1e);
						if ((*ppUVar23 != null) && (pUVar10 = UnityEngine_GameObject.get_transform(*ppUVar23), pUVar10 != null)) {
							UnityEngine_Transform.set_position(pUVar10,farAway);
							pUVar9 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar9,"PageCamera");
							if (pUVar9 != null) {
								UnityEngine_GameObject.set_layer(pUVar9,0x1e);
								pUVar10 = UnityEngine_GameObject.get_transform(pUVar9);
								if ((*ppUVar23 != null) && (pUVar11 = UnityEngine_GameObject.get_transform(*ppUVar23), pUVar10 != null)) {
									UnityEngine_Transform.SetParent(pUVar10,pUVar11,false);
									pUVar10 = UnityEngine_GameObject.get_transform(pUVar9);
									if (pUVar10 != null) {
										UnityEngine_Transform.set_localPosition(pUVar10,(UnityEngine_Vector3_o)(ZEXT412(0xc2c80000) << 0x40));
										pUVar12 =  UnityEngine_GameObject.AddComponent<object>(pUVar9, Method_UnityEngine_GameObject_AddComponent<Camera>__);
										ppUVar25 = &this.cam;
										*ppUVar25 = pUVar12;
										func_0x026009b8(ppUVar25,pUVar12);
										if (*ppUVar25 != null) {
											UnityEngine_Behaviour.set_enabled(*ppUVar25,false);
											if (*ppUVar25 != null) {
												UnityEngine_Camera.set_orthographic(*ppUVar25,true);
												if (*ppUVar25 != null) {
													UnityEngine_Camera.set_orthographicSize(*ppUVar25,(float)this.H * 0.5);
													if (this.cam != null) {
														UnityEngine_Camera.set_aspect(this.cam,(float)this.W / (float)this.H);
														if (this.cam != null) {
															UnityEngine_Camera.set_nearClipPlane(this.cam,1.0);
															if (*ppUVar25 != null) {
																UnityEngine_Camera.set_farClipPlane(*ppUVar25,200.0);
																if (*ppUVar25 != null) {
																	UnityEngine_Camera.set_cullingMask(*ppUVar25,0x40000000);
																	if (*ppUVar25 != null) {
																		UnityEngine_Camera.set_clearFlags(*ppUVar25,2);
																		if (*ppUVar25 != null) {
																			UnityEngine_Camera.set_backgroundColor(*ppUVar25,(UnityEngine_Color_o)ZEXT416(0));
																			if (*ppUVar25 != null) {
																				UnityEngine_Camera.set_targetTexture(*ppUVar25,*ppUVar24);
																				if (*ppUVar25 != null) {
																					UnityEngine_Camera.set_stereoTargetEye(*ppUVar25,0);
																					if (*ppUVar25 != null) {
																						UnityEngine_Camera.set_allowHDR(*ppUVar25,false);
																						if (*ppUVar25 != null) {
																							UnityEngine_Camera.set_allowMSAA(*ppUVar25,false);
																							if (*ppUVar25 != null) {
																								UnityEngine_Camera.set_useOcclusionCulling(*ppUVar25,false);
																								if (*ppUVar25 != null) {
																									UnityEngine_Camera.set_renderingPath(*ppUVar25,1);
																									if (*ppUVar25 != null) {
																										UnityEngine_Camera.set_transparencySortMode(*ppUVar25,2);
																										uStack_74 = 0;
																										while( true ) {
																											uVar2 = uStack_74;
																											pSVar5 = *ppSVar20;
																											__this_04 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
																										System_Collections_Generic_List<Vector3>.ctor(__this_04,0x800, 

																										Method_System_Collections_Generic_List<Vector3>__ctor__);
																										if (pSVar5 ==  0x0) break;
																										if ((__this_04 != null) && (lVar13 = func_0x02600b70(__this_04, (((pSVar5.obj).klass)._1).element_class), lVar13 == 0)) {
		LAB_027242e8:
																											uVar17 = func_0x02600cac();
																											FUN_02600b5c(uVar17,0);
																										}
																										if ((uint)pSVar5.Length <= uVar2) goto LAB_027242e4;
																										pSVar5[(int)uVar2] = __this_04;
																										func_0x026009b8(pSVar5.m_Items + (int)uVar2, __this_04);
																										uVar2 = uStack_74;
																										pSVar6 = *ppSVar21;
																										lVar13 = (long)(int)uStack_74;
																										__this_05 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
																										System_Collections_Generic_List<Color>.ctor(__this_05,0x800, 

																										Method_System_Collections_Generic_List<Color>__ctor__);
																										if (pSVar6 == null) break;
																										if ((__this_05 !=  0x0) && (lVar14 = func_0x02600b70(__this_05, (((pSVar6. obj).klass)._1).element_class), lVar14 == 0)) goto LAB_027242e8;
																										if ((uint)pSVar6.Length <= uVar2) goto LAB_027242e4;
																										pSVar6[lVar13] = __this_05;
																										func_0x026009b8(pSVar6.m_Items + lVar13,__this_05);
																										uVar2 = uStack_74;
																										pSVar7 = *ppSVar22;
																										lVar13 = (long)(int)uStack_74;
																										__this_06 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
																										System_Collections_Generic_List<int>.ctor(__this_06,0x1000, 

																										Method_System_Collections_Generic_List<int>__ctor__);
																										if (pSVar7 == null) break;
																										if ((__this_06 != null) && (lVar14 = func_0x02600b70(__this_06, (((pSVar7.obj) .klass)._1). element_class), lVar14 == 0)) goto LAB_027242e8;
																										if ((uint)pSVar7.Length <= uVar2) {
		LAB_027242e4:
																											ThrowIndexOutOfRangeException();
																										}
																										pSVar7[lVar13] = __this_06;
																										func_0x026009b8(pSVar7.m_Items + lVar13,__this_06);
																										pSVar15 = System_Int32.ToString((int)&uStack_74);
																										pSVar15 = System_String.Concat("PageMesh",pSVar15);
																										pUVar9 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar9,pSVar15);
																										if (pUVar9 == null) break;
																										UnityEngine_GameObject.set_layer(pUVar9,0x1e);
																										pUVar10 = UnityEngine_GameObject.get_transform(pUVar9);
																										if ((*ppUVar23 == null) || (pUVar11 = UnityEngine_GameObject.get_transform(*ppUVar23), pUVar10 == null)) break;
																										UnityEngine_Transform.SetParent(pUVar10,pUVar11,false);
																										pUVar10 = UnityEngine_GameObject.get_transform(pUVar9);
																										if (pUVar10 == null) break;
																										auVar1._4_8_ = 0;
																										auVar1._0_4_ = (float)(int)-uStack_74 * 10.0;
																										UnityEngine_Transform.set_localPosition(pUVar10,(UnityEngine_Vector3_o) (auVar1 << 0x40));
																										uVar2 = uStack_74;
																										pUVar3 = *ppUVar18;
																										lVar13 = (long)(int)uStack_74;
																										__this_07 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
																										UnityEngine_Mesh.ctor(__this_07);
																										pSVar15 = System_Int32.ToString((int)&uStack_74);
																										pSVar15 = System_String.Concat("BundleTabletPage",pSVar15);
																										if ((__this_07 == null) || (UnityEngine_Object.set_name(__this_07,pSVar15), pUVar3 == null)) break;
																										if ((uint)pUVar3.Length <= uVar2) goto LAB_027242e4;
																										pUVar3[lVar13] = __this_07;
																										func_0x026009b8(pUVar3.m_Items + lVar13,__this_07);
																										pUVar3 = *ppUVar18;
																										if (pUVar3 == null) break;
																										if ((uint)pUVar3.Length <= uStack_74) goto LAB_027242e4;
																										if (pUVar3[(int)uStack_74] == null) break;
																										UnityEngine_Mesh.MarkDynamic(pUVar3[(int)uStack_74]);
																										__this_08 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar9,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
																										pUVar3 = *ppUVar18;
																										if (pUVar3 == null) break;
																										if ((uint)pUVar3.Length <= uStack_74) goto LAB_027242e4;
																										if (__this_08 == null) break;
																										UnityEngine_MeshFilter.set_sharedMesh(__this_08, pUVar3[(int)uStack_74]);
																										uVar2 = uStack_74;
																										pUVar4 = *ppUVar19;
																										lVar13 = (long)(int)uStack_74;
																										pUVar16 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar9,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
																										if (pUVar4 ==  0x0) break;
																										if ((pUVar16 != null) && (lVar14 = func_0x02600b70(pUVar16,(((pUVar4 .obj).klass)._1).element_class), lVar14 == 0)) goto LAB_027242e8;
																										if ((uint)pUVar4.Length <= uVar2) goto LAB_027242e4;
																										pUVar4[lVar13] = pUVar16;
																										func_0x026009b8(pUVar4.m_Items + lVar13,pUVar16);
																										pUVar4 = *ppUVar19;
																										if (pUVar4 ==  0x0) break;
																										if ((uint)pUVar4.Length <= uStack_74) goto LAB_027242e4;
																										if ( pUVar4[(int)uStack_74] == null) break;
																										UnityEngine_Renderer.set_sharedMaterial( pUVar4[(int)uStack_74], uiMaterial);
																										pUVar4 = *ppUVar19;
																										if (pUVar4 ==  0x0) break;
																										if ((uint)pUVar4.Length <= uStack_74) goto LAB_027242e4;
																										Wardraft_CargoPlane_Shop_BundleTabletCanvas.Plain( pUVar4[(int)uStack_74], method_00);
																										pUVar4 = *ppUVar19;
																										if (pUVar4 ==  0x0) break;
																										if ((uint)pUVar4.Length <= uStack_74) goto LAB_027242e4;
																										if ( pUVar4[(int)uStack_74] == null) break;
																										UnityEngine_Renderer.set_forceRenderingOff( pUVar4[(int)uStack_74],true);
																										uStack_74 = uStack_74 + 1;
																										if (2 < (int)uStack_74) {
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
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Dispose()
	{
		uint uVar1;
		Il2CppObject *x;
		bool bVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_array *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_RenderTexture_o *pUVar5;
		long lVar6;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_80;

		SStack_80._dictionary = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._currentValue = 0x0;
		pUVar4 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar2) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Application.get_isPlaying();
			pUVar4 = this.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if (bVar2) {
				UnityEngine_Object.Destroy(pUVar4);
			}
			else {
				UnityEngine_Object.DestroyImmediate(pUVar4);
			}
		}
		lVar6 = 4;
		do {
			pUVar3 = this.meshes;
			if (pUVar3 == null) goto LAB_027246a4;
			if ((ulong)(uint)pUVar3.Length <= lVar6 - 4U) {
		LAB_027246a8:
				ThrowIndexOutOfRangeException();
			}
			pUVar4 = pUVar3[lVar6 + -4];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar2) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Application.get_isPlaying();
				pUVar3 = this.meshes;
				if (pUVar3 == null) goto LAB_027246a4;
				if ((ulong)(uint)pUVar3.Length <= lVar6 - 4U) goto LAB_027246a8;
				pUVar4 = pUVar3[lVar6 + -4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (bVar2) {
					UnityEngine_Object.Destroy(pUVar4);
				}
				else {
					UnityEngine_Object.DestroyImmediate(pUVar4);
				}
			}
			lVar6 = lVar6 + 1;
		} while (lVar6 != 7);
		if ((this.fontMats != null) && (__this_00 = System_Collections_Generic_Dictionary<object,_object>.get_Values( this.fontMats,  Method_System_Collections_Generic_Dictionary<TMP_FontAsset,_Material>_get_Values__), __this_00 != null))
		{
			System_Collections_Generic_Dictionary_ValueCollection<object,_object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<TMP_FontAsset,_Material>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._dictionary = SStack_98._dictionary;
			SStack_80._currentValue = SStack_98._currentValue;
			while (bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<TMP_FontAsset,_Material>_MoveNext__), x = SStack_80._currentValue, bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Application.get_isPlaying();
					uVar1 = (UnityEngine_Object_TypeInfo._2).cctor_finished;
					if (bVar2) {
						if (uVar1 == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(x);
					}
					else {
						if (uVar1 == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.DestroyImmediate(x);
					}
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_object>.Dispose(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<TMP_FontAsset,_Material>_Dispose__);
			pUVar5 = this.Rt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if (this.Rt == null) goto LAB_027246a4;
				UnityEngine_RenderTexture.Release(this.Rt);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Application.get_isPlaying();
				pUVar5 = this.Rt;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if (bVar2) {
					UnityEngine_Object.Destroy(pUVar5);
				}
				else {
					UnityEngine_Object.DestroyImmediate(pUVar5);
				}
			}
			return;
		}
		LAB_027246a4:
		ThrowNullReferenceException();
	}

	private static void Plain(Renderer r)
	{
		if (r != null) {
			UnityEngine_Renderer.set_shadowCastingMode(r,0);
			UnityEngine_Renderer.set_receiveShadows(r,false);
			UnityEngine_Renderer.set_lightProbeUsage(r,0);
			UnityEngine_Renderer.set_reflectionProbeUsage(r,0);
			if (pcRam0000000005e1a278 == (code *)0x0) {
				pcRam0000000005e1a278 = (code *)func_0x026009d0(&UNK_0116fd3f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a278)(r,0);
			return;
		}
		ThrowNullReferenceException();
	}

	private void Snap(TextMeshPro t)
	{
		uint uVar1;
		uint uVar2;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_TextCore_Glyph_o *__this_01;
		bool bVar3;
		UnityEngine_Quaternion_StaticFields *pUVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		long lVar6;
		long lVar7;
		long lVar8;
		long lVar9;
		ulong uVar10;
		long lVar11;
		float fVar12;
		double dVar13;
		float fVar14;
		float fVar15;
		undefined8 uVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_TextCore_GlyphMetrics_o UStack_c8;
		double adStack_b0 [2];
		float fStack_a0;

		adStack_b0[0] = 0.0;
		adStack_b0[1] = 0.0;
		fStack_a0 = 0.0;
		if (t != null) {
			__this_00 = TMPro_TMP_Text.get_rectTransform(t);
			if (*(float *)((long)&t.m_TextStyle + 4) <= this.SnapMaxPx) {
				if (__this_00 == null) goto LAB_02724b00;
				UVar20 = UnityEngine_Transform.get_localRotation(__this_00);
				pUVar4 = UnityEngine_Quaternion_TypeInfo.static_fields;
				if (0.999999 < UVar20.w * (pUVar4.identityQuaternion).w + UVar20.z * (pUVar4.identityQuaternion).z + UVar20.x * (pUVar4.identityQuaternion).x + UVar20.y * (pUVar4.identityQuaternion).y) {
					UVar19 = UnityEngine_Transform.get_localScale(__this_00);
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar12 = UVar19.x - (pUVar5.oneVector).x;
					fVar14 = UVar19.y - (pUVar5.oneVector).y;
					fVar17 = UVar19.z - (pUVar5.oneVector).z;
					if (fVar17 * fVar17 + fVar12 * fVar12 + fVar14 * fVar14 < 9.9999994e-11) {
						lVar11 = *(long *)&(t.m_margin).z;
						UVar19 = UnityEngine_Transform.get_localPosition(__this_00);
						if (lVar11 == 0) goto LAB_02724b00;
						if (0 < *(int *)(lVar11 + 0x18)) {
							bVar3 = false;
							uVar10 = 0;
							do {
								lVar6 = *(long *)(lVar11 + 0x38);
								if (lVar6 == 0) goto LAB_02724b00;
								if (*(uint *)(lVar6 + 0x18) <= uVar10) goto LAB_02724afc;
								lVar6 = lVar6 + uVar10 * 0x178;
								if (((*(long *)(lVar6 + 0x30) != 0) && ((*(byte *)(lVar6 + 0x194) & 1) != 0)) && (__this_01 = *(UnityEngine_TextCore_Glyph_o **)(*(long *)(lVar6 + 0x30) + 0x20), __this_01 != null)) {
									uVar2 = *(uint *)(lVar6 + 0x58);
									uVar1 = *(uint *)(lVar6 + 0x6c);
									fVar17 = *(float *)(lVar6 + 0x140);
									fVar14 = *(float *)(lVar6 + 0x14c);
									fVar18 = *(float *)(lVar6 + 0x160);
									UnityEngine_TextCore_Glyph.get_metrics(&UStack_c8,__this_01);
									adStack_b0[1] = (double)UStack_c8._8_8_;
									adStack_b0[0] = (double)UStack_c8._0_8_;
									fStack_a0 = UStack_c8.m_HorizontalAdvance;
									fVar12 = UnityEngine_TextCore_GlyphMetrics.get_horizontalBearingX(adStack_b0);
									fVar12 = UVar19.x + fVar17 + fVar18 * fVar12;
									dVar13 = (double)func_0x05699b50((double)fVar12,&UStack_c8);
									if (0.0 <= fVar12) {
										if (dVar13 == 0.5) {
											fVar17 = (float)(double)UStack_c8._0_8_ + 1.0;
											goto LAB_02724998;
										}
										fVar18 = (float)(int)(fVar12 + 0.5);
									}
									else if (dVar13 == -0.5) {
										fVar17 = (float)(double)UStack_c8._0_8_ + -1.0;
		LAB_02724998:
										fVar18 = (float)(double)UStack_c8._0_8_;
										if (((long)(double)UStack_c8._0_8_ & 1U) != 0) {
											fVar18 = fVar17;
										}
									}
									else {
										fVar18 = (float)(int)(fVar12 + -0.5);
									}
									fVar14 = UVar19.y + fVar14;
									dVar13 = (double)func_0x05699b50((double)fVar14,&UStack_c8);
									if (0.0 <= fVar14) {
										if (dVar13 == 0.5) {
											fVar17 = (float)(double)UStack_c8._0_8_ + 1.0;
											goto LAB_02724a10;
										}
										fVar15 = (float)(int)(fVar14 + 0.5);
									}
									else if (dVar13 == -0.5) {
										fVar17 = (float)(double)UStack_c8._0_8_ + -1.0;
		LAB_02724a10:
										fVar15 = (float)(double)UStack_c8._0_8_;
										if (((long)(double)UStack_c8._0_8_ & 1U) != 0) {
											fVar15 = fVar17;
										}
									}
									else {
										fVar15 = (float)(int)(fVar14 + -0.5);
									}
									lVar6 = *(long *)(lVar11 + 0x60);
									if (lVar6 == 0) goto LAB_02724b00;
									if (*(uint *)(lVar6 + 0x18) <= uVar2) {
		LAB_02724afc:
										ThrowIndexOutOfRangeException();
									}
									lVar6 = *(long *)(lVar6 + (long)(int)uVar2 * 0x50 + 0x30);
									if (lVar6 == 0) goto LAB_02724b00;
									uVar2 = *(uint *)(lVar6 + 0x18);
									lVar7 = 0;
									lVar8 = (ulong)uVar1 << 0x20;
									do {
										if ((ulong)uVar2 <= (ulong)uVar1 + lVar7) goto LAB_02724afc;
										lVar9 = lVar6 + (lVar8 >> 0x20) * 0xc;
										uVar16 = *(undefined8 *)(lVar9 + 0x20);
										lVar7 = lVar7 + 1;
										lVar8 = lVar8 + 0x100000000;
										*(ulong *)(lVar9 + 0x20) = CONCAT44((fVar15 - fVar14) + (float)((ulong)uVar16 >> 0x20), (fVar18 - fVar12) + (float)uVar16);
									} while (lVar7 != 4);
									bVar3 = true;
								}
								uVar10 = uVar10 + 1;
							} while ((long)uVar10 < (long)*(int *)(lVar11 + 0x18));
							if (bVar3) {
								(*(t.klass.vtable)._108_UpdateVertexData.methodPtr) (t,1,(t.klass.vtable)._108_UpdateVertexData.method);
							}
						}
					}
				}
			}
			return;
		}
		LAB_02724b00:
		ThrowNullReferenceException();
	}

	public void Begin()
	{
		ulonglong uVar1;
		System_Collections_Generic_List_Vector3__array *pSVar2;
		long lVar3;
		ulong uVar4;
		System_Collections_Generic_List_int__o *pSVar5;
		System_Collections_Generic_List_Vector3__o *pSVar6;
		System_Collections_Generic_List_Color__array *pSVar7;
		System_Collections_Generic_List_Color__o *pSVar8;
		System_Collections_Generic_List_int__array *pSVar9;
		undefined1 auVar10 [16];

		auVar10._8_8_ = method;
		auVar10._0_8_ = this;
		pSVar2 = this.vs;
		if (pSVar2 != null) {
			uVar1 = pSVar2.Length;
			lVar3 = 4;
			do {
				uVar4 = lVar3 - 4;
				if ((uint)uVar1 <= uVar4) {
		LAB_02724bf4:
					ThrowIndexOutOfRangeException(auVar10._0_8_,auVar10._8_8_);
				}
				pSVar6 = pSVar2[lVar3 + -4];
				if (pSVar6 == null) break;
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				pSVar7 = this.cs;
				if (pSVar7 == null) break;
				if ((uint)pSVar7.Length <= uVar4) goto LAB_02724bf4;
				pSVar8 = pSVar7[lVar3 + -4];
				if (pSVar8 == null) break;
				pSVar8._size = 0;
				pSVar8._version = pSVar8._version + 1;
				pSVar9 = this.ts;
				if (pSVar9 == null) break;
				if ((uint)pSVar9.Length <= uVar4) goto LAB_02724bf4;
				pSVar5 = pSVar9[lVar3 + -4];
				if (pSVar5 == null) break;
				lVar3 = lVar3 + 1;
				pSVar5._size = 0;
				pSVar5._version = pSVar5._version + 1;
				if (lVar3 == 7) {
					this.textCount = 0;
					this.imageCount = 0;
					this._Layer_k__BackingField = 0;
					this.xf = false;
					return;
				}
			} while( true );
		}
		ThrowNullReferenceException();
	}

	public void Render()
	{
		int iVar1;
		UnityEngine_Renderer_o *pUVar2;
		Il2CppObject *pIVar3;
		TMPro_TextMeshPro_o *t;
		System_Collections_Generic_List_MeshRenderer__o *pSVar4;
		MethodInfo *method_00;
		UnityEngine_Mesh_array *pUVar5;
		System_Collections_Generic_List_Vector3__array *pSVar6;
		System_Collections_Generic_List_Color__array *pSVar7;
		System_Collections_Generic_List_int__array *pSVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_MeshRenderer_array *pUVar10;
		System_Collections_Generic_List_TextMeshPro__o *pSVar11;
		int iVar12;
		ulong uVar13;
		UnityEngine_Mesh_o *__this_00;
		long lVar14;
		uint uVar15;
		undefined8 uVar16;
		float fVar17;
		UnityEngine_Bounds_o UStack_78;

		lVar14 = 4;
		do {
			pUVar5 = this.meshes;
			if (pUVar5 == null) goto LAB_02724fb8;
			uVar15 = (int)lVar14 - 4;
			if ((uint)pUVar5.Length <= uVar15) goto LAB_02724fe0;
			__this_00 = pUVar5[lVar14 + -4];
			if (__this_00 == null) goto LAB_02724fb8;
			UnityEngine_Mesh.Clear(__this_00,false);
			pSVar6 = this.vs;
			if (pSVar6 == null) goto LAB_02724fb8;
			if ((uint)pSVar6.Length <= uVar15) goto LAB_02724fe0;
			UnityEngine_Mesh.SetVertices(__this_00,pSVar6[lVar14 + -4]);
			pSVar7 = this.cs;
			if (pSVar7 == null) goto LAB_02724fb8;
			if ((uint)pSVar7.Length <= uVar15) goto LAB_02724fe0;
			UnityEngine_Mesh.SetColors(__this_00,pSVar7[lVar14 + -4]);
			pSVar8 = this.ts;
			if (pSVar8 == null) goto LAB_02724fb8;
			if ((uint)pSVar8.Length <= uVar15) goto LAB_02724fe0;
			UnityEngine_Mesh.SetTriangles(__this_00,pSVar8[lVar14 + -4],0,false);
			uVar16._0_4_ = this.W;
			uVar16._4_4_ = this.H;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar16 = NEON_scvtf(uVar16,4);
			fVar17 = (float)((ulong)uVar16 >> 0x20);
			UStack_78.m_Extents.x = ((float)uVar16 + (float)uVar16) * 0.5;
			UStack_78.m_Extents.y = (fVar17 + fVar17) * 0.5;
			UStack_78.m_Center.x = (pUVar9.zeroVector).x;
			UStack_78.m_Center.y = (pUVar9.zeroVector).y;
			UStack_78.m_Center.z = (pUVar9.zeroVector).z;
			UStack_78.m_Extents.z = 5.0;
			UnityEngine_Mesh.set_bounds(__this_00,&UStack_78);
			pUVar10 = this.meshR;
			if (pUVar10 == null) goto LAB_02724fb8;
			if ((uint)pUVar10.Length <= uVar15) goto LAB_02724fe0;
			pSVar6 = this.vs;
			if (pSVar6 == null) goto LAB_02724fb8;
			if ((uint)pSVar6.Length <= uVar15) goto LAB_02724fe0;
			if ((pSVar6[lVar14 + -4] == null) || (pUVar10[lVar14 + -4] == null)) goto LAB_02724fb8;
			UnityEngine_Renderer.set_forceRenderingOff(pUVar10[lVar14 + -4], pSVar6[lVar14 + -4]._size == 0);
			lVar14 = lVar14 + 1;
		} while ((int)lVar14 != 7);
		pSVar11 = this.texts;
		if (pSVar11 != null) {
			iVar12 = 0;
			while (iVar12 < pSVar11._size) {
				if (this.textR == null) goto LAB_02724fb8;
				iVar1 = this.textCount;
				pUVar2 =  System_Collections_Generic_List<object>.get_Item(this.textR,iVar12,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
				if (pUVar2 == null) goto LAB_02724fb8;
				UnityEngine_Renderer.set_forceRenderingOff(pUVar2,iVar1 <= iVar12);
				if (iVar12 < iVar1) {
					if ((this.texts == null) || (pIVar3 = System_Collections_Generic_List<object>.get_Item(this.texts,iVar12,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__), pIVar3 == null)) goto LAB_02724fb8;
					(*pIVar3.klass.vtable[0x6a].methodPtr)(pIVar3,0,0,pIVar3.klass.vtable[0x6a].method);
					if (this.SnapText != false) {
						if (this.texts == null) goto LAB_02724fb8;
						method_00 = Method_System_Collections_Generic_List<TextMeshPro>_get_Item__;
						t =  System_Collections_Generic_List<object>.get_Item(this.texts,iVar12,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__);
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Snap(this,t,method_00);
					}
				}
				pSVar11 = this.texts;
				iVar12 = iVar12 + 1;
				if (pSVar11 == null) goto LAB_02724fb8;
			}
			pSVar4 = this.images;
			if (pSVar4 != null) {
				iVar12 = 0;
				goto LAB_02724ea8;
			}
		}
		goto LAB_02724fb8;
		while( true ) {
			pUVar2 =  System_Collections_Generic_List<object>.get_Item(pSVar4,iVar12,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
			if (pUVar2 == null) break;
			UnityEngine_Renderer.set_forceRenderingOff(pUVar2,this.imageCount <= iVar12);
			pSVar4 = this.images;
			iVar12 = iVar12 + 1;
			if (pSVar4 == null) break;
		LAB_02724ea8:
			if (pSVar4._size <= iVar12) {
				if (this.cam != null) {
					UnityEngine_Camera.Render(this.cam);
					uVar13 = 0;
					goto LAB_02724efc;
				}
				break;
			}
		}
		goto LAB_02724fb8;
		LAB_02724efc:
		do {
			pUVar10 = this.meshR;
			if (pUVar10 == null) goto LAB_02724fb8;
			if ((uint)pUVar10.Length <= uVar13) {
		LAB_02724fe0:
				ThrowIndexOutOfRangeException();
			}
			if (pUVar10[uVar13] == null) goto LAB_02724fb8;
			UnityEngine_Renderer.set_forceRenderingOff(pUVar10[uVar13],true);
			uVar13 = uVar13 + 1;
		} while (uVar13 != 3);
		pSVar4 = this.textR;
		if (pSVar4 != null) {
			iVar12 = 0;
			do {
				if (pSVar4._size <= iVar12) {
					pSVar4 = this.images;
					if (pSVar4 != null) {
						iVar12 = 0;
						goto LAB_02724f84;
					}
					break;
				}
				pUVar2 =  System_Collections_Generic_List<object>.get_Item(pSVar4,iVar12,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
				if (pUVar2 == null) break;
				UnityEngine_Renderer.set_forceRenderingOff(pUVar2,true);
				pSVar4 = this.textR;
				iVar12 = iVar12 + 1;
			} while (pSVar4 != null);
		}
		goto LAB_02724fb8;
		while( true ) {
			UnityEngine_Renderer.set_forceRenderingOff(pUVar2,true);
			pSVar4 = this.images;
			iVar12 = iVar12 + 1;
			if (pSVar4 == null) break;
		LAB_02724f84:
			if (pSVar4._size <= iVar12) {
				return;
			}
			pUVar2 =  System_Collections_Generic_List<object>.get_Item(pSVar4,iVar12,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
			if (pUVar2 == null) break;
		}
		LAB_02724fb8:
		ThrowNullReferenceException();
	}

	public void SetTransform(Vector2 centre, float deg, float scale)
	{
		float fStack_18;
		float fStack_14;

		this.xf = true;
		(this.xfC).x = centre.x;
		(this.xfC).y = centre.y;
		this.xfScale = scale;
		this.xfDeg = deg;
		func_0x05699b70(deg * 0.017453292,&fStack_14,&fStack_18);
		this.xfCos = fStack_18;
		this.xfSin = fStack_14;
		return;
	}

	public void ClearTransform()
	{
		this.xf = false;
		return;
	}

	private Vector3 P(float x, float y)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		fVar4 = (float)this.W * 0.5;
		fVar5 = (float)this.H * 0.5;
		fVar1 = x - fVar4;
		fVar3 = fVar5 - y;
		if (this.xf != false) {
			fVar5 = fVar5 - (this.xfC).y;
			fVar4 = (this.xfC).x - fVar4;
			fVar2 = (fVar1 - fVar4) * this.xfScale;
			fVar3 = this.xfScale * (fVar3 - fVar5);
			fVar1 = (fVar4 + fVar2 * this.xfCos) - fVar3 * this.xfSin;
			fVar3 = this.xfCos * fVar3 + fVar5 + fVar2 * this.xfSin;
		}
		UVar6.y = fVar3;
		UVar6.x = fVar1;
		UVar6.z = 0.0;
		return UVar6;
	}

	private void V(float x, float y, Color c)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_Color__o *pSVar3;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Vector3__array *pSVar4;
		UnityEngine_Vector3_array *pUVar5;
		System_Collections_Generic_List_Color__array *pSVar6;
		UnityEngine_Color_array *pUVar7;
		System_Collections_Generic_List_Vector3__o *__this_00;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o item;

		pSVar4 = this.vs;
		if (pSVar4 != null) {
			if ((uint)pSVar4.Length <= (uint)this._Layer_k__BackingField) {
		LAB_0272527c:
				ThrowIndexOutOfRangeException();
			}
			__this_00 = pSVar4[this._Layer_k__BackingField];
			item = Wardraft_CargoPlane_Shop_BundleTabletCanvas.P(this,x,y,method);
			pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (__this_00 != null) {
				pUVar5 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar5 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pUVar5.Length) {
						__this_00._size = uVar1 + 1;
						pUVar5[(int)uVar1].x = item.x;
						pUVar5[(int)uVar1].y = item.y;
						pUVar5[(int)uVar1].z = item.z;
					}
					else {
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					fVar8 = UnityEngine_Mathf.GammaToLinearSpace(c.r);
					fVar9 = UnityEngine_Mathf.GammaToLinearSpace(c.g);
					fVar10 = UnityEngine_Mathf.GammaToLinearSpace(c.b);
					pMVar2 = Method_System_Collections_Generic_List<Color>_Add__;
					pSVar6 = this.cs;
					if (pSVar6 != null) {
						if ((uint)pSVar6.Length <= (uint)this._Layer_k__BackingField) goto LAB_0272527c;
						pSVar3 = pSVar6[this._Layer_k__BackingField];
						if (pSVar3 != null) {
							pUVar7 = pSVar3._items;
							pSVar3._version = pSVar3._version + 1;
							if (pUVar7 != null) {
								uVar1 = pSVar3._size;
								if (uVar1 < (uint)pUVar7.Length) {
									pSVar3._size = uVar1 + 1;
									pUVar7[(int)uVar1].r = fVar8;
									pUVar7[(int)uVar1].g = fVar9;
									pUVar7[(int)uVar1].b = fVar10;
									pUVar7[(int)uVar1].a = c.a;
									return;
								}
								uVar1 = pSVar3._size;
								FUN_035c54b0(pSVar3,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
								pUVar7 = pSVar3._items;
								pSVar3._size = uVar1 + 1;
								if (pUVar7 != null) {
									if (uVar1 < (uint)pUVar7.Length) {
										pUVar7[(int)uVar1].b = fVar10;
										pUVar7[(int)uVar1].a = c.a;
										pUVar7[(int)uVar1].r = fVar8;
										pUVar7[(int)uVar1].g = fVar9;
										return;
									}
									ThrowIndexOutOfRangeException();
								}
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private int get_N()
	{
		System_Collections_Generic_List_Vector3__array *pSVar1;
		undefined1 auVar2 [16];

		auVar2._8_8_ = method;
		auVar2._0_8_ = this;
		pSVar1 = this.vs;
		if (pSVar1 != null) {
			if ((uint)pSVar1.Length <= (uint)this._Layer_k__BackingField) {
				ThrowIndexOutOfRangeException(auVar2._0_8_,auVar2._8_8_);
			}
			if (pSVar1[this._Layer_k__BackingField] != null) {
				return pSVar1[this._Layer_k__BackingField]._size;
			}
		}
		ThrowNullReferenceException();
	}

	private void Tri(int a, int b, int c)
	{
		uint uVar1;
		System_Collections_Generic_List_int__array *pSVar2;
		System_Int32_array *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_int__o *__this_00;

		pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
		pSVar2 = this.ts;
		if (pSVar2 != null) {
			__this_00 = pSVar2[this._Layer_k__BackingField];
			if (__this_00 != null) {
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = b;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,b, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = c;
						return;
					}
					uVar1 = __this_00._size;
					FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar3 = __this_00._items;
					__this_00._size = uVar1 + 1;
					if (pSVar3 != null) {
						if (uVar1 < (uint)pSVar3.Length) {
							pSVar3[(int)uVar1] = c;
							return;
						}
						ThrowIndexOutOfRangeException();
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0272547c:
		ThrowNullReferenceException();
	}

	private void QuadI(int a, int b, int c, int d)
	{
		uint uVar1;
		System_Collections_Generic_List_int__array *pSVar2;
		System_Int32_array *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_int__o *__this_00;

		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,b,c,(ulong)(uint)d);
		pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
		pSVar2 = this.ts;
		if (pSVar2 != null) {
			__this_00 = pSVar2[this._Layer_k__BackingField];
			if (__this_00 != null) {
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = c;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,c, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = d;
						return;
					}
					uVar1 = __this_00._size;
					FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar3 = __this_00._items;
					__this_00._size = uVar1 + 1;
					if (pSVar3 != null) {
						if (uVar1 < (uint)pSVar3.Length) {
							pSVar3[(int)uVar1] = d;
							return;
						}
						ThrowIndexOutOfRangeException();
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0272547c:
		ThrowNullReferenceException();
	}

	public void Rect(float x0, float y0, float x1, float y1, Color c)
	{
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Gradient(this,x0,y0,x1,y1,c,c,method);
		return;
	}

	public void Gradient(float x0, float y0, float x1, float y1, Color top, Color bottom)
	{
		int c;
		uint uVar1;
		int a;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x4;
		System_Collections_Generic_List_int__array *pSVar2;
		System_Int32_array *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_int__o *__this_00;

		if ((x1 <= x0) || (y1 <= y0)) {
			return;
		}
		a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x0,y0,top,method_00);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x1,y0,top,method_01);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x1,y1,bottom,method_02);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x0,y1,bottom,method_03);
		c = a + 2;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + 1,c,in_x4);
		pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
		pSVar2 = this.ts;
		if (pSVar2 != null) {
			__this_00 = pSVar2[this._Layer_k__BackingField];
			if (__this_00 != null) {
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = c;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,c, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a + 3;
						return;
					}
					uVar1 = __this_00._size;
					FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar3 = __this_00._items;
					__this_00._size = uVar1 + 1;
					if (pSVar3 != null) {
						if (uVar1 < (uint)pSVar3.Length) {
							pSVar3[(int)uVar1] = a + 3;
							return;
						}
						ThrowIndexOutOfRangeException();
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0272547c:
		ThrowNullReferenceException();
	}

	public void GradientH(float x0, float y0, float x1, float y1, Color left, Color right)
	{
		int c;
		uint uVar1;
		int a;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x4;
		System_Collections_Generic_List_int__array *pSVar2;
		System_Int32_array *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_int__o *__this_00;

		if ((x1 <= x0) || (y1 <= y0)) {
			return;
		}
		a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x0,y0,left,method_00);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x1,y0,right,method_01);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x1,y1,right,method_02);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x0,y1,left,method_03);
		c = a + 2;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + 1,c,in_x4);
		pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
		pSVar2 = this.ts;
		if (pSVar2 != null) {
			__this_00 = pSVar2[this._Layer_k__BackingField];
			if (__this_00 != null) {
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = c;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,c, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a + 3;
						return;
					}
					uVar1 = __this_00._size;
					FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar3 = __this_00._items;
					__this_00._size = uVar1 + 1;
					if (pSVar3 != null) {
						if (uVar1 < (uint)pSVar3.Length) {
							pSVar3[(int)uVar1] = a + 3;
							return;
						}
						ThrowIndexOutOfRangeException();
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0272547c:
		ThrowNullReferenceException();
	}

	public void Frame(float x0, float y0, float x1, float y1, float th, Color c)
	{
		int c_00;
		uint uVar1;
		int a;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *in_x4;
		System_Collections_Generic_List_int__array *pSVar2;
		System_Int32_array *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_int__o *__this_00;
		float x;
		float y1_00;
		float y0_00;

		y1_00 = y0 + th;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Gradient(this,x0,y0,x1,y1_00,c,c,method);
		y0_00 = y1 - th;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Gradient(this,x0,y0_00,x1,y1,c,c,method_04);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Gradient(this,x0,y1_00,x0 + th,y0_00,c,c,method_05);
		x = x1 - th;
		if ((x1 <= x) || (y0_00 <= y1_00)) {
			return;
		}
		a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method_06);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x,y1_00,c,method_00);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x1,y1_00,c,method_01);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x1,y0_00,c,method_02);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x,y0_00,c,method_03);
		c_00 = a + 2;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + 1,c_00,in_x4);
		pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
		pSVar2 = this.ts;
		if (pSVar2 != null) {
			__this_00 = pSVar2[this._Layer_k__BackingField];
			if (__this_00 != null) {
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = c_00;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,c_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a + 3;
						return;
					}
					uVar1 = __this_00._size;
					FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar3 = __this_00._items;
					__this_00._size = uVar1 + 1;
					if (pSVar3 != null) {
						if (uVar1 < (uint)pSVar3.Length) {
							pSVar3[(int)uVar1] = a + 3;
							return;
						}
						ThrowIndexOutOfRangeException();
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0272547c:
		ThrowNullReferenceException();
	}

	public void Line(float x0, float y0, float x1, float y1, float th, Color c)
	{
		int c_00;
		uint uVar1;
		int a;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x4;
		System_Collections_Generic_List_int__array *pSVar2;
		System_Int32_array *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_int__o *__this_00;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar7 = x1 - x0;
		fVar6 = y1 - y0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		fVar5 = SQRT(fVar7 * fVar7 + fVar6 * fVar6);
		if (fVar5 <= 1e-05) {
			fVar7 = (UnityEngine_Vector2.zeroVector).x;
			fVar6 = (UnityEngine_Vector2.zeroVector).y;
		}
		else {
			fVar7 = fVar7 / fVar5;
			fVar6 = fVar6 / fVar5;
		}
		fVar6 = th * 0.5 * -fVar6;
		fVar7 = th * 0.5 * fVar7;
		a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x0 - fVar6,y0 - fVar7,c,method_00);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x1 - fVar6,y1 - fVar7,c,method_01);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar6 + x1,fVar7 + y1,c,method_02);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar6 + x0,fVar7 + y0,c,method_03);
		c_00 = a + 2;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + 1,c_00,in_x4);
		pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
		pSVar2 = this.ts;
		if (pSVar2 != null) {
			__this_00 = pSVar2[this._Layer_k__BackingField];
			if (__this_00 != null) {
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,a, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = c_00;
						__this_00._version = __this_00._version + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,c_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar3 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar3 == null) goto LAB_0272547c;
					}
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1] = a + 3;
						return;
					}
					uVar1 = __this_00._size;
					FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar3 = __this_00._items;
					__this_00._size = uVar1 + 1;
					if (pSVar3 != null) {
						if (uVar1 < (uint)pSVar3.Length) {
							pSVar3[(int)uVar1] = a + 3;
							return;
						}
						ThrowIndexOutOfRangeException();
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0272547c:
		ThrowNullReferenceException();
	}

	private void RoundedOutline(float x0, float y0, float x1, float y1, float rTop, float rBottom)
	{
		uint uVar1;
		float fVar2;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		UnityEngine_Vector2_array *pUVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		undefined8 unaff_d8;
		float fVar9;
		UnityEngine_Vector2_o item;
		UnityEngine_Vector2_o item_00;

		pSVar4 = this.outline;
		fVar7 = x1 - x0;
		if (y1 - y0 <= x1 - x0) {
			fVar7 = y1 - y0;
		}
		fVar7 = fVar7 * 0.5;
		fVar9 = fVar7;
		if (rTop <= fVar7) {
			fVar9 = rTop;
		}
		pSVar4._size = 0;
		pSVar4._version = pSVar4._version + 1;
		if (rTop < 0.0) {
			fVar9 = 0.0;
		}
		if (rBottom <= fVar7) {
			fVar7 = rBottom;
		}
		if (rBottom < 0.0) {
			fVar7 = 0.0;
		}
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Arc(this,fVar9 + x0,fVar9 + y0,fVar9,180.0,270.0,method);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Arc(this,x1 - fVar9,fVar9 + y0,fVar9,270.0,360.0,method_00);
		fVar9 = y1 - fVar7;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.Arc(this,x1 - fVar7,fVar9,fVar7,0.0,90.0,method_01);
		item_00.x = fVar7 + x0;
		if (fVar7 <= 0.01) {
			iVar6 = 7;
			do {
				pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
				pSVar4 = this.outline;
				if (pSVar4 == null) goto LAB_02725de0;
				pUVar5 = pSVar4._items;
				pSVar4._version = pSVar4._version + 1;
				if (pUVar5 == null) goto LAB_02725de0;
				uVar1 = pSVar4._size;
				if (uVar1 < (uint)pUVar5.Length) {
					pSVar4._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = item_00.x;
					pUVar5[(int)uVar1].y = fVar9;
				}
				else {
					item_00.y = fVar9;
					System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,item_00, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				iVar6 = iVar6 + -1;
			} while (iVar6 != 0);
		}
		else {
			iVar6 = 0;
			do {
				fVar8 = (float)iVar6 / 6.0;
				fVar2 = fVar8;
				if (1.0 < fVar8) {
					fVar2 = 1.0;
				}
				if (fVar8 < 0.0) {
					fVar2 = 0.0;
				}
				pSVar4 = this.outline;
				func_0x05699b70((fVar2 * 90.0 + 90.0) * 0.017453292,&stack0xffffffffffffffdc, &stack0xffffffffffffffd8);
				pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
				if (pSVar4 == null) {
		LAB_02725de0:
					ThrowNullReferenceException();
				}
				pUVar5 = pSVar4._items;
				pSVar4._version = pSVar4._version + 1;
				if (pUVar5 == null) goto LAB_02725de0;
				uVar1 = pSVar4._size;
				item.x = (float)unaff_d8 * fVar7 + item_00.x;
				item.y = (float)((ulong)unaff_d8 >> 0x20) * fVar7 + fVar9;
				if (uVar1 < (uint)pUVar5.Length) {
					pSVar4._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = item.x;
					pUVar5[(int)uVar1].y = item.y;
				}
				else {
					System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,item, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				iVar6 = iVar6 + 1;
			} while (iVar6 != 7);
		}
		return;
	}

	private void Arc(float cx, float cy, float r, float a0, float a1)
	{
		uint uVar1;
		float fVar2;
		MethodInfo *pMVar3;
		UnityEngine_Vector2_array *pUVar4;
		System_Collections_Generic_List_Vector2__o *pSVar5;
		int iVar6;
		float fVar7;
		UnityEngine_Vector2_o item;
		UnityEngine_Vector2_o item_00;
		float fStack_28;
		float fStack_24;

		if (r <= 0.01) {
			iVar6 = 7;
			do {
				pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
				pSVar5 = this.outline;
				if (pSVar5 == null) goto LAB_02725de0;
				pUVar4 = pSVar5._items;
				pSVar5._version = pSVar5._version + 1;
				if (pUVar4 == null) goto LAB_02725de0;
				uVar1 = pSVar5._size;
				if (uVar1 < (uint)pUVar4.Length) {
					pSVar5._size = uVar1 + 1;
					pUVar4[(int)uVar1].x = cx;
					pUVar4[(int)uVar1].y = cy;
				}
				else {
					item_00.y = cy;
					item_00.x = cx;
					System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item_00, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				iVar6 = iVar6 + -1;
			} while (iVar6 != 0);
		}
		else {
			iVar6 = 0;
			do {
				fVar7 = (float)iVar6 / 6.0;
				fVar2 = fVar7;
				if (1.0 < fVar7) {
					fVar2 = 1.0;
				}
				if (fVar7 < 0.0) {
					fVar2 = 0.0;
				}
				pSVar5 = this.outline;
				func_0x05699b70(((a1 - a0) * fVar2 + a0) * 0.017453292,&fStack_24,&fStack_28);
				pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
				if (pSVar5 == null) {
		LAB_02725de0:
					ThrowNullReferenceException();
				}
				pUVar4 = pSVar5._items;
				pSVar5._version = pSVar5._version + 1;
				if (pUVar4 == null) goto LAB_02725de0;
				uVar1 = pSVar5._size;
				item.x = fStack_28 * r + cx;
				item.y = fStack_24 * r + cy;
				if (uVar1 < (uint)pUVar4.Length) {
					pSVar5._size = uVar1 + 1;
					pUVar4[(int)uVar1].x = item.x;
					pUVar4[(int)uVar1].y = item.y;
				}
				else {
					System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				iVar6 = iVar6 + 1;
			} while (iVar6 != 7);
		}
		return;
	}

	public void RRect(float x0, float y0, float x1, float y1, float rTop, float rBottom, Color top, Color bottom)
	{
		bool bVar1;
		int iVar2;
		int a;
		System_Collections_Generic_List_Vector2__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		int iVar3;
		int iVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector2_o UVar7;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;

		if ((x1 <= x0) || (y1 <= y0)) {
			return;
		}
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RoundedOutline(this,x0,y0,x1,y1,rTop,rBottom,method);
		a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method_00);
		c.g = top.g + (bottom.g - top.g) * 0.5;
		c.r = top.r + (bottom.r - top.r) * 0.5;
		c.b = top.b + (bottom.b - top.b) * 0.5;
		c.a = top.a + (bottom.a - top.a) * 0.5;
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,(x0 + x1) * 0.5,(y0 + y1) * 0.5,c,method_01);
		__this_00 = this.outline;
		if (__this_00 != null) {
			iVar4 = 0;
			do {
				iVar3 = __this_00._size;
				if (iVar3 <= iVar4) {
					if (iVar3 < 1) {
						return;
					}
					iVar4 = 1;
					while( true ) {
						iVar2 = 0;
						if (iVar3 != 0) {
							iVar2 = iVar4 / iVar3;
						}
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + iVar4,(iVar4 - iVar2 * iVar3) + a + 1,in_x4);
						if (this.outline == null) break;
						iVar3 = this.outline._size;
						bVar1 = iVar3 <= iVar4;
						iVar4 = iVar4 + 1;
						if (bVar1) {
							return;
						}
					}
					break;
				}
				UVar7 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar4,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
				fVar5 = 0.0;
				if ((y0 != y1) && (fVar6 = (UVar7.y - y0) / (y1 - y0), fVar5 = 0.0, 0.0 <= fVar6)) {
					fVar5 = fVar6;
				}
				if (fVar5 <= 0.0) {
					fVar5 = 0.0;
				}
				c_00.r = top.r + (bottom.r - top.r) * fVar5;
				c_00.g = top.g + (bottom.g - top.g) * fVar5;
				c_00.b = top.b + (bottom.b - top.b) * fVar5;
				c_00.a = top.a + (bottom.a - top.a) * fVar5;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,UVar7.x,UVar7.y,c_00,method_02);
				__this_00 = this.outline;
				iVar4 = iVar4 + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void RRect(float x0, float y0, float x1, float y1, float r, Color c)
	{
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.RRect(this,x0,y0,x1,y1,r,r,c,c,method);
		return;
	}

	public void RRectLine(float x0, float y0, float x1, float y1, float r, float th, Color c)
	{
		int c_00;
		int iVar1;
		int a;
		int iVar2;
		System_Collections_Generic_List_Vector2__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x4;
		System_Collections_Generic_List_Vector2__o *collection;
		int iVar3;
		int iVar4;
		UnityEngine_Vector2_o UVar5;
		UnityEngine_Vector2_o UVar6;

		if ((th + th < x1 - x0) && (th + th < y1 - y0)) {
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.RoundedOutline(this,x0,y0,x1,y1,r,r,method);
			collection = this.outline;
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
			System_Collections_Generic_List<Vector2>.ctor(__this_00,collection, Method_System_Collections_Generic_List<Vector2>__ctor__);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.RoundedOutline(this,x0 + th,y0 + th,x1 - th,y1 - th,r - th,r - th,method_00);
			if ((__this_00 == null) || (this.outline == null)) {
		LAB_027262d8:
				ThrowNullReferenceException();
			}
			iVar2 = this.outline._size;
			iVar4 = __this_00._size;
			if (iVar2 <= __this_00._size) {
				iVar4 = iVar2;
			}
			iVar2 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method_01);
			if (0 < iVar4) {
				iVar3 = 0;
				do {
					UVar5 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					UVar6 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,UVar5.x,UVar6.y,c,method_02);
					if (this.outline == null) goto LAB_027262d8;
					UVar5 = System_Collections_Generic_List<Vector2>.get_Item(this.outline,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					if (this.outline == null) goto LAB_027262d8;
					UVar6 = System_Collections_Generic_List<Vector2>.get_Item(this.outline,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,UVar5.x,UVar6.y,c,method_03);
					iVar3 = iVar3 + 1;
				} while (iVar4 != iVar3);
				if (0 < iVar4) {
					iVar3 = 2;
					do {
						iVar4 = iVar4 + -1;
						iVar1 = 0;
						if (iVar4 != 0) {
							iVar1 = iVar3;
						}
						a = iVar2 + iVar3 + -2;
						c_00 = iVar1 + iVar2 + 1;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,iVar1 + iVar2,c_00,in_x4);
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,c_00,iVar2 + iVar3 + -1,in_x4);
						iVar3 = iVar3 + 2;
					} while (iVar4 != 0);
				}
			}
		}
		return;
	}

	public void Radial(float cx, float cy, float rx, float ry, Color centre, Color edge, Nullable<Rect> clip, int seg = 40)
	{
		int c;
		int iVar1;
		float fVar2;
		bool bVar3;
		int a;
		System_Array_o *array;
		System_Array_o *array_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		ulong uVar4;
		int iVar5;
		int iVar6;
		ulong uVar7;
		int iVar8;
		int iVar9;
		float fVar10;
		float y;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Rect_o UVar14;
		UnityEngine_Color_o c_00;
		float fStack_a8;
		float fStack_a4;

		array = func_0x02600adc(float___TypeInfo,4);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_8EDF8294595E7F0ECC11350450C9255A3C0BE775943EEAE59171375E55A974DF);
		array_00 = func_0x02600adc(float___TypeInfo,4);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array_00, _Field_<PrivateImplementationDetails>_1A67C892721508139867133279A6287C2652C5937BFBBC61F706B86FFB7D51EE);
		a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method_00);
		if (array == null) {
		LAB_027266d0:
			ThrowNullReferenceException();
		}
		uVar4 = *(ulong *)(array + 0x18) & 0xffffffff;
		if (0 < (int)*(ulong *)(array + 0x18)) {
			uVar7 = 0;
			do {
				if (array_00 == null) goto LAB_027266d0;
				if (*(uint *)(array_00 + 0x18) <= uVar7) {
		LAB_027266cc:
					ThrowIndexOutOfRangeException();
				}
				fVar2 = *(float *)(array_00 + uVar7 * 4 + 0x20);
				if (*(float *)(array_00 + uVar7 * 4 + 0x20) < 0.0) {
					fVar2 = 0.0;
				}
				iVar6 = seg;
				if (uVar7 == 0) {
					iVar6 = 1;
				}
				if (0 < iVar6) {
					if (uVar4 <= uVar7) goto LAB_027266cc;
					fVar13 = 0.0;
					iVar9 = 1;
					while( true ) {
						func_0x05699b70(fVar13 / (float)seg,&fStack_a4,&fStack_a8);
						fVar13 = fStack_a8 * rx * *(float *)(array + uVar7 * 4 + 0x20) + cx;
						fVar12 = fStack_a4 * ry * *(float *)(array + uVar7 * 4 + 0x20) + cy;
						method_01 = extraout_x1;
						y = fVar12;
						if (clip.hasValue != false) {
							UVar14 = System_Nullable<Rect>.get_Value(clip,Method_System_Nullable<Rect>_get_Value__);
							y = UVar14.m_YMin;
							fVar10 = UVar14.m_XMin;
							fVar11 = UVar14.m_Width + fVar10;
							if (fVar13 <= fVar11) {
								fVar11 = fVar13;
							}
							bVar3 = fVar13 < fVar10;
							fVar13 = fVar11;
							if (bVar3) {
								fVar13 = fVar10;
							}
							method_01 = extraout_x1_00;
							if ((y <= fVar12) && (y = UVar14.m_Height + y, fVar12 <= y)) {
								y = fVar12;
							}
						}
						c_00.g = centre.g + (edge.g - centre.g) * fVar2;
						c_00.r = centre.r + (edge.r - centre.r) * fVar2;
						c_00.a = centre.a + (edge.a - centre.a) * fVar2;
						c_00.b = centre.b + (edge.b - centre.b) * fVar2;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar13,y,c_00,method_01);
						if (iVar6 == iVar9) break;
						fVar13 = (float)iVar9 * 3.1415927 + (float)iVar9 * 3.1415927;
						iVar9 = iVar9 + 1;
						if (*(uint *)(array + 0x18) <= uVar7) goto LAB_027266cc;
					}
				}
				uVar4 = (ulong)*(uint *)(array + 0x18);
				uVar7 = uVar7 + 1;
			} while ((long)uVar7 < (long)(int)*(uint *)(array + 0x18));
		}
		if (0 < seg) {
			iVar6 = 1;
			do {
				iVar9 = 0;
				if (iVar6 != seg) {
					iVar9 = iVar6;
				}
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + iVar6,iVar9 + a + 1,in_x4);
				iVar6 = iVar6 + 1;
			} while (iVar6 - seg != 1);
			uVar4 = *(ulong *)(array + 0x18);
		}
		if (1 < (int)uVar4 + -1) {
			iVar6 = a + 1;
			iVar9 = 1;
			iVar8 = a;
			do {
				iVar8 = iVar8 + seg;
				if (0 < seg) {
					iVar5 = 1;
					do {
						iVar1 = 0;
						if (iVar5 != seg) {
							iVar1 = iVar5;
						}
						c = iVar1 + iVar6 + iVar9 * seg;
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a + iVar5,iVar1 + iVar6 + (iVar9 + -1) * seg,c,in_x4);
						Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a + iVar5,c,iVar8 + iVar5,in_x4);
						iVar5 = iVar5 + 1;
					} while (iVar5 - seg != 1);
					uVar4 = *(ulong *)(array + 0x18);
				}
				iVar9 = iVar9 + 1;
				a = a + seg;
			} while (iVar9 < (int)uVar4 + -1);
		}
		return;
	}

	public void Disc(float cx, float cy, float r, Color c, int seg = 24)
	{
		int iVar1;
		int a;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		int iVar2;
		float fStack_78;
		float fStack_74;

		a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,(ulong)(uint)seg);
		Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,cx,cy,c,method_00);
		if (0 < seg) {
			iVar2 = 0;
			do {
				func_0x05699b70(((float)iVar2 * 3.1415927 + (float)iVar2 * 3.1415927) / (float)seg,&fStack_74, &fStack_78);
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fStack_78 * r + cx,fStack_74 * r + cy,c,method_01);
				iVar2 = iVar2 + 1;
			} while (seg != iVar2);
			if (0 < seg) {
				iVar2 = 1;
				do {
					iVar1 = 0;
					if (iVar2 != seg) {
						iVar1 = iVar2;
					}
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + iVar2,iVar1 + a + 1,in_x4);
					iVar2 = iVar2 + 1;
				} while (iVar2 - seg != 1);
			}
		}
		return;
	}

	public void Ring(float cx, float cy, float r, float th, Color c, int seg = 32)
	{
		int c_00;
		int iVar1;
		int a;
		uint uVar2;
		float fVar3;
		float fVar4;
		int iVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		MethodInfo *method_02;
		int iVar6;
		float fStack_88;
		float fStack_84;

		method_02 = (ulong)(uint)seg;
		iVar5 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method_02);
		if (0 < seg) {
			iVar6 = 0;
			do {
				func_0x05699b70(((float)iVar6 * 3.1415927 + (float)iVar6 * 3.1415927) / (float)seg,&fStack_84, &fStack_88);
				fVar4 = fStack_84;
				fVar3 = fStack_88;
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fStack_88 * r + cx,fStack_84 * r + cy,c,method_00);
				Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,(r - th) * fVar3 + cx,(r - th) * fVar4 + cy,c,method_01);
				iVar6 = iVar6 + 1;
			} while (seg != iVar6);
			if (0 < seg) {
				iVar6 = 2;
				do {
					uVar2 = (int)method_02 - 1;
					method_02 = (ulong)uVar2;
					iVar1 = 0;
					if (uVar2 != 0) {
						iVar1 = iVar6;
					}
					a = iVar5 + iVar6 + -2;
					c_00 = iVar1 + iVar5 + 1;
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,iVar1 + iVar5,c_00,in_x4);
					Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,c_00,iVar5 + iVar6 + -1,in_x4);
					iVar6 = iVar6 + 2;
				} while (uVar2 != 0);
			}
		}
		return;
	}

	public void Chamfer(float x0, float y0, float x1, float y1, float cut, Color top, Color mid, float midAt, Color bottom)
	{
		ulong uVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		bool bVar5;
		int a;
		long lVar6;
		System_Single_array *array;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_04;
		MethodInfo *in_x4;
		uint uVar7;
		long lVar8;
		ulong uVar9;
		float *pfVar10;
		float fVar11;
		ulong uVar12;
		ulong uVar13;
		ulong uVar14;
		float fVar15;
		ulong uVar16;
		ulong uVar17;
		float fVar18;
		float fVar19;
		float y;
		float fVar20;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;
		float fStack_a0;
		float fStack_9c;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		fStack_9c = bottom.a;
		fStack_a0 = bottom.b;
		fStack_c0 = top.g;
		fStack_c8 = 0.0;
		fStack_c4 = top.r;
		fStack_bc = top.b;
		fStack_b8 = top.a;
		fStack_b4 = mid.r;
		fStack_b0 = mid.g;
		fStack_ac = mid.b;
		fStack_a8 = mid.a;
		fStack_a4 = y0;
		fStack_90 = y1;
		fStack_8c = cut;
		fStack_88 = x0;
		fStack_84 = x1;
		lVar6 = func_0x02600adc(float___TypeInfo,3);
		fVar3 = fStack_a4;
		if (lVar6 != 0) {
			uVar7 = (uint)*(ulong *)(lVar6 + 0x18);
			if ((uVar7 != 0) && (*(float *)(lVar6 + 0x20) = cut, uVar7 != 1)) {
				fVar15 = (fStack_84 - fStack_88) * 0.3;
				*(float *)(lVar6 + 0x24) = fVar15;
				if (2 < uVar7) {
					*(float *)(lVar6 + 0x28) = (fStack_90 - fStack_a4) * 0.45;
					if (1 < (int)uVar7) {
						if (cut <= fVar15) {
							fVar15 = cut;
						}
						cut = fVar15;
						lVar8 = (*(ulong *)(lVar6 + 0x18) & 0xffffffff) - 2;
						if (lVar8 != 0) {
							pfVar10 = (float *)(lVar6 + 0x28);
							do {
								fVar15 = *pfVar10;
								if (cut <= *pfVar10) {
									fVar15 = cut;
								}
								cut = fVar15;
								lVar8 = lVar8 + -1;
								pfVar10 = pfVar10 + 1;
							} while (lVar8 != 0);
						}
					}
					bVar5 = bottom.r < 0.0;
					if (1.0 < bottom.r) {
						bottom.r = 1.0;
					}
					if (bVar5) {
						bottom.r = 0.0;
					}
					fStack_c8 = fStack_a4 + bottom.r * (fStack_90 - fStack_a4);
					fStack_8c = cut;
					array = func_0x02600adc(float___TypeInfo,5);
					if (array == null) goto LAB_02726e0c;
					uVar7 = (uint)array.Length;
					if ((((uVar7 != 0) && (array[0] = fVar3, uVar7 != 1)) && (array[1] = fStack_a4 + fStack_8c, 2 < uVar7)) && ((array[2] = fStack_c8, uVar7 != 3 && (array[3] = fStack_90 - fStack_8c, 4 < uVar7)))) {
						array[4] = fStack_90;
						System_Array.Sort<float>(array,Method_System_Array_Sort<float>__);
						fVar4 = fStack_84;
						fVar15 = fStack_88;
						fVar3 = fStack_a4;
						if (0 < (int)array.Length + -1) {
							fVar19 = fStack_a4 + fStack_8c;
							uVar17 = (ulong)(uint)fVar19;
							uVar9 = array.Length & 0xffffffff;
							fVar18 = fStack_8c + fStack_88;
							uVar13 = (ulong)(uint)fVar18;
							fVar11 = fStack_90 - fStack_8c;
							method_04 = extraout_x1;
							uVar14 = 0;
							do {
								if ((uVar9 <= uVar14) || (uVar1 = uVar14 + 1, uVar9 <= uVar1)) goto LAB_02726e08;
								fVar20 = array[uVar14];
								uVar16 = (ulong)(uint)fVar20;
								y = array[uVar14 + 1];
								if (0.01 <= y - fVar20) {
									a = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method_04);
									uVar14 = (ulong)(uint)fVar18;
									fVar2 = fVar18 - (fVar20 - fVar3);
									if (fVar19 <= fVar20) {
										fVar2 = fVar15;
									}
									uVar12 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.<Chamfer>g__Col_63_0(uVar16,&fStack_c8);
									c.r = (undefined4)uVar12;
									c.g = (undefined4)uVar14;
									c.b = (undefined4)uVar13;
									c.a = (undefined4)uVar17;
									uVar14 = uVar14 & 0xffffffff;
									uVar12 = uVar12 & 0xffffffff;
									uVar9 = uVar16;
									Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar2,fVar20,c,method_00);
									fVar2 = fVar4 - (fVar20 - fVar11);
									if (fVar20 <= fVar11) {
										fVar2 = fVar4;
									}
									uVar13 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.<Chamfer>g__Col_63_0(uVar16,&fStack_c8);
									c_00.r = (undefined4)uVar13;
									c_00.g = (undefined4)uVar9;
									c_00.b = (undefined4)uVar12;
									c_00.a = (undefined4)uVar14;
									uVar9 = uVar9 & 0xffffffff;
									uVar13 = uVar13 & 0xffffffff;
									Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar2,fVar20,c_00,method_01);
									fVar20 = fVar4 - (y - fVar11);
									if (y <= fVar11) {
										fVar20 = fVar4;
									}
									uVar14 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.<Chamfer>g__Col_63_0(y,&fStack_c8);
									c_01.r = (undefined4)uVar14;
									c_01.g = (undefined4)uVar16;
									c_01.b = (undefined4)uVar13;
									c_01.a = (undefined4)uVar9;
									uVar16 = uVar16 & 0xffffffff;
									uVar14 = uVar14 & 0xffffffff;
									Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar20,y,c_01,method_02);
									uVar17 = (ulong)(uint)fVar18;
									fVar20 = fVar18 - (y - fVar3);
									if (fVar19 <= y) {
										fVar20 = fVar15;
									}
									uVar13 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.<Chamfer>g__Col_63_0(y,&fStack_c8);
									c_02.r = (undefined4)uVar13;
									c_02.g = (undefined4)uVar17;
									c_02.b = (undefined4)uVar14;
									c_02.a = (undefined4)uVar16;
									uVar17 = uVar17 & 0xffffffff;
									uVar13 = uVar13 & 0xffffffff;
									Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar20,y,c_02,method_03);
									Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + 1,a + 2,in_x4);
									Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,a,a + 2,a + 3,in_x4);
									uVar9 = (ulong)(uint)array.Length;
									method_04 = extraout_x1_00;
								}
								uVar14 = uVar1;
							} while ((long)uVar1 < (long)((int)uVar9 + -1));
						}
						return;
					}
				}
			}
		LAB_02726e08:
			ThrowIndexOutOfRangeException();
		}
		LAB_02726e0c:
		ThrowNullReferenceException();
	}

	public void ChamferLine(float x0, float y0, float x1, float y1, float cut, float th, Color c)
	{
		uint uVar1;
		int iVar2;
		long lVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x4;
		uint uVar4;
		ulong uVar5;
		long lVar6;
		float *pfVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float x;
		float y;
		undefined1 auVar14 [16];

		lVar3 = func_0x02600adc(float___TypeInfo,3);
		if (lVar3 == 0) {
		LAB_027272e8:
			ThrowNullReferenceException();
		}
		uVar4 = (uint)*(ulong *)(lVar3 + 0x18);
		if ((uVar4 != 0) && (*(float *)(lVar3 + 0x20) = cut, uVar4 != 1)) {
			fVar9 = (x1 - x0) * 0.3;
			*(float *)(lVar3 + 0x24) = fVar9;
			if (2 < uVar4) {
				*(float *)(lVar3 + 0x28) = (y1 - y0) * 0.45;
				fVar13 = cut;
				if (1 < (int)uVar4) {
					fVar13 = fVar9;
					if (cut <= fVar9) {
						fVar13 = cut;
					}
					lVar6 = (*(ulong *)(lVar3 + 0x18) & 0xffffffff) - 2;
					if (lVar6 != 0) {
						pfVar7 = (float *)(lVar3 + 0x28);
						do {
							fVar9 = *pfVar7;
							if (fVar13 <= *pfVar7) {
								fVar9 = fVar13;
							}
							fVar13 = fVar9;
							lVar6 = lVar6 + -1;
							pfVar7 = pfVar7 + 1;
						} while (lVar6 != 0);
					}
				}
				auVar14 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,6);
				method_00 = auVar14._8_8_;
				lVar3 = auVar14._0_8_;
				if (lVar3 == 0) goto LAB_027272e8;
				uVar5 = *(ulong *)(lVar3 + 0x18);
				uVar4 = (uint)uVar5;
				if (uVar4 != 0) {
					*(float *)(lVar3 + 0x20) = fVar13 + x0;
					*(float *)(lVar3 + 0x24) = y0;
					if (uVar4 != 1) {
						*(float *)(lVar3 + 0x28) = x1;
						*(float *)(lVar3 + 0x2c) = y0;
						if (2 < uVar4) {
							*(float *)(lVar3 + 0x30) = x1;
							*(float *)(lVar3 + 0x34) = y1 - fVar13;
							if (uVar4 != 3) {
								*(float *)(lVar3 + 0x38) = x1 - fVar13;
								*(float *)(lVar3 + 0x3c) = y1;
								if (4 < uVar4) {
									*(float *)(lVar3 + 0x40) = x0;
									*(float *)(lVar3 + 0x44) = y1;
									if (uVar4 != 5) {
										*(float *)(lVar3 + 0x48) = x0;
										*(float *)(lVar3 + 0x4c) = fVar13 + y0;
										if (0 < (int)uVar4) {
											uVar8 = 0;
											pfVar7 = (float *)(lVar3 + 0x24);
											do {
												if ((uVar5 & 0xffffffff) <= uVar8) goto LAB_027272e4;
												uVar8 = uVar8 + 1;
												iVar2 = 0;
												uVar4 = (uint)uVar5;
												if (uVar4 != 0) {
													iVar2 = (int)uVar8 / (int)uVar4;
												}
												uVar1 = (int)uVar8 - iVar2 * uVar4;
												if (uVar4 <= uVar1) goto LAB_027272e4;
												lVar6 = lVar3 + (long)(int)uVar1 * 8;
												fVar9 = pfVar7[-1];
												y = *pfVar7;
												x = *(float *)(lVar6 + 0x20);
												fVar13 = *(float *)(lVar6 + 0x24);
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													method_00 = extraout_x1_00;
												}
												fVar10 = x - fVar9;
												fVar11 = fVar13 - y;
												fVar12 = SQRT(fVar10 * fVar10 + fVar11 * fVar11);
												if (fVar12 <= 1e-05) {
													fVar10 = (UnityEngine_Vector2.zeroVector).x;
													fVar11 = (UnityEngine_Vector2.zeroVector).y;
												}
												else {
													fVar10 = fVar10 / fVar12;
													fVar11 = fVar11 / fVar12;
												}
												fVar12 = -fVar10;
												if (0.0 <= ((y0 + y1) * 0.5 - y) * fVar10 - ((x0 + x1) * 0.5 - fVar9) * fVar11) {
													fVar11 = -fVar11;
													fVar12 = fVar10;
												}
												iVar2 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.get_N(this,method_00);
												Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar9,y,c,method_01);
												Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x,fVar13,c,method_02);
												Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,x + fVar11 * th,fVar13 + fVar12 * th,c,method_03);
												Wardraft_CargoPlane_Shop_BundleTabletCanvas.V(this,fVar9 + fVar11 * th,y + fVar12 * th,c,method_04);
												Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,iVar2,iVar2 + 1,iVar2 + 2,in_x4);
												Wardraft_CargoPlane_Shop_BundleTabletCanvas.Tri(this,iVar2,iVar2 + 2,iVar2 + 3,in_x4);
												uVar5 = *(ulong *)(lVar3 + 0x18);
												pfVar7 = pfVar7 + 2;
												method_00 = extraout_x1_02;
											} while ((long)uVar8 < (long)(int)uVar5);
										}
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_027272e4:
		ThrowIndexOutOfRangeException();
	}

	public void Image(Texture tex, Vector4 st, float x0, float y0, float x1, float y1, Color tint)
	{
		int iVar1;
		uint uVar2;
		undefined1 auVar3 [12];
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_Mesh_o *pUVar6;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		System_String_o *pSVar7;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		System_Collections_Generic_List_MeshRenderer__o *__this_04;
		UnityEngine_Component_o *__this_05;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_MeshRenderer_array *pUVar9;
		UnityEngine_Quaternion_StaticFields *pUVar10;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_MaterialPropertyBlock_o **ppUVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar18;
		int iStack_34;

		iStack_34 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(tex,null);
		if (bVar5) {
			return;
		}
		pUVar11 = this.imageMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (y1 <= y0) {
			return;
		}
		if (x1 <= x0) {
			return;
		}
		if (bVar5) {
			return;
		}
		pUVar11 =  Wardraft_CargoPlane_Shop_BundleTabletCanvas.unitQuad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar5) {
			pUVar6 =  UnityEngine_Resources.GetBuiltinResource<object>("Quad.fbx",  Method_UnityEngine_Resources_GetBuiltinResource<Mesh>__);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.unitQuad = pUVar6;
			func_0x026009b8(Wardraft_CargoPlane_Shop_BundleTabletCanvas_TypeInfo.static_fields,pUVar6);
		}
		ppUVar12 = &this.mpb;
		if (*ppUVar12 == null) {
			__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_00);
			*ppUVar12 = __this_00;
			func_0x026009b8(ppUVar12,__this_00);
		}
		if (this.images == null) goto LAB_02727894;
		iVar1 = this.images._size;
		if (iVar1 <= this.imageCount) {
			iStack_34 = iVar1;
			pSVar7 = System_Int32.ToString((int)&iStack_34);
			pSVar7 = System_String.Concat("Img",pSVar7);
			__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_01,pSVar7);
			if (__this_01 == null) goto LAB_02727894;
			UnityEngine_GameObject.set_layer(__this_01,0x1e);
			pUVar8 = UnityEngine_GameObject.get_transform(__this_01);
			if ((this.root == null) || (parent = UnityEngine_GameObject.get_transform(this.root), pUVar8 == null)) goto LAB_02727894;
			UnityEngine_Transform.SetParent(pUVar8,parent,false);
			__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (__this_02 == null) goto LAB_02727894;
			UnityEngine_MeshFilter.set_sharedMesh(__this_02, Wardraft_CargoPlane_Shop_BundleTabletCanvas.unitQuad);
			__this_03 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			if (__this_03 == null) goto LAB_02727894;
			UnityEngine_Renderer.set_sharedMaterial(__this_03,this.imageMat);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Plain(__this_03,method_00);
			UnityEngine_Renderer.set_forceRenderingOff(__this_03,true);
			pMVar4 = Method_System_Collections_Generic_List<MeshRenderer>_Add__;
			__this_04 = this.images;
			if (__this_04 == null) goto LAB_02727894;
			pUVar9 = __this_04._items;
			__this_04._version = __this_04._version + 1;
			if (pUVar9 == null) goto LAB_02727894;
			uVar2 = __this_04._size;
			if (uVar2 < (uint)pUVar9.Length) {
				__this_04._size = uVar2 + 1;
				pUVar9[(int)uVar2] = __this_03;
				func_0x026009b8(pUVar9.m_Items + (int)uVar2,__this_03);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_04,__this_03, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
			}
		}
		if ((this.images != null) && (__this_05 =  System_Collections_Generic_List<object>.get_Item(this.images, this.imageCount,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__), __this_05 != null)) {
			pUVar8 = UnityEngine_Component.get_transform(__this_05);
			UVar17 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.P(this,(x0 + x1) * 0.5,(y0 + y1) * 0.5,method_01);
			if (pUVar8 != null) {
				value.z = (float)-this._Layer_k__BackingField * 10.0 + -1.0 + (float)this.imageCount * -0.01;
				value.x = (float)(int)UVar17._0_8_;
				value.y = (float)(int)((ulong)UVar17._0_8_ >> 0x20);
				UnityEngine_Transform.set_localPosition(pUVar8,value);
				if (this.xf == false) {
					pUVar10 = UnityEngine_Quaternion_TypeInfo.static_fields;
					fVar13 = (pUVar10.identityQuaternion).x;
					fVar14 = (pUVar10.identityQuaternion).y;
					fVar15 = (pUVar10.identityQuaternion).z;
					fVar16 = (pUVar10.identityQuaternion).w;
				}
				else {
					auVar3._4_8_ = 0;
					auVar3._0_4_ = this.xfDeg * 0.017453292;
					UVar18 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar3 << 0x40));
					fVar16 = UVar18.w;
					fVar15 = UVar18.z;
					fVar14 = UVar18.y;
					fVar13 = UVar18.x;
				}
				UVar18.y = fVar14;
				UVar18.x = fVar13;
				UVar18.w = fVar16;
				UVar18.z = fVar15;
				UnityEngine_Transform.set_localRotation(pUVar8,UVar18);
				if (this.xf == false) {
					fVar13 = 1.0;
				}
				else {
					fVar13 = this.xfScale;
				}
				UVar17.y = (y1 - y0) * fVar13;
				UVar17.x = (x1 - x0) * fVar13;
				UVar17.z = 1.0;
				UnityEngine_Transform.set_localScale(pUVar8,UVar17);
				UnityEngine_Renderer.GetPropertyBlock(__this_05,*ppUVar12);
				if (*ppUVar12 != null) {
					UnityEngine_MaterialPropertyBlock.SetTexture(*ppUVar12,"_MainTex",tex);
					if (*ppUVar12 != null) {
						UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar12,"_MainTex_ST",st);
						if (*ppUVar12 != null) {
							UnityEngine_MaterialPropertyBlock.SetColor(*ppUVar12,"_Color",tint);
							UnityEngine_Renderer.SetPropertyBlock(__this_05,this.mpb);
							this.imageCount = this.imageCount + 1;
							return;
						}
					}
				}
			}
		}
		LAB_02727894:
		ThrowNullReferenceException();
	}

	public static Vector4 Cover(Texture tex, float boxAspect)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector4_o UVar8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(tex,null);
		fVar7 = 0.0;
		if (bVar1) {
		LAB_0272796c:
			fVar5 = 1.0;
			fVar7 = 0.0;
		}
		else {
			iVar2 = (*(tex.klass.vtable)._6_get_height.methodPtr) (tex,(tex.klass.vtable)._6_get_height.method);
			if (iVar2 == 0) goto LAB_0272796c;
			iVar2 = (*(tex.klass.vtable)._4_get_width.methodPtr) (tex,(tex.klass.vtable)._4_get_width.method);
			iVar3 = (*(tex.klass.vtable)._6_get_height.methodPtr) (tex,(tex.klass.vtable)._6_get_height.method);
			fVar4 = (float)iVar2 / (float)iVar3;
			if (boxAspect < fVar4) {
				fVar4 = boxAspect / fVar4;
				fVar5 = 1.0;
				fVar6 = (1.0 - fVar4) * 0.5;
				goto LAB_02727974;
			}
			fVar5 = fVar4 / boxAspect;
			fVar7 = (1.0 - fVar5) * 0.5;
		}
		fVar4 = 1.0;
		fVar6 = 0.0;
		LAB_02727974:
		UVar8.y = fVar5;
		UVar8.x = fVar4;
		UVar8.w = fVar7;
		UVar8.z = fVar6;
		return UVar8;
	}

	private Material FontMat(TMP_FontAsset f)
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		System_String_o *pSVar3;
		UnityEngine_Material_o *source;
		UnityEngine_Object_o *pUStack_28;

		pUStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(f,null);
		if (bVar1) {
			return 0x0;
		}
		if (this.fontMats != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.fontMats, f,(Il2CppObject **)&pUStack_28,  Method_System_Collections_Generic_Dictionary<TMP_FontAsset,_Material>_TryGetValue__);
			pUVar2 = pUStack_28;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
				if (!bVar1) {
					return pUStack_28;
				}
			}
			if (f != null) {
				source = f.material;
				pUVar2 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar2,source);
				pSVar3 = UnityEngine_Object.get_name(f);
				pSVar3 = System_String.Concat(pSVar3," (BundleTablet)");
				if (pUVar2 != null) {
					UnityEngine_Object.set_name(pUVar2,pSVar3);
					UnityEngine_Material.set_renderQueue(pUVar2,3000);
					pUStack_28 = pUVar2;
					if (this.fontMats != null) {
						System_Collections_Generic_Dictionary<object,_object>.set_Item(this.fontMats, f,pUVar2,  Method_System_Collections_Generic_Dictionary<TMP_FontAsset,_Material>_set_Item__);
						return pUStack_28;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private TextMeshPro NextText(TMP_FontAsset font)
	{
		uint uVar1;
		bool bVar2;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshPro_o *pTVar4;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Renderer_o *r;
		System_Collections_Generic_List_TextMeshPro__o *__this_03;
		System_Collections_Generic_List_MeshRenderer__o *__this_04;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		MethodInfo *method_00;
		MethodInfo *pMVar5;
		TMPro_TextMeshPro_array *pTVar6;
		UnityEngine_MeshRenderer_array *pUVar7;
		TMPro_TMP_FontAsset_o *x_01;
		int iStack_34;

		if (this.texts == null) goto LAB_02727f98;
		iStack_34 = this.texts._size;
		if (iStack_34 <= this.textCount) {
			pSVar3 = System_Int32.ToString((int)&iStack_34);
			pSVar3 = System_String.Concat("T",pSVar3);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,pSVar3);
			if (__this_00 == null) goto LAB_02727f98;
			UnityEngine_GameObject.set_layer(__this_00,0x1e);
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			if ((this.root == null) || (parent = UnityEngine_GameObject.get_transform(this.root), __this_01 == null)) goto LAB_02727f98;
			UnityEngine_Transform.SetParent(__this_01,parent,false);
			pTVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
			if (pTVar4 == null) goto LAB_02727f98;
			TMPro_TMP_Text.set_richText(pTVar4,false);
			TMPro_TMP_Text.set_isOrthographic(pTVar4,true);
			TMPro_TMP_Text.set_enableAutoSizing(pTVar4,false);
			(*(pTVar4.klass.vtable)._66_set_text.methodPtr) (pTVar4,"",(pTVar4.klass.vtable)._66_set_text.method);
			__this_02 = TMPro_TMP_Text.get_rectTransform(pTVar4);
			if (__this_02 == null) goto LAB_02727f98;
			UnityEngine_RectTransform.set_pivot(__this_02,(UnityEngine_Vector2_o)0x3f0000003f000000);
			r =  UnityEngine_GameObject.GetComponent<object>(__this_00, Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
			Wardraft_CargoPlane_Shop_BundleTabletCanvas.Plain(r,method_00);
			if (r == null) goto LAB_02727f98;
			UnityEngine_Renderer.set_forceRenderingOff(r,true);
			pMVar5 = Method_System_Collections_Generic_List<TextMeshPro>_Add__;
			__this_03 = this.texts;
			if (__this_03 == null) goto LAB_02727f98;
			pTVar6 = __this_03._items;
			__this_03._version = __this_03._version + 1;
			if (pTVar6 == null) goto LAB_02727f98;
			uVar1 = __this_03._size;
			if (uVar1 < (uint)pTVar6.Length) {
				__this_03._size = uVar1 + 1;
				pTVar6[(int)uVar1] = pTVar4;
				func_0x026009b8(pTVar6.m_Items + (int)uVar1,pTVar4);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_03,pTVar4, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
			}
			pMVar5 = Method_System_Collections_Generic_List<MeshRenderer>_Add__;
			__this_04 = this.textR;
			if (__this_04 == null) goto LAB_02727f98;
			pUVar7 = __this_04._items;
			__this_04._version = __this_04._version + 1;
			if (pUVar7 == null) goto LAB_02727f98;
			uVar1 = __this_04._size;
			if (uVar1 < (uint)pUVar7.Length) {
				__this_04._size = uVar1 + 1;
				pUVar7[(int)uVar1] = r;
				func_0x026009b8(pUVar7.m_Items + (int)uVar1,r);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_04,r, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
			}
		}
		iStack_34 = this.textCount;
		this.textCount = iStack_34 + 1;
		if (this.texts != null) {
			pTVar4 =  System_Collections_Generic_List<object>.get_Item(this.texts,iStack_34,  Method_System_Collections_Generic_List<TextMeshPro>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pMVar5 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(font,null);
			if (bVar2) {
				if (pTVar4 == null) goto LAB_02727f98;
				x_01 = pTVar4.m_fontAsset;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar5 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(x_01,font);
				if (bVar2) {
					pMVar5 = 0x0;
					TMPro_TMP_Text.set_font(pTVar4,font);
				}
			}
			x =  Wardraft_CargoPlane_Shop_BundleTabletCanvas.FontMat(this,font,pMVar5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (pTVar4 == null) goto LAB_02727f98;
				x_00 =  (*(pTVar4.klass.vtable)._67_get_fontSharedMaterial.methodPtr) (pTVar4,(pTVar4.klass.vtable)._67_get_fontSharedMaterial.method);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(x_00,x);
				if (bVar2) {
					(*(pTVar4.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar4,x,(pTVar4.klass.vtable)._68_set_fontSharedMaterial.method);
				}
			}
			else if (pTVar4 == null) goto LAB_02727f98;
			TMPro_TMP_Text.set_enableVertexGradient(pTVar4,false);
			TMPro_TMP_Text.set_fontStyle(pTVar4,0);
			return pTVar4;
		}
		LAB_02727f98:
		ThrowNullReferenceException();
	}

	public TextMeshPro Text(string s, TMP_FontAsset font, float size, float x0, float y0, float x1, float y1, Color c, TextAlignmentOptions align, float spacing = 0, bool wrap = False, float lineSpacing = 0)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		TMPro_TextMeshPro_o *__this_00;
		System_String_o *a;
		UnityEngine_RectTransform_o *__this_01;
		MethodInfo *method_00;
		UnityEngine_Quaternion_StaticFields *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar10;
		UnityEngine_Vector2_o UVar11;
		float in_stack_00000010;
		float in_stack_00000018;

		__this_00 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.NextText(this,font,font);
		if (__this_00 != null) {
			a =  (*(__this_00.klass.vtable)._65_get_text.methodPtr) (__this_00,(__this_00.klass.vtable)._65_get_text.method);
			bVar2 = System_String.op_Inequality(a,s);
			if (bVar2) {
				(*(__this_00.klass.vtable)._66_set_text.methodPtr) (__this_00,s,(__this_00.klass.vtable)._66_set_text.method);
			}
			(*(__this_00.klass.vtable)._23_set_color.methodPtr) (c.r,c.g,c.b,c.a,__this_00,(__this_00.klass.vtable)._23_set_color.method);
			TMPro_TMP_Text.set_alignment(__this_00,align);
			TMPro_TMP_Text.set_characterSpacing(__this_00,in_stack_00000010 * 100.0);
			TMPro_TMP_Text.set_lineSpacing(__this_00,in_stack_00000018);
			TMPro_TMP_Text.set_enableWordWrapping(__this_00,wrap);
			TMPro_TMP_Text.set_overflowMode(__this_00,0);
			fVar8 = x1 - x0;
			if (x1 - x0 <= 1.0) {
				fVar8 = 1.0;
			}
			fVar5 = y1 - y0;
			if (y1 - y0 <= 1.0) {
				fVar5 = 1.0;
			}
			TMPro_TMP_Text.set_fontSize(__this_00,size);
			if (wrap) {
				__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
			}
			else {
				UVar11 = TMPro_TMP_Text.GetPreferredValues(__this_00,s,99999.0,99999.0);
				fVar6 = UVar11.x;
				if ((fVar8 < fVar6) && (0.01 < fVar6)) {
					TMPro_TMP_Text.set_fontSize(__this_00,(fVar8 / fVar6) * size);
				}
				__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
				fVar6 = *(float *)((long)&__this_00.m_TextStyle + 4) * 1.6;
				if (fVar5 <= fVar6) {
					fVar5 = fVar6;
				}
			}
			if (__this_01 != null) {
				UVar11.y = fVar5;
				UVar11.x = fVar8;
				UnityEngine_RectTransform.set_sizeDelta(__this_01,UVar11);
				UVar9 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.P(this,(x0 + x1) * 0.5,(y0 + y1) * 0.5,method_00);
				value.z = (float)-this._Layer_k__BackingField * 10.0 + -2.0 + (float)this.textCount * -0.01;
				value.x = (float)(int)UVar9._0_8_;
				value.y = (float)(int)((ulong)UVar9._0_8_ >> 0x20);
				UnityEngine_Transform.set_localPosition(__this_01,value);
				if (this.xf == false) {
					pUVar3 = UnityEngine_Quaternion_TypeInfo.static_fields;
					fVar8 = (pUVar3.identityQuaternion).x;
					fVar5 = (pUVar3.identityQuaternion).y;
					fVar6 = (pUVar3.identityQuaternion).z;
					fVar7 = (pUVar3.identityQuaternion).w;
				}
				else {
					auVar1._4_8_ = 0;
					auVar1._0_4_ = this.xfDeg * 0.017453292;
					UVar10 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x40));
					fVar7 = UVar10.w;
					fVar6 = UVar10.z;
					fVar5 = UVar10.y;
					fVar8 = UVar10.x;
				}
				UVar10.y = fVar5;
				UVar10.x = fVar8;
				UVar10.w = fVar7;
				UVar10.z = fVar6;
				UnityEngine_Transform.set_localRotation(__this_01,UVar10);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				if (this.xf == false) {
					fVar8 = 1.0;
				}
				else {
					fVar8 = this.xfScale;
				}
				UVar9.z = (pUVar4.oneVector).z * fVar8;
				UVar9.y = (pUVar4.oneVector).y * fVar8;
				UVar9.x = (pUVar4.oneVector).x * fVar8;
				UnityEngine_Transform.set_localScale(__this_01,UVar9);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	public float MeasureHeight(string s, TMP_FontAsset font, float size, float width, float spacing = 0, float lineSpacing = 0)
	{
		TMPro_TextMeshPro_o *__this_00;
		UnityEngine_Vector2_o UVar1;

		__this_00 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.NextText(this,font,font);
		this.textCount = this.textCount + -1;
		if (__this_00 != null) {
			TMPro_TMP_Text.set_fontSize(__this_00,size);
			TMPro_TMP_Text.set_characterSpacing(__this_00,spacing * 100.0);
			TMPro_TMP_Text.set_lineSpacing(__this_00,lineSpacing);
			TMPro_TMP_Text.set_enableWordWrapping(__this_00,true);
			UVar1 = TMPro_TMP_Text.GetPreferredValues(__this_00,s,width,99999.0);
			return UVar1.y;
		}
		ThrowNullReferenceException();
	}

	public float MeasureWidth(string s, TMP_FontAsset font, float size, float spacing = 0)
	{
		TMPro_TextMeshPro_o *__this_00;
		TMPro_TextMeshPro_c *pTVar1;
		float fVar2;
		undefined8 uVar3;

		__this_00 = Wardraft_CargoPlane_Shop_BundleTabletCanvas.NextText(this,font,font);
		this.textCount = this.textCount + -1;
		if (__this_00 != null) {
			TMPro_TMP_Text.set_fontSize(__this_00,size);
			TMPro_TMP_Text.set_characterSpacing(__this_00,spacing * 100.0);
			TMPro_TMP_Text.set_enableWordWrapping(__this_00,false);
			*(undefined1 *)((long)&__this_00.m_maxHeight + 1) = 1;
			FUN_052fb140(__this_00,s,0);
			uVar3._0_4_ = (__this_00.m_FXMatrix).m12;
			uVar3._4_4_ = (__this_00.m_FXMatrix).m22;
			(*(__this_00.klass.vtable)._114_SetArraySizes.methodPtr) (__this_00,uVar3,(__this_00.klass.vtable)._114_SetArraySizes.method);
			uVar3 = NEON_rev64(*(undefined8 *)&(__this_00.m_FontWeightStack).m_Count,4);
			*(undefined8 *)((long)&(__this_00.m_FontWeightStack).itemStack + 4) = uVar3;
			pTVar1 = __this_00.klass;
			__this_00.m_wordSpacing = 0.0;
			(__this_00.m_FontWeightStack).m_DefaultItem = 0;
			fVar2 = (float)(*(pTVar1.vtable)._115_CalculatePreferredValues.methodPtr) (0x47c34f80,0x47c34f80,__this_00,&stack0xffffffffffffffdc,0,0, (pTVar1.vtable)._115_CalculatePreferredValues.method);
			FUN_052fc8f4(0x47c34f80,0x47c34f80,__this_00);
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	public static Color Hex(string hex)
	{
		bool bVar1;
		UnityEngine_Color_o UVar2;
		undefined1 auVar3 [16];
		UnityEngine_Color_o UStack_30;

		auVar3._8_8_ = method;
		auVar3._0_8_ = hex;
		UStack_30.r = 0.0;
		UStack_30.g = 0.0;
		UStack_30.b = 0.0;
		UStack_30.a = 0.0;
		if (hex != null) {
			bVar1 = System_String.StartsWith(hex,"#");
			if (!bVar1) {
				hex = System_String.Concat("#",hex);
			}
			bVar1 = UnityEngine_ColorUtility.TryParseHtmlString(hex,&UStack_30);
			if (bVar1) {
			}
			else {
				UStack_30.g = 0.0;
				UStack_30.r = 1.0;
				UStack_30.b = 1.0;
				UStack_30.a = 1.0;
			}
			UVar2.g = UStack_30.g;
			UVar2.r = UStack_30.r;
			UVar2.a = UStack_30.a;
			UVar2.b = UStack_30.b;
			return UVar2;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
	}

	public static Color WithA(Color c, float a)
	{
		UnityEngine_Color_o UVar1;

		UVar1.b = c.b;
		UVar1.a = a;
		UVar1.r = (float)(int)c._0_8_;
		UVar1.g = (float)(int)((ulong)c._0_8_ >> 0x20);
		return UVar1;
	}

	[CompilerGenerated]
	internal static Color <Chamfer>g__Col|63_0(float y, ref BundleTabletCanvas.<>c__DisplayClass63_0 )
	{
		return;
	}

	[CompilerGenerated]
	internal static float <Chamfer>g__XL|63_1(float y, ref BundleTabletCanvas.<>c__DisplayClass63_0 )
	{
		float fVar1;

		fVar1 = (*(float *)(param_2 + 0x3c) + *(float *)(param_2 + 0x40)) - (param_1 - *(float *)(param_2 + 0x24));
		if (*(float *)(param_2 + 0x24) + *(float *)(param_2 + 0x3c) <= param_1) {
			fVar1 = *(float *)(param_2 + 0x40);
		}
		return fVar1;
	}

	[CompilerGenerated]
	internal static float <Chamfer>g__XR|63_2(float y, ref BundleTabletCanvas.<>c__DisplayClass63_0 )
	{
		float fVar1;
		float fVar2;

		fVar2 = *(float *)(param_2 + 0x38) - *(float *)(param_2 + 0x3c);
		fVar1 = *(float *)(param_2 + 0x44) - (param_1 - fVar2);
		if (param_1 <= fVar2) {
			fVar1 = *(float *)(param_2 + 0x44);
		}
		return fVar1;
	}
}

