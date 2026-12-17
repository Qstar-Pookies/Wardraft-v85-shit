// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class MatchHud : MonoBehaviour // TypeDefIndex: 511
{
	// Fields
	private const float Distance = 2.1;
	private const float PlateW = 0.4;
	private const float PlateH = 0.36;
	private const float Pop = 1.12;
	private const float GoHold = 1.25;
	private const float GoFade = 0.35;
	private Transform root; // 0x20
	private Transform numberT; // 0x28
	private TextMeshPro number; // 0x30
	private TextMeshPro caption; // 0x38
	private TextMeshPro tagText; // 0x40
	private MeshRenderer[] plates; // 0x48
	private MaterialPropertyBlock mpb; // 0x50
	private readonly HeadFollow follow; // 0x58
	private int shown; // 0x60
	private float shownAt; // 0x64
	private bool shownEnd; // 0x68
	private MatchPhase lastPhase; // 0x69
	private float goUntil; // 0x6C
	private bool goIsEnd; // 0x70
	private float plateAlpha; // 0x74
	private static readonly int ColorId; // 0x0
	private static Material clean; // 0x8

	// Methods

	private void Start()
	{
		uint uVar1;
		UnityEngine_Color_o color;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_MeshRenderer_o *pUVar6;
		Wardraft_Combat_DeathScreenSettings_o *pWVar7;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		TMPro_TextMeshPro_o *pTVar10;
		UnityEngine_Material_o *pUVar11;
		MethodInfo *pMVar12;
		long lVar13;
		System_String_o *pSVar14;
		System_Object_array *pSVar15;
		UnityEngine_MeshRenderer_array *pUVar16;
		long lVar17;
		undefined8 *puVar18;
		undefined8 uVar19;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		ulong uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		UnityEngine_MeshRenderer_array **ppUVar23;
		UnityEngine_Transform_o **ppUVar24;
		UnityEngine_Transform_o *__this_01;
		TMPro_TextMeshPro_o **ppTVar25;
		UnityEngine_Transform_o **ppUVar26;
		Il2CppObject *pIVar27;
		ulong uVar28;
		float extraout_s0;
		float fVar29;
		undefined1 auVar30 [16];
		UnityEngine_Color_o UVar31;
		UnityEngine_MeshRenderer_o *pUStack_78;
		UnityEngine_MeshRenderer_o *pUStack_68;

		pUStack_68 = 0x0;
		pUStack_78 = 0x0;
		pWVar7 = Wardraft_Combat_DeathScreenSettings.Get();
		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		func_0x026009b8(&this.mpb,__this_00);
		pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar8,"[MatchHud]");
		if (pUVar8 != null) {
			pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
			ppUVar24 = &this.root;
			*ppUVar24 = pUVar9;
			func_0x026009b8(ppUVar24,pUVar9);
			__this_01 = *ppUVar24;
			pUVar9 = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,pUVar9,false);
				pUVar9 = *ppUVar24;
				if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchUi.Panel(pUVar9,0.4,0.36,0xfde,&pUStack_68,&pUStack_78,in_x4);
				if (pWVar7 != null) {
					uVar21 = (pWVar7.subColor).b;
					uVar2 = (pWVar7.subColor).r;
					uVar3 = (pWVar7.subColor).g;
					UVar31.g = (float)uVar3;
					UVar31.r = (float)uVar2;
					UVar31.b = (float)uVar21;
					UVar31.a = (pWVar7.subColor).a;
					pTVar10 = Wardraft_Match_MatchUi.Text(this.root,"Caption", (UnityEngine_Vector3_o)(ZEXT412(0x3e0a3d71) << 0x20), (UnityEngine_Vector2_o)0x3d23d70a3eae147b,pWVar7.footerSize * 1.1, pWVar7.footerSize * 0.7,UVar31,0x202,true,0xfe2,in_x5);
					ppTVar25 = &this.caption;
					*ppTVar25 = pTVar10;
					func_0x026009b8(ppTVar25,pTVar10);
					if (*ppTVar25 != null) {
						TMPro_TMP_Text.set_characterSpacing(*ppTVar25,6.0);
						pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar8,"NumberPivot");
						if (pUVar8 != null) {
							pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
							ppUVar26 = &this.numberT;
							*ppUVar26 = pUVar9;
							func_0x026009b8(ppUVar26,pUVar9);
							if (*ppUVar26 != null) {
								UnityEngine_Transform.SetParent(*ppUVar26,*ppUVar24,false);
								if (*ppUVar26 != null) {
									UnityEngine_Transform.set_localPosition(*ppUVar26,(UnityEngine_Vector3_o)(ZEXT412(0xbba3d70a) << 0x20));
									pUVar9 = *ppUVar26;
									uVar22 = (pWVar7.countdownColor).b;
									uVar4 = (pWVar7.countdownColor).r;
									uVar5 = (pWVar7.countdownColor).g;
									color.g = (float)uVar5;
									color.r = (float)uVar4;
									color.b = (float)uVar22;
									color.a = (pWVar7.countdownColor).a;
									pTVar10 = Wardraft_Match_MatchUi.Text(pUVar9,"Number", UnityEngine_Vector3.zeroVector, (UnityEngine_Vector2_o)0x3e2db6db3e9b6db7,1.35,0.6,color,0x202, false,0xfe2,in_x5);
									ppTVar25 = &this.number;
									*ppTVar25 = pTVar10;
									func_0x026009b8(ppTVar25,pTVar10);
									pTVar10 = *ppTVar25;
									if (pTVar10 != null) {
										auVar30 = (*(pTVar10.klass.vtable)._67_get_fontSharedMaterial.methodPtr) (pTVar10,(pTVar10.klass.vtable)._67_get_fontSharedMaterial. method);
										pMVar12 = auVar30._8_8_;
										if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Match_MatchHud_TypeInfo);
											pMVar12 = extraout_x1;
										}
										pUVar11 = Wardraft_Match_MatchHud.CleanMaterial(auVar30._0_8_,pMVar12);
										pMVar12 =  (*(pTVar10.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar10,pUVar11, (pTVar10.klass.vtable)._68_set_fontSharedMaterial.method);
										pUVar9 = this.root;
										fVar29 = pWVar7.footerSize;
										UVar31 = Wardraft_Match_MatchUi.get_Dim(pMVar12);
										pTVar10 = Wardraft_Match_MatchUi.Text(pUVar9,"Tag", (UnityEngine_Vector3_o)(ZEXT412(0xbe0f5c2a) << 0x20), (UnityEngine_Vector2_o)0x3d0f5c293e4ccccd,fVar29 * 0.95, fVar29 * 0.6,UVar31,0x202,false,0xfe2,in_x5);
										ppTVar25 = &this.tagText;
										*ppTVar25 = pTVar10;
										func_0x026009b8(ppTVar25,pTVar10);
										if (*ppTVar25 != null) {
											TMPro_TMP_Text.set_characterSpacing(*ppTVar25,6.0);
											lVar13 = func_0x02600adc(string___TypeInfo,2);
											if (lVar13 != 0) {
												if (*(int *)(lVar13 + 0x18) != 0) {
													*(undefined8 *)(lVar13 + 0x20) = "DRAFT ZONE";
													func_0x026009b8((undefined8 *)(lVar13 + 0x20));
													if (1 < *(uint *)(lVar13 + 0x18)) {
														*(undefined8 *)(lVar13 + 0x28) = "DEATHMATCH";
														pMVar12 = func_0x026009b8((undefined8 *)(lVar13 + 0x28));
														if ((int)*(ulong *)(lVar13 + 0x18) < 1) {
															fVar29 = 0.0;
														}
														else {
															uVar28 = 0;
															uVar20 = *(ulong *)(lVar13 + 0x18) & 0xffffffff;
															fVar29 = 0.0;
															do {
																if (uVar20 <= uVar28) goto LAB_027f423c;
																pTVar10 = *ppTVar25;
																if (pTVar10 == null) goto LAB_027f4238;
																(*(pTVar10.klass.vtable)._66_set_text.methodPtr) (pTVar10,*(undefined8 *)(lVar13 + 0x20 + uVar28 * 8), (pTVar10.klass.vtable)._66_set_text.method);
																pTVar10 = *ppTVar25;
																if (pTVar10 == null) goto LAB_027f4238;
																(*(pTVar10.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar10,0,0, (pTVar10.klass.vtable)._106_ForceMeshUpdate.method);
																pTVar10 = *ppTVar25;
																if (pTVar10 == null) goto LAB_027f4238;
																pMVar12 =  (*(pTVar10.klass.vtable)._84_get_preferredWidth.methodPtr) (pTVar10,(pTVar10.klass.vtable). _84_get_preferredWidth.method);
																uVar20 = (ulong)*(uint *)(lVar13 + 0x18);
																uVar28 = uVar28 + 1;
																if (fVar29 <= extraout_s0) {
																	fVar29 = extraout_s0;
																}
															} while ((long)uVar28 < (long)(int)*(uint *)(lVar13 + 0x18));
														}
														pTVar10 = *ppTVar25;
														pSVar14 = Wardraft_Match_ModeNames.get_Current(pMVar12);
														if (pTVar10 != null) {
															(*(pTVar10.klass.vtable)._66_set_text.methodPtr) (pTVar10,pSVar14,(pTVar10.klass.vtable)._66_set_text.method);
															pUVar8 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
															UnityEngine_GameObject.ctor(pUVar8,"Lines");
															if ((pUVar8 != null) && (pUVar9 = UnityEngine_GameObject.get_transform(pUVar8), pUVar9 != null)) {
																pMVar12 = 0x0;
																UnityEngine_Transform.SetParent(pUVar9,*ppUVar24,false);
																fVar29 = (float)NEON_fminnm(fVar29,0x3e4ccccd);
																if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Match_MatchUi.AccentLines(pUVar9,-0.14000002,fVar29 * 0.5 + 0.02,0.06,0xfe0,pMVar12);
																pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar9, 

																										Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
																if (pSVar15 != null) {
																	pUVar16 =  func_0x02600adc(UnityEngine_MeshRenderer___TypeInfo, (int)pSVar15.Length + 2);
																	ppUVar23 = &this.plates;
																	*ppUVar23 = pUVar16;
																	func_0x026009b8(ppUVar23,pUVar16);
																	pUVar6 = pUStack_68;
																	pUVar16 = *ppUVar23;
																	if (pUVar16 != null) {
																		if ((pUStack_68 != null) && (lVar13 = func_0x02600b70(pUStack_68, (((pUVar16.obj).klass)._1). element_class), lVar13 == 0)) {
		LAB_027f4240:
																			uVar19 = func_0x02600cac();
																			FUN_02600b5c(uVar19,0);
																		}
																		if ((int)pUVar16.Length == 0) goto LAB_027f423c;
																		pUVar16[0] = pUVar6;
																		func_0x026009b8(pUVar16.m_Items,pUVar6);
																		pUVar6 = pUStack_78;
																		pUVar16 = *ppUVar23;
																		if (pUVar16 != null) {
																			if ((pUStack_78 != null) && (lVar13 = func_0x02600b70(pUStack_78, (((pUVar16.obj).klass)._1). element_class), lVar13 == 0)) goto LAB_027f4240;
																			if ((uint)pUVar16.Length < 2) goto LAB_027f423c;
																			pUVar16[1] = pUVar6;
																			func_0x026009b8(pUVar16.m_Items + 1,pUVar6);
																			if (0 < (int)pSVar15.Length) {
																				uVar20 = 0;
																				uVar28 = pSVar15.Length & 0xffffffff;
																				lVar13 = 0x200000000;
																				do {
																					if (uVar28 <= uVar20) goto LAB_027f423c;
																					pUVar16 = *ppUVar23;
																					if (pUVar16 == null) goto LAB_027f4238;
																					pIVar27 = pSVar15[uVar20];
																					if ((pIVar27 != null) && (lVar17 = func_0x02600b70(pIVar27,(((pUVar16.obj).klass) ._1).element_class), lVar17 == 0)) goto LAB_027f4240;
																					if ((ulong)(uint)pUVar16.Length <= uVar20 + 2) goto LAB_027f423c;
																					puVar18 = (undefined8 *) ((long)pUVar16.m_Items + (lVar13 >> 0x1d));
																					*puVar18 = pIVar27;
																					func_0x026009b8(puVar18,pIVar27);
																					uVar1 = (uint)pSVar15.Length;
																					uVar28 = (ulong)uVar1;
																					uVar20 = uVar20 + 1;
																					lVar13 = lVar13 + 0x100000000;
																				} while ((long)uVar20 < (long)(int)uVar1);
																			}
																			if ((*ppUVar24 != null) && (pUVar8 = UnityEngine_Component.get_gameObject(*ppUVar24), pUVar8 != null)) {
																				UnityEngine_GameObject.SetActive(pUVar8,false);
																				return;
																			}
																		}
																	}
																}
															}
														}
														goto LAB_027f4238;
													}
												}
		LAB_027f423c:
												ThrowIndexOutOfRangeException();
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
		LAB_027f4238:
		ThrowNullReferenceException();
	}

	private void Build()
	{
		uint uVar1;
		UnityEngine_Color_o color;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_MeshRenderer_o *pUVar6;
		Wardraft_Combat_DeathScreenSettings_o *pWVar7;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		TMPro_TextMeshPro_o *pTVar10;
		UnityEngine_Material_o *pUVar11;
		MethodInfo *pMVar12;
		long lVar13;
		System_String_o *pSVar14;
		System_Object_array *pSVar15;
		UnityEngine_MeshRenderer_array *pUVar16;
		long lVar17;
		undefined8 *puVar18;
		undefined8 uVar19;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		ulong uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		UnityEngine_MeshRenderer_array **ppUVar23;
		UnityEngine_Transform_o **ppUVar24;
		UnityEngine_Transform_o *__this_01;
		TMPro_TextMeshPro_o **ppTVar25;
		UnityEngine_Transform_o **ppUVar26;
		Il2CppObject *pIVar27;
		ulong uVar28;
		float extraout_s0;
		float fVar29;
		UnityEngine_Color_o UVar30;
		undefined1 auVar31 [16];
		UnityEngine_MeshRenderer_o *pUStack_78;
		UnityEngine_MeshRenderer_o *pUStack_68;

		pUStack_68 = 0x0;
		pUStack_78 = 0x0;
		pWVar7 = Wardraft_Combat_DeathScreenSettings.Get();
		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		func_0x026009b8(&this.mpb,__this_00);
		pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar8,"[MatchHud]");
		if (pUVar8 != null) {
			pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
			ppUVar24 = &this.root;
			*ppUVar24 = pUVar9;
			func_0x026009b8(ppUVar24,pUVar9);
			__this_01 = *ppUVar24;
			pUVar9 = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,pUVar9,false);
				pUVar9 = *ppUVar24;
				if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchUi.Panel(pUVar9,0.4,0.36,0xfde,&pUStack_68,&pUStack_78,in_x4);
				if (pWVar7 != null) {
					uVar21 = (pWVar7.subColor).b;
					uVar2 = (pWVar7.subColor).r;
					uVar3 = (pWVar7.subColor).g;
					UVar30.g = (float)uVar3;
					UVar30.r = (float)uVar2;
					UVar30.b = (float)uVar21;
					UVar30.a = (pWVar7.subColor).a;
					pTVar10 = Wardraft_Match_MatchUi.Text(this.root,"Caption", (UnityEngine_Vector3_o)(ZEXT412(0x3e0a3d71) << 0x20), (UnityEngine_Vector2_o)0x3d23d70a3eae147b,pWVar7.footerSize * 1.1, pWVar7.footerSize * 0.7,UVar30,0x202,true,0xfe2,in_x5);
					ppTVar25 = &this.caption;
					*ppTVar25 = pTVar10;
					func_0x026009b8(ppTVar25,pTVar10);
					if (*ppTVar25 != null) {
						TMPro_TMP_Text.set_characterSpacing(*ppTVar25,6.0);
						pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar8,"NumberPivot");
						if (pUVar8 != null) {
							pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
							ppUVar26 = &this.numberT;
							*ppUVar26 = pUVar9;
							func_0x026009b8(ppUVar26,pUVar9);
							if (*ppUVar26 != null) {
								UnityEngine_Transform.SetParent(*ppUVar26,*ppUVar24,false);
								if (*ppUVar26 != null) {
									UnityEngine_Transform.set_localPosition(*ppUVar26,(UnityEngine_Vector3_o)(ZEXT412(0xbba3d70a) << 0x20));
									pUVar9 = *ppUVar26;
									uVar22 = (pWVar7.countdownColor).b;
									uVar4 = (pWVar7.countdownColor).r;
									uVar5 = (pWVar7.countdownColor).g;
									color.g = (float)uVar5;
									color.r = (float)uVar4;
									color.b = (float)uVar22;
									color.a = (pWVar7.countdownColor).a;
									pTVar10 = Wardraft_Match_MatchUi.Text(pUVar9,"Number", UnityEngine_Vector3.zeroVector, (UnityEngine_Vector2_o)0x3e2db6db3e9b6db7,1.35,0.6,color,0x202, false,0xfe2,in_x5);
									ppTVar25 = &this.number;
									*ppTVar25 = pTVar10;
									func_0x026009b8(ppTVar25,pTVar10);
									pTVar10 = *ppTVar25;
									if (pTVar10 != null) {
										auVar31 = (*(pTVar10.klass.vtable)._67_get_fontSharedMaterial.methodPtr) (pTVar10,(pTVar10.klass.vtable)._67_get_fontSharedMaterial. method);
										pMVar12 = auVar31._8_8_;
										if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Match_MatchHud_TypeInfo);
											pMVar12 = extraout_x1;
										}
										pUVar11 = Wardraft_Match_MatchHud.CleanMaterial(auVar31._0_8_,pMVar12);
										pMVar12 =  (*(pTVar10.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar10,pUVar11, (pTVar10.klass.vtable)._68_set_fontSharedMaterial.method);
										pUVar9 = this.root;
										fVar29 = pWVar7.footerSize;
										UVar30 = Wardraft_Match_MatchUi.get_Dim(pMVar12);
										pTVar10 = Wardraft_Match_MatchUi.Text(pUVar9,"Tag", (UnityEngine_Vector3_o)(ZEXT412(0xbe0f5c2a) << 0x20), (UnityEngine_Vector2_o)0x3d0f5c293e4ccccd,fVar29 * 0.95, fVar29 * 0.6,UVar30,0x202,false,0xfe2,in_x5);
										ppTVar25 = &this.tagText;
										*ppTVar25 = pTVar10;
										func_0x026009b8(ppTVar25,pTVar10);
										if (*ppTVar25 != null) {
											TMPro_TMP_Text.set_characterSpacing(*ppTVar25,6.0);
											lVar13 = func_0x02600adc(string___TypeInfo,2);
											if (lVar13 != 0) {
												if (*(int *)(lVar13 + 0x18) != 0) {
													*(undefined8 *)(lVar13 + 0x20) = "DRAFT ZONE";
													func_0x026009b8((undefined8 *)(lVar13 + 0x20));
													if (1 < *(uint *)(lVar13 + 0x18)) {
														*(undefined8 *)(lVar13 + 0x28) = "DEATHMATCH";
														pMVar12 = func_0x026009b8((undefined8 *)(lVar13 + 0x28));
														if ((int)*(ulong *)(lVar13 + 0x18) < 1) {
															fVar29 = 0.0;
														}
														else {
															uVar28 = 0;
															uVar20 = *(ulong *)(lVar13 + 0x18) & 0xffffffff;
															fVar29 = 0.0;
															do {
																if (uVar20 <= uVar28) goto LAB_027f423c;
																pTVar10 = *ppTVar25;
																if (pTVar10 == null) goto LAB_027f4238;
																(*(pTVar10.klass.vtable)._66_set_text.methodPtr) (pTVar10,*(undefined8 *)(lVar13 + 0x20 + uVar28 * 8), (pTVar10.klass.vtable)._66_set_text.method);
																pTVar10 = *ppTVar25;
																if (pTVar10 == null) goto LAB_027f4238;
																(*(pTVar10.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar10,0,0, (pTVar10.klass.vtable)._106_ForceMeshUpdate.method);
																pTVar10 = *ppTVar25;
																if (pTVar10 == null) goto LAB_027f4238;
																pMVar12 =  (*(pTVar10.klass.vtable)._84_get_preferredWidth.methodPtr) (pTVar10,(pTVar10.klass.vtable). _84_get_preferredWidth.method);
																uVar20 = (ulong)*(uint *)(lVar13 + 0x18);
																uVar28 = uVar28 + 1;
																if (fVar29 <= extraout_s0) {
																	fVar29 = extraout_s0;
																}
															} while ((long)uVar28 < (long)(int)*(uint *)(lVar13 + 0x18));
														}
														pTVar10 = *ppTVar25;
														pSVar14 = Wardraft_Match_ModeNames.get_Current(pMVar12);
														if (pTVar10 != null) {
															(*(pTVar10.klass.vtable)._66_set_text.methodPtr) (pTVar10,pSVar14,(pTVar10.klass.vtable)._66_set_text.method);
															pUVar8 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
															UnityEngine_GameObject.ctor(pUVar8,"Lines");
															if ((pUVar8 != null) && (pUVar9 = UnityEngine_GameObject.get_transform(pUVar8), pUVar9 != null)) {
																pMVar12 = 0x0;
																UnityEngine_Transform.SetParent(pUVar9,*ppUVar24,false);
																fVar29 = (float)NEON_fminnm(fVar29,0x3e4ccccd);
																if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Match_MatchUi.AccentLines(pUVar9,-0.14000002,fVar29 * 0.5 + 0.02,0.06,0xfe0,pMVar12);
																pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar9, 

																										Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
																if (pSVar15 != null) {
																	pUVar16 =  func_0x02600adc(UnityEngine_MeshRenderer___TypeInfo, (int)pSVar15.Length + 2);
																	ppUVar23 = &this.plates;
																	*ppUVar23 = pUVar16;
																	func_0x026009b8(ppUVar23,pUVar16);
																	pUVar6 = pUStack_68;
																	pUVar16 = *ppUVar23;
																	if (pUVar16 != null) {
																		if ((pUStack_68 != null) && (lVar13 = func_0x02600b70(pUStack_68, (((pUVar16.obj).klass)._1). element_class), lVar13 == 0)) {
		LAB_027f4240:
																			uVar19 = func_0x02600cac();
																			FUN_02600b5c(uVar19,0);
																		}
																		if ((int)pUVar16.Length == 0) goto LAB_027f423c;
																		pUVar16[0] = pUVar6;
																		func_0x026009b8(pUVar16.m_Items,pUVar6);
																		pUVar6 = pUStack_78;
																		pUVar16 = *ppUVar23;
																		if (pUVar16 != null) {
																			if ((pUStack_78 != null) && (lVar13 = func_0x02600b70(pUStack_78, (((pUVar16.obj).klass)._1). element_class), lVar13 == 0)) goto LAB_027f4240;
																			if ((uint)pUVar16.Length < 2) goto LAB_027f423c;
																			pUVar16[1] = pUVar6;
																			func_0x026009b8(pUVar16.m_Items + 1,pUVar6);
																			if (0 < (int)pSVar15.Length) {
																				uVar20 = 0;
																				uVar28 = pSVar15.Length & 0xffffffff;
																				lVar13 = 0x200000000;
																				do {
																					if (uVar28 <= uVar20) goto LAB_027f423c;
																					pUVar16 = *ppUVar23;
																					if (pUVar16 == null) goto LAB_027f4238;
																					pIVar27 = pSVar15[uVar20];
																					if ((pIVar27 != null) && (lVar17 = func_0x02600b70(pIVar27,(((pUVar16.obj).klass) ._1).element_class), lVar17 == 0)) goto LAB_027f4240;
																					if ((ulong)(uint)pUVar16.Length <= uVar20 + 2) goto LAB_027f423c;
																					puVar18 = (undefined8 *) ((long)pUVar16.m_Items + (lVar13 >> 0x1d));
																					*puVar18 = pIVar27;
																					func_0x026009b8(puVar18,pIVar27);
																					uVar1 = (uint)pSVar15.Length;
																					uVar28 = (ulong)uVar1;
																					uVar20 = uVar20 + 1;
																					lVar13 = lVar13 + 0x100000000;
																				} while ((long)uVar20 < (long)(int)uVar1);
																			}
																			if ((*ppUVar24 != null) && (pUVar8 = UnityEngine_Component.get_gameObject(*ppUVar24), pUVar8 != null)) {
																				UnityEngine_GameObject.SetActive(pUVar8,false);
																				return;
																			}
																		}
																	}
																}
															}
														}
														goto LAB_027f4238;
													}
												}
		LAB_027f423c:
												ThrowIndexOutOfRangeException();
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
		LAB_027f4238:
		ThrowNullReferenceException();
	}

	private static Material CleanMaterial(Material src)
	{
		bool bVar1;
		int value;
		System_String_o *pSVar2;
		UnityEngine_Material_o **ppUVar3;
		UnityEngine_Material_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Object_o *pUVar5;

		if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchHud_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar5 = Wardraft_Match_MatchHud.clean;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(src,null);
			if (!bVar1) {
				pUVar5 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar5,src);
				if (src == null) {
		LAB_027f4b6c:
					ThrowNullReferenceException();
				}
				pSVar2 = UnityEngine_Object.get_name(src);
				pSVar2 = System_String.Concat(pSVar2,"_NoStroke");
				if (pUVar5 == null) goto LAB_027f4b6c;
				UnityEngine_Object.set_name(pUVar5,pSVar2);
				if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppUVar3 = &Wardraft_Match_MatchHud.clean;
				*ppUVar3 = pUVar5;
				func_0x026009b8(ppUVar3,pUVar5);
				pUVar4 = Wardraft_Match_MatchHud.clean;
				if (pUVar4 == null) goto LAB_027f4b6c;
				bVar1 = UnityEngine_Material.HasProperty(pUVar4,"_UnderlayDilate");
				if (bVar1) {
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Match_MatchHud.clean;
					if (pUVar4 == null) goto LAB_027f4b6c;
					UnityEngine_Material.SetFloat(pUVar4,"_UnderlayDilate",0.0);
				}
				if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Match_MatchHud.clean;
				if (pUVar4 == null) goto LAB_027f4b6c;
				bVar1 = UnityEngine_Material.HasProperty(pUVar4,"_UnderlayOffsetX");
				if (bVar1) {
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Match_MatchHud.clean;
					if (pUVar4 == null) goto LAB_027f4b6c;
					UnityEngine_Material.SetFloat(pUVar4,"_UnderlayOffsetX",0.0);
					pUVar4 = Wardraft_Match_MatchHud.clean;
					if (pUVar4 == null) goto LAB_027f4b6c;
					UnityEngine_Material.SetFloat(pUVar4,"_UnderlayOffsetY",0.0);
				}
				if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Match_MatchHud.clean;
				if (pUVar4 == null) goto LAB_027f4b6c;
				bVar1 = UnityEngine_Material.HasProperty(pUVar4,"_OutlineWidth");
				if (bVar1) {
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Match_MatchHud.clean;
					if (pUVar4 == null) goto LAB_027f4b6c;
					UnityEngine_Material.SetFloat(pUVar4,"_OutlineWidth",0.0);
				}
				if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Match_MatchHud.clean;
				if (pUVar4 == null) goto LAB_027f4b6c;
				bVar1 = UnityEngine_Material.HasProperty(pUVar4,"_OutlineSoftness");
				if (bVar1) {
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Match_MatchHud.clean;
					if (pUVar4 == null) goto LAB_027f4b6c;
					UnityEngine_Material.SetFloat(pUVar4,"_OutlineSoftness",0.0);
				}
				if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Match_MatchHud.clean;
				if (pUVar4 == null) goto LAB_027f4b6c;
				bVar1 = UnityEngine_Material.HasProperty(pUVar4,"_FaceDilate");
				if (bVar1) {
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Match_MatchHud.clean;
					if (pUVar4 == null) goto LAB_027f4b6c;
					UnityEngine_Material.SetFloat(pUVar4,"_FaceDilate",0.0);
				}
				if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Match_MatchHud.clean;
				if (pUVar4 == null) goto LAB_027f4b6c;
				bVar1 = UnityEngine_Material.HasProperty(pUVar4,"_UnderlayColor");
				if (bVar1) {
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Match_MatchHud.clean;
					if (pUVar4 == null) goto LAB_027f4b6c;
					UnityEngine_Material.SetColor(pUVar4,"_UnderlayColor",(UnityEngine_Color_o)ZEXT816(0));
				}
				if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Match_MatchHud.clean;
				value = UnityEngine_Material.get_renderQueue(src);
				if (pUVar4 == null) goto LAB_027f4b6c;
				UnityEngine_Material.set_renderQueue(pUVar4,value);
				goto LAB_027f4b50;
			}
		}
		if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 = Wardraft_Match_MatchHud.clean;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (!bVar1) {
			return src;
		}
		if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		LAB_027f4b50:
		return Wardraft_Match_MatchHud.clean;
	}

	private void LateUpdate()
	{
		System_String_o **ppSVar1;
		byte bVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Match_DeathmatchSettings_o *pWVar5;
		Wardraft_Combat_DeathScreenSettings_o *pWVar6;
		UnityEngine_GameObject_o *pUVar7;
		TMPro_TextMeshPro_o *pTVar8;
		System_String_o *pSVar9;
		System_String_o *method_00;
		Wardraft_Match_MatchUi_c *method_01;
		UnityEngine_Camera_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_MeshRenderer_array *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		Wardraft_Match_HeadFollow_o *__this_00;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		long lVar12;
		System_String_o **ppSVar13;
		UnityEngine_Transform_o *piece;
		Wardraft_Match_MatchDirector_o *__this_02;
		uint uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		undefined8 in_d1;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		undefined8 in_d3;
		undefined4 uVar23;
		float fVar24;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o UVar25;
		ulong uVar18;
		ulong uVar22;

		uVar19 = (undefined4)((ulong)in_d1 >> 0x20);
		uVar23 = (undefined4)((ulong)in_d3 >> 0x20);
		pUVar11 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar3) {
			return;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
		pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (bVar3) {
			if (__this_02 == null) goto LAB_027f558c;
			bVar3 = Wardraft_Match_MatchDirector.get_Running(__this_02);
			if (!bVar3) goto LAB_027f5040;
			bVar2 = __this_02._Phase_k__BackingField;
			if ((bVar2 == 2) && (this.lastPhase == 1)) {
				fVar15 = UnityEngine_Time.get_unscaledTime();
				this.goIsEnd = false;
				this.goUntil = fVar15 + 1.25 + 0.35;
				this.lastPhase = 2;
				fVar15 = Wardraft_Match_MatchDirector.get_SecondsLeft(__this_02);
		LAB_027f4fc8:
				if (pWVar5 == null) goto LAB_027f558c;
				if ((fVar15 <= 0.0) || ((float)pWVar5.finalCountdown < fVar15)) goto LAB_027f55b4;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar20 = 0;
				uVar14 = 0x80000000;
				if ((float)(int)fVar15 != INFINITY) {
					uVar14 = (int)fVar15;
				}
				bVar3 = true;
			}
			else {
				if ((bVar2 == 3) && (this.lastPhase == 2)) {
					fVar15 = UnityEngine_Time.get_unscaledTime();
					this.goIsEnd = true;
					this.goUntil = fVar15 + 1.25 + 0.35;
					this.lastPhase = 3;
					Wardraft_Match_MatchDirector.get_SecondsLeft(__this_02);
				}
				else {
					this.lastPhase = bVar2;
					fVar15 = Wardraft_Match_MatchDirector.get_SecondsLeft(__this_02);
					if (bVar2 == 1) {
						if ((fVar15 <= 3.05) && (0.0 < fVar15)) {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar20 = 0;
							bVar3 = false;
							uVar14 = 0x80000000;
							if ((float)(int)fVar15 != INFINITY) {
								uVar14 = (int)fVar15;
							}
							goto LAB_027f5050;
						}
					}
					else if (bVar2 == 2) goto LAB_027f4fc8;
				}
		LAB_027f55b4:
				fVar15 = UnityEngine_Time.get_unscaledTime();
				uVar20 = 0;
				uVar19 = 0;
				if (this.goUntil <= fVar15) goto LAB_027f504c;
				bVar3 = this.goIsEnd != false;
				uVar14 = 0;
			}
		}
		else {
		LAB_027f5040:
			this.goUntil = -1.0;
		LAB_027f504c:
			uVar20 = uVar19;
			bVar3 = false;
			uVar14 = 0xffffffff;
		}
		LAB_027f5050:
		if ((this.root == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.root), pUVar7 == null)) goto LAB_027f558c;
		bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar7);
		if ((uint)bVar4 != -((int)~uVar14 >> 0x1f)) {
			if ((this.root == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.root), pUVar7 == null)) goto LAB_027f558c;
			UnityEngine_GameObject.SetActive(pUVar7,(bool)((byte)~(byte)(uVar14 >> 0x18) >> 7));
			if (this.follow == null) goto LAB_027f558c;
			Wardraft_Match_HeadFollow.Snap(this.follow);
		}
		if ((int)uVar14 < 0) {
			this.shown = -1;
			return;
		}
		if ((uVar14 != this.shown) || (this.shownEnd != bVar3)) {
			if ((uVar14 == 0) || (this.shown < 0)) {
				if (this.follow == null) goto LAB_027f558c;
				Wardraft_Match_HeadFollow.Snap(this.follow);
			}
			this.shown = uVar14;
			this.shownEnd = bVar3;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			pTVar8 = this.number;
			this.shownAt = fVar15;
			if (uVar14 == 0) {
				if (pTVar8 == null) goto LAB_027f558c;
				ppSVar1 = &"TIME";
				if (bVar3 == false) {
					ppSVar1 = &"GO";
				}
				ppSVar13 = &"MATCH OVER";
				if (bVar3 == false) {
					ppSVar13 = &"FIGHT";
				}
				(*(pTVar8.klass.vtable)._66_set_text.methodPtr) (pTVar8,*ppSVar1,(pTVar8.klass.vtable)._66_set_text.method);
			}
			else {
				if (pTVar8 == null) goto LAB_027f558c;
				TMPro_TMP_Text.SetText(pTVar8,"{0}",(float)(int)uVar14);
				ppSVar13 = &"MATCH ENDS";
				if (bVar3 == false) {
					ppSVar13 = &"MATCH STARTS";
				}
			}
			pTVar8 = this.caption;
			if (pTVar8 == null) goto LAB_027f558c;
			(*(pTVar8.klass.vtable)._66_set_text.methodPtr) (pTVar8,*ppSVar13,(pTVar8.klass.vtable)._66_set_text.method);
			pTVar8 = this.tagText;
			if (pTVar8 == null) goto LAB_027f558c;
			pSVar9 =  (*(pTVar8.klass.vtable)._65_get_text.methodPtr) (pTVar8,(pTVar8.klass.vtable)._65_get_text.method);
			method_00 = Wardraft_Match_ModeNames.get_Current(pSVar9);
			if (pSVar9 != method_00) {
				pTVar8 = this.tagText;
				pSVar9 = Wardraft_Match_ModeNames.get_Current(method_00);
				if (pTVar8 == null) goto LAB_027f558c;
				(*(pTVar8.klass.vtable)._66_set_text.methodPtr) (pTVar8,pSVar9,(pTVar8.klass.vtable)._66_set_text.method);
			}
			pTVar8 = this.number;
			if (uVar14 == 0) {
				if (bVar3 != false) goto LAB_027f5228;
				method_01 = Wardraft_Match_MatchUi_TypeInfo;
				if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
					method_01 = func_0x02600b6c();
				}
				UVar25 = Wardraft_Match_MatchUi.get_Accent(method_01);
				uVar22 = CONCAT44(uVar23,UVar25.a);
				fVar21 = UVar25.b;
				uVar18 = CONCAT44(uVar20,UVar25.g);
				fVar15 = UVar25.r;
			}
			else if ((bVar3 & (int)uVar14 < 4) == 0) {
				if (pWVar6 == null) goto LAB_027f558c;
				fVar15 = (pWVar6.countdownColor).r;
				uVar18 = (ulong)(uint)(pWVar6.countdownColor).g;
				fVar21 = (pWVar6.countdownColor).b;
				uVar22 = (ulong)(uint)(pWVar6.countdownColor).a;
			}
			else {
		LAB_027f5228:
				if (pWVar6 == null) goto LAB_027f558c;
				fVar15 = (pWVar6.accentColor).r;
				uVar18 = (ulong)(uint)(pWVar6.accentColor).g;
				fVar21 = (pWVar6.accentColor).b;
				uVar22 = (ulong)(uint)(pWVar6.accentColor).a;
			}
			if (pTVar8 == null) goto LAB_027f558c;
			(*(pTVar8.klass.vtable)._23_set_color.methodPtr) (fVar15,uVar18,fVar21,uVar22,pTVar8,(pTVar8.klass.vtable)._23_set_color.method);
		}
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			return;
		}
		if (x != null) {
			__this_00 = this.follow;
			piece = this.root;
			pUVar11 = UnityEngine_Component.get_transform(x);
			fVar15 = UnityEngine_Time.get_unscaledDeltaTime();
			if (__this_00 != null) {
				Wardraft_Match_HeadFollow.Place(__this_00,piece,pUVar11,2.1,0.0,-2.0,10.0,3.5,fVar15);
				fVar16 = UnityEngine_Time.get_unscaledTime();
				fVar15 = 1.0;
				fVar16 = fVar16 - this.shownAt;
				fVar17 = fVar16 / 0.2;
				fVar21 = fVar17;
				if (1.0 < fVar17) {
					fVar21 = 1.0;
				}
				fVar21 = 1.0 - fVar21;
				if (fVar17 < 0.0) {
					fVar21 = 1.0;
				}
				fVar21 = 1.0 - fVar21 * fVar21 * fVar21;
				bVar3 = fVar21 < 0.0;
				if (1.0 < fVar21) {
					fVar21 = 1.0;
				}
				fVar17 = fVar16 / 0.08;
				fVar21 = fVar21 * -0.120000005 + 1.12;
				if (bVar3) {
					fVar21 = 1.12;
				}
				fVar24 = fVar17;
				if (1.0 < fVar17) {
					fVar24 = 1.0;
				}
				if (fVar17 < 0.0) {
					fVar24 = 0.0;
				}
				if (this.shown < 1) {
					if (1.25 < fVar16) {
						fVar16 = (fVar16 + -1.25) / 0.35;
						fVar15 = fVar16;
						if (1.0 < fVar16) {
							fVar15 = 1.0;
						}
						fVar15 = 1.0 - fVar15;
						if (fVar16 < 0.0) {
							fVar15 = 1.0;
						}
					}
				}
				else {
					fVar15 = 1.0;
					if (0.72 < fVar16) {
						fVar15 = 1.0;
						fVar16 = (fVar16 + -0.72) * 4.0;
						bVar3 = fVar16 < 0.0;
						if (1.0 < fVar16) {
							fVar16 = 1.0;
						}
						if (bVar3) {
							fVar16 = 0.0;
						}
						if (fVar16 <= 0.0) {
							fVar16 = 0.0;
						}
						fVar24 = fVar24 * (fVar16 * -0.7 + 1.0);
						fVar21 = (fVar16 * -0.04000002 + 1.0) * fVar21;
					}
				}
				if (this.numberT != null) {
					value.y = fVar21;
					value.x = fVar21;
					value.z = 1.0;
					UnityEngine_Transform.set_localScale(this.numberT,value);
					pTVar8 = this.number;
					method_02 = extraout_x1_00;
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_02 = extraout_x1_01;
					}
					Wardraft_Match_MatchHud.SetTextAlpha(pTVar8,fVar15 * fVar24,method_02);
					Wardraft_Match_MatchHud.SetTextAlpha(this.caption,fVar15,method_03);
					Wardraft_Match_MatchHud.SetTextAlpha(this.tagText,fVar15 * 0.75,method_04);
					if (ABS(fVar15 - this.plateAlpha) < 0.004) {
						return;
					}
					this.plateAlpha = fVar15;
					__this_01 = this.mpb;
					if ((Wardraft_Match_MatchHud_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (__this_01 != null) {
						UVar25.a = fVar15;
						UVar25.b = 1.0;
						UVar25.r = 1.0;
						UVar25.g = 1.0;
						UnityEngine_MaterialPropertyBlock.SetColor(__this_01,Wardraft_Match_MatchHud.ColorId,UVar25);
						pUVar10 = this.plates;
						if (pUVar10 != null) {
							lVar12 = 0;
							do {
								uVar14 = (uint)pUVar10.Length;
								if ((int)uVar14 <= (int)(uint)lVar12) {
									return;
								}
								if (pUVar10[lVar12] == null) break;
								UnityEngine_Renderer.SetPropertyBlock(pUVar10[lVar12],this.mpb);
								pUVar10 = this.plates;
								lVar12 = lVar12 + 1;
							} while (pUVar10 != null);
						}
					}
				}
			}
		}
		LAB_027f558c:
		ThrowNullReferenceException();
	}

	private static void SetTextAlpha(TextMeshPro t, float a)
	{
		float in_s3;

		(*(t.klass.vtable)._22_get_color.methodPtr)(t,(t.klass.vtable)._22_get_color.method);
		if (0.004 <= ABS(in_s3 - a)) {
			(*(t.klass.vtable)._23_set_color.methodPtr)(t,(t.klass.vtable)._23_set_color.method);
			return;
		}
		return;
	}

	public void .ctor()
	{
		Wardraft_Match_HeadFollow_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Match_HeadFollow_TypeInfo,method);
		Wardraft_Match_HeadFollow.ctor(__this_00);
		this.follow = __this_00;
		func_0x026009b8(&this.follow,__this_00);
		this.shown = -1;
		this.goUntil = -1.0;
		this.plateAlpha = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Color");
		Wardraft_Match_MatchHud.ColorId = iVar1;
		return;
	}
}

