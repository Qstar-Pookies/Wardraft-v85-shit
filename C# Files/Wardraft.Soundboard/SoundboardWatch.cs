// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class SoundboardWatch.<>c // TypeDefIndex: 192
{
	// Fields
	public static readonly SoundboardWatch.<>c <>9; // 0x0
	public static Func<bool> <>9__0_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Soundboard_SoundboardWatch___c_o *this;
		Wardraft_Soundboard_SoundboardWatch___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Soundboard_SoundboardWatch_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Soundboard_SoundboardWatch_<>c.__9 = this;
		pWVar4 = Wardraft_Soundboard_SoundboardWatch_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal bool <Install>b__0_0()
	{
		char cVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Soundboard_Soundboard_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
			cVar1 = (Wardraft_Soundboard_Soundboard.ForceAvailable).hasValue;
			method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
		}
		else {
			cVar1 = (Wardraft_Soundboard_Soundboard.ForceAvailable).hasValue;
			method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
		}
		if (cVar1 == '\0') {
			bVar2 = Wardraft_Soundboard_Soundboard.get_Owned(method_00);
		}
		else {
			bVar2 = System_Nullable<bool>.get_Value(&Wardraft_Soundboard_Soundboard.ForceAvailable, Method_System_Nullable<bool>_get_Value__);
		}
		if (bVar2) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = UnityEngine_PlayerPrefs.GetInt("wd_sb_mine",1);
			return iVar3 == 1;
		}
		return false;
	}
}

// Namespace: Wardraft.Soundboard
public sealed class SoundboardWatch : MonoBehaviour // TypeDefIndex: 193
{
	// Fields
	[CompilerGenerated]
	private static SoundboardWatch <Instance>k__BackingField; // 0x0
	[CompilerGenerated]
	private bool <Open>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <Presses>k__BackingField; // 0x24
	private const float W = 0.128;
	private const float H = 0.084;
	private const float BW = 0.036;
	private const float BH = 0.025;
	private Transform root; // 0x28
	private MeshRenderer meshR; // 0x30
	private Mesh mesh; // 0x38
	private readonly TextMeshPro[] labels; // 0x40
	private TextMeshPro title; // 0x48
	private AudioSource sfx; // 0x50
	private float k; // 0x58
	private float openedAt; // 0x5C
	private bool armed; // 0x60
	private readonly Vector3[] tips; // 0x68
	private readonly bool[] tipOn; // 0x70
	private readonly bool[] tipLeft; // 0x78
	private readonly bool[,] btnArmed; // 0x80
	private readonly float[] btnDepth; // 0x88
	private readonly float[] btnFlash; // 0x90
	public static Nullable<Vector3> TestTip; // 0x8
	private readonly List<Vector3> v; // 0x98
	private readonly List<Color> c; // 0xA0
	private readonly List<int> t; // 0xA8

	// Properties
	public static SoundboardWatch Instance { get; set; }
	public bool Open { get; set; }
	public float OpenAmount { get; }
	public int Presses { get; set; }

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Soundboard_SoundboardWatch_StaticFields *pWVar4;
		Wardraft_Soundboard_SoundboardWatch_o *pWVar5;

		pWVar5 = Wardraft_Soundboard_SoundboardWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[SoundboardWatch]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<SoundboardWatch>__);
			Wardraft_Soundboard_SoundboardWatch._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_Soundboard_SoundboardWatch_TypeInfo.static_fields;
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
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static SoundboardWatch get_Instance()
	{
		return Wardraft_Soundboard_SoundboardWatch._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(SoundboardWatch value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Soundboard_SoundboardWatch_StaticFields *pWVar4;

		Wardraft_Soundboard_SoundboardWatch._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Soundboard_SoundboardWatch_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public bool get_Open()
	{
		return this._Open_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Open(bool value)
	{
		this._Open_k__BackingField = value;
		return;
	}

	public float get_OpenAmount()
	{
		return this.k;
	}

	[CompilerGenerated]
	public int get_Presses()
	{
		return this._Presses_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Presses(int value)
	{
		this._Presses_k__BackingField = value;
		return;
	}

	public void SetOpen(bool open)
	{
		System_String_o *pSVar1;
		bool bVar2;
		Wardraft_Soundboard_Soundboard_c *method_00;
		UnityEngine_AudioClip_o *x;
		undefined8 *puVar3;
		MethodInfo *method_01;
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

		if (open) {
			method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Soundboard_Soundboard.get_Available(method_00);
			if (!bVar2) {
				return;
			}
		}
		if ((this._Open_k__BackingField != false) != open) {
			this._Open_k__BackingField = open;
			fVar10 = UnityEngine_Time.get_unscaledTime();
			this.openedAt = fVar10;
			Wardraft_Soundboard_SoundboardWatch.Build(this,method_01);
			x_00 = this.sfx;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar2) {
				pUVar8 = this.sfx;
				if (open) {
					x = Wardraft_CargoPlane_HoloSfx.get_PowerUp();
				}
				else {
					x = Wardraft_CargoPlane_HoloSfx.get_PowerDown();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (pcRam0000000005e19730 == (code *)0x0) {
						pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19730)(0x3ecccccd,pUVar8,x);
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
		return;
	}

	private void Build()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		TMPro_TMP_FontAsset_o *font;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_MeshRenderer_o *pUVar5;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Shader_o *shader;
		MethodInfo *method_00;
		Wardraft_Soundboard_SoundboardSettings_o *pWVar6;
		TMPro_TextMeshPro_o *pTVar7;
		System_String_o *pSVar8;
		long lVar9;
		UnityEngine_AudioSource_o *pUVar10;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_String_o **ppSVar12;
		System_String_array *pSVar13;
		UnityEngine_AudioSource_o **ppUVar14;
		UnityEngine_Transform_o **ppUVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_MeshRenderer_o **ppUVar17;
		UnityEngine_Mesh_o **ppUVar18;
		UnityEngine_Renderer_o *__this_02;
		TMPro_TextMeshPro_o **ppTVar19;
		TMPro_TextMeshPro_array *pTVar20;
		UnityEngine_Vector2_o at;
		uint uStack_84;

		ppUVar15 = &this.root;
		pUVar16 = *ppUVar15;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar16,null);
		if (bVar2) {
			return;
		}
		pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar3,"SoundboardHolo");
		if (pUVar3 != null) {
			pUVar16 = UnityEngine_GameObject.get_transform(pUVar3);
			this.root = pUVar16;
			func_0x026009b8(ppUVar15,pUVar16);
			__this_01 = this.root;
			pUVar16 = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,pUVar16,false);
				font = TMPro_TMP_Settings.get_defaultFontAsset();
				pUVar4 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(pUVar4);
				if (pUVar4 != null) {
					UnityEngine_Object.set_name(pUVar4,"SoundboardHolo");
					ppUVar18 = &this.mesh;
					*ppUVar18 = pUVar4;
					func_0x026009b8(ppUVar18,pUVar4);
					pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar3,"Panel");
					if (pUVar3 != null) {
						pUVar5 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						ppUVar17 = &this.meshR;
						*ppUVar17 = pUVar5;
						func_0x026009b8(ppUVar17,pUVar5);
						if ((*ppUVar17 != null) && (pUVar16 = UnityEngine_Component.get_transform(*ppUVar17), pUVar16 != null)) {
							method_01 = 0x0;
							UnityEngine_Transform.SetParent(pUVar16,*ppUVar15,false);
							if ((*ppUVar17 != null) && ((pUVar3 = UnityEngine_Component.get_gameObject(*ppUVar17), pUVar3 != 0x0 && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), __this_00 != null)))) {
								UnityEngine_MeshFilter.set_sharedMesh(__this_00,*ppUVar18);
								__this_02 = *ppUVar17;
								shader = UnityEngine_Shader.Find("Sprites/Default");
								pUVar4 = func_0x02600c80(UnityEngine_Material_TypeInfo);
								UnityEngine_Material.ctor(pUVar4,shader);
								if (pUVar4 != null) {
									UnityEngine_Object.set_name(pUVar4,"SoundboardHolo");
									UnityEngine_Material.set_renderQueue(pUVar4,0xbcc);
									if (__this_02 != null) {
										UnityEngine_Renderer.set_sharedMaterial(__this_02,pUVar4);
										if (*ppUVar17 != null) {
											UnityEngine_Renderer.set_shadowCastingMode(*ppUVar17,0);
											if (*ppUVar17 != null) {
												UnityEngine_Renderer.set_receiveShadows(*ppUVar17,false);
												pWVar6 = Wardraft_Soundboard_SoundboardSettings.Get(method_00);
												pTVar7 = Wardraft_Soundboard_SoundboardWatch.Label(this,"Title", (UnityEngine_Vector2_o)0x3d072b0200000000,0.0062,font, method_01);
												ppTVar19 = &this.title;
												*ppTVar19 = pTVar7;
												func_0x026009b8(ppTVar19,pTVar7);
												pTVar7 = *ppTVar19;
												if (pTVar7 != null) {
													(*(pTVar7.klass.vtable)._66_set_text.methodPtr) (pTVar7,"SOUNDBOARD", (pTVar7.klass.vtable)._66_set_text.method);
													uStack_84 = 0;
													do {
														uVar1 = uStack_84;
														pTVar20 = this.labels;
														pSVar8 = System_Int32.ToString((int)&uStack_84);
														pSVar8 = System_String.Concat("B",pSVar8);
														at.x = (float)(int)(~(((int)uStack_84 / 3) * 3) + uStack_84) * 0.040999997;
														at.y = (float)((int)uStack_84 / 3) * -0.030000001 + -0.004 + 0.012;
														pTVar7 = Wardraft_Soundboard_SoundboardWatch.Label(this,pSVar8,at,0.0085,font,method_01);
														if (pTVar20 == null) goto LAB_029c5f18;
														if ((uint)pTVar20.Length <= uVar1) {
		LAB_029c5f1c:
															ThrowIndexOutOfRangeException();
														}
														pTVar20[(int)uVar1] = pTVar7;
														func_0x026009b8(pTVar20.m_Items + (int)uVar1,pTVar7);
														pTVar20 = this.labels;
														if (pTVar20 == null) goto LAB_029c5f18;
														if ((uint)pTVar20.Length <= uStack_84) goto LAB_029c5f1c;
														if ((pWVar6 == null) || (pSVar13 = pWVar6.labels, pSVar13 == null)) goto LAB_029c5f18;
														uVar1 = (uint)pSVar13.Length;
														pTVar7 = pTVar20[(int)uStack_84];
														ppSVar12 = &"?";
														if ((int)uStack_84 < (int)uVar1) {
															if (uVar1 <= uStack_84) goto LAB_029c5f1c;
															ppSVar12 = pSVar13.m_Items + (int)uStack_84;
														}
														if (pTVar7 == null) goto LAB_029c5f18;
														(*(pTVar7.klass.vtable)._66_set_text.methodPtr) (pTVar7,*ppSVar12,(pTVar7.klass.vtable)._66_set_text.method);
														uStack_84 = uStack_84 + 1;
													} while ((int)uStack_84 < 6);
													if ((*ppUVar15 != null) && (pUVar3 = UnityEngine_Component.get_gameObject(*ppUVar15), pUVar3 != null)) {
														pUVar10 =  UnityEngine_GameObject.AddComponent<object>(pUVar3,

																										Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
														ppUVar14 = &this.sfx;
														*ppUVar14 = pUVar10;
														func_0x026009b8(ppUVar14,pUVar10);
														if (*ppUVar14 != null) {
															UnityEngine_AudioSource.set_playOnAwake(*ppUVar14,false);
															if (*ppUVar14 != null) {
																UnityEngine_AudioSource.set_spatialBlend(*ppUVar14,0.0);
																if (*ppUVar14 != null) {
																	UnityEngine_AudioSource.set_dopplerLevel(*ppUVar14,0.0);
																	pUVar10 = *ppUVar14;
																	if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	Wardraft_Audio_AudioMix.Route(pUVar10,2);
																	if ((*ppUVar15 != null) && (pUVar3 = UnityEngine_Component.get_gameObject(*ppUVar15), pUVar3 != null)) {
																		UnityEngine_GameObject.SetActive(pUVar3,false);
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
		LAB_029c5f18:
		ThrowNullReferenceException();
	}

	private TextMeshPro Label(string n, Vector2 at, float size, TMP_FontAsset font)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		TMPro_TextMeshPro_o *__this_01;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Vector3_o value;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,n);
		if ((__this_00 != null) && (pUVar2 = UnityEngine_GameObject.get_transform(__this_00), pUVar2 != null)) {
			UnityEngine_Transform.SetParent(pUVar2,this.root,false);
			pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar2 != null) {
				value.z = -0.0015;
				value._0_8_ = at;
				UnityEngine_Transform.set_localPosition(pUVar2,value);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(font,null);
				if (bVar1) {
					if (__this_01 == null) goto LAB_029c6148;
					TMPro_TMP_Text.set_font(__this_01,font);
				}
				else if (__this_01 == null) goto LAB_029c6148;
				TMPro_TMP_Text.set_fontSize(__this_01,size * 10.0);
				TMPro_TMP_Text.set_alignment(__this_01,0x202);
				TMPro_TMP_Text.set_enableWordWrapping(__this_01,false);
				(*(__this_01.klass.vtable)._23_set_color.methodPtr) (0x3f333333,0x3f800000,0x3f4ccccd,0x3f800000,__this_01, (__this_01.klass.vtable)._23_set_color.method);
				__this_02 = TMPro_TMP_Text.get_rectTransform(__this_01);
				if (__this_02 != null) {
					UnityEngine_RectTransform.set_sizeDelta(__this_02,(UnityEngine_Vector2_o)0x3ccccccd3d1374bc);
					__this_03 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
					if (__this_03 != null) {
						UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
						UnityEngine_Renderer.set_receiveShadows(__this_03,false);
						return __this_01;
					}
				}
			}
		}
		LAB_029c6148:
		ThrowNullReferenceException();
	}

	public bool ButtonWorld(int b, out Vector3 point, out Vector3 normal)
	{
		float fVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *x;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		point.z = 0.0;
		point.x = 0.0;
		point.y = 0.0;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar3.upVector).y;
		fVar4 = (pUVar3.upVector).z;
		normal.x = (pUVar3.upVector).x;
		normal.y = fVar1;
		normal.z = fVar4;
		x = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return false;
		}
		if ((this.root != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.root), __this_00 != null)) {
			bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
			if (5 < (uint)b) {
				return false;
			}
			if (!bVar2) {
				return false;
			}
			if (this.root != null) {
				UVar5 = UnityEngine_Transform.TransformPoint(this.root, (float)(int)(~(((b & 0xffU) / 3) * 3) + (b & 0xffU)) * 0.040999997, (float)((ulong)(b & 0xffU) / 3) * -0.030000001 + -0.004 + 0.012,0.0);
				point.x = UVar5.x;
				point.y = UVar5.y;
				point.z = UVar5.z;
				if (this.root != null) {
					UVar5 = UnityEngine_Transform.get_forward(this.root);
					normal.x = -UVar5.x;
					normal.y = -UVar5.y;
					normal.z = -UVar5.z;
					return true;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Vector2 Btn(int i)
	{
		UnityEngine_Vector2_o UVar1;

		UVar1.x = (float)(~((i / 3) * 3) + i) * 0.040999997;
		UVar1.y = (float)(i / 3) * -0.030000001 + -0.004 + 0.012;
		return UVar1;
	}

	private void LateUpdate()
	{
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_Color_o col_03;
		UnityEngine_Color_o col_04;
		bool bVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Soundboard_Soundboard_c *pWVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Object_o *__this_00;
		undefined8 *puVar6;
		System_String_o *pSVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar8;
		System_Collections_Generic_List_Vector3__o *pSVar9;
		System_Collections_Generic_List_Color__o *pSVar10;
		System_Collections_Generic_List_int__o *pSVar11;
		System_Single_array *pSVar12;
		System_Single_array *pSVar13;
		TMPro_TextMeshPro_array *pTVar14;
		long lVar15;
		int iVar16;
		int *piVar17;
		Wardraft_Combat_HealthWatch_o *__this_01;
		TMPro_TextMeshPro_o *pTVar18;
		UnityEngine_ILogger_o *pUVar19;
		UnityEngine_Transform_o *pUVar20;
		ulong uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o centre;
		UnityEngine_Vector2_o centre_00;

		__this_01 = Wardraft_Combat_HealthWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (!bVar1) goto LAB_029c6470;
		if (__this_01 == null) goto LAB_029c669c;
		bVar1 = Wardraft_Combat_HealthWatch.get_Shown(__this_01);
		if (bVar1) {
			pUVar20 = __this_01.watch;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar20,null);
			if (!bVar1) goto LAB_029c6470;
			pWVar4 = Wardraft_Soundboard_Soundboard_TypeInfo;
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Soundboard_Soundboard.get_Available(pWVar4);
			if (!bVar1) goto LAB_029c6470;
		}
		else {
		LAB_029c6470:
			if (this._Open_k__BackingField != false) {
				this._Open_k__BackingField = false;
				fVar22 = UnityEngine_Time.get_unscaledTime();
				this.openedAt = fVar22;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Soundboard] closed: the watch is hidden or the soundboard is not available");
			}
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_PlayerReady.get_Frozen();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			if (__this_01 == null) goto LAB_029c669c;
			bVar2 = Wardraft_Combat_HealthWatch.get_Shown(__this_01);
			if (!bVar1 && ((bVar2 ^ 0xffU) & 1) == 0) {
				Wardraft_Soundboard_SoundboardWatch.DetectTap(this,__this_01,pMVar8);
			}
		}
		fVar27 = this.k;
		fVar22 = 0.0;
		if (this._Open_k__BackingField != false) {
			fVar22 = 1.0;
		}
		fVar23 = UnityEngine_Time.get_unscaledDeltaTime();
		fVar23 = fVar23 / 0.18;
		fVar24 = fVar23;
		if (fVar22 - fVar27 < 0.0) {
			fVar24 = -fVar23;
		}
		fVar24 = fVar27 + fVar24;
		if (ABS(fVar22 - fVar27) <= fVar23) {
			fVar24 = fVar22;
		}
		this.k = fVar24;
		pUVar20 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar20,null);
		if (bVar2) {
			return;
		}
		if (this.k <= 0.001) {
		LAB_029c6604:
			bVar2 = false;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (!bVar2) goto LAB_029c6604;
			if (__this_01 == null) goto LAB_029c669c;
			pUVar20 = __this_01.watch;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar20,null);
		}
		if ((this.root == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.root), pUVar5 == null)) {
		LAB_029c669c:
			ThrowNullReferenceException();
		}
		bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar5);
		if (bVar2 != bVar3) {
			if ((this.root == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.root), pUVar5 == null)) goto LAB_029c669c;
			pMVar8 = 0x0;
			UnityEngine_GameObject.SetActive(pUVar5,bVar2);
		}
		if (bVar2 == false) {
			return;
		}
		Wardraft_Soundboard_SoundboardWatch.Place(this,__this_01,pMVar8);
		if (!bVar1) {
			Wardraft_Soundboard_SoundboardWatch.Pokes(this,method_00);
		}
		fVar22 = UnityEngine_Time.get_unscaledTime();
		fVar27 = 1.0;
		if (fVar22 - this.openedAt < 0.25) {
			fVar24 = (float)func_0x05699af0((float)(int)(fVar22 * 40.0) * 12.99);
			fVar27 = 1.0;
			fVar23 = fVar24 * 4375.5 - (float)(int)(fVar24 * 4375.5);
			fVar24 = fVar23;
			if (1.0 < fVar23) {
				fVar24 = 1.0;
			}
			if (fVar23 < 0.0) {
				fVar24 = 0.0;
			}
			if (fVar24 <= 0.3) {
				fVar27 = 0.35;
			}
		}
		fVar24 = this.k;
		pWVar4 = Wardraft_Soundboard_Soundboard_TypeInfo;
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		fVar23 = Wardraft_Soundboard_Soundboard.get_CooldownLeft(pWVar4);
		fVar28 = 0.45;
		pSVar9 = this.v;
		if (fVar23 <= 0.0) {
			fVar28 = 1.0;
		}
		if (pSVar9 != null) {
			pSVar9._size = 0;
			pSVar9._version = pSVar9._version + 1;
			pSVar10 = this.c;
			if (pSVar10 != null) {
				pSVar10._size = 0;
				pSVar10._version = pSVar10._version + 1;
				pSVar11 = this.t;
				if (pSVar11 != null) {
					fVar27 = fVar27 * fVar24;
					pSVar11._size = 0;
					pSVar11._version = pSVar11._version + 1;
					pMVar8 = extraout_x1_00;
					col.b = 0.06;
					col.r = 0.02;
					col.g = 0.1;
					col.a = fVar27 * 0.55;
					Wardraft_Soundboard_SoundboardWatch.Quad(this,UnityEngine_Vector2.zeroVector, (UnityEngine_Vector2_o)0x3dac08313e03126f,0.0005,col,pMVar8);
					pMVar8 = extraout_x1_02;
					fVar23 = 0.0;
					col_00.b = 0.62;
					col_00.r = 0.45;
					col_00.g = 1.0;
					col_00.a = fVar27 * 0.85;
					Wardraft_Soundboard_SoundboardWatch.Frame(this,UnityEngine_Vector2.zeroVector, (UnityEngine_Vector2_o)0x3dac08313e03126f,0.0012,0.0,col_00,pMVar8);
					col_01.b = 0.35;
					col_01.r = 1.0;
					col_01.g = 0.85;
					col_01.a = fVar27;
					Wardraft_Soundboard_SoundboardWatch.Quad(this,(UnityEngine_Vector2_o)0x3d1db22dbd6d9169, (UnityEngine_Vector2_o)0x3ad1b7173c449ba6,-0.0002,col_01,method_01);
					col_02.b = 0.35;
					col_02.r = 1.0;
					col_02.g = 0.85;
					col_02.a = fVar27;
					Wardraft_Soundboard_SoundboardWatch.Quad(this,(UnityEngine_Vector2_o)0x3d1db22d3d6d9169, (UnityEngine_Vector2_o)0x3ad1b7173c449ba6,-0.0002,col_02,method_02);
					uVar21 = 0;
					fVar24 = fVar27 * 0.6 * fVar28;
					pMVar8 = extraout_x1_04;
					do {
						pSVar12 = this.btnFlash;
						if (pSVar12 == null) goto LAB_029c7fa0;
						if ((uint)pSVar12.Length <= uVar21) {
		LAB_029c7fa4:
							ThrowIndexOutOfRangeException();
						}
						pSVar13 = this.btnDepth;
						fVar25 = (fVar22 - pSVar12[uVar21]) / -0.3 + 1.0;
						fVar26 = fVar25;
						if (1.0 < fVar25) {
							fVar26 = 1.0;
						}
						if (fVar25 < 0.0) {
							fVar26 = fVar23;
						}
						if (pSVar13 == null) goto LAB_029c7fa0;
						if ((uint)pSVar13.Length <= uVar21) goto LAB_029c7fa4;
						iVar16 = (int)((uVar21 & 0xffffffff) / 3);
						fVar31 = (float)iVar16 * -0.030000001 + -0.004 + 0.012;
						fVar25 = pSVar13[uVar21] / 0.006;
						bVar1 = fVar25 < 0.0;
						fVar29 = (float)(~((int)((uVar21 & 0xffffffff) / 3) + iVar16 * 2) + (int)uVar21) * 0.040999997;
						if (1.0 < fVar25) {
							fVar25 = 1.0;
						}
						if (bVar1) {
							fVar25 = fVar23;
						}
						fVar30 = fVar25 * 0.002;
						if (fVar26 <= fVar25 * 0.6) {
							fVar26 = fVar25 * 0.6;
						}
						fVar25 = fVar26;
						if (1.0 < fVar26) {
							fVar25 = 1.0;
						}
						if (fVar26 < 0.0) {
							fVar25 = fVar23;
						}
						col_03.g = fVar25 * 0.75 + 0.25;
						col_03.r = fVar25 * 0.45 + 0.05;
						col_03.b = fVar25 * 0.52 + 0.13;
						col_03.a = fVar24 + (fVar27 * 0.85 - fVar24) * fVar25;
						centre.y = fVar31;
						centre.x = fVar29;
						Wardraft_Soundboard_SoundboardWatch.Quad(this,centre,(UnityEngine_Vector2_o)0x3ccccccd3d1374bc,fVar30 + 0.0001,col_03, pMVar8);
						col_04.b = 0.62;
						col_04.r = 0.45;
						col_04.g = 1.0;
						col_04.a = fVar27 * 0.9 * fVar28;
						centre_00.y = fVar31;
						centre_00.x = fVar29;
						Wardraft_Soundboard_SoundboardWatch.Frame(this,centre_00,(UnityEngine_Vector2_o)0x3ccccccd3d1374bc,0.0008, fVar30 + -0.0001,col_04,method_03);
						pTVar14 = this.labels;
						if (pTVar14 == null) goto LAB_029c7fa0;
						if ((uint)pTVar14.Length <= uVar21) goto LAB_029c7fa4;
						pTVar18 = pTVar14[uVar21];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pTVar18,null);
						pMVar8 = extraout_x1_05;
						if (bVar1) {
							pTVar14 = this.labels;
							if (pTVar14 == null) goto LAB_029c7fa0;
							if ((uint)pTVar14.Length <= uVar21) goto LAB_029c7fa4;
							if ((pTVar14[uVar21] == null) || (pUVar20 = TMPro_TextMeshPro.get_transform(pTVar14[uVar21]), pUVar20 == null)) goto LAB_029c7fa0;
							value.z = fVar30 + -0.0015;
							value.y = fVar31;
							value.x = fVar29;
							UnityEngine_Transform.set_localPosition(pUVar20,value);
							pTVar14 = this.labels;
							if (pTVar14 == null) goto LAB_029c7fa0;
							if ((uint)pTVar14.Length <= uVar21) goto LAB_029c7fa4;
							if (pTVar14[uVar21] == null) goto LAB_029c7fa0;
							TMPro_TMP_Text.set_alpha(pTVar14[uVar21],fVar27 * (fVar28 * 0.45 + 0.55));
							pMVar8 = extraout_x1_06;
						}
						uVar21 = uVar21 + 1;
					} while (uVar21 != 6);
					pTVar18 = this.title;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pTVar18,null);
					if (bVar1) {
						if (this.title == null) goto LAB_029c7fa0;
						TMPro_TMP_Text.set_alpha(this.title,fVar27);
					}
					if (this.mesh != null) {
						UnityEngine_Mesh.Clear(this.mesh);
						if (this.mesh != null) {
							UnityEngine_Mesh.SetVertices(this.mesh,this.v);
							if (this.mesh != null) {
								UnityEngine_Mesh.SetColors(this.mesh,this.c);
								if (this.mesh != null) {
									UnityEngine_Mesh.SetTriangles(this.mesh,this.t,0);
									__this_00 = this.mesh;
									if (__this_00 != null) {
										if (pcRam0000000005e1a6f0 == (code *)0x0) {
											pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
										}
										uVar21 = (*pcRam0000000005e1a6f0)(__this_00);
										if ((uVar21 & 1) != 0) {
											if (pcRam0000000005e1a718 == (code *)0x0) {
												pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
											}
											(*pcRam0000000005e1a718)(__this_00,0);
											return;
										}
										pSVar7 = UnityEngine_Object.get_name(__this_00);
										pSVar7 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar7);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar19 = UnityEngine_Debug.s_Logger;
										lVar15 = *(long *)pUVar19;
										uVar21 = (ulong)*(ushort *)(lVar15 + 0x12e);
										if (uVar21 != 0) {
											piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
											do {
												if (*(UnityEngine_ILogger_c **)(piVar17 + -2) == UnityEngine_ILogger_TypeInfo)
												{
													puVar6 = (undefined8 *)(lVar15 + (long)(*piVar17 + 3) * 0x10 + 0x138);
													goto LAB_054392a0;
												}
												uVar21 = uVar21 - 1;
												piVar17 = piVar17 + 4;
											} while (uVar21 != 0);
										}
										puVar6 = (undefined8 *)func_0x025e35b8(pUVar19,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
										(*(code *)*puVar6)(pUVar19,0,pSVar7,puVar6[1]);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029c7fa0:
		ThrowNullReferenceException();
	}

	private void Place(HealthWatch watch)
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *pUVar4;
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
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o upwards;

		if ((watch != null) && (pUVar4 = watch.watch, pUVar4 != null)) {
			UVar13 = UnityEngine_Transform.get_up(pUVar4);
			fVar6 = UVar13.z;
			fVar7 = UVar13.y;
			fVar8 = UVar13.x;
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((x == null) || (pUVar2 = UnityEngine_Component.get_transform(x), pUVar2 == null)) goto LAB_029c7174;
				UVar13 = UnityEngine_Transform.get_position(pUVar2);
				UVar14 = Wardraft_Combat_HealthWatch.get_FaceCenter(watch);
				if (fVar6 * (UVar13.z - UVar14.z) + fVar8 * (UVar13.x - UVar14.x) + fVar7 * (UVar13.y - UVar14.y) < 0.0) {
					fVar8 = -fVar8;
					fVar7 = -fVar7;
					fVar6 = -fVar6;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((x == null) || (pUVar2 = UnityEngine_Component.get_transform(x), pUVar2 == null)) goto LAB_029c7174;
				UVar13 = UnityEngine_Transform.get_up(pUVar2);
				fVar11 = UVar13.z;
				fVar10 = UVar13.y;
				fVar9 = UVar13.x;
			}
			else {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = (pUVar3.upVector).x;
				fVar10 = (pUVar3.upVector).y;
				fVar11 = (pUVar3.upVector).z;
			}
			fVar12 = fVar6 * fVar6 + fVar7 * fVar7 + fVar8 * fVar8;
			if (UnityEngine_Mathf.Epsilon <= fVar12) {
				fVar5 = fVar6 * fVar11 + fVar8 * fVar9 + fVar7 * fVar10;
				fVar9 = fVar9 - (fVar8 * fVar5) / fVar12;
				fVar10 = fVar10 - (fVar7 * fVar5) / fVar12;
				fVar11 = fVar11 - (fVar6 * fVar5) / fVar12;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = SQRT(fVar11 * fVar11 + fVar9 * fVar9 + fVar10 * fVar10);
			if (fVar5 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = (pUVar3.zeroVector).x;
				fVar10 = (pUVar3.zeroVector).y;
				fVar11 = (pUVar3.zeroVector).z;
			}
			else {
				fVar9 = fVar9 / fVar5;
				fVar10 = fVar10 / fVar5;
				fVar11 = fVar11 / fVar5;
			}
			if (fVar9 * fVar9 + fVar10 * fVar10 + fVar11 * fVar11 < 0.01) {
				UVar13 = UnityEngine_Transform.get_forward(pUVar4);
				fVar11 = UVar13.z;
				fVar10 = UVar13.y;
				fVar9 = UVar13.x;
				if (UnityEngine_Mathf.Epsilon <= fVar12) {
					fVar5 = fVar6 * fVar11 + fVar8 * fVar9 + fVar7 * fVar10;
					fVar9 = fVar9 - (fVar8 * fVar5) / fVar12;
					fVar10 = fVar10 - (fVar7 * fVar5) / fVar12;
					fVar11 = fVar11 - (fVar6 * fVar5) / fVar12;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = SQRT(fVar11 * fVar11 + fVar9 * fVar9 + fVar10 * fVar10);
				if (fVar12 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar9 = (pUVar3.zeroVector).x;
					fVar10 = (pUVar3.zeroVector).y;
					fVar11 = (pUVar3.zeroVector).z;
				}
				else {
					fVar9 = fVar9 / fVar12;
					fVar10 = fVar10 / fVar12;
					fVar11 = fVar11 / fVar12;
				}
			}
			fVar12 = this.k;
			pUVar4 = this.root;
			UVar13 = Wardraft_Combat_HealthWatch.get_FaceCenter(watch);
			if (pUVar4 != null) {
				fVar12 = 1.0 - fVar12;
				fVar5 = 1.0 - fVar12 * fVar12;
				fVar12 = fVar5 * 0.03 + 0.012;
				fVar5 = fVar5 * 0.05;
				UVar14.z = fVar11 * fVar5 + UVar13.z + fVar6 * fVar12;
				UVar14.y = fVar10 * fVar5 + UVar13.y + fVar7 * fVar12;
				UVar14.x = fVar9 * fVar5 + UVar13.x + fVar8 * fVar12;
				UnityEngine_Transform.set_position(pUVar4,UVar14);
				pUVar4 = this.root;
				UVar13.x = -fVar8;
				UVar13.y = -fVar7;
				UVar13.z = -fVar6;
				upwards.y = fVar10;
				upwards.x = fVar9;
				upwards.z = fVar11;
				value = UnityEngine_Quaternion.LookRotation(UVar13,upwards);
				if (pUVar4 != null) {
					UnityEngine_Transform.set_rotation(pUVar4,value);
					pUVar4 = this.root;
					if (pUVar4 != null) {
						if (pcRam0000000005e1b368 == (code *)0x0) {
							pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b368)(pUVar4,&stack0xffffffffffffffd0);
						return;
					}
				}
			}
		}
		LAB_029c7174:
		ThrowNullReferenceException();
	}

	private void DetectTap(HealthWatch watch)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Soundboard_Soundboard_c *method_00;
		Il2CppObject *arg0;
		Il2CppObject *pIVar4;
		Il2CppObject *arg2;
		System_String_o *pSVar5;
		MethodInfo *method_01;
		Wardraft_Soundboard_SoundboardWatch_StaticFields *pWVar6;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		System_String_o *arg0_00;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		undefined1 auStack_c0 [4];
		undefined1 auStack_bc [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo);
		}
		__this_00 = Wardraft_Interaction_HandGrabber.All;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_a0._list =  CONCAT44(SStack_b8._list._4_4_,SStack_b8._list._0_4_);
			SStack_a0._index = SStack_b8._index;
			SStack_a0._version = SStack_b8._version;
			SStack_a0._current = SStack_b8._current;
			do {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
				if (!bVar2) {
					__this_02 = 0x0;
					break;
				}
				__this_02 = SStack_a0._current;
			} while (*(int *)((long)SStack_a0._current + 0x20) != 5);
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(__this_02,null);
			if (bVar2) {
				return;
			}
			pWVar6 = Wardraft_Soundboard_SoundboardWatch_TypeInfo.static_fields;
			if ((pWVar6.TestTip).hasValue == false) {
				if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_01 = 0x0;
				bVar2 = Wardraft_CargoPlane_PlaneButton.IndexTip(false,&UStack_80);
				if (bVar2) {
					fVar8 = UStack_80.y;
					fVar7 = UStack_80.z;
					fVar9 = UStack_80.x;
				}
				else {
					if (((__this_02 == null) || (__this_01 = UnityEngine_Component.get_transform(__this_02), pWVar3 == null)) || (__this_01 == null)) goto LAB_029c6c08;
					UVar10 = UnityEngine_Transform.TransformPoint(__this_01,(pWVar3.tapFingerOffset).x,(pWVar3.tapFingerOffset).y, (pWVar3.tapFingerOffset).z);
					fVar7 = UVar10.z;
					fVar8 = UVar10.y;
					fVar9 = UVar10.x;
				}
			}
			else {
				fVar8 = (pWVar6.TestTip).value.y;
				fVar7 = (pWVar6.TestTip).value.z;
				fVar9 = (pWVar6.TestTip).value.x;
			}
			if (watch == null) goto LAB_029c6c08;
			UVar10 = Wardraft_Combat_HealthWatch.get_FaceCenter(watch);
			fVar9 = fVar9 - UVar10.x;
			fVar8 = fVar8 - UVar10.y;
			fVar7 = fVar7 - UVar10.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar7 * fVar7 + fVar9 * fVar9 + fVar8 * fVar8);
			if (this.armed == false) {
				if (pWVar3 != null) {
		LAB_029c6ae0:
					if (fVar8 <= pWVar3.tapRearm) {
						return;
					}
					this.armed = true;
					return;
				}
				goto LAB_029c6c08;
			}
			if (pWVar3 == null) goto LAB_029c6c08;
			if (pWVar3.tapRadius <= fVar8) goto LAB_029c6ae0;
			this.armed = false;
			if (this._Open_k__BackingField == false) {
				method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
				if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar2 = Wardraft_Soundboard_Soundboard.get_Available(method_00);
				if (!bVar2) goto LAB_029c6a04;
			}
			fVar7 = UnityEngine_Time.get_unscaledTime();
			if (fVar7 - this.openedAt < 0.3) {
		LAB_029c6a04:
				SStack_b8._list._0_4_ = (float)((uint)SStack_b8._list._0_4_ & 0xffffff00);
				arg0 = func_0x02600b74(bool_TypeInfo,&SStack_b8);
				pIVar4 = arg0;
				if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
					pIVar4 = func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
				}
				auStack_bc[0] = Wardraft_Soundboard_Soundboard.get_Available(pIVar4);
				pIVar4 = func_0x02600b74(bool_TypeInfo,auStack_bc);
				fVar8 = UnityEngine_Time.get_unscaledTime();
				auStack_c0[0] = fVar8 - this.openedAt < 0.3;
				arg2 = func_0x02600b74(bool_TypeInfo,auStack_c0);
				pSVar5 = System_String.Format("[Soundboard] watch tap ignored (match owns it {0}, available {1}, just toggled {2})",arg0,pIVar4,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar5);
				return;
			}
			Wardraft_Soundboard_SoundboardWatch.SetOpen(this,this._Open_k__BackingField == false,method_01);
			pSVar5 = "[Soundboard] watch tap -> {0} (tip {1:F1} cm from the face)";
			ppSVar1 = &"closed";
			if (this._Open_k__BackingField != false) {
				ppSVar1 = &"OPEN";
			}
			arg0_00 = *ppSVar1;
			SStack_b8._list._0_4_ = fVar8 * 100.0;
			pIVar4 = func_0x02600b74(float_TypeInfo,&SStack_b8);
			pSVar5 = System_String.Format(pSVar5,arg0_00,pIVar4);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar5);
			set = pWVar3.watchTap;
			UVar10 = Wardraft_Combat_HealthWatch.get_FaceCenter(watch);
			Wardraft_Audio_SfxPool.Play(set,UVar10,1.0,1);
			if (__this_02 != null) {
				Wardraft_Interaction_HandGrabber.Haptic(__this_02,0.15,0.02);
				return;
			}
		}
		LAB_029c6c08:
		ThrowNullReferenceException();
	}

	private void Pokes()
	{
		uint uVar1;
		long lVar2;
		bool bVar3;
		Wardraft_Maps_DoorSettings_o *pWVar4;
		System_Nullable_Vector3__o *__this_00;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		System_Boolean_array *pSVar5;
		MethodInfo *in_x2;
		int iVar6;
		ulong uVar7;
		System_Boolean_array *pSVar8;
		ulong uVar9;
		UnityEngine_Vector3_array *pUVar10;
		UnityEngine_Object_o *x;
		long lVar11;
		long lVar12;
		System_Single_array *pSVar13;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;

		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		if (0.95 <= this.k) {
			pWVar4 = Wardraft_Maps_DoorSettings.Get();
			pSVar5 = this.tipOn;
			if (pSVar5 == null) goto LAB_029c7824;
			uVar1 = (uint)pSVar5.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar7 = 0;
				do {
					if (uVar1 <= uVar7) goto LAB_029c7828;
					pSVar5[uVar7] = false;
					uVar7 = uVar7 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			__this_00 = &Wardraft_Soundboard_SoundboardWatch.TestTip;
			pUVar10 = this.tips;
			if (__this_00.hasValue == false) {
				Wardraft_CargoPlane_HoloPoke.GatherTips(pUVar10,pSVar5,this.tipLeft,true);
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Interaction_HandGrabber.All;
				if (__this_01 == null) goto LAB_029c7824;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				SStack_a0._index = SStack_b8._index;
				SStack_a0._version = SStack_b8._version;
				SStack_a0._list = SStack_b8._list;
				SStack_a0._current = SStack_b8._current;
				do {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
					if (!bVar3) {
						x = 0x0;
						break;
					}
					x = SStack_a0._current;
				} while (*(int *)&(((long)SStack_a0._current + 0x18)).monitor != 5);
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x2 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (bVar3) {
					bVar3 = true;
				}
				else {
					if (x == null) goto LAB_029c7824;
					bVar3 = x[2].monitor != (void *)0x0;
				}
				pSVar5 = this.tipOn;
				if (pSVar5 == null) goto LAB_029c7824;
				uVar1 = (uint)pSVar5.Length;
				if (0 < (long)((ulong)uVar1 << 0x20)) {
					pSVar8 = this.tipLeft;
					uVar7 = 0;
					do {
						if (pSVar8 == null) goto LAB_029c7824;
						if ((uint)pSVar8.Length <= uVar7) goto LAB_029c7828;
						if (bVar3 || pSVar8[uVar7] != false) {
							if (uVar1 <= uVar7) goto LAB_029c7828;
							pSVar5[uVar7] = false;
						}
						uVar7 = uVar7 + 1;
					} while ((long)uVar7 < (long)(int)uVar1);
				}
			}
			else {
				UVar24 = System_Nullable<Vector3>.get_Value(__this_00, Method_System_Nullable<Vector3>_get_Value__);
				if (pUVar10 == null) goto LAB_029c7824;
				if ((int)pUVar10.Length == 0) {
		LAB_029c7828:
					ThrowIndexOutOfRangeException();
				}
				pUVar10[0].x = UVar24.x;
				pUVar10[0].y = UVar24.y;
				pUVar10[0].z = UVar24.z;
				pSVar5 = this.tipOn;
				if (pSVar5 == null) goto LAB_029c7824;
				if ((int)pSVar5.Length == 0) goto LAB_029c7828;
				pSVar5[0] = true;
				pSVar5 = this.tipLeft;
				if (pSVar5 == null) goto LAB_029c7824;
				if ((int)pSVar5.Length == 0) goto LAB_029c7828;
				pSVar5[0] = false;
			}
			if ((pWVar4 == null) || (this.root == null)) {
		LAB_029c7824:
				ThrowNullReferenceException();
			}
			fVar21 = pWVar4.fingertipRadius;
			UVar24 = UnityEngine_Transform.get_forward(this.root);
			fVar17 = fVar21 * 0.4 + 0.018;
			fVar15 = fVar21 * 0.4 + 0.0125;
			uVar7 = 0;
			do {
				if (this.root == null) goto LAB_029c7824;
				iVar6 = (int)((uVar7 & 0xffffffff) / 3);
				UVar25 = UnityEngine_Transform.TransformPoint(this.root, (float)(~((int)((uVar7 & 0xffffffff) / 3) + iVar6 * 2) + (int)uVar7) * 0.040999997,(float)iVar6 * -0.030000001 + -0.004 + 0.012,0.0);
				pUVar10 = this.tips;
				if (pUVar10 == null) goto LAB_029c7824;
				lVar11 = 0;
				fVar19 = 0.0;
				lVar12 = 0x20;
				while( true ) {
					uVar1 = (uint)pUVar10.Length;
					uVar14 = lVar12 - 0x20;
					if ((long)(int)uVar1 <= (long)uVar14) break;
					pSVar5 = this.tipOn;
					if (pSVar5 == null) goto LAB_029c7824;
					if ((uint)pSVar5.Length <= uVar14) goto LAB_029c7828;
					if (pSVar5[lVar12 + -0x20] == false) {
						pSVar5 = this.btnArmed;
						if (pSVar5 == null) goto LAB_029c7824;
						if (((uint)pSVar5.bounds.length <= uVar7) || (uVar9 = pSVar5.bounds[1].length, (uVar9 & 0xffffffff) <= uVar14)) goto LAB_029c7828;
						pSVar5[lVar12 + uVar7 * uVar9 + -0x20] = false;
					}
					else {
						if (uVar1 <= uVar14) goto LAB_029c7828;
						if (this.root == null) goto LAB_029c7824;
						fVar22 = *(float *)((long)&pUVar10[0].x + lVar11);
						fVar18 = *(float *)((long)&pUVar10[0].y + lVar11);
						fVar20 = *(float *)((long)&pUVar10[0].z + lVar11);
						UVar26 = UnityEngine_Transform.get_right(this.root);
						if (this.root == null) goto LAB_029c7824;
						fVar22 = fVar22 - UVar25.x;
						fVar18 = fVar18 - UVar25.y;
						fVar20 = fVar20 - UVar25.z;
						fVar23 = (fVar18 * -UVar24.y - UVar24.x * fVar22) - UVar24.z * fVar20;
						UVar27 = UnityEngine_Transform.get_up(this.root);
						fVar16 = ABS(fVar20 * UVar26.z + fVar22 * UVar26.x + fVar18 * UVar26.y);
						fVar18 = ABS(fVar20 * UVar27.z + fVar22 * UVar27.x + fVar18 * UVar27.y);
						if (fVar23 <= fVar21 + pWVar4.releaseDepth) {
							pSVar5 = this.btnArmed;
							if ((fVar23 < 0.0) && (fVar17 < fVar16 || fVar15 < fVar18)) {
								if (pSVar5 != null) {
									if ((uVar7 < (uint)pSVar5.bounds.length) && (uVar9 = pSVar5.bounds[1].length, uVar14 < (uVar9 & 0xffffffff))) {
										bVar3 = false;
										goto LAB_029c76d0;
									}
									goto LAB_029c7828;
								}
								goto LAB_029c7824;
							}
						}
						else {
							pSVar5 = this.btnArmed;
							if (pSVar5 == null) goto LAB_029c7824;
							if (((uint)pSVar5.bounds.length <= uVar7) || (uVar9 = pSVar5.bounds[1].length, (uVar9 & 0xffffffff) <= uVar14)) goto LAB_029c7828;
							bVar3 = true;
		LAB_029c76d0:
							pSVar5[lVar12 + uVar7 * uVar9 + -0x20] = bVar3;
						}
						fVar23 = fVar21 - fVar23;
						fVar20 = fVar19;
						if (fVar19 <= fVar23) {
							fVar20 = fVar23;
						}
						if (0.04 <= fVar23 || (fVar23 <= 0.0 || (fVar16 > fVar17 || fVar18 > fVar15))) {
							fVar20 = fVar19;
						}
						fVar19 = fVar20;
						if (pSVar5 == null) goto LAB_029c7824;
						if (((uint)pSVar5.bounds.length <= uVar7) || (uVar9 = pSVar5.bounds[1].length, (uVar9 & 0xffffffff) <= uVar14)) goto LAB_029c7828;
						lVar2 = uVar7 * uVar9;
						if ((((pSVar5[lVar12 + lVar2 + -0x20] & (fVar16 <= fVar17 && fVar18 <= fVar15)) != 0) && (fVar23 < 0.04)) && (pWVar4.pressDepth <= fVar23)) {
							pSVar5[lVar12 + lVar2 + -0x20] = false;
							Wardraft_Soundboard_SoundboardWatch.Press(this,(int)uVar7,in_x2);
						}
					}
					pUVar10 = this.tips;
					lVar12 = lVar12 + 1;
					lVar11 = lVar11 + 0xc;
					if (pUVar10 == null) goto LAB_029c7824;
				}
				pSVar13 = this.btnDepth;
				if (pSVar13 == null) goto LAB_029c7824;
				if ((uint)pSVar13.Length <= uVar7) goto LAB_029c7828;
				fVar20 = pSVar13[uVar7];
				fVar18 = UnityEngine_Time.get_unscaledDeltaTime();
				if ((uint)pSVar13.Length <= uVar7) goto LAB_029c7828;
				fVar18 = fVar18 * 0.2;
				fVar16 = fVar19 - fVar20;
				fVar22 = fVar18;
				if (fVar16 < 0.0) {
					fVar22 = -fVar18;
				}
				fVar20 = fVar20 + fVar22;
				if (ABS(fVar16) <= fVar18) {
					fVar20 = fVar19;
				}
				pSVar13[uVar7] = fVar20;
				pSVar13 = this.btnDepth;
				if (pSVar13 == null) goto LAB_029c7824;
				if ((uint)pSVar13.Length <= uVar7) goto LAB_029c7828;
				if (pSVar13[uVar7] < fVar19) {
					pSVar13[uVar7] = fVar19;
				}
				uVar7 = uVar7 + 1;
			} while (uVar7 != 6);
		}
		return;
	}

	public bool Press(int b)
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_Camera_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_AudioClip_o *clip;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_AudioSource_o *__this_01;
		UnityEngine_Object_o *x;
		Wardraft_Combat_HealthWatch_o *__this_02;
		System_Single_array *pSVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;
		float fVar7;
		float fVar8;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		__this_02 = Wardraft_Combat_HealthWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (bVar1) {
			if (__this_02 == null) goto LAB_029c82bc;
			UVar9 = Wardraft_Combat_HealthWatch.get_FaceCenter(__this_02);
			fVar8 = UVar9.z;
			fVar7 = UVar9.y;
			fVar6 = UVar9.x;
		}
		else {
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 == null) goto LAB_029c82bc;
			UVar9 = UnityEngine_Transform.get_position(pUVar4);
			fVar8 = UVar9.z;
			fVar7 = UVar9.y;
			fVar6 = UVar9.x;
		}
		pUVar3 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		method_00 = extraout_x1;
		if (bVar1) {
			pUVar3 = UnityEngine_Camera.get_main();
			if ((pUVar3 == null) || (pUVar4 = UnityEngine_Component.get_transform(pUVar3), pUVar4 == null)) goto LAB_029c82bc;
			UVar9 = UnityEngine_Transform.get_position(pUVar4);
			fVar8 = UVar9.z;
			fVar7 = UVar9.y;
			fVar6 = UVar9.x;
			method_00 = extraout_x1_00;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		UVar9.y = fVar7;
		UVar9.x = fVar6;
		UVar9.z = fVar8;
		bVar1 = Wardraft_Soundboard_Soundboard.TryPlayLocal(b,UVar9,method_00);
		if (bVar1) {
			pSVar5 = this.btnFlash;
			this._Presses_k__BackingField = this._Presses_k__BackingField + 1;
			fVar6 = UnityEngine_Time.get_unscaledTime();
			if (pSVar5 == null) goto LAB_029c82bc;
			pSVar5[b] = fVar6;
		}
		else {
			x = this.sfx;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				__this_01 = this.sfx;
				clip = Wardraft_CargoPlane_HoloSfx.get_Deny();
				if (__this_01 == null) goto LAB_029c82bc;
				UnityEngine_AudioSource.PlayOneShot(__this_01,clip,0.25);
			}
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Interaction_HandGrabber.All;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			fVar6 = 0.2;
			if (!bVar1) {
				fVar6 = 0.08;
			}
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					return bVar1;
				}
				if (SStack_58._current == null) break;
				if (*(int *)((long)SStack_58._current + 0x20) == 5) {
					Wardraft_Interaction_HandGrabber.Haptic(SStack_58._current,fVar6,0.02);
				}
			}
			ThrowNullReferenceException();
		}
		LAB_029c82bc:
		ThrowNullReferenceException();
	}

	private void Quad(Vector2 centre, Vector2 size, float z, Color col)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_List_Color__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Color_array *pUVar6;
		System_Int32_array *pSVar7;
		int iVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;

		pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
		pSVar4 = this.v;
		if (pSVar4 != null) {
			uVar1 = pSVar4._size;
			pUVar5 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pUVar5 != null) {
				fVar9 = size.x * 0.5;
				fVar11 = size.y * 0.5;
				item.x = centre.x - fVar9;
				fVar10 = centre.y - fVar11;
				if (uVar1 < (uint)pUVar5.Length) {
					pSVar4._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = item.x;
					pUVar5[(int)uVar1].y = fVar10;
					pUVar5[(int)uVar1].z = z;
				}
				else {
					item.y = fVar10;
					item.z = z;
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pSVar4 = this.v;
				if (pSVar4 != null) {
					pUVar5 = pSVar4._items;
					pSVar4._version = pSVar4._version + 1;
					if (pUVar5 != null) {
						uVar2 = pSVar4._size;
						fVar9 = centre.x + fVar9;
						if (uVar2 < (uint)pUVar5.Length) {
							pSVar4._size = uVar2 + 1;
							pUVar5[(int)uVar2].x = fVar9;
							pUVar5[(int)uVar2].y = fVar10;
							pUVar5[(int)uVar2].z = z;
						}
						else {
							item_00.y = fVar10;
							item_00.x = fVar9;
							item_00.z = z;
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pSVar4 = this.v;
						if (pSVar4 != null) {
							pUVar5 = pSVar4._items;
							pSVar4._version = pSVar4._version + 1;
							if (pUVar5 != null) {
								uVar2 = pSVar4._size;
								fVar11 = centre.y + fVar11;
								if (uVar2 < (uint)pUVar5.Length) {
									pSVar4._size = uVar2 + 1;
									pUVar5[(int)uVar2].x = fVar9;
									pUVar5[(int)uVar2].y = fVar11;
									pUVar5[(int)uVar2].z = z;
								}
								else {
									item_01.y = fVar11;
									item_01.x = fVar9;
									item_01.z = z;
									System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pSVar4 = this.v;
								if (pSVar4 != null) {
									pUVar5 = pSVar4._items;
									pSVar4._version = pSVar4._version + 1;
									if (pUVar5 != null) {
										uVar2 = pSVar4._size;
										if (uVar2 < (uint)pUVar5.Length) {
											pSVar4._size = uVar2 + 1;
											pUVar5[(int)uVar2].x = item.x;
											pUVar5[(int)uVar2].y = fVar11;
											pUVar5[(int)uVar2].z = z;
										}
										else {
											item_02.y = fVar11;
											item_02.x = item.x;
											item_02.z = z;
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
										iVar8 = 4;
										do {
											pMVar3 = Method_System_Collections_Generic_List<Color>_Add__;
											__this_00 = this.c;
											if (__this_00 == null) goto LAB_029c8864;
											pUVar6 = __this_00._items;
											__this_00._version = __this_00._version + 1;
											if (pUVar6 == null) goto LAB_029c8864;
											uVar2 = __this_00._size;
											if (uVar2 < (uint)pUVar6.Length) {
												__this_00._size = uVar2 + 1;
												pUVar6[(int)uVar2].r = col.r;
												pUVar6[(int)uVar2].g = col.g;
												pUVar6[(int)uVar2].b = col.b;
												pUVar6[(int)uVar2].a = col.a;
											}
											else {
												System_Collections_Generic_List<Color>.AddWithResize(__this_00,col, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
											}
											pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
											iVar8 = iVar8 + -1;
										} while (iVar8 != 0);
										__this_01 = this.t;
										if (__this_01 != null) {
											pSVar7 = __this_01._items;
											__this_01._version = __this_01._version + 1;
											if (pSVar7 != null) {
												uVar2 = __this_01._size;
												if (uVar2 < (uint)pSVar7.Length) {
													__this_01._size = uVar2 + 1;
													pSVar7[(int)uVar2] = uVar1;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
													__this_01 = this.t;
													if (__this_01 == null) goto LAB_029c8864;
												}
												pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
												pSVar7 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pSVar7 != null) {
													uVar2 = __this_01._size;
													iVar8 = uVar1 + 2;
													if (uVar2 < (uint)pSVar7.Length) {
														__this_01._size = uVar2 + 1;
														pSVar7[(int)uVar2] = iVar8;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar8, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
														__this_01 = this.t;
														if (__this_01 == null) goto LAB_029c8864;
													}
													pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar7 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar7 != null) {
														uVar2 = __this_01._size;
														if (uVar2 < (uint)pSVar7.Length) {
															__this_01._size = uVar2 + 1;
															pSVar7[(int)uVar2] = uVar1 + 1;
														}
														else {
															System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
															__this_01 = this.t;
															if (__this_01 == null) goto LAB_029c8864;
														}
														pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
														pSVar7 = __this_01._items;
														__this_01._version = __this_01._version + 1;
														if (pSVar7 != null) {
															uVar2 = __this_01._size;
															if (uVar2 < (uint)pSVar7.Length) {
																__this_01._size = uVar2 + 1;
																pSVar7[(int)uVar2] = uVar1;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																__this_01 = this.t;
																if (__this_01 == null) goto LAB_029c8864;
															}
															pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar7 = __this_01._items;
															__this_01._version = __this_01._version + 1;
															if (pSVar7 != null) {
																uVar2 = __this_01._size;
																if (uVar2 < (uint)pSVar7.Length) {
																	__this_01._size = uVar2 + 1;
																	pSVar7[(int)uVar2] = uVar1 + 3;
																}
																else {
																	System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																	__this_01 = this.t;
																	if (__this_01 == null) goto LAB_029c8864;
																}
																pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																pSVar7 = __this_01._items;
																__this_01._version = __this_01._version + 1;
																if (pSVar7 != null) {
																	uVar1 = __this_01._size;
																	if (uVar1 < (uint)pSVar7.Length) {
																		__this_01._size = uVar1 + 1;
																		pSVar7[(int)uVar1] = iVar8;
																		return;
																	}
																	uVar1 = __this_01._size;
																	FUN_035f38b4(__this_01,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
																	pSVar7 = __this_01._items;
																	__this_01._size = uVar1 + 1;
																	if (pSVar7 != null) {
																		if (uVar1 < (uint)pSVar7.Length) {
																			pSVar7[(int)uVar1] = iVar8;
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
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029c8864:
		ThrowNullReferenceException();
	}

	private void Frame(Vector2 centre, Vector2 size, float th, float z, Color col)
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_Vector3__o *pSVar5;
		System_Collections_Generic_List_Color__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Color_array *pUVar7;
		System_Int32_array *pSVar8;
		int iVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector2_o centre_00;
		UnityEngine_Vector2_o centre_01;
		UnityEngine_Vector2_o centre_02;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector2_o size_00;
		UnityEngine_Vector2_o size_01;
		UnityEngine_Vector2_o size_02;

		fVar3 = size.y;
		fVar10 = centre.x;
		centre_00.x = fVar10 + 0.0;
		fVar12 = centre.y;
		centre_00.y = fVar12 + fVar3 * 0.5;
		size_00.x = size.x;
		size_00.y = th;
		Wardraft_Soundboard_SoundboardWatch.Quad(this,centre_00,size_00,z,col,method);
		centre_01.y = fVar12 - fVar3 * 0.5;
		centre_01.x = fVar10;
		size_01.y = th;
		size_01.x = size_00.x;
		Wardraft_Soundboard_SoundboardWatch.Quad(this,centre_01,size_01,z,col,method_00);
		centre_02.y = fVar12 + 0.0;
		centre_02.x = fVar10 + size_00.x * 0.5;
		size_02.y = fVar3;
		size_02.x = th;
		Wardraft_Soundboard_SoundboardWatch.Quad(this,centre_02,size_02,z,col,method_01);
		fVar10 = fVar10 - size_00.x * 0.5;
		pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
		pSVar5 = this.v;
		if (pSVar5 != null) {
			uVar1 = pSVar5._size;
			pUVar6 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			if (pUVar6 != null) {
				item.x = fVar10 - th * 0.5;
				fVar11 = fVar12 - fVar3 * 0.5;
				if (uVar1 < (uint)pUVar6.Length) {
					pSVar5._size = uVar1 + 1;
					pUVar6[(int)uVar1].x = item.x;
					pUVar6[(int)uVar1].y = fVar11;
					pUVar6[(int)uVar1].z = z;
				}
				else {
					item.y = fVar11;
					item.z = z;
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar5,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pSVar5 = this.v;
				if (pSVar5 != null) {
					pUVar6 = pSVar5._items;
					pSVar5._version = pSVar5._version + 1;
					if (pUVar6 != null) {
						uVar2 = pSVar5._size;
						fVar10 = fVar10 + th * 0.5;
						if (uVar2 < (uint)pUVar6.Length) {
							pSVar5._size = uVar2 + 1;
							pUVar6[(int)uVar2].x = fVar10;
							pUVar6[(int)uVar2].y = fVar11;
							pUVar6[(int)uVar2].z = z;
						}
						else {
							item_00.y = fVar11;
							item_00.x = fVar10;
							item_00.z = z;
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar5,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						}
						pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pSVar5 = this.v;
						if (pSVar5 != null) {
							pUVar6 = pSVar5._items;
							pSVar5._version = pSVar5._version + 1;
							if (pUVar6 != null) {
								uVar2 = pSVar5._size;
								fVar12 = fVar12 + fVar3 * 0.5;
								if (uVar2 < (uint)pUVar6.Length) {
									pSVar5._size = uVar2 + 1;
									pUVar6[(int)uVar2].x = fVar10;
									pUVar6[(int)uVar2].y = fVar12;
									pUVar6[(int)uVar2].z = z;
								}
								else {
									item_01.y = fVar12;
									item_01.x = fVar10;
									item_01.z = z;
									System_Collections_Generic_List<Vector3>.AddWithResize(pSVar5,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								}
								pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pSVar5 = this.v;
								if (pSVar5 != null) {
									pUVar6 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pUVar6 != null) {
										uVar2 = pSVar5._size;
										if (uVar2 < (uint)pUVar6.Length) {
											pSVar5._size = uVar2 + 1;
											pUVar6[(int)uVar2].x = item.x;
											pUVar6[(int)uVar2].y = fVar12;
											pUVar6[(int)uVar2].z = z;
										}
										else {
											item_02.y = fVar12;
											item_02.x = item.x;
											item_02.z = z;
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar5,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										}
										iVar9 = 4;
										do {
											pMVar4 = Method_System_Collections_Generic_List<Color>_Add__;
											__this_00 = this.c;
											if (__this_00 == null) goto LAB_029c8864;
											pUVar7 = __this_00._items;
											__this_00._version = __this_00._version + 1;
											if (pUVar7 == null) goto LAB_029c8864;
											uVar2 = __this_00._size;
											if (uVar2 < (uint)pUVar7.Length) {
												__this_00._size = uVar2 + 1;
												pUVar7[(int)uVar2].r = col.r;
												pUVar7[(int)uVar2].g = col.g;
												pUVar7[(int)uVar2].b = col.b;
												pUVar7[(int)uVar2].a = col.a;
											}
											else {
												System_Collections_Generic_List<Color>.AddWithResize(__this_00,col, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
											}
											pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
											iVar9 = iVar9 + -1;
										} while (iVar9 != 0);
										__this_01 = this.t;
										if (__this_01 != null) {
											pSVar8 = __this_01._items;
											__this_01._version = __this_01._version + 1;
											if (pSVar8 != null) {
												uVar2 = __this_01._size;
												if (uVar2 < (uint)pSVar8.Length) {
													__this_01._size = uVar2 + 1;
													pSVar8[(int)uVar2] = uVar1;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
													__this_01 = this.t;
													if (__this_01 == null) goto LAB_029c8864;
												}
												pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
												pSVar8 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pSVar8 != null) {
													uVar2 = __this_01._size;
													iVar9 = uVar1 + 2;
													if (uVar2 < (uint)pSVar8.Length) {
														__this_01._size = uVar2 + 1;
														pSVar8[(int)uVar2] = iVar9;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar9, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
														__this_01 = this.t;
														if (__this_01 == null) goto LAB_029c8864;
													}
													pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
													pSVar8 = __this_01._items;
													__this_01._version = __this_01._version + 1;
													if (pSVar8 != null) {
														uVar2 = __this_01._size;
														if (uVar2 < (uint)pSVar8.Length) {
															__this_01._size = uVar2 + 1;
															pSVar8[(int)uVar2] = uVar1 + 1;
														}
														else {
															System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
															__this_01 = this.t;
															if (__this_01 == null) goto LAB_029c8864;
														}
														pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
														pSVar8 = __this_01._items;
														__this_01._version = __this_01._version + 1;
														if (pSVar8 != null) {
															uVar2 = __this_01._size;
															if (uVar2 < (uint)pSVar8.Length) {
																__this_01._size = uVar2 + 1;
																pSVar8[(int)uVar2] = uVar1;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																__this_01 = this.t;
																if (__this_01 == null) goto LAB_029c8864;
															}
															pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar8 = __this_01._items;
															__this_01._version = __this_01._version + 1;
															if (pSVar8 != null) {
																uVar2 = __this_01._size;
																if (uVar2 < (uint)pSVar8.Length) {
																	__this_01._size = uVar2 + 1;
																	pSVar8[(int)uVar2] = uVar1 + 3;
																}
																else {
																	System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																	__this_01 = this.t;
																	if (__this_01 == null) goto LAB_029c8864;
																}
																pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
																pSVar8 = __this_01._items;
																__this_01._version = __this_01._version + 1;
																if (pSVar8 != null) {
																	uVar1 = __this_01._size;
																	if (uVar1 < (uint)pSVar8.Length) {
																		__this_01._size = uVar1 + 1;
																		pSVar8[(int)uVar1] = iVar9;
																		return;
																	}
																	uVar1 = __this_01._size;
																	FUN_035f38b4(__this_01,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
																	pSVar8 = __this_01._items;
																	__this_01._size = uVar1 + 1;
																	if (pSVar8 != null) {
																		if (uVar1 < (uint)pSVar8.Length) {
																			pSVar8[(int)uVar1] = iVar9;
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
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029c8864:
		ThrowNullReferenceException();
	}

	private void Draw()
	{
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_Color_o col_03;
		UnityEngine_Color_o col_04;
		bool bVar1;
		Wardraft_Soundboard_Soundboard_c *method_00;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *__this_01;
		undefined8 *puVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_Vector3__o *pSVar5;
		System_Collections_Generic_List_Color__o *pSVar6;
		System_Collections_Generic_List_int__o *pSVar7;
		System_Single_array *pSVar8;
		System_Single_array *pSVar9;
		TMPro_TextMeshPro_array *pTVar10;
		long lVar11;
		int iVar12;
		int *piVar13;
		TMPro_TextMeshPro_o *pTVar14;
		UnityEngine_ILogger_o *pUVar15;
		ulong uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o centre;
		UnityEngine_Vector2_o centre_00;

		fVar17 = UnityEngine_Time.get_unscaledTime();
		fVar23 = 1.0;
		if (fVar17 - this.openedAt < 0.25) {
			fVar18 = (float)func_0x05699af0((float)(int)(fVar17 * 40.0) * 12.99);
			fVar23 = 1.0;
			fVar19 = fVar18 * 4375.5 - (float)(int)(fVar18 * 4375.5);
			fVar18 = fVar19;
			if (1.0 < fVar19) {
				fVar18 = 1.0;
			}
			if (fVar19 < 0.0) {
				fVar18 = 0.0;
			}
			if (fVar18 <= 0.3) {
				fVar23 = 0.35;
			}
		}
		fVar18 = this.k;
		method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar19 = Wardraft_Soundboard_Soundboard.get_CooldownLeft(method_00);
		fVar22 = 0.45;
		pSVar5 = this.v;
		if (fVar19 <= 0.0) {
			fVar22 = 1.0;
		}
		if (pSVar5 != null) {
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			pSVar6 = this.c;
			if (pSVar6 != null) {
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				pSVar7 = this.t;
				if (pSVar7 != null) {
					fVar23 = fVar23 * fVar18;
					pSVar7._size = 0;
					pSVar7._version = pSVar7._version + 1;
					pMVar4 = extraout_x1;
					col.b = 0.06;
					col.r = 0.02;
					col.g = 0.1;
					col.a = fVar23 * 0.55;
					Wardraft_Soundboard_SoundboardWatch.Quad(this,UnityEngine_Vector2.zeroVector, (UnityEngine_Vector2_o)0x3dac08313e03126f,0.0005,col,pMVar4);
					pMVar4 = extraout_x1_01;
					fVar19 = 0.0;
					col_00.b = 0.62;
					col_00.r = 0.45;
					col_00.g = 1.0;
					col_00.a = fVar23 * 0.85;
					Wardraft_Soundboard_SoundboardWatch.Frame(this,UnityEngine_Vector2.zeroVector, (UnityEngine_Vector2_o)0x3dac08313e03126f,0.0012,0.0,col_00,pMVar4);
					col_01.b = 0.35;
					col_01.r = 1.0;
					col_01.g = 0.85;
					col_01.a = fVar23;
					Wardraft_Soundboard_SoundboardWatch.Quad(this,(UnityEngine_Vector2_o)0x3d1db22dbd6d9169, (UnityEngine_Vector2_o)0x3ad1b7173c449ba6,-0.0002,col_01,method_01);
					col_02.b = 0.35;
					col_02.r = 1.0;
					col_02.g = 0.85;
					col_02.a = fVar23;
					Wardraft_Soundboard_SoundboardWatch.Quad(this,(UnityEngine_Vector2_o)0x3d1db22d3d6d9169, (UnityEngine_Vector2_o)0x3ad1b7173c449ba6,-0.0002,col_02,method_02);
					uVar16 = 0;
					fVar18 = fVar23 * 0.6 * fVar22;
					pMVar4 = extraout_x1_03;
					do {
						pSVar8 = this.btnFlash;
						if (pSVar8 == null) goto LAB_029c7fa0;
						if ((uint)pSVar8.Length <= uVar16) {
		LAB_029c7fa4:
							ThrowIndexOutOfRangeException();
						}
						pSVar9 = this.btnDepth;
						fVar20 = (fVar17 - pSVar8[uVar16]) / -0.3 + 1.0;
						fVar21 = fVar20;
						if (1.0 < fVar20) {
							fVar21 = 1.0;
						}
						if (fVar20 < 0.0) {
							fVar21 = fVar19;
						}
						if (pSVar9 == null) goto LAB_029c7fa0;
						if ((uint)pSVar9.Length <= uVar16) goto LAB_029c7fa4;
						iVar12 = (int)((uVar16 & 0xffffffff) / 3);
						fVar26 = (float)iVar12 * -0.030000001 + -0.004 + 0.012;
						fVar20 = pSVar9[uVar16] / 0.006;
						bVar1 = fVar20 < 0.0;
						fVar24 = (float)(~((int)((uVar16 & 0xffffffff) / 3) + iVar12 * 2) + (int)uVar16) * 0.040999997;
						if (1.0 < fVar20) {
							fVar20 = 1.0;
						}
						if (bVar1) {
							fVar20 = fVar19;
						}
						fVar25 = fVar20 * 0.002;
						if (fVar21 <= fVar20 * 0.6) {
							fVar21 = fVar20 * 0.6;
						}
						fVar20 = fVar21;
						if (1.0 < fVar21) {
							fVar20 = 1.0;
						}
						if (fVar21 < 0.0) {
							fVar20 = fVar19;
						}
						col_03.g = fVar20 * 0.75 + 0.25;
						col_03.r = fVar20 * 0.45 + 0.05;
						col_03.b = fVar20 * 0.52 + 0.13;
						col_03.a = fVar18 + (fVar23 * 0.85 - fVar18) * fVar20;
						centre.y = fVar26;
						centre.x = fVar24;
						Wardraft_Soundboard_SoundboardWatch.Quad(this,centre,(UnityEngine_Vector2_o)0x3ccccccd3d1374bc,fVar25 + 0.0001,col_03, pMVar4);
						col_04.b = 0.62;
						col_04.r = 0.45;
						col_04.g = 1.0;
						col_04.a = fVar23 * 0.9 * fVar22;
						centre_00.y = fVar26;
						centre_00.x = fVar24;
						Wardraft_Soundboard_SoundboardWatch.Frame(this,centre_00,(UnityEngine_Vector2_o)0x3ccccccd3d1374bc,0.0008, fVar25 + -0.0001,col_04,method_03);
						pTVar10 = this.labels;
						if (pTVar10 == null) goto LAB_029c7fa0;
						if ((uint)pTVar10.Length <= uVar16) goto LAB_029c7fa4;
						pTVar14 = pTVar10[uVar16];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pTVar14,null);
						pMVar4 = extraout_x1_04;
						if (bVar1) {
							pTVar10 = this.labels;
							if (pTVar10 == null) goto LAB_029c7fa0;
							if ((uint)pTVar10.Length <= uVar16) goto LAB_029c7fa4;
							if ((pTVar10[uVar16] == null) || (__this_00 = TMPro_TextMeshPro.get_transform(pTVar10[uVar16]), __this_00 == null)) goto LAB_029c7fa0;
							value.z = fVar25 + -0.0015;
							value.y = fVar26;
							value.x = fVar24;
							UnityEngine_Transform.set_localPosition(__this_00,value);
							pTVar10 = this.labels;
							if (pTVar10 == null) goto LAB_029c7fa0;
							if ((uint)pTVar10.Length <= uVar16) goto LAB_029c7fa4;
							if (pTVar10[uVar16] == null) goto LAB_029c7fa0;
							TMPro_TMP_Text.set_alpha(pTVar10[uVar16],fVar23 * (fVar22 * 0.45 + 0.55));
							pMVar4 = extraout_x1_05;
						}
						uVar16 = uVar16 + 1;
					} while (uVar16 != 6);
					pTVar14 = this.title;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pTVar14,null);
					if (bVar1) {
						if (this.title == null) goto LAB_029c7fa0;
						TMPro_TMP_Text.set_alpha(this.title,fVar23);
					}
					if (this.mesh != null) {
						UnityEngine_Mesh.Clear(this.mesh);
						if (this.mesh != null) {
							UnityEngine_Mesh.SetVertices(this.mesh,this.v);
							if (this.mesh != null) {
								UnityEngine_Mesh.SetColors(this.mesh,this.c);
								if (this.mesh != null) {
									UnityEngine_Mesh.SetTriangles(this.mesh,this.t,0);
									__this_01 = this.mesh;
									if (__this_01 != null) {
										if (pcRam0000000005e1a6f0 == (code *)0x0) {
											pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
										}
										uVar16 = (*pcRam0000000005e1a6f0)(__this_01);
										if ((uVar16 & 1) != 0) {
											if (pcRam0000000005e1a718 == (code *)0x0) {
												pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
											}
											(*pcRam0000000005e1a718)(__this_01,0);
											return;
										}
										pSVar3 = UnityEngine_Object.get_name(__this_01);
										pSVar3 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar3);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar15 = UnityEngine_Debug.s_Logger;
										lVar11 = *(long *)pUVar15;
										uVar16 = (ulong)*(ushort *)(lVar11 + 0x12e);
										if (uVar16 != 0) {
											piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
											do {
												if (*(UnityEngine_ILogger_c **)(piVar13 + -2) == UnityEngine_ILogger_TypeInfo)
												{
													puVar2 = (undefined8 *)(lVar11 + (long)(*piVar13 + 3) * 0x10 + 0x138);
													goto LAB_054392a0;
												}
												uVar16 = uVar16 - 1;
												piVar13 = piVar13 + 4;
											} while (uVar16 != 0);
										}
										puVar2 = (undefined8 *)func_0x025e35b8(pUVar15,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
										(*(code *)*puVar2)(pUVar15,0,pSVar3,puVar2[1]);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029c7fa0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		TMPro_TextMeshPro_array *pTVar1;
		UnityEngine_Vector3_array *pUVar2;
		System_Boolean_array *pSVar3;
		System_Single_array *pSVar4;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_Color__o *__this_01;
		System_Collections_Generic_List_int__o *__this_02;
		undefined8 uStack_70;
		undefined8 uStack_68;

		pTVar1 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,6);
		this.labels = pTVar1;
		func_0x026009b8();
		this.openedAt = -10.0;
		this.armed = true;
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
		this.tips = pUVar2;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipOn = pSVar3;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipLeft = pSVar3;
		func_0x026009b8();
		uStack_68 = 0xc;
		uStack_70 = 6;
		pSVar3 = func_0x02600ae4(bool____TypeInfo,&uStack_70);
		this.btnArmed = pSVar3;
		func_0x026009b8();
		pSVar4 = func_0x02600adc(float___TypeInfo,6);
		this.btnDepth = pSVar4;
		func_0x026009b8();
		pSVar4 = func_0x02600adc(float___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar4, _Field_<PrivateImplementationDetails>_5AECF577630385D6908D91D794A49DB0BD04438FB89EC1F17B677443A582CC37);
		this.btnFlash = pSVar4;
		func_0x026009b8(&this.btnFlash,pSVar4);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,0x80, Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.v = __this_00;
		func_0x026009b8(&this.v,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
		System_Collections_Generic_List<Color>.ctor(__this_01,0x80, Method_System_Collections_Generic_List<Color>__ctor__);
		this.c = __this_01;
		func_0x026009b8(&this.c,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_02,0xc0, Method_System_Collections_Generic_List<int>__ctor__);
		this.t = __this_02;
		func_0x026009b8(&this.t,__this_02);
		UnityEngine_MonoBehaviour.ctor(this);
		return;
	}
}

