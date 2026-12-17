// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class DropView // TypeDefIndex: 549
{
	// Fields
	[CompilerGenerated]
	private DropRecord <Record>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <LandedShown>k__BackingField; // 0x18
	private readonly Transform root; // 0x20
	private readonly Transform plane; // 0x28
	private readonly Transform crate; // 0x30
	private readonly Transform canopy; // 0x38
	private readonly Transform cords; // 0x40
	private readonly Transform flare; // 0x48
	private readonly Transform flareFx; // 0x50
	private readonly float glowRate; // 0x58
	private readonly float sparkRate; // 0x5C
	private readonly float smokeRate; // 0x60
	private int flareState; // 0x64
	private readonly Transform[] propT; // 0x68
	private readonly Transform[] boards; // 0x70
	private readonly Transform[] hinges; // 0x78
	private readonly BoxCollider[] boardCols; // 0x80
	private readonly Renderer[] fadeRenderers; // 0x88
	private readonly AudioSource planeAudio; // 0x90
	private readonly AudioSource flareAudio; // 0x98
	private readonly ParticleSystem smoke; // 0xA0
	private readonly ParticleSystem dust; // 0xA8
	private readonly ParticleSystem sparks; // 0xB0
	private readonly ParticleSystem glow; // 0xB8
	private MaterialPropertyBlock mpb; // 0xC0
	private float openT; // 0xC8
	private float fade; // 0xCC
	private bool chutePopped; // 0xD0
	private bool opened; // 0xD1
	private bool rustled; // 0xD2
	private static readonly int FadeId; // 0x0
	private const float CanopyRise = 3.2;
	private const float PackRise = 0.45;
	private const float CollapseTime = 2.4;
	private static readonly float RimR; // 0x4
	private static readonly float RimY; // 0x8
	private readonly ChuteLines lines; // 0xD8
	private readonly Vector3[] rimLocal; // 0xE0
	private readonly Vector3[] cornerTop; // 0xE8
	private readonly Vector3[] cornerFloor; // 0xF0
	private readonly Vector3[] endA; // 0xF8
	private readonly Vector3[] endB; // 0x100
	private readonly Vector3[] farFrom; // 0x108
	private readonly Vector3[] farTo; // 0x110
	private float ropeLength; // 0x118
	private bool linesInit; // 0x11C
	private float landedAt; // 0x120
	private const float CollapseDelay = 0.25;
	private bool animatedLanding; // 0x124
	private bool canopySettled; // 0x125
	private Vector3 canopyLandPos; // 0x128
	private Vector3 canopyLandScale; // 0x134
	private Vector3 sideDir; // 0x140
	private Quaternion canopyLandRot; // 0x14C
	private float curSxz; // 0x15C
	private float curSy; // 0x160

	// Properties
	public DropRecord Record { get; set; }
	public bool LandedShown { get; set; }
	public Transform Crate { get; }
	public Transform Collapsed { get; }
	public Transform[] Boards { get; }
	public Transform Flare { get; }
	private static DeathmatchSettings S { get; }
	private float Wall { get; }

	// Methods

	[CompilerGenerated]
	public DropRecord get_Record()
	{
		return this._Record_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Record(DropRecord value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_DropRecord_o **ppWVar4;

		ppWVar4 = &this._Record_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public bool get_LandedShown()
	{
		return this._LandedShown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LandedShown(bool value)
	{
		this._LandedShown_k__BackingField = value;
		return;
	}

	public Transform get_Crate()
	{
		return this.crate;
	}

	public Transform get_Collapsed()
	{
		return this.canopy;
	}

	public Transform[] get_Boards()
	{
		return this.boards;
	}

	public Transform get_Flare()
	{
		return this.flare;
	}

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	private float get_Wall()
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DropView_TypeInfo,method);
		}
		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar1 != null) {
			return (pWVar1.crateSize).y + -0.025;
		}
		ThrowNullReferenceException();
	}

	public void .ctor(Transform parent, Material crateMat, Material planeMat, Material chuteMat, Material smokeMat, Material sparkMat, Material beaconMat, AudioClip clip)
	{
		float *pfVar1;
		undefined1 auVar2 [12];
		int iVar3;
		bool bVar4;
		UnityEngine_Transform_array *pUVar5;
		UnityEngine_BoxCollider_array *pUVar6;
		UnityEngine_BoxCollider_array **ppUVar7;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Vector3_array **ppUVar9;
		UnityEngine_Vector3_array **ppUVar10;
		UnityEngine_GameObject_o *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		System_Collections_Generic_List_Renderer__o *list;
		UnityEngine_Mesh_o *pUVar13;
		UnityEngine_MeshRenderer_o *pUVar14;
		System_String_o *pSVar15;
		long lVar16;
		UnityEngine_MeshFilter_o *pUVar17;
		UnityEngine_Renderer_o *pUVar18;
		UnityEngine_AudioSource_o *pUVar19;
		Wardraft_Match_DeathmatchSettings_o *pWVar20;
		long lVar21;
		long lVar22;
		long lVar23;
		Wardraft_Match_DropView_o *__this_00;
		UnityEngine_BoxCollider_o *pUVar24;
		Il2CppObject *pIVar25;
		Wardraft_Match_ChuteLines_o *__this_01;
		UnityEngine_ParticleSystem_o *pUVar26;
		UnityEngine_Transform_o *pUVar27;
		UnityEngine_Renderer_array *pUVar28;
		UnityEngine_MaterialPropertyBlock_o *__this_02;
		MethodInfo *method_00;
		UnityEngine_AudioClip_o *value;
		MethodInfo *method_01;
		MethodInfo *pMVar29;
		UnityEngine_Material_o *method_02;
		UnityEngine_Vector3_StaticFields *pUVar30;
		long lVar31;
		UnityEngine_AudioClip_array *pUVar32;
		UnityEngine_Vector3_array *pUVar33;
		uint uVar34;
		UnityEngine_Transform_array *pUVar35;
		Wardraft_Match_ChuteLines_o **ppWVar36;
		UnityEngine_ParticleSystem_o **ppUVar37;
		Wardraft_Audio_SoundSet_o *pWVar38;
		UnityEngine_AudioSource_o **ppUVar39;
		ulong uVar40;
		UnityEngine_Transform_o **ppUVar41;
		UnityEngine_Transform_array **ppUVar42;
		UnityEngine_Transform_array **ppUVar43;
		UnityEngine_Transform_o **ppUVar44;
		UnityEngine_Transform_array **ppUVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		undefined8 uVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		undefined8 uVar54;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o color;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		undefined1 auVar56 [16];
		float fStack_d8;
		float fStack_d4;
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_b8;
		int iStack_ac;
		undefined8 uStack_a8;

		method_02 = smokeMat;
		uStack_a8 = 0;
		iStack_ac = 0;
		UStack_b8.m_ParticleSystem = 0x0;
		pUVar5 = func_0x02600adc(UnityEngine_Transform___TypeInfo,4);
		ppUVar43 = &this.propT;
		*ppUVar43 = pUVar5;
		func_0x026009b8(ppUVar43,pUVar5);
		pUVar5 = func_0x02600adc(UnityEngine_Transform___TypeInfo,7);
		ppUVar45 = &this.boards;
		*ppUVar45 = pUVar5;
		func_0x026009b8(ppUVar45,pUVar5);
		pUVar5 = func_0x02600adc(UnityEngine_Transform___TypeInfo,4);
		ppUVar42 = &this.hinges;
		*ppUVar42 = pUVar5;
		func_0x026009b8(ppUVar42,pUVar5);
		pUVar6 = func_0x02600adc(UnityEngine_BoxCollider___TypeInfo,7);
		ppUVar7 = &this.boardCols;
		*ppUVar7 = pUVar6;
		func_0x026009b8();
		this.openT = -1.0;
		this.fade = 1.0;
		pUVar8 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		ppUVar9 = &this.rimLocal;
		*ppUVar9 = pUVar8;
		func_0x026009b8();
		pUVar8 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		ppUVar10 = &this.cornerTop;
		*ppUVar10 = pUVar8;
		func_0x026009b8();
		pUVar8 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		this.cornerFloor = pUVar8;
		func_0x026009b8();
		pUVar8 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		this.endA = pUVar8;
		func_0x026009b8(&this.endA,pUVar8);
		pUVar8 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		this.endB = pUVar8;
		func_0x026009b8(&this.endB);
		pUVar8 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		this.farFrom = pUVar8;
		func_0x026009b8(&this.farFrom);
		pUVar8 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		this.farTo = pUVar8;
		func_0x026009b8(&this.farTo);
		uVar49 = NEON_fmov(0x3f800000,4);
		pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar46 = (pUVar30.oneVector).y;
		fVar47 = (pUVar30.oneVector).z;
		(this.canopyLandScale).x = (pUVar30.oneVector).x;
		(this.canopyLandScale).y = fVar46;
		(this.canopyLandScale).z = fVar47;
		this.curSxz = (float)(int)uVar49;
		this.curSy = (float)(int)((ulong)uVar49 >> 0x20);
		System_Object.ctor(this);
		pUVar11 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar11,"[Drop]");
		if (pUVar11 != null) {
			pUVar12 = UnityEngine_GameObject.get_transform(pUVar11);
			ppUVar41 = &this.root;
			*ppUVar41 = pUVar12;
			func_0x026009b8(ppUVar41,pUVar12);
			if (*ppUVar41 != null) {
				UnityEngine_Transform.SetParent(*ppUVar41,parent,false);
				list =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(list, Method_System_Collections_Generic_List<Renderer>__ctor__);
				pUVar12 = *ppUVar41;
				if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar13 = Wardraft_Match_DropMeshes.get_Plane();
				if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_DropView_TypeInfo);
				}
				pUVar14 = Wardraft_Match_DropView.Part("Plane",pUVar12,pUVar13,planeMat,list, method_02);
				if (pUVar14 != null) {
					pUVar12 = UnityEngine_Component.get_transform(pUVar14);
					ppUVar44 = &this.plane;
					*ppUVar44 = pUVar12;
					func_0x026009b8(ppUVar44,pUVar12);
					uVar34 = 0;
					uStack_a8 = uStack_a8 & 0xffffffff;
					do {
						pUVar5 = *ppUVar43;
						pSVar15 = System_Int32.ToString((int)&uStack_a8 + 4);
						pSVar15 = System_String.Concat("Prop",pSVar15);
						pUVar12 = *ppUVar44;
						if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
						}
						pUVar13 = Wardraft_Match_DropMeshes.get_Prop();
						if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Match_DropView_TypeInfo);
						}
						pUVar14 = Wardraft_Match_DropView.Part(pSVar15,pUVar12,pUVar13,planeMat,list,method_02);
						if ((pUVar14 == null) || (pUVar12 = UnityEngine_Component.get_transform(pUVar14), pUVar5 == null)) goto LAB_0280ee78;
						if ((pUVar12 != null) && (lVar16 = func_0x02600b70(pUVar12,(((pUVar5.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_0280ee80;
						if ((uint)pUVar5.Length <= uVar34) goto LAB_0280ee7c;
						pUVar5[(int)uVar34] = pUVar12;
						func_0x026009b8(pUVar5.m_Items + (int)uVar34,pUVar12);
						pUVar5 = *ppUVar43;
						if (pUVar5 == null) goto LAB_0280ee78;
						if ((uint)pUVar5.Length <= uStack_a8._4_4_) goto LAB_0280ee7c;
						pUVar8 = Wardraft_Match_DropMeshes.PropPositions;
						if (pUVar8 == null) goto LAB_0280ee78;
						if ((uint)pUVar8.Length <= uStack_a8._4_4_) goto LAB_0280ee7c;
						if (pUVar5[(int)uStack_a8._4_4_] == null) goto LAB_0280ee78;
						UnityEngine_Transform.set_localPosition(pUVar5[(int)uStack_a8._4_4_],pUVar8[(int)uStack_a8._4_4_]);
						uVar34 = uStack_a8._4_4_ + 1;
						uStack_a8 = CONCAT44(uVar34,(uint)uStack_a8);
					} while ((int)uVar34 < 4);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(beaconMat,null);
					if (bVar4) {
						pUVar11 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar11,"Beacons");
						if ((pUVar11 == null) || (pUVar12 = UnityEngine_GameObject.get_transform(pUVar11), pUVar12 == null)) goto LAB_0280ee78;
						UnityEngine_Transform.SetParent(pUVar12,*ppUVar44,false);
						pUVar17 =  UnityEngine_GameObject.AddComponent<object>(pUVar11, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
						if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
						}
						pUVar13 = Wardraft_Match_DropMeshes.get_Beacons();
						if (pUVar17 == null) goto LAB_0280ee78;
						UnityEngine_MeshFilter.set_sharedMesh(pUVar17,pUVar13);
						pUVar18 =  UnityEngine_GameObject.AddComponent<object>(pUVar11, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						if (pUVar18 == null) goto LAB_0280ee78;
						UnityEngine_Renderer.set_sharedMaterial(pUVar18,beaconMat);
						UnityEngine_Renderer.set_shadowCastingMode(pUVar18,0);
						UnityEngine_Renderer.set_receiveShadows(pUVar18,false);
						UnityEngine_Renderer.set_lightProbeUsage(pUVar18,0);
						UnityEngine_Renderer.set_reflectionProbeUsage(pUVar18,0);
					}
					if ((*ppUVar44 != null) && (pUVar11 = UnityEngine_Component.get_gameObject(*ppUVar44), pUVar11 != null)) {
						pUVar19 =  UnityEngine_GameObject.AddComponent<object>(pUVar11, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
						ppUVar39 = &this.planeAudio;
						*ppUVar39 = pUVar19;
						func_0x026009b8(ppUVar39,pUVar19);
						if (*ppUVar39 != null) {
							UnityEngine_AudioSource.set_clip(*ppUVar39,clip);
							if (*ppUVar39 != null) {
								UnityEngine_AudioSource.set_loop(*ppUVar39,true);
								if (*ppUVar39 != null) {
									UnityEngine_AudioSource.set_playOnAwake(*ppUVar39,false);
									if (*ppUVar39 != null) {
										UnityEngine_AudioSource.set_spatialBlend(*ppUVar39,1.0);
										if (*ppUVar39 != null) {
											UnityEngine_AudioSource.set_dopplerLevel(*ppUVar39,0.0);
											if (*ppUVar39 != null) {
												UnityEngine_AudioSource.set_rolloffMode(*ppUVar39,1);
												pUVar19 = *ppUVar39;
												if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar20 = Wardraft_Match_DeathmatchSettings.Get();
												if ((pWVar20 != null) && (pUVar19 != null)) {
													UnityEngine_AudioSource.set_minDistance(pUVar19,pWVar20.planeMinDistance);
													pUVar19 = *ppUVar39;
													pWVar20 = Wardraft_Match_DeathmatchSettings.Get();
													if ((pWVar20 != null) && (pUVar19 != null)) {
														UnityEngine_AudioSource.set_maxDistance(pUVar19,pWVar20.planeMaxDistance);
														if (*ppUVar39 != null) {
															UnityEngine_AudioSource.set_priority(*ppUVar39,0x14);
															pUVar19 = *ppUVar39;
															pWVar20 = Wardraft_Match_DeathmatchSettings.Get();
															if (((pWVar20 != null) && (pWVar20.planeLoop != null)) && (pUVar19 != null)) {
																UnityEngine_AudioSource.set_volume(pUVar19,pWVar20.planeLoop.volume);
																pUVar19 = *ppUVar39;
																if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Audio_AudioMix.Route(pUVar19,6);
																pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																UnityEngine_GameObject.ctor(pUVar11,"Crate");
																if (pUVar11 != null) {
																	pUVar12 = UnityEngine_GameObject.get_transform(pUVar11);
																	ppUVar44 = &this.crate;
																	*ppUVar44 = pUVar12;
																	func_0x026009b8(ppUVar44,pUVar12);
																	if (*ppUVar44 != null) {
																		UnityEngine_Transform.SetParent(*ppUVar44,*ppUVar41,false);
																		pWVar20 = Wardraft_Match_DeathmatchSettings.Get();
																		if (pWVar20 != null) {
																			fVar46 = (pWVar20.crateSize).y;
																			fVar47 = (pWVar20.crateSize).x;
																			fVar50 = (pWVar20.crateSize).z;
																			pUVar5 = *ppUVar45;
																			pUVar12 = *ppUVar44;
																			fVar51 = fVar47 + -0.05;
																			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			UVar55.y = 0.0;
																			UVar55.x = fVar51;
																			UVar55.z = fVar50 + -0.05;
																			pUVar13 = Wardraft_Match_DropMeshes.BoardBottom(UVar55);
																			pUVar14 = Wardraft_Match_DropView.Part("Bottom",pUVar12,pUVar13, crateMat,list,method_02);
																			if ((pUVar14 != null) && (pUVar12 = UnityEngine_Component.get_transform(pUVar14), pUVar5 != null)) {
																				if ((pUVar12 != null) && (lVar16 = func_0x02600b70(pUVar12,(((pUVar5.obj).klass). _1).element_class), lVar16 == 0)) {
		LAB_0280ee80:
																					uVar49 = func_0x02600cac();
																					FUN_02600b5c(uVar49,0);
																				}
																				if ((int)pUVar5.Length == 0) {
		LAB_0280ee7c:
																					ThrowIndexOutOfRangeException();
																				}
																				pUVar5[0] = pUVar12;
																				func_0x026009b8(pUVar5.m_Items,pUVar12);
																				pUVar5 = *ppUVar45;
																				if (pUVar5 != null) {
																					if ((int)pUVar5.Length == 0) goto LAB_0280ee7c;
																					if (pUVar5[0] != null) {
																						UnityEngine_Transform.set_localPosition(pUVar5[0], (UnityEngine_Vector3_o) (ZEXT412(0x3c4ccccd) << 0x20));
																						lVar16 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
																						if (lVar16 != 0) {
																							uVar34 = *(uint *)(lVar16 + 0x18);
																							if (uVar34 != 0) {
																								fVar48 = (UnityEngine_Vector3_TypeInfo.static_fields .rightVector).z;
																								*(undefined8 *)(lVar16 + 0x20) = *(undefined8 *) &UnityEngine_Vector3. rightVector;
																								*(float *)(lVar16 + 0x28) = fVar48;
																								if (cRam0000000005e091e5 == '\0') {
																									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																									cRam0000000005e091e5 = '\x01';
																									uVar34 = *(uint *)(lVar16 + 0x18);
																								}
																								if (1 < uVar34) {
																									fVar48 = (UnityEngine_Vector3_TypeInfo. static_fields.leftVector).z;
																									*(undefined8 *)(lVar16 + 0x2c) = *(undefined8 *) &UnityEngine_Vector3. leftVector;
																									*(float *)(lVar16 + 0x34) = fVar48;
																									if (cRam0000000005e09133 == '\0') {
																										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																										cRam0000000005e09133 = '\x01';
																										uVar34 = *(uint *)(lVar16 + 0x18);
																									}
																									if (2 < uVar34) {
																										fVar48 = (UnityEngine_Vector3_TypeInfo. static_fields.forwardVector).z;
																										*(undefined8 *)(lVar16 + 0x38) = *(undefined8 *) &UnityEngine_Vector3_TypeInfo.static_fields .forwardVector;
																										*(float *)(lVar16 + 0x40) = fVar48;
																										if (cRam0000000005e09255 == '\0') {
																											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																											cRam0000000005e09255 = '\x01';
																											uVar34 = *(uint *)(lVar16 + 0x18);
																										}
																										if (3 < uVar34) {
																											fVar48 = (UnityEngine_Vector3_TypeInfo. static_fields.backVector).z;
																											*(undefined8 *)(lVar16 + 0x44) = *(undefined8 *) &UnityEngine_Vector3_TypeInfo. static_fields.backVector;
																											*(float *)(lVar16 + 0x4c) = fVar48;
																											lVar21 = func_0x02600adc(float___TypeInfo,4);
																											if (lVar21 == 0) goto LAB_0280ee78;
																											uVar34 = *(uint *)(lVar21 + 0x18);
																											if (uVar34 != 0) {
																												fVar47 = fVar47 * 0.5;
																												*(float *)(lVar21 + 0x20) = fVar47;
																												if ((uVar34 != 1) && (*(float *)(lVar21 + 0x24) = fVar47, 2 < uVar34)) {
																													fVar48 = fVar50 * 0.5;
																													*(float *)(lVar21 + 0x28) = fVar48;
																													if (uVar34 != 3) {
																														*(float *)(lVar21 + 0x2c) = fVar48;
																														lVar22 = func_0x02600adc(float___TypeInfo, 4);
																														if (lVar22 != 0) {
																															uVar34 = *(uint *)(lVar22 + 0x18);
																															if ((((uVar34 == 0) || (*(float *)(lVar22 + 0x20) = fVar50, uVar34 == 1)) || (*(float *)(lVar22 + 0x24) = fVar50, uVar34 < 3)) || (*(float *)(lVar22 + 0x28) = fVar51, uVar34 == 3)) goto LAB_0280ee7c;
																															uVar34 = 0;
																															*(float *)(lVar22 + 0x2c) = fVar51;
																															uStack_a8 = uStack_a8 & 0xffffffff00000000;
																															do {
																																pUVar5 = *ppUVar42;
																																pSVar15 = System_Int32.ToString((int)&uStack_a8);
																																pSVar15 = System_String.Concat("Hinge",pSVar15);
																										pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar11,pSVar15);
																										if ((pUVar11 == null) || (pUVar12 = UnityEngine_GameObject.get_transform(pUVar11), pUVar5 == null)) goto LAB_0280ee78;
																										if ((pUVar12 != null) && (lVar23 = func_0x02600b70(pUVar12,(((pUVar5. obj).klass)._1).element_class), lVar23 == 0)) goto LAB_0280ee80;
																										if ((uint)pUVar5.Length <= uVar34) goto LAB_0280ee7c;
																										pUVar5[(int)uVar34] = pUVar12;
																										func_0x026009b8(pUVar5.m_Items + (int)uVar34, pUVar12);
																										pUVar5 = *ppUVar42;
																										if (pUVar5 == null) goto LAB_0280ee78;
																										if ((uint)pUVar5.Length <= (uint)uStack_a8) goto LAB_0280ee7c;
																										if (pUVar5[(int)(uint)uStack_a8] == null) goto LAB_0280ee78;
																										UnityEngine_Transform.SetParent(pUVar5[(int)(uint)uStack_a8], *ppUVar44,false);
																										pUVar5 = *ppUVar42;
																										if (pUVar5 == null) goto LAB_0280ee78;
																										lVar23 = (long)(int)(uint)uStack_a8;
																										if ((((uint)pUVar5.Length <= (uint)uStack_a8) || (*(uint *)(lVar16 + 0x18) <= (uint)uStack_a8)) || (*(uint *)(lVar21 + 0x18) <= (uint)uStack_a8)) goto LAB_0280ee7c;
																										if (pUVar5[lVar23] == null) goto LAB_0280ee78;
																										lVar31 = lVar16 + lVar23 * 0xc;
																										fVar51 = *(float *)(lVar21 + lVar23 * 4 + 0x20);
																										value_01.z = fVar51 * *(float *)(lVar31 + 0x28);
																										value_01.y = fVar51 * *(float *)(lVar31 + 0x24);
																										value_01.x = fVar51 * *(float *)(lVar31 + 0x20);
																										UnityEngine_Transform.set_localPosition(pUVar5[lVar23],value_01);
																										pUVar5 = *ppUVar42;
																										if (pUVar5 == null) goto LAB_0280ee78;
																										if (((uint)pUVar5.Length <= (uint)uStack_a8) || (*(uint *)(lVar16 + 0x18) <= (uint)uStack_a8)) goto LAB_0280ee7c;
																										pUVar12 = pUVar5[(int)(uint)uStack_a8];
																										UVar55 = * (lVar16 + (long)(int)(uint)uStack_a8 * 0xc + 0x20);
																										value_00 = UnityEngine_Quaternion.LookRotation(UVar55, UnityEngine_Vector3. upVector);
																										if (pUVar12 == null) goto LAB_0280ee78;
																										UnityEngine_Transform.set_localRotation(pUVar12,value_00);
																										pUVar35 = *ppUVar45;
																										iVar3 = (uint)uStack_a8;
																										pSVar15 = System_Int32.ToString((int)&uStack_a8);
																										__this_00 =  System_String.Concat("Wall", pSVar15);
																										pUVar5 = *ppUVar42;
																										if (pUVar5 == null) goto LAB_0280ee78;
																										if (((uint)pUVar5.Length <= (uint)uStack_a8) || (*(uint *)(lVar22 + 0x18) <= (uint)uStack_a8)) goto LAB_0280ee7c;
																										pUVar12 = pUVar5[(int)(uint)uStack_a8];
																										fVar52 = *(float *)(lVar22 + (long)(int)(uint) uStack_a8 * 4 + 0x20);
																										fVar51 = Wardraft_Match_DropView.get_Wall(__this_00,method_00);
																										if ((Wardraft_Match_DropMeshes_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										pUVar13 = Wardraft_Match_DropMeshes.BoardWall(fVar52,fVar51);
																										if ((Wardraft_Match_DropView_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Match_DropView_TypeInfo);
																										}
																										pUVar14 = Wardraft_Match_DropView.Part(__this_00, pUVar12,pUVar13,crateMat,list,method_02);
																										if ((pUVar14 == null) || (pUVar12 = UnityEngine_Component.get_transform(pUVar14), pUVar35 == null)) goto LAB_0280ee78;
																										if ((pUVar12 != null) && (lVar23 = func_0x02600b70(pUVar12,(((pUVar35. obj).klass) ._1). element_class), lVar23 == 0)) goto LAB_0280ee80;
																										if ((uint)pUVar35.Length <= iVar3 + 1U) goto LAB_0280ee7c;
																										pUVar35[(int)(iVar3 + 1U)] = pUVar12;
																										auVar56 = func_0x026009b8(pUVar35.m_Items + (int)(iVar3 + 1U), pUVar12);
																										pUVar5 = *ppUVar45;
																										if (pUVar5 == null) goto LAB_0280ee78;
																										if ((uint)pUVar5.Length <= (uint)uStack_a8 + 1) goto LAB_0280ee7c;
																										pUVar12 = pUVar5.m_Items [(int)((uint)uStack_a8 + 1)];
																										fVar51 = Wardraft_Match_DropView.get_Wall(auVar56._0_8_,auVar56._8_8_);
																										if (pUVar12 == null) goto LAB_0280ee78;
																										auVar2._4_4_ = fVar51 * 0.5;
																										auVar2._0_4_ = 0x3c4ccccd;
																										auVar2._8_4_ = 0;
																										UnityEngine_Transform.set_localPosition(pUVar12,(UnityEngine_Vector3_o) (auVar2 << 0x20));
																										uVar34 = (uint)uStack_a8 + 1;
																										uStack_a8 = CONCAT44(uStack_a8._4_4_,uVar34);
																										} while ((int)uVar34 < 4);
																										iStack_ac = 0;
																										do {
																											iVar3 = iStack_ac;
																											pUVar5 = *ppUVar45;
																											pSVar15 = System_Int32.ToString((int)&iStack_ac);
																											pSVar15 = System_String.Concat("Lid", pSVar15);
																											pUVar12 = *ppUVar44;
																											if ((Wardraft_Match_DropMeshes_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
																										}
																										pUVar13 = Wardraft_Match_DropMeshes.BoardWall(fVar47,fVar50);
																										if ((Wardraft_Match_DropView_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Match_DropView_TypeInfo);
																										}
																										pUVar14 = Wardraft_Match_DropView.Part(pSVar15,pUVar12,pUVar13, crateMat,list, method_02);
																										if ((pUVar14 == null) || (pUVar12 = UnityEngine_Component.get_transform(pUVar14), pUVar5 == null)) goto LAB_0280ee78;
																										if ((pUVar12 != null) && (lVar16 = func_0x02600b70(pUVar12,(((pUVar5. obj).klass)._1).element_class), lVar16 == 0)) goto LAB_0280ee80;
																										if ((uint)pUVar5.Length <= iVar3 + 5U) goto LAB_0280ee7c;
																										pUVar5[(long)iVar3 + 5] = pUVar12;
																										func_0x026009b8(pUVar5.m_Items + (long)iVar3 + 5, pUVar12);
																										iStack_ac = iStack_ac + 1;
																										} while (iStack_ac < 2);
																										uVar40 = 0;
																										lVar16 = 0x20;
																										do {
																											pUVar5 = *ppUVar45;
																											if (pUVar5 == null) goto LAB_0280ee78;
																											if ((uint)pUVar5.Length <= uVar40) goto LAB_0280ee7c;
																											if (((pUVar5[uVar40] == null) || (pUVar17 = 

																										UnityEngine_Component.GetComponent<object>( pUVar5[uVar40], 

																										Method_UnityEngine_Component_GetComponent<MeshFilter>__), pUVar17 == null)) || (pUVar13 = UnityEngine_MeshFilter.get_sharedMesh(pUVar17), pUVar13 == null)) goto LAB_0280ee78;
																										UnityEngine_Mesh.get_bounds(&UStack_d0,pUVar13);
																										fVar52 = UStack_d0.m_Extents.z;
																										fVar51 = UStack_d0.m_Extents.y;
																										fVar50 = UStack_d0.m_Extents.x;
																										UVar55 = UStack_d0.m_Center;
																										pUVar5 = *ppUVar45;
																										if (pUVar5 == null) goto LAB_0280ee78;
																										if ((uint)pUVar5.Length <= uVar40) goto LAB_0280ee7c;
																										if (pUVar5[uVar40] == null) goto LAB_0280ee78;
																										pUVar6 = *ppUVar7;
																										pUVar11 = UnityEngine_Component.get_gameObject( pUVar5[uVar40]);
																										if ((pUVar11 == null) || (pUVar24 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar11,

																										Method_UnityEngine_GameObject_AddComponent<BoxCollider>__), pUVar6 == null)) goto LAB_0280ee78;
																										if ((pUVar24 != null) && (lVar21 = func_0x02600b70(pUVar24,(((pUVar6 .obj).klass)._1).element_class), lVar21 == 0)) goto LAB_0280ee80;
																										if ((uint)pUVar6.Length <= uVar40) goto LAB_0280ee7c;
																										pUVar6[uVar40] = pUVar24;
																										func_0x026009b8((long)pUVar6.m_Items + lVar16 + -0x20,pUVar24);
																										pUVar6 = *ppUVar7;
																										if (pUVar6 == null) goto LAB_0280ee78;
																										if ((uint)pUVar6.Length <= uVar40) goto LAB_0280ee7c;
																										if (pUVar6[uVar40] == null) goto LAB_0280ee78;
																										UnityEngine_BoxCollider.set_center(pUVar6[uVar40],UVar55);
																										pUVar6 = *ppUVar7;
																										if (pUVar6 == null) goto LAB_0280ee78;
																										if ((uint)pUVar6.Length <= uVar40) goto LAB_0280ee7c;
																										if (pUVar6[uVar40] == null) goto LAB_0280ee78;
																										value_02.z = fVar52 + fVar52;
																										value_02.y = fVar51 + fVar51;
																										value_02.x = fVar50 + fVar50;
																										UnityEngine_BoxCollider.set_size(pUVar6[uVar40],value_02);
																										pUVar6 = *ppUVar7;
																										if (pUVar6 == null) goto LAB_0280ee78;
																										if ((uint)pUVar6.Length <= uVar40) goto LAB_0280ee7c;
																										if ( pUVar6[uVar40] == null) goto LAB_0280ee78;
																										UnityEngine_Collider.set_enabled( pUVar6[uVar40],false);
																										pUVar5 = *ppUVar45;
																										if (pUVar5 == null) goto LAB_0280ee78;
																										if ((uint)pUVar5.Length <= uVar40) goto LAB_0280ee7c;
																										if (((pUVar5[uVar40] == null) || (pUVar11 = UnityEngine_Component.get_gameObject( pUVar5[uVar40]), pUVar11 == null)) || (pIVar25 = UnityEngine_GameObject.AddComponent<object>(pUVar11,

																										Method_UnityEngine_GameObject_AddComponent<ImpactSurface>__), pIVar25 == null)) goto LAB_0280ee78;
																										uVar40 = uVar40 + 1;
																										lVar16 = lVar16 + 8;
																										*(undefined4 *)&pIVar25[2].klass = 2;
																										} while (uVar40 != 7);
																										pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar11,"Canopy");
																										if (pUVar11 != null) {
																											pUVar12 = UnityEngine_GameObject.get_transform(pUVar11);
																											ppUVar44 = &this.canopy;
																											*ppUVar44 = pUVar12;
																											func_0x026009b8(ppUVar44,pUVar12);
																											if (*ppUVar44 != null)
																											{
																												UnityEngine_Transform.SetParent(*ppUVar44,*ppUVar41,false);
																												pUVar12 = *ppUVar44;
																												if ((Wardraft_Match_DropMeshes_TypeInfo._2). cctor_finished == 0) {
																													func_0x02600b6c();
																												}
																												pUVar13 = Wardraft_Match_DropMeshes.get_Canopy();
																										if ((Wardraft_Match_DropView_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Match_DropView_TypeInfo);
																										}
																										Wardraft_Match_DropView.Part("Shell",pUVar12,pUVar13, chuteMat,list,method_02);
																										__this_01 =  func_0x02600c80(Wardraft_Match_ChuteLines_TypeInfo);
																										color.b = 0.26;
																										color.a = 1.0;
																										color.r = 0.3;
																										color.g = 0.3;
																										Wardraft_Match_ChuteLines.ctor(__this_01,color);
																										ppWVar36 = &this.lines;
																										*ppWVar36 = __this_01;
																										func_0x026009b8(ppWVar36,__this_01);
																										if ((*ppWVar36 != null) && (pUVar14 = Wardraft_Match_DropView.Part("Cords", *ppUVar41, (*ppWVar36).mesh, chuteMat,list, method_02), pUVar14 != null))
																										{
																											pUVar12 = UnityEngine_Component.get_transform( pUVar14);
																											ppUVar44 = &this.cords;
																											*ppUVar44 = pUVar12;
																											func_0x026009b8(ppUVar44,pUVar12);
																											if ((*ppUVar44 != null) && (pUVar18 = 

																										UnityEngine_Component.GetComponent<object>(*ppUVar44, 

																										Method_UnityEngine_Component_GetComponent<MeshRenderer>__), pUVar18 != null)) {
																											UnityEngine_Renderer.set_lightProbeUsage(pUVar18,0);
																											uVar40 = 0;
																											lVar16 = 0x28;
																											do {
																												fVar50 = ((float)(int)uVar40 + 0.5) * 3.1415927;
																												pUVar8 = *ppUVar9;
																												fVar51 = (fVar50 + fVar50) * 0.125;
																												fVar50 = (float)func_0x05699b00(fVar51);
																												if ((Wardraft_Match_DropView_TypeInfo._2). cctor_finished == 0) {
																													func_0x02600b6c();
																												}
																												fVar52 = Wardraft_Match_DropView_TypeInfo. static_fields.RimR;
																												fVar53 = Wardraft_Match_DropView_TypeInfo. static_fields.RimY;
																												fVar51 = (float)func_0x05699af0(fVar51);
																												if (pUVar8 == null) goto LAB_0280ee78;
																												if ((uint)pUVar8.Length <= uVar40) goto LAB_0280ee7c;
																												pfVar1 = (float *)((long)pUVar8.m_Items + lVar16 + -0x20);
																												pfVar1[-2] = fVar50 * fVar52;
																												pfVar1[-1] = fVar53;
																												*pfVar1 = fVar51 * fVar52;
																												pUVar8 = *ppUVar10;
																												func_0x05699b70(((float)((uint)(uVar40 >> 1) & 0x7fffffff) + 0.5) * 3.1415927 * 0.5,&fStack_d4, &fStack_d8);
																												fVar50 = fVar47 + -0.06;
																												if (fStack_d8 < 0.0) {
																													fVar50 = -(fVar47 + -0.06);
																												}
																												fVar51 = fVar48 + -0.06;
																												if (fStack_d4 < 0.0) {
																													fVar51 = -(fVar48 + -0.06);
																												}
																												if (pUVar8 == null) goto LAB_0280ee78;
																												if ((uint)pUVar8.Length <= uVar40) goto LAB_0280ee7c;
																												pfVar1 = (float *)((long)pUVar8.m_Items + lVar16 + -0x20);
																												pfVar1[-2] = fVar50;
																												pfVar1[-1] = fVar46;
																												*pfVar1 = fVar51;
																												pUVar8 = *ppUVar10;
																												if (pUVar8 == null) goto LAB_0280ee78;
																												if ((uint)pUVar8.Length <= uVar40) goto LAB_0280ee7c;
																												pUVar33 = this.cornerFloor;
																												if (pUVar33 == null) goto LAB_0280ee78;
																												if ((uint)pUVar33.Length <= uVar40) goto LAB_0280ee7c;
																												pfVar1 = (float *)((long)pUVar8.m_Items + lVar16 + -0x20);
																												fVar50 = pfVar1[-2];
																												fVar51 = *pfVar1;
																												pfVar1 = (float *)((long)pUVar33.m_Items + lVar16 + -0x20);
																												pfVar1[-1] = 0.025;
																												pfVar1[-2] = fVar50 * 0.8;
																												*pfVar1 = fVar51 * 0.8;
																												pUVar8 = this.cornerTop;
																												if (pUVar8 == null) goto LAB_0280ee78;
																												if ((uint)pUVar8.Length <= uVar40) goto LAB_0280ee7c;
																												pUVar33 = *ppUVar9;
																												if (pUVar33 == null) goto LAB_0280ee78;
																												if ((uint)pUVar33.Length <= uVar40) goto LAB_0280ee7c;
																												fVar50 = this.ropeLength;
																												fVar51 = *(float *)((long)pUVar8.m_Items + lVar16 + -0x28);
																												uVar49 = *(undefined8 *) ((long)(pUVar8.m_Items + -3) + lVar16);
																												fVar52 = *(float *)((long)pUVar33.m_Items + lVar16 + -0x28);
																												uVar54 = *(undefined8 *) ((long)(pUVar33.m_Items + -3) + lVar16);
																												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																													func_0x02600b6c();
																												}
																												fVar51 = fVar51 - (fVar52 + 0.0);
																												fVar52 = (float)uVar49 - (fVar46 + 3.2 + (float)uVar54);
																												fVar53 = (float)((ulong)uVar49 >> 0x20) - ((float)((ulong)uVar54 >> 0x20) + 0.0);
																												fVar51 = SQRT(fVar53 * fVar53 + fVar51 * fVar51 + fVar52 * fVar52);
																												lVar16 = lVar16 + 0xc;
																												if (fVar50 <= fVar51) {
																													fVar50 = fVar51;
																												}
																												uVar40 = uVar40 + 1;
																												this.ropeLength = fVar50;
																											} while (lVar16 != 0x88);
																											pUVar12 = *ppUVar41;
																											if ((Wardraft_Match_DropMeshes_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											pUVar13 = Wardraft_Match_DropMeshes.get_Flare();
																											if ((Wardraft_Match_DropView_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c(Wardraft_Match_DropView_TypeInfo);
																										}
																										pUVar14 = Wardraft_Match_DropView.Part("Flare",pUVar12,pUVar13,planeMat,list, method_02);
																										if (pUVar14 != null)
																										{
																											pUVar12 = UnityEngine_Component.get_transform( pUVar14);
																											this.flare = pUVar12;
																											func_0x026009b8();
																											pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar11,"FlareFx");
																										if ((pUVar11 != null) && (pUVar12 = UnityEngine_GameObject.get_transform(pUVar11), pUVar12 != null)) {
																											pMVar29 = 0x0;
																											UnityEngine_Transform.SetParent(pUVar12,this.flare,false);
																											UnityEngine_Transform.set_localPosition(pUVar12,(UnityEngine_Vector3_o) (ZEXT412(0x3ea3d70a) << 0x20));
																											this.flareFx = pUVar12;
																											func_0x026009b8(&this.flareFx,pUVar12);
																											pUVar11 = UnityEngine_Component.get_gameObject( pUVar12);
																											if (pUVar11 != null)
																											{
																												pUVar26 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar11,

																										Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
																										ppUVar37 = &this.glow;
																										*ppUVar37 = pUVar26;
																										func_0x026009b8(ppUVar37,pUVar26);
																										Wardraft_Match_DropView.SetupGlow(*ppUVar37,sparkMat,pMVar29);
																										pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar11,"Sparks");
																										if ((pUVar11 != null) && (pUVar27 = UnityEngine_GameObject.get_transform(pUVar11), pUVar27 != null)) {
																											pMVar29 = 0x0;
																											UnityEngine_Transform.SetParent(pUVar27,pUVar12,false);
																											pUVar26 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar11,

																										Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
																										ppUVar37 = &this.sparks;
																										*ppUVar37 = pUVar26;
																										func_0x026009b8(ppUVar37,pUVar26);
																										Wardraft_Match_DropView.SetupSparks(*ppUVar37,sparkMat,pMVar29);
																										pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar11,"Smoke");
																										if ((pUVar11 != null) && (pUVar27 = UnityEngine_GameObject.get_transform(pUVar11), pUVar27 != null)) {
																											pMVar29 = 0x0;
																											UnityEngine_Transform.SetParent(pUVar27,pUVar12,false);
																											pUVar26 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar11,

																										Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
																										ppUVar37 = &this.smoke;
																										*ppUVar37 = pUVar26;
																										func_0x026009b8(ppUVar37,pUVar26);
																										Wardraft_Match_DropView.SetupSmoke(*ppUVar37,smokeMat,pMVar29);
																										pUVar11 = UnityEngine_Component.get_gameObject( pUVar12);
																										if (pUVar11 != null) {
																											pUVar19 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar11,

																										Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
																										ppUVar39 = &this.flareAudio;
																										*ppUVar39 = pUVar19;
																										func_0x026009b8(ppUVar39,pUVar19);
																										pWVar20 = Wardraft_Match_DeathmatchSettings.Get();
																										if ((pWVar20 != null) && (pWVar38 = pWVar20.flareLoop, pWVar38 != null)) {
																											pUVar32 = pWVar38.clips;
																											if ((pUVar32 == null) || (pUVar32.Length == 0)) {
																												value = 0x0;
																											}
																											else {
																												if ((int)pUVar32.Length == 0) goto LAB_0280ee7c;
																												value = pUVar32[0];
																											}
																											if (*ppUVar39 != null) {
																												UnityEngine_AudioSource.set_clip(*ppUVar39,value);
																												if (*ppUVar39 != null) {
																													UnityEngine_AudioSource.set_loop(*ppUVar39,true);
																													if (*ppUVar39 != null) {
																														UnityEngine_AudioSource.set_playOnAwake(*ppUVar39,false);
																														if (*ppUVar39 != null) {

																										UnityEngine_AudioSource.set_spatialBlend(*ppUVar39,1.0);
																										if (*ppUVar39 != null)
																										{
																											UnityEngine_AudioSource.set_dopplerLevel(*ppUVar39,0.0);
																											if (*ppUVar39 != null) {
																												UnityEngine_AudioSource.set_rolloffMode(*ppUVar39,1);
																												if (*ppUVar39 != null) {
																													UnityEngine_AudioSource.set_minDistance(*ppUVar39,pWVar38.minDistance);
																													if (*ppUVar39 != null) {
																														UnityEngine_AudioSource.set_maxDistance(*ppUVar39,pWVar38.maxDistance);
																														if (*ppUVar39 != null) {
																															UnityEngine_AudioSource.set_volume(*ppUVar39,pWVar38.volume);
																															pUVar19 = *ppUVar39;
																															if ((Wardraft_Audio_AudioMix_TypeInfo. _2).cctor_finished == 0) {
																																func_0x02600b6c();
																															}
																															Wardraft_Audio_AudioMix.Route(pUVar19,5);
																															pUVar11 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																										UnityEngine_GameObject.ctor(pUVar11,"Dust");
																										if ((pUVar11 != null) && (pUVar12 = UnityEngine_GameObject.get_transform(pUVar11), pUVar12 != null)) {
																											pMVar29 = 0x0;
																											UnityEngine_Transform.SetParent(pUVar12,this.root,false);
																											pUVar26 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar11,

																										Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
																										ppUVar37 = &this.dust;
																										*ppUVar37 = pUVar26;
																										func_0x026009b8(ppUVar37,pUVar26);
																										pUVar26 = *ppUVar37;
																										if ((Wardraft_Match_DropView_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Match_DropView.SetupDust(pUVar26,smokeMat,pMVar29);
																										if (list != null)
																										{
																											pUVar28 = 

																										System_Collections_Generic_List<object>.ToArray(list,  Method_System_Collections_Generic_List<Renderer>_ToArray__);
																										this.fadeRenderers = pUVar28;
																										func_0x026009b8();
																										__this_02 = func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
																										UnityEngine_MaterialPropertyBlock.ctor(__this_02);
																										this.mpb = __this_02;
																										func_0x026009b8(&this.mpb,__this_02);
																										if (this.glow != null) {
																											UStack_b8 = UnityEngine_ParticleSystem.get_emission(this.glow);
																										fVar46 = UnityEngine_ParticleSystem_EmissionModule.get_rateOverTimeMultiplier(&UStack_b8);
																										this.glowRate = fVar46;
																										if (this.sparks != null) {
																											UStack_b8 = UnityEngine_ParticleSystem.get_emission(this.sparks);
																										fVar46 = UnityEngine_ParticleSystem_EmissionModule.get_rateOverTimeMultiplier(&UStack_b8);
																										this.sparkRate = fVar46;
																										if (this.smoke != null) {
																											UStack_b8 = UnityEngine_ParticleSystem.get_emission(this.smoke);
																										fVar46 = UnityEngine_ParticleSystem_EmissionModule.get_rateOverTimeMultiplier(&UStack_b8);
																										this.smokeRate = fVar46;
																										Wardraft_Match_DropView.Hide(this,method_01);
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
																										goto LAB_0280ee78;
																										}
																										}
																										}
																										}
																									}
																								}
																							}
																							goto LAB_0280ee7c;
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
		LAB_0280ee78:
		ThrowNullReferenceException();
	}

	private static MeshRenderer Part(string name, Transform parent, Mesh mesh, Material mat, List<Renderer> list)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Renderer_array *pUVar3;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (__this_01 != null) {
				UnityEngine_MeshFilter.set_sharedMesh(__this_01,mesh);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
				if (__this_02 != null) {
					UnityEngine_Renderer.set_sharedMaterial(__this_02,mat);
					UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
					UnityEngine_Renderer.set_receiveShadows(__this_02,false);
					UnityEngine_Renderer.set_lightProbeUsage(__this_02,1);
					UnityEngine_Renderer.set_reflectionProbeUsage(__this_02,0);
					pMVar2 = Method_System_Collections_Generic_List<Renderer>_Add__;
					if (list != null) {
						pUVar3 = list._items;
						list._version = list._version + 1;
						if (pUVar3 != null) {
							uVar1 = list._size;
							if (uVar1 < (uint)pUVar3.Length) {
								list._size = uVar1 + 1;
								pUVar3[(int)uVar1] = __this_02;
								func_0x026009b8(pUVar3.m_Items + (int)uVar1,__this_02);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(list,__this_02,*(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							return __this_02;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static ParticleSystemRenderer Base(ParticleSystem ps, Material mat, int max, float lifeMin, float lifeMax)
	{
		UnityEngine_Renderer_o *this;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_80;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_60;
		UnityEngine_ParticleSystem_MainModule_o UStack_28;

		if (ps != null) {
			UnityEngine_ParticleSystem.Stop(ps,true,0);
			UStack_28 = UnityEngine_ParticleSystem.get_main(ps);
			UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_28,true);
			UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_28,false);
			UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_28,5.0);
			UStack_60.m_CurveMin = 0x0;
			UStack_60.m_Mode = 0;
			UStack_60.m_CurveMultiplier = 0.0;
			UStack_60.m_ConstantMin = 0.0;
			UStack_60.m_ConstantMax = 0.0;
			UStack_60.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_60,lifeMin,lifeMax);
			UStack_80.m_CurveMin = UStack_60.m_CurveMin;
			UStack_80.m_Mode = UStack_60.m_Mode;
			UStack_80.m_CurveMultiplier = UStack_60.m_CurveMultiplier;
			UStack_80.m_ConstantMin = UStack_60.m_ConstantMin;
			UStack_80.m_ConstantMax = UStack_60.m_ConstantMax;
			UStack_80.m_CurveMax = UStack_60.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_28,&UStack_80);
			UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_28,max);
			UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_28,1);
			this =  UnityEngine_Component.GetComponent<object>(ps,  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__);
			if (this != null) {
				UnityEngine_Renderer.set_sharedMaterial(this,mat);
				UnityEngine_ParticleSystemRenderer.set_renderMode(this,0);
				UnityEngine_ParticleSystemRenderer.set_sortMode(this,0);
				UnityEngine_Renderer.set_shadowCastingMode(this,0);
				UnityEngine_Renderer.set_receiveShadows(this,false);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	private static void SetupSmoke(ParticleSystem ps, Material mat)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		UnityEngine_ParticleSystemRenderer_o *this;
		UnityEngine_AnimationCurve_o *curve;
		UnityEngine_Gradient_o *__this_00;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		MethodInfo *in_x3;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_3b0;
		UnityEngine_GradientAlphaKey_o UStack_370;
		UnityEngine_GradientAlphaKey_o UStack_368;
		UnityEngine_GradientAlphaKey_o UStack_360;
		UnityEngine_GradientAlphaKey_o UStack_358;
		UnityEngine_Color_o UStack_350;
		float fStack_340;
		UnityEngine_GradientColorKey_o UStack_338;
		UnityEngine_Color_o UStack_320;
		float fStack_310;
		UnityEngine_GradientColorKey_o UStack_308;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_290;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_270;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_250;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_230;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_210;
		undefined1 auStack_1f0 [32];
		undefined1 auStack_1d0 [40];
		UnityEngine_Gradient_o *pUStack_1a8;
		UnityEngine_Gradient_o *pUStack_1a0;
		UnityEngine_Color_o UStack_198;
		UnityEngine_Color_o UStack_188;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_178;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_140;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_120;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_100;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_e0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_80;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_78;
		UnityEngine_ParticleSystem_VelocityOverLifetimeModule_o UStack_70;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_68;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_60;
		UnityEngine_ParticleSystem_MainModule_o UStack_58;

		UStack_60.m_ParticleSystem = 0x0;
		UStack_68.m_ParticleSystem = 0x0;
		UStack_70.m_ParticleSystem = 0x0;
		UStack_78.m_ParticleSystem = 0x0;
		UStack_80.m_ParticleSystem = 0x0;
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (((pWVar1 != null) && (this = Wardraft_Match_DropView.Base(ps,mat,pWVar1.smokeMaxParticles,6.0,8.0,in_x3), this != null)) && (UnityEngine_ParticleSystemRenderer.set_maxParticleSize(this,1.5), ps != null)) {
			UStack_58 = UnityEngine_ParticleSystem.get_main(ps);
			UStack_a0.m_CurveMin = 0x0;
			UStack_a0.m_Mode = 0;
			UStack_a0.m_CurveMultiplier = 0.0;
			UStack_a0.m_ConstantMin = 0.0;
			UStack_a0.m_ConstantMax = 0.0;
			UStack_a0.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_a0,0.3,0.7);
			UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
			UStack_c0.m_Mode = UStack_a0.m_Mode;
			UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
			UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
			UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
			UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_58,&UStack_c0);
			UStack_e0.m_CurveMin = 0x0;
			UStack_e0.m_Mode = 0;
			UStack_e0.m_CurveMultiplier = 0.0;
			UStack_e0.m_ConstantMin = 0.0;
			UStack_e0.m_ConstantMax = 0.0;
			UStack_e0.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_e0,0.9,1.8);
			UStack_100.m_CurveMin = UStack_e0.m_CurveMin;
			UStack_100.m_Mode = UStack_e0.m_Mode;
			UStack_100.m_CurveMultiplier = UStack_e0.m_CurveMultiplier;
			UStack_100.m_ConstantMin = UStack_e0.m_ConstantMin;
			UStack_100.m_ConstantMax = UStack_e0.m_ConstantMax;
			UStack_100.m_CurveMax = UStack_e0.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_58,&UStack_100);
			UStack_120.m_CurveMin = 0x0;
			UStack_120.m_Mode = 0;
			UStack_120.m_CurveMultiplier = 0.0;
			UStack_120.m_ConstantMin = 0.0;
			UStack_120.m_ConstantMax = 0.0;
			UStack_120.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_120,0.0,6.2831855);
			UStack_140.m_CurveMin = UStack_120.m_CurveMin;
			UStack_140.m_Mode = UStack_120.m_Mode;
			UStack_140.m_CurveMultiplier = UStack_120.m_CurveMultiplier;
			UStack_140.m_ConstantMin = UStack_120.m_ConstantMin;
			UStack_140.m_ConstantMax = UStack_120.m_ConstantMax;
			UStack_140.m_CurveMax = UStack_120.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_58,&UStack_140);
			UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_178,pWVar1.smokeColor);
			pUStack_1a8 = UStack_178.m_GradientMin;
			auStack_1d0._32_8_ = UStack_178._0_8_;
			UStack_198.r = UStack_178.m_ColorMin.r;
			UStack_198.g = UStack_178.m_ColorMin.g;
			pUStack_1a0 = UStack_178.m_GradientMax;
			UStack_188.r = UStack_178.m_ColorMax.r;
			UStack_188.g = UStack_178.m_ColorMax.g;
			UStack_198.b = UStack_178.m_ColorMin.b;
			UStack_198.a = UStack_178.m_ColorMin.a;
			UStack_188.b = UStack_178.m_ColorMax.b;
			UStack_188.a = UStack_178.m_ColorMax.a;
			UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_58,(auStack_1d0 + 0x20));
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_178,-0.05);
			auStack_1d0._8_8_ = UStack_178.m_GradientMin;
			auStack_1d0._0_8_ = UStack_178._0_8_;
			auStack_1d0._24_4_ = UStack_178.m_ColorMin.r;
			auStack_1d0._28_4_ = UStack_178.m_ColorMin.g;
			auStack_1d0._16_8_ = UStack_178.m_GradientMax;
			UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_58,auStack_1d0);
			UStack_60 = UnityEngine_ParticleSystem.get_emission(ps);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_178, (float)pWVar1.smokeMaxParticles / 7.0);
			auStack_1f0._8_8_ = UStack_178.m_GradientMin;
			auStack_1f0._0_8_ = UStack_178._0_8_;
			auStack_1f0._24_4_ = UStack_178.m_ColorMin.r;
			auStack_1f0._28_4_ = UStack_178.m_ColorMin.g;
			auStack_1f0._16_8_ = UStack_178.m_GradientMax;
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_60,auStack_1f0);
			UStack_68 = UnityEngine_ParticleSystem.get_shape(ps);
			UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_68,4);
			UnityEngine_ParticleSystem_ShapeModule.set_angle(&UStack_68,14.0);
			UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_68,0.04);
			UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_68,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
			UStack_70 = UnityEngine_ParticleSystem.get_velocityOverLifetime(ps);
			UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_enabled(&UStack_70,true);
			UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_space(&UStack_70,1);
			UStack_210.m_CurveMin = 0x0;
			UStack_210.m_Mode = 0;
			UStack_210.m_CurveMultiplier = 0.0;
			UStack_210.m_ConstantMin = 0.0;
			UStack_210.m_ConstantMax = 0.0;
			UStack_210.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_210,0.35,0.7);
			UStack_230.m_CurveMin = UStack_210.m_CurveMin;
			UStack_230.m_Mode = UStack_210.m_Mode;
			UStack_230.m_CurveMultiplier = UStack_210.m_CurveMultiplier;
			UStack_230.m_ConstantMin = UStack_210.m_ConstantMin;
			UStack_230.m_ConstantMax = UStack_210.m_ConstantMax;
			UStack_230.m_CurveMax = UStack_210.m_CurveMax;
			UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_x(&UStack_70,&UStack_230);
			UStack_250.m_CurveMin = 0x0;
			UStack_250.m_Mode = 0;
			UStack_250.m_CurveMultiplier = 0.0;
			UStack_250.m_ConstantMin = 0.0;
			UStack_250.m_ConstantMax = 0.0;
			UStack_250.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_250,1.1,1.6);
			UStack_270.m_CurveMin = UStack_250.m_CurveMin;
			UStack_270.m_Mode = UStack_250.m_Mode;
			UStack_270.m_CurveMultiplier = UStack_250.m_CurveMultiplier;
			UStack_270.m_ConstantMin = UStack_250.m_ConstantMin;
			UStack_270.m_ConstantMax = UStack_250.m_ConstantMax;
			UStack_270.m_CurveMax = UStack_250.m_CurveMax;
			UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_y(&UStack_70,&UStack_270);
			UStack_290.m_CurveMin = 0x0;
			UStack_290.m_Mode = 0;
			UStack_290.m_CurveMultiplier = 0.0;
			UStack_290.m_ConstantMin = 0.0;
			UStack_290.m_ConstantMax = 0.0;
			UStack_290.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_290,0.1,0.3);
			UStack_2b0.m_CurveMin = UStack_290.m_CurveMin;
			UStack_2b0.m_Mode = UStack_290.m_Mode;
			UStack_2b0.m_CurveMultiplier = UStack_290.m_CurveMultiplier;
			UStack_2b0.m_ConstantMin = UStack_290.m_ConstantMin;
			UStack_2b0.m_ConstantMax = UStack_290.m_ConstantMax;
			UStack_2b0.m_CurveMax = UStack_290.m_CurveMax;
			UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_z(&UStack_70,&UStack_2b0);
			UStack_78 = UnityEngine_ParticleSystem.get_sizeOverLifetime(ps);
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_78,true);
			curve = UnityEngine_AnimationCurve.Linear(0.0,0.4,1.0,2.8);
			UStack_2d0.m_CurveMin = 0x0;
			UStack_2d0.m_Mode = 0;
			UStack_2d0.m_CurveMultiplier = 0.0;
			UStack_2d0.m_ConstantMin = 0.0;
			UStack_2d0.m_ConstantMax = 0.0;
			UStack_2d0.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_2d0,1.0,curve);
			UStack_2f0.m_CurveMin = UStack_2d0.m_CurveMin;
			UStack_2f0.m_Mode = UStack_2d0.m_Mode;
			UStack_2f0.m_CurveMultiplier = UStack_2d0.m_CurveMultiplier;
			UStack_2f0.m_ConstantMin = UStack_2d0.m_ConstantMin;
			UStack_2f0.m_ConstantMax = UStack_2d0.m_ConstantMax;
			UStack_2f0.m_CurveMax = UStack_2d0.m_CurveMax;
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_78,&UStack_2f0);
			UStack_80 = UnityEngine_ParticleSystem.get_colorOverLifetime(ps);
			UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_80,true);
			__this_00 = func_0x02600c80(UnityEngine_Gradient_TypeInfo);
			UnityEngine_Gradient.ctor(__this_00);
			colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,2);
			UStack_308.color.r = 0.0;
			UStack_308.color.g = 0.0;
			UStack_308.color.b = 0.0;
			UStack_308.color.a = 0.0;
			UStack_308.time = 0.0;
			col.b = 1.0;
			col.a = 1.0;
			col.r = 1.0;
			col.g = 1.0;
			UnityEngine_GradientColorKey.ctor(&UStack_308,col,0.0);
			if (colorKeys != null) {
				UStack_320.b = UStack_308.color.b;
				UStack_320.a = UStack_308.color.a;
				UStack_320.r = UStack_308.color.r;
				UStack_320.g = UStack_308.color.g;
				fStack_310 = UStack_308.time;
				if (*(int *)(colorKeys + 0x18) != 0) {
					*(float *)(colorKeys + 0x30) = UStack_308.time;
					*(undefined8 *)(colorKeys + 0x28) = UStack_308.color._8_8_;
					*(undefined8 *)(colorKeys + 0x20) = UStack_308.color._0_8_;
					UStack_338.color.r = 0.0;
					UStack_338.color.g = 0.0;
					UStack_338.color.b = 0.0;
					UStack_338.color.a = 0.0;
					UStack_338.time = 0.0;
					col_00.b = 0.75;
					col_00.a = 1.0;
					col_00.r = 0.8;
					col_00.g = 0.75;
					UnityEngine_GradientColorKey.ctor(&UStack_338,col_00,1.0);
					fStack_340 = UStack_338.time;
					UStack_350.b = UStack_338.color.b;
					UStack_350.a = UStack_338.color.a;
					UStack_350.r = UStack_338.color.r;
					UStack_350.g = UStack_338.color.g;
					if (1 < *(uint *)(colorKeys + 0x18)) {
						*(float *)(colorKeys + 0x44) = UStack_338.time;
						*(undefined8 *)(colorKeys + 0x3c) = UStack_338.color._8_8_;
						*(undefined8 *)(colorKeys + 0x34) = UStack_338.color._0_8_;
						alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,4);
						UStack_358.alpha = 0.0;
						UStack_358.time = 0.0;
						UnityEngine_GradientAlphaKey.ctor(&UStack_358,0.0,0.0);
						if (alphaKeys == null) goto LAB_02812384;
						if (*(int *)(alphaKeys + 0x18) != 0) {
							*(alphaKeys + 0x20) = UStack_358;
							UStack_360.alpha = 0.0;
							UStack_360.time = 0.0;
							UnityEngine_GradientAlphaKey.ctor(&UStack_360,1.0,0.1);
							if (1 < *(uint *)(alphaKeys + 0x18)) {
								*(alphaKeys + 0x28) = UStack_360;
								UStack_368.alpha = 0.0;
								UStack_368.time = 0.0;
								UnityEngine_GradientAlphaKey.ctor(&UStack_368,0.7,0.6);
								if (2 < *(uint *)(alphaKeys + 0x18)) {
									*(alphaKeys + 0x30) = UStack_368;
									UStack_370.alpha = 0.0;
									UStack_370.time = 0.0;
									UnityEngine_GradientAlphaKey.ctor(&UStack_370,0.0,1.0);
									if (3 < *(uint *)(alphaKeys + 0x18)) {
										*(alphaKeys + 0x38) = UStack_370;
										if (__this_00 != null) {
											UnityEngine_Gradient.SetKeys(__this_00,colorKeys,alphaKeys);
											UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_178,__this_00);
											UStack_3b0.m_GradientMin = UStack_178.m_GradientMin;
											UStack_3b0.m_Mode = UStack_178.m_Mode;
											UStack_3b0._4_4_ = UStack_178._4_4_;
											UStack_3b0.m_ColorMin.r = UStack_178.m_ColorMin.r;
											UStack_3b0.m_ColorMin.g = UStack_178.m_ColorMin.g;
											UStack_3b0.m_GradientMax = UStack_178.m_GradientMax;
											UStack_3b0.m_ColorMax.r = UStack_178.m_ColorMax.r;
											UStack_3b0.m_ColorMax.g = UStack_178.m_ColorMax.g;
											UStack_3b0.m_ColorMin.b = UStack_178.m_ColorMin.b;
											UStack_3b0.m_ColorMin.a = UStack_178.m_ColorMin.a;
											UStack_3b0.m_ColorMax.b = UStack_178.m_ColorMax.b;
											UStack_3b0.m_ColorMax.a = UStack_178.m_ColorMax.a;
											UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_80,&UStack_3b0);
											return;
										}
										goto LAB_02812384;
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02812384:
		ThrowNullReferenceException();
	}

	private static void SetupGlow(ParticleSystem ps, Material mat)
	{
		UnityEngine_ParticleSystemRenderer_o *this;
		MethodInfo *in_x3;
		UnityEngine_Color_o min;
		UnityEngine_Color_o max;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_170;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_150;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_130;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_90;
		undefined1 auStack_70 [40];
		UnityEngine_ParticleSystem_ShapeModule_o UStack_48;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_40;
		UnityEngine_ParticleSystem_MainModule_o UStack_38;

		UStack_48.m_ParticleSystem = 0x0;
		UStack_40.m_ParticleSystem = 0x0;
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Match_DropView.Base(ps,mat,6,0.08,0.14,in_x3);
		if ((this != null) && (UnityEngine_ParticleSystemRenderer.set_maxParticleSize(this,0.6), ps != null)) {
			UStack_38 = UnityEngine_ParticleSystem.get_main(ps);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_f0,0.0);
			auStack_70._8_8_ = UStack_f0.m_GradientMin;
			auStack_70._0_8_ = UStack_f0._0_8_;
			auStack_70._24_4_ = UStack_f0.m_ColorMin.r;
			auStack_70._28_4_ = UStack_f0.m_ColorMin.g;
			auStack_70._16_8_ = UStack_f0.m_GradientMax;
			UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_38,auStack_70);
			UStack_90.m_CurveMin = 0x0;
			UStack_90.m_Mode = 0;
			UStack_90.m_CurveMultiplier = 0.0;
			UStack_90.m_ConstantMin = 0.0;
			UStack_90.m_ConstantMax = 0.0;
			UStack_90.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_90,0.22,0.38);
			UStack_b0.m_CurveMin = UStack_90.m_CurveMin;
			UStack_b0.m_Mode = UStack_90.m_Mode;
			UStack_b0.m_CurveMultiplier = UStack_90.m_CurveMultiplier;
			UStack_b0.m_ConstantMin = UStack_90.m_ConstantMin;
			UStack_b0.m_ConstantMax = UStack_90.m_ConstantMax;
			UStack_b0.m_CurveMax = UStack_90.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_38,&UStack_b0);
			UStack_f0.m_ColorMin.r = 0.0;
			UStack_f0.m_ColorMin.g = 0.0;
			UStack_f0.m_GradientMax = 0x0;
			UStack_f0.m_ColorMax.r = 0.0;
			UStack_f0.m_ColorMax.g = 0.0;
			UStack_f0.m_ColorMin.b = 0.0;
			UStack_f0.m_ColorMin.a = 0.0;
			UStack_f0.m_GradientMin = 0x0;
			UStack_f0.m_Mode = 0;
			UStack_f0._4_4_ = 0;
			UStack_f0.m_ColorMax.b = 0.0;
			UStack_f0.m_ColorMax.a = 0.0;
			min.b = 0.12;
			min.a = 0.9;
			min.r = 1.0;
			min.g = 0.25;
			max.b = 0.2;
			max.a = 0.7;
			max.r = 1.0;
			max.g = 0.45;
			UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_f0,min,max);
			UStack_130.m_GradientMin = UStack_f0.m_GradientMin;
			UStack_130.m_Mode = UStack_f0.m_Mode;
			UStack_130._4_4_ = UStack_f0._4_4_;
			UStack_130.m_ColorMin.r = UStack_f0.m_ColorMin.r;
			UStack_130.m_ColorMin.g = UStack_f0.m_ColorMin.g;
			UStack_130.m_GradientMax = UStack_f0.m_GradientMax;
			UStack_130.m_ColorMax.r = UStack_f0.m_ColorMax.r;
			UStack_130.m_ColorMax.g = UStack_f0.m_ColorMax.g;
			UStack_130.m_ColorMin.b = UStack_f0.m_ColorMin.b;
			UStack_130.m_ColorMin.a = UStack_f0.m_ColorMin.a;
			UStack_130.m_ColorMax.b = UStack_f0.m_ColorMax.b;
			UStack_130.m_ColorMax.a = UStack_f0.m_ColorMax.a;
			UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_38,&UStack_130);
			UStack_40 = UnityEngine_ParticleSystem.get_emission(ps);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_150,40.0);
			UStack_170.m_CurveMin = UStack_150.m_CurveMin;
			UStack_170.m_Mode = UStack_150.m_Mode;
			UStack_170.m_CurveMultiplier = UStack_150.m_CurveMultiplier;
			UStack_170.m_ConstantMin = UStack_150.m_ConstantMin;
			UStack_170.m_ConstantMax = UStack_150.m_ConstantMax;
			UStack_170.m_CurveMax = UStack_150.m_CurveMax;
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_40,&UStack_170);
			UStack_48 = UnityEngine_ParticleSystem.get_shape(ps);
			UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_48,false);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void SetupSparks(ParticleSystem ps, Material mat)
	{
		UnityEngine_ParticleSystemRenderer_o *this;
		UnityEngine_Gradient_o *__this_00;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		MethodInfo *in_x3;
		UnityEngine_Color_o min;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o max;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_290;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_250;
		UnityEngine_GradientAlphaKey_o UStack_218;
		UnityEngine_GradientAlphaKey_o UStack_210;
		UnityEngine_GradientAlphaKey_o UStack_208;
		UnityEngine_Color_o UStack_200;
		float fStack_1f0;
		UnityEngine_GradientColorKey_o UStack_1e8;
		UnityEngine_Color_o UStack_1d0;
		float fStack_1c0;
		UnityEngine_GradientColorKey_o UStack_1b8;
		undefined1 auStack_1a0 [32];
		undefined1 auStack_180 [40];
		UnityEngine_Gradient_o *pUStack_158;
		UnityEngine_Gradient_o *pUStack_150;
		UnityEngine_Color_o UStack_148;
		UnityEngine_Color_o UStack_138;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_120;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_e0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_80;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_60;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_58;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_50;
		UnityEngine_ParticleSystem_MainModule_o UStack_48;

		UStack_50.m_ParticleSystem = 0x0;
		UStack_58.m_ParticleSystem = 0x0;
		UStack_60.m_ParticleSystem = 0x0;
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Match_DropView.Base(ps,mat,0x28,0.35,0.7,in_x3);
		if ((this != null) && (UnityEngine_ParticleSystemRenderer.set_maxParticleSize(this,0.05), ps != null)) {
			UStack_48 = UnityEngine_ParticleSystem.get_main(ps);
			UStack_80.m_CurveMin = 0x0;
			UStack_80.m_Mode = 0;
			UStack_80.m_CurveMultiplier = 0.0;
			UStack_80.m_ConstantMin = 0.0;
			UStack_80.m_ConstantMax = 0.0;
			UStack_80.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_80,0.6,1.7);
			UStack_a0.m_CurveMin = UStack_80.m_CurveMin;
			UStack_a0.m_Mode = UStack_80.m_Mode;
			UStack_a0.m_CurveMultiplier = UStack_80.m_CurveMultiplier;
			UStack_a0.m_ConstantMin = UStack_80.m_ConstantMin;
			UStack_a0.m_ConstantMax = UStack_80.m_ConstantMax;
			UStack_a0.m_CurveMax = UStack_80.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_48,&UStack_a0);
			UStack_c0.m_CurveMin = 0x0;
			UStack_c0.m_Mode = 0;
			UStack_c0.m_CurveMultiplier = 0.0;
			UStack_c0.m_ConstantMin = 0.0;
			UStack_c0.m_ConstantMax = 0.0;
			UStack_c0.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_c0,0.012,0.026);
			UStack_e0.m_CurveMin = UStack_c0.m_CurveMin;
			UStack_e0.m_Mode = UStack_c0.m_Mode;
			UStack_e0.m_CurveMultiplier = UStack_c0.m_CurveMultiplier;
			UStack_e0.m_ConstantMin = UStack_c0.m_ConstantMin;
			UStack_e0.m_ConstantMax = UStack_c0.m_ConstantMax;
			UStack_e0.m_CurveMax = UStack_c0.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_48,&UStack_e0);
			UStack_120.m_ColorMin.r = 0.0;
			UStack_120.m_ColorMin.g = 0.0;
			UStack_120.m_GradientMax = 0x0;
			UStack_120.m_ColorMax.r = 0.0;
			UStack_120.m_ColorMax.g = 0.0;
			UStack_120.m_ColorMin.b = 0.0;
			UStack_120.m_ColorMin.a = 0.0;
			UStack_120.m_GradientMin = 0x0;
			UStack_120.m_Mode = 0;
			UStack_120._4_4_ = 0;
			UStack_120.m_ColorMax.b = 0.0;
			UStack_120.m_ColorMax.a = 0.0;
			min.b = 0.45;
			min.a = 1.0;
			min.r = 1.0;
			min.g = 0.85;
			max.b = 0.15;
			max.a = 1.0;
			max.r = 1.0;
			max.g = 0.45;
			UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_120,min,max);
			pUStack_158 = UStack_120.m_GradientMin;
			auStack_180._32_8_ = UStack_120._0_8_;
			UStack_148.r = UStack_120.m_ColorMin.r;
			UStack_148.g = UStack_120.m_ColorMin.g;
			pUStack_150 = UStack_120.m_GradientMax;
			UStack_138.r = UStack_120.m_ColorMax.r;
			UStack_138.g = UStack_120.m_ColorMax.g;
			UStack_148.b = UStack_120.m_ColorMin.b;
			UStack_148.a = UStack_120.m_ColorMin.a;
			UStack_138.b = UStack_120.m_ColorMax.b;
			UStack_138.a = UStack_120.m_ColorMax.a;
			UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_48,(auStack_180 + 0x20));
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_250,0.7);
			auStack_180._8_8_ = UStack_250.m_GradientMin;
			auStack_180._0_8_ = UStack_250._0_8_;
			auStack_180._24_4_ = UStack_250.m_ColorMin.r;
			auStack_180._28_4_ = UStack_250.m_ColorMin.g;
			auStack_180._16_8_ = UStack_250.m_GradientMax;
			UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_48,auStack_180);
			UStack_50 = UnityEngine_ParticleSystem.get_emission(ps);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_250,32.0);
			auStack_1a0._8_8_ = UStack_250.m_GradientMin;
			auStack_1a0._0_8_ = UStack_250._0_8_;
			auStack_1a0._24_4_ = UStack_250.m_ColorMin.r;
			auStack_1a0._28_4_ = UStack_250.m_ColorMin.g;
			auStack_1a0._16_8_ = UStack_250.m_GradientMax;
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_50,auStack_1a0);
			UStack_58 = UnityEngine_ParticleSystem.get_shape(ps);
			UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_58,4);
			UnityEngine_ParticleSystem_ShapeModule.set_angle(&UStack_58,35.0);
			UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_58,0.01);
			UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_58,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
			UStack_60 = UnityEngine_ParticleSystem.get_colorOverLifetime(ps);
			UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_60,true);
			__this_00 = func_0x02600c80(UnityEngine_Gradient_TypeInfo);
			UnityEngine_Gradient.ctor(__this_00);
			colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,2);
			UStack_1b8.color.r = 0.0;
			UStack_1b8.color.g = 0.0;
			UStack_1b8.color.b = 0.0;
			UStack_1b8.color.a = 0.0;
			UStack_1b8.time = 0.0;
			col.b = 0.6;
			col.a = 1.0;
			col.r = 1.0;
			col.g = 0.9;
			UnityEngine_GradientColorKey.ctor(&UStack_1b8,col,0.0);
			if (colorKeys != null) {
				UStack_1d0.b = UStack_1b8.color.b;
				UStack_1d0.a = UStack_1b8.color.a;
				UStack_1d0.r = UStack_1b8.color.r;
				UStack_1d0.g = UStack_1b8.color.g;
				fStack_1c0 = UStack_1b8.time;
				if (*(int *)(colorKeys + 0x18) != 0) {
					*(float *)(colorKeys + 0x30) = UStack_1b8.time;
					*(undefined8 *)(colorKeys + 0x28) = UStack_1b8.color._8_8_;
					*(undefined8 *)(colorKeys + 0x20) = UStack_1b8.color._0_8_;
					UStack_1e8.color.r = 0.0;
					UStack_1e8.color.g = 0.0;
					UStack_1e8.color.b = 0.0;
					UStack_1e8.color.a = 0.0;
					UStack_1e8.time = 0.0;
					col_00.b = 0.1;
					col_00.a = 1.0;
					col_00.r = 1.0;
					col_00.g = 0.3;
					UnityEngine_GradientColorKey.ctor(&UStack_1e8,col_00,1.0);
					fStack_1f0 = UStack_1e8.time;
					UStack_200.b = UStack_1e8.color.b;
					UStack_200.a = UStack_1e8.color.a;
					UStack_200.r = UStack_1e8.color.r;
					UStack_200.g = UStack_1e8.color.g;
					if (1 < *(uint *)(colorKeys + 0x18)) {
						*(float *)(colorKeys + 0x44) = UStack_1e8.time;
						*(undefined8 *)(colorKeys + 0x3c) = UStack_1e8.color._8_8_;
						*(undefined8 *)(colorKeys + 0x34) = UStack_1e8.color._0_8_;
						alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,3);
						UStack_208.alpha = 0.0;
						UStack_208.time = 0.0;
						UnityEngine_GradientAlphaKey.ctor(&UStack_208,1.0,0.0);
						if (alphaKeys == null) goto LAB_02811d38;
						if (*(int *)(alphaKeys + 0x18) != 0) {
							*(alphaKeys + 0x20) = UStack_208;
							UStack_210.alpha = 0.0;
							UStack_210.time = 0.0;
							UnityEngine_GradientAlphaKey.ctor(&UStack_210,0.8,0.5);
							if (1 < *(uint *)(alphaKeys + 0x18)) {
								*(alphaKeys + 0x28) = UStack_210;
								UStack_218.alpha = 0.0;
								UStack_218.time = 0.0;
								UnityEngine_GradientAlphaKey.ctor(&UStack_218,0.0,1.0);
								if (2 < *(uint *)(alphaKeys + 0x18)) {
									*(alphaKeys + 0x30) = UStack_218;
									if (__this_00 != null) {
										UnityEngine_Gradient.SetKeys(__this_00,colorKeys,alphaKeys);
										UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_250,__this_00);
										UStack_290.m_GradientMin = UStack_250.m_GradientMin;
										UStack_290.m_Mode = UStack_250.m_Mode;
										UStack_290._4_4_ = UStack_250._4_4_;
										UStack_290.m_ColorMin.r = UStack_250.m_ColorMin.r;
										UStack_290.m_ColorMin.g = UStack_250.m_ColorMin.g;
										UStack_290.m_GradientMax = UStack_250.m_GradientMax;
										UStack_290.m_ColorMax.r = UStack_250.m_ColorMax.r;
										UStack_290.m_ColorMax.g = UStack_250.m_ColorMax.g;
										UStack_290.m_ColorMin.b = UStack_250.m_ColorMin.b;
										UStack_290.m_ColorMin.a = UStack_250.m_ColorMin.a;
										UStack_290.m_ColorMax.b = UStack_250.m_ColorMax.b;
										UStack_290.m_ColorMax.a = UStack_250.m_ColorMax.a;
										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_60,&UStack_290);
										return;
									}
									goto LAB_02811d38;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02811d38:
		ThrowNullReferenceException();
	}

	private static void SetupDust(ParticleSystem ps, Material mat)
	{
		UnityEngine_ParticleSystemRenderer_o *this;
		UnityEngine_AnimationCurve_o *curve;
		UnityEngine_Gradient_o *__this_00;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		MethodInfo *in_x3;
		UnityEngine_Color_o color;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_2d0;
		UnityEngine_GradientAlphaKey_o UStack_298;
		UnityEngine_GradientAlphaKey_o UStack_290;
		UnityEngine_GradientAlphaKey_o UStack_288;
		UnityEngine_Color_o UStack_280;
		float fStack_270;
		UnityEngine_GradientColorKey_o UStack_268;
		UnityEngine_Color_o UStack_250;
		float fStack_240;
		UnityEngine_GradientColorKey_o UStack_238;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_220;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_200;
		undefined1 auStack_1e0 [32];
		undefined1 auStack_1c0 [40];
		UnityEngine_Gradient_o *pUStack_198;
		UnityEngine_Gradient_o *pUStack_190;
		UnityEngine_Color_o UStack_188;
		UnityEngine_Color_o UStack_178;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_168;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_130;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_110;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_90;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_68;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_60;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_58;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_50;
		UnityEngine_ParticleSystem_MainModule_o UStack_48;

		UStack_50.m_ParticleSystem = 0x0;
		UStack_58.m_ParticleSystem = 0x0;
		UStack_60.m_ParticleSystem = 0x0;
		UStack_68.m_ParticleSystem = 0x0;
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Match_DropView.Base(ps,mat,0x14,1.0,1.7,in_x3);
		if ((this != null) && (UnityEngine_ParticleSystemRenderer.set_maxParticleSize(this,1.2), ps != null)) {
			UStack_48 = UnityEngine_ParticleSystem.get_main(ps);
			UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_48,false);
			UStack_90.m_CurveMin = 0x0;
			UStack_90.m_Mode = 0;
			UStack_90.m_CurveMultiplier = 0.0;
			UStack_90.m_ConstantMin = 0.0;
			UStack_90.m_ConstantMax = 0.0;
			UStack_90.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_90,0.8,2.2);
			UStack_b0.m_CurveMin = UStack_90.m_CurveMin;
			UStack_b0.m_Mode = UStack_90.m_Mode;
			UStack_b0.m_CurveMultiplier = UStack_90.m_CurveMultiplier;
			UStack_b0.m_ConstantMin = UStack_90.m_ConstantMin;
			UStack_b0.m_ConstantMax = UStack_90.m_ConstantMax;
			UStack_b0.m_CurveMax = UStack_90.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_48,&UStack_b0);
			UStack_d0.m_CurveMin = 0x0;
			UStack_d0.m_Mode = 0;
			UStack_d0.m_CurveMultiplier = 0.0;
			UStack_d0.m_ConstantMin = 0.0;
			UStack_d0.m_ConstantMax = 0.0;
			UStack_d0.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_d0,0.35,0.8);
			UStack_f0.m_CurveMin = UStack_d0.m_CurveMin;
			UStack_f0.m_Mode = UStack_d0.m_Mode;
			UStack_f0.m_CurveMultiplier = UStack_d0.m_CurveMultiplier;
			UStack_f0.m_ConstantMin = UStack_d0.m_ConstantMin;
			UStack_f0.m_ConstantMax = UStack_d0.m_ConstantMax;
			UStack_f0.m_CurveMax = UStack_d0.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_48,&UStack_f0);
			UStack_110.m_CurveMin = 0x0;
			UStack_110.m_Mode = 0;
			UStack_110.m_CurveMultiplier = 0.0;
			UStack_110.m_ConstantMin = 0.0;
			UStack_110.m_ConstantMax = 0.0;
			UStack_110.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_110,0.0,6.2831855);
			UStack_130.m_CurveMin = UStack_110.m_CurveMin;
			UStack_130.m_Mode = UStack_110.m_Mode;
			UStack_130.m_CurveMultiplier = UStack_110.m_CurveMultiplier;
			UStack_130.m_ConstantMin = UStack_110.m_ConstantMin;
			UStack_130.m_ConstantMax = UStack_110.m_ConstantMax;
			UStack_130.m_CurveMax = UStack_110.m_CurveMax;
			UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_48,&UStack_130);
			color.b = 0.92;
			color.a = 0.55;
			color.r = 0.86;
			color.g = 0.88;
			UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_168,color);
			pUStack_198 = UStack_168.m_GradientMin;
			auStack_1c0._32_8_ = UStack_168._0_8_;
			UStack_188.r = UStack_168.m_ColorMin.r;
			UStack_188.g = UStack_168.m_ColorMin.g;
			pUStack_190 = UStack_168.m_GradientMax;
			UStack_178.r = UStack_168.m_ColorMax.r;
			UStack_178.g = UStack_168.m_ColorMax.g;
			UStack_188.b = UStack_168.m_ColorMin.b;
			UStack_188.a = UStack_168.m_ColorMin.a;
			UStack_178.b = UStack_168.m_ColorMax.b;
			UStack_178.a = UStack_168.m_ColorMax.a;
			UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_48,(auStack_1c0 + 0x20));
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_168,0.05);
			auStack_1c0._8_8_ = UStack_168.m_GradientMin;
			auStack_1c0._0_8_ = UStack_168._0_8_;
			auStack_1c0._24_4_ = UStack_168.m_ColorMin.r;
			auStack_1c0._28_4_ = UStack_168.m_ColorMin.g;
			auStack_1c0._16_8_ = UStack_168.m_GradientMax;
			UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_48,auStack_1c0);
			UStack_50 = UnityEngine_ParticleSystem.get_emission(ps);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_168,0.0);
			auStack_1e0._8_8_ = UStack_168.m_GradientMin;
			auStack_1e0._0_8_ = UStack_168._0_8_;
			auStack_1e0._24_4_ = UStack_168.m_ColorMin.r;
			auStack_1e0._28_4_ = UStack_168.m_ColorMin.g;
			auStack_1e0._16_8_ = UStack_168.m_GradientMax;
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_50,auStack_1e0);
			UStack_58 = UnityEngine_ParticleSystem.get_shape(ps);
			UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_58,10);
			UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_58,0.55);
			UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_58,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
			UStack_60 = UnityEngine_ParticleSystem.get_sizeOverLifetime(ps);
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_60,true);
			curve = UnityEngine_AnimationCurve.Linear(0.0,0.6,1.0,1.8);
			UStack_200.m_CurveMin = 0x0;
			UStack_200.m_Mode = 0;
			UStack_200.m_CurveMultiplier = 0.0;
			UStack_200.m_ConstantMin = 0.0;
			UStack_200.m_ConstantMax = 0.0;
			UStack_200.m_CurveMax = 0x0;
			UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_200,1.0,curve);
			UStack_220.m_CurveMin = UStack_200.m_CurveMin;
			UStack_220.m_Mode = UStack_200.m_Mode;
			UStack_220.m_CurveMultiplier = UStack_200.m_CurveMultiplier;
			UStack_220.m_ConstantMin = UStack_200.m_ConstantMin;
			UStack_220.m_ConstantMax = UStack_200.m_ConstantMax;
			UStack_220.m_CurveMax = UStack_200.m_CurveMax;
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_60,&UStack_220);
			UStack_68 = UnityEngine_ParticleSystem.get_colorOverLifetime(ps);
			UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_68,true);
			__this_00 = func_0x02600c80(UnityEngine_Gradient_TypeInfo);
			UnityEngine_Gradient.ctor(__this_00);
			colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,2);
			UStack_238.color.r = 0.0;
			UStack_238.color.g = 0.0;
			UStack_238.color.b = 0.0;
			UStack_238.color.a = 0.0;
			UStack_238.time = 0.0;
			col.b = 1.0;
			col.a = 1.0;
			col.r = 1.0;
			col.g = 1.0;
			UnityEngine_GradientColorKey.ctor(&UStack_238,col,0.0);
			if (colorKeys != null) {
				UStack_250.b = UStack_238.color.b;
				UStack_250.a = UStack_238.color.a;
				UStack_250.r = UStack_238.color.r;
				UStack_250.g = UStack_238.color.g;
				fStack_240 = UStack_238.time;
				if (*(int *)(colorKeys + 0x18) != 0) {
					*(undefined8 *)(colorKeys + 0x28) = UStack_238.color._8_8_;
					*(undefined8 *)(colorKeys + 0x20) = UStack_238.color._0_8_;
					*(float *)(colorKeys + 0x30) = UStack_238.time;
					UStack_268.color.r = 0.0;
					UStack_268.color.g = 0.0;
					UStack_268.color.b = 0.0;
					UStack_268.color.a = 0.0;
					UStack_268.time = 0.0;
					col_00.b = 1.0;
					col_00.a = 1.0;
					col_00.r = 1.0;
					col_00.g = 1.0;
					UnityEngine_GradientColorKey.ctor(&UStack_268,col_00,1.0);
					fStack_270 = UStack_268.time;
					UStack_280.b = UStack_268.color.b;
					UStack_280.a = UStack_268.color.a;
					UStack_280.r = UStack_268.color.r;
					UStack_280.g = UStack_268.color.g;
					if (1 < *(uint *)(colorKeys + 0x18)) {
						*(float *)(colorKeys + 0x44) = UStack_268.time;
						*(undefined8 *)(colorKeys + 0x3c) = UStack_268.color._8_8_;
						*(undefined8 *)(colorKeys + 0x34) = UStack_268.color._0_8_;
						alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,3);
						UStack_288.alpha = 0.0;
						UStack_288.time = 0.0;
						UnityEngine_GradientAlphaKey.ctor(&UStack_288,0.8,0.0);
						if (alphaKeys == null) goto LAB_02812898;
						if (*(int *)(alphaKeys + 0x18) != 0) {
							*(alphaKeys + 0x20) = UStack_288;
							UStack_290.alpha = 0.0;
							UStack_290.time = 0.0;
							UnityEngine_GradientAlphaKey.ctor(&UStack_290,0.4,0.5);
							if (1 < *(uint *)(alphaKeys + 0x18)) {
								*(alphaKeys + 0x28) = UStack_290;
								UStack_298.alpha = 0.0;
								UStack_298.time = 0.0;
								UnityEngine_GradientAlphaKey.ctor(&UStack_298,0.0,1.0);
								if (2 < *(uint *)(alphaKeys + 0x18)) {
									*(alphaKeys + 0x30) = UStack_298;
									if (__this_00 != null) {
										UnityEngine_Gradient.SetKeys(__this_00,colorKeys,alphaKeys);
										UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_168,__this_00);
										UStack_2d0.m_GradientMin = UStack_168.m_GradientMin;
										UStack_2d0.m_Mode = UStack_168.m_Mode;
										UStack_2d0._4_4_ = UStack_168._4_4_;
										UStack_2d0.m_ColorMin.r = UStack_168.m_ColorMin.r;
										UStack_2d0.m_ColorMin.g = UStack_168.m_ColorMin.g;
										UStack_2d0.m_GradientMax = UStack_168.m_GradientMax;
										UStack_2d0.m_ColorMax.r = UStack_168.m_ColorMax.r;
										UStack_2d0.m_ColorMax.g = UStack_168.m_ColorMax.g;
										UStack_2d0.m_ColorMin.b = UStack_168.m_ColorMin.b;
										UStack_2d0.m_ColorMin.a = UStack_168.m_ColorMin.a;
										UStack_2d0.m_ColorMax.b = UStack_168.m_ColorMax.b;
										UStack_2d0.m_ColorMax.a = UStack_168.m_ColorMax.a;
										UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_68,&UStack_2d0);
										return;
									}
									goto LAB_02812898;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02812898:
		ThrowNullReferenceException();
	}

	public void Bind(DropRecord d)
	{
		uint uVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o position;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_BoxCollider_array *pUVar6;
		UnityEngine_Renderer_o *__this_00;
		ulong uVar7;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		UnityEngine_Renderer_array *pUVar8;
		uint uVar9;
		float fVar10;
		undefined8 uVar11;
		float fVar12;
		UnityEngine_Quaternion_o rotation;

		this._Record_k__BackingField = d;
		func_0x026009b8(&this._Record_k__BackingField,d);
		uVar11 = NEON_fmov(0x3f800000,4);
		this._LandedShown_k__BackingField = false;
		this.rustled = false;
		this.chutePopped = false;
		this.opened = false;
		this.animatedLanding = false;
		this.canopySettled = false;
		this.flareState = 0;
		this.openT = -1.0;
		this.fade = 1.0;
		this.curSxz = (float)(int)uVar11;
		this.curSy = (float)(int)((ulong)uVar11 >> 0x20);
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar12 = (pUVar5.oneVector).y;
		fVar10 = (pUVar5.oneVector).z;
		(this.canopyLandScale).x = (pUVar5.oneVector).x;
		(this.canopyLandScale).y = fVar12;
		pUVar3 = this.root;
		(this.canopyLandScale).z = fVar10;
		if (((pUVar3 != null) && (pUVar4 = UnityEngine_Component.get_gameObject(pUVar3), pUVar4 != null)) && (UnityEngine_GameObject.SetActive(pUVar4,true), d != null)) {
			pUVar3 = this.crate;
			position = d.land;
			UVar2 = d.landNormal;
			fVar12 = d.yaw;
			if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			rotation = Wardraft_Match_PhysicsMapProbe.Frame(UVar2,fVar12);
			if (pUVar3 != null) {
				UnityEngine_Transform.SetPositionAndRotation(pUVar3,position,rotation);
				Wardraft_Match_DropView.CloseCrate(this,method_00);
				uVar7 = 0;
				do {
					pUVar6 = this.boardCols;
					if (pUVar6 == null) goto LAB_0280f53c;
					if (pUVar6[uVar7] == null) goto LAB_0280f53c;
					UnityEngine_Collider.set_enabled(pUVar6[uVar7],false);
					uVar7 = uVar7 + 1;
				} while (uVar7 != 7);
				this.linesInit = false;
				pUVar3 = this.canopy;
				if (pUVar3 != null) {
					UnityEngine_Transform.set_localScale(pUVar3,UnityEngine_Vector3.oneVector);
					pUVar3 = this.cords;
					UVar2 = UnityEngine_Vector3.zeroVector;
					if (pUVar3 != null) {
						UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar2,UnityEngine_Quaternion.identityQuaternion);
						pUVar3 = this.cords;
						if (pUVar3 != null) {
							UnityEngine_Transform.set_localScale(pUVar3,UnityEngine_Vector3.oneVector);
							method_01 = 0x0;
							Wardraft_Match_DropView.SetFalling(this,false,false,in_x3);
							Wardraft_Match_DropView.PlaceFlare(this,d,method_01);
							if ((this.flare != null) && (pUVar4 = UnityEngine_Component.get_gameObject(this.flare), pUVar4 != null)) {
								UnityEngine_GameObject.SetActive(pUVar4,false);
								pUVar8 = this.fadeRenderers;
								this.fade = 1.0;
								if (pUVar8 != null) {
									uVar1 = (uint)pUVar8.Length;
									if (0 < (int)uVar1) {
										uVar9 = 0;
										do {
											__this_00 = pUVar8[(int)uVar9];
											if (__this_00 == null) goto LAB_02813898;
											UnityEngine_Renderer.GetPropertyBlock(__this_00,this.mpb);
											__this_01 = this.mpb;
											if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (__this_01 == null) goto LAB_02813898;
											UnityEngine_MaterialPropertyBlock.SetFloat(__this_01,Wardraft_Match_DropView.FadeId,1.0);
											UnityEngine_Renderer.SetPropertyBlock(__this_00,this.mpb);
											uVar1 = (uint)pUVar8.Length;
											uVar9 = uVar9 + 1;
										} while ((int)uVar9 < (int)uVar1);
									}
									return;
								}
		LAB_02813898:
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		LAB_0280f53c:
		ThrowNullReferenceException();
	}

	private void PlaceFlare(DropRecord d)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Transform_o *__this_00;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Vector3_o upwards;
		UnityEngine_Vector3_o toDirection;
		float fStack_ec;
		float fStack_dc;
		UnityEngine_RaycastHit_o UStack_d0;

		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		if (d != null) {
			fVar11 = (d.land).x - (d.chute).x;
			fVar7 = 0.0;
			fVar13 = (d.land).z - (d.chute).z;
			if (fVar11 * fVar11 + 0.0 + fVar13 * fVar13 < 0.001) {
				UVar15 = d.landNormal;
				fVar11 = d.yaw;
				if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar17 = Wardraft_Match_PhysicsMapProbe.Frame(UVar15,fVar11);
				UVar15 = UnityEngine_Quaternion.op_Multiply(UVar17,UnityEngine_Vector3.forwardVector);
				fVar13 = UVar15.z;
				fVar7 = UVar15.y;
				fVar11 = UVar15.x;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar4 = SQRT(fVar13 * fVar13 + fVar7 * fVar7 + fVar11 * fVar11);
			if (fVar4 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar3.zeroVector).x;
				fVar7 = (pUVar3.zeroVector).y;
				fVar13 = (pUVar3.zeroVector).z;
			}
			else {
				fVar11 = fVar11 / fVar4;
				fVar7 = fVar7 / fVar4;
				fVar13 = fVar13 / fVar4;
			}
			fVar14 = (d.land).z;
			fVar4 = (d.landNormal).x;
			fVar9 = (d.landNormal).y;
			fStack_dc = (d.land).x;
			fVar12 = (d.land).y;
			fVar10 = (d.landNormal).z;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_dc = fVar11 * 1.8 + fStack_dc;
			fVar5 = (pUVar3.upVector).x;
			fVar6 = (pUVar3.upVector).y;
			fVar8 = (pUVar3.upVector).z;
			fVar14 = fVar13 * 1.8 + fVar14;
			if (cRam0000000005e09130 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09130 = '\x01';
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar15 = pUVar3.downVector;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar16.y = fVar7 * 1.8 + fVar12 + fVar6 * 3.0;
			UVar16.x = fStack_dc + fVar5 * 3.0;
			UVar16.z = fVar14 + fVar8 * 3.0;
			bVar2 = UnityEngine_Physics.Raycast(UVar16,UVar15,&UStack_d0,8.0,1,1);
			if (bVar2) {
				UVar15 = UnityEngine_RaycastHit.get_point(&UStack_d0);
				fVar14 = UVar15.z;
				fStack_ec = UVar15.y;
				fStack_dc = UVar15.x;
				UVar15 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
				fVar10 = UVar15.z;
				fVar9 = UVar15.y;
				fVar4 = UVar15.x;
			}
			else {
				fStack_ec = (d.land).y;
			}
			if (fVar9 < 0.3) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar3.upVector).x;
				fVar9 = (pUVar3.upVector).y;
				fVar10 = (pUVar3.upVector).z;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar12 = SQRT(fVar10 * fVar10 + fVar4 * fVar4 + fVar9 * fVar9);
			if (fVar12 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar3.zeroVector).x;
				fVar9 = (pUVar3.zeroVector).y;
				fVar10 = (pUVar3.zeroVector).z;
			}
			else {
				fVar4 = fVar4 / fVar12;
				fVar9 = fVar9 / fVar12;
				fVar10 = fVar10 / fVar12;
			}
			iVar1 = d.id;
			UVar15 = UnityEngine_Vector3.upVector;
			fVar12 = (float)FUN_05699b10((float)iVar1 * 47.0,0x43b40000);
			UVar17 = UnityEngine_Quaternion.AngleAxis(fVar12,UVar15);
			UVar15.y = fVar7;
			UVar15.x = fVar11;
			UVar15.z = fVar13;
			UVar15 = UnityEngine_Quaternion.op_Multiply(UVar17,UVar15);
			fVar13 = UVar15.z;
			fVar7 = UVar15.y;
			fVar11 = UVar15.x;
			fVar12 = fVar10 * fVar10 + fVar4 * fVar4 + fVar9 * fVar9;
			if (UnityEngine_Mathf.Epsilon <= fVar12) {
				fVar5 = fVar10 * fVar13 + fVar4 * fVar11 + fVar9 * fVar7;
				fVar11 = fVar11 - (fVar4 * fVar5) / fVar12;
				fVar7 = fVar7 - (fVar9 * fVar5) / fVar12;
				fVar13 = fVar13 - (fVar10 * fVar5) / fVar12;
			}
			if (fVar11 * fVar11 + fVar7 * fVar7 + fVar13 * fVar13 < 0.0001) {
				if (cRam0000000005e09133 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09133 = '\x01';
					bVar2 = cRam0000000005e09131 == '\0';
				}
				else {
					bVar2 = false;
				}
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar3.forwardVector).x;
				fVar7 = (pUVar3.forwardVector).y;
				fVar13 = (pUVar3.forwardVector).z;
				if (bVar2) {
					func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
					cRam0000000005e09131 = '\x01';
				}
				if (UnityEngine_Mathf.Epsilon <= fVar12) {
					fVar5 = fVar10 * fVar13 + fVar4 * fVar11 + fVar9 * fVar7;
					fVar11 = fVar11 - (fVar4 * fVar5) / fVar12;
					fVar7 = fVar7 - (fVar9 * fVar5) / fVar12;
					fVar13 = fVar13 - (fVar10 * fVar5) / fVar12;
				}
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar12 = SQRT(fVar13 * fVar13 + fVar11 * fVar11 + fVar7 * fVar7);
			if (fVar12 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar3.zeroVector).x;
				fVar7 = (pUVar3.zeroVector).y;
				fVar13 = (pUVar3.zeroVector).z;
			}
			else {
				fVar11 = fVar11 / fVar12;
				fVar7 = fVar7 / fVar12;
				fVar13 = fVar13 / fVar12;
			}
			forward.y = fVar9;
			forward.x = fVar4;
			forward.z = fVar10;
			upwards.y = fVar7;
			upwards.x = fVar11;
			upwards.z = fVar13;
			UVar17 = UnityEngine_Quaternion.LookRotation(forward,upwards);
			if (this.flare != null) {
				position.z = fVar14 + fVar10 * 0.0172;
				position.y = fStack_ec + fVar9 * 0.0172;
				position.x = fStack_dc + fVar4 * 0.0172;
				UnityEngine_Transform.SetPositionAndRotation(this.flare,position,UVar17);
				if (this.flare != null) {
					__this_00 = this.flareFx;
					UVar15 = UnityEngine_Transform.TransformPoint(this.flare,0.0,0.32,0.0);
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar5 = (pUVar3.upVector).x;
					fVar12 = (pUVar3.upVector).y;
					fVar14 = (pUVar3.upVector).z;
					UVar16 = pUVar3.upVector;
					fVar11 = fVar11 * 0.45 + fVar5 * 0.8;
					fVar7 = fVar7 * 0.45 + fVar12 * 0.8;
					fVar13 = fVar13 * 0.45 + fVar14 * 0.8;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar14 = SQRT(fVar13 * fVar13 + fVar11 * fVar11 + fVar7 * fVar7);
					if (fVar14 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar11 = (pUVar3.zeroVector).x;
						fVar7 = (pUVar3.zeroVector).y;
						fVar13 = (pUVar3.zeroVector).z;
					}
					else {
						fVar11 = fVar11 / fVar14;
						fVar7 = fVar7 / fVar14;
						fVar13 = fVar13 / fVar14;
					}
					toDirection.y = fVar7;
					toDirection.x = fVar11;
					toDirection.z = fVar13;
					UVar17 = UnityEngine_Quaternion.FromToRotation(UVar16,toDirection);
					if (__this_00 != null) {
						position_00.z = fVar10 * 0.02 + UVar15.z;
						position_00.y = fVar9 * 0.02 + UVar15.y;
						position_00.x = fVar4 * 0.02 + UVar15.x;
						UnityEngine_Transform.SetPositionAndRotation(__this_00,position_00,UVar17);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Release()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;

		this._Record_k__BackingField = 0x0;
		func_0x026009b8(&this._Record_k__BackingField,0);
		if (this.planeAudio != null) {
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.planeAudio);
			if (bVar1) {
				if (this.planeAudio == null) goto LAB_02812974;
				UnityEngine_AudioSource.Stop(this.planeAudio);
			}
			if (this.flareAudio != null) {
				bVar1 = UnityEngine_AudioSource.get_isPlaying(this.flareAudio);
				if (bVar1) {
					if (this.flareAudio == null) goto LAB_02812974;
					UnityEngine_AudioSource.Stop(this.flareAudio);
				}
				if (this.smoke != null) {
					UnityEngine_ParticleSystem.Stop(this.smoke,true,0);
					if (this.sparks != null) {
						UnityEngine_ParticleSystem.Stop(this.sparks,true,0);
						if (this.glow != null) {
							UnityEngine_ParticleSystem.Stop(this.glow,true,0);
							if (this.dust != null) {
								UnityEngine_ParticleSystem.Stop(this.dust,true,0);
								if ((this.root != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.root), pUVar2 != null)) {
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
		LAB_02812974:
		ThrowNullReferenceException();
	}

	private void Hide()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;

		if (this.planeAudio != null) {
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.planeAudio);
			if (bVar1) {
				if (this.planeAudio == null) goto LAB_02812974;
				UnityEngine_AudioSource.Stop(this.planeAudio);
			}
			if (this.flareAudio != null) {
				bVar1 = UnityEngine_AudioSource.get_isPlaying(this.flareAudio);
				if (bVar1) {
					if (this.flareAudio == null) goto LAB_02812974;
					UnityEngine_AudioSource.Stop(this.flareAudio);
				}
				if (this.smoke != null) {
					UnityEngine_ParticleSystem.Stop(this.smoke,true,0);
					if (this.sparks != null) {
						UnityEngine_ParticleSystem.Stop(this.sparks,true,0);
						if (this.glow != null) {
							UnityEngine_ParticleSystem.Stop(this.glow,true,0);
							if (this.dust != null) {
								UnityEngine_ParticleSystem.Stop(this.dust,true,0);
								if ((this.root != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.root), pUVar2 != null)) {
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
		LAB_02812974:
		ThrowNullReferenceException();
	}

	private void CloseCrate()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		Wardraft_Match_DropView_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		UnityEngine_Transform_array *pUVar3;
		ulong uVar4;
		UnityEngine_Transform_o *pUVar5;
		bool bVar6;
		float fVar7;
		float fVar8;
		float fVar10;
		float fVar12;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Quaternion_o UVar16;
		float fVar9;
		float fVar11;
		float fVar13;

		uVar4 = 0;
		do {
			pUVar3 = this.hinges;
			if (pUVar3 == null) goto LAB_02812d94;
			if ((uint)pUVar3.Length <= uVar4) goto LAB_02812d98;
			pUVar5 = pUVar3[uVar4];
			if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			UVar15 = Wardraft_Match_DropView.Outward((int)uVar4,method);
			UVar16 = UnityEngine_Quaternion.LookRotation(UVar15,UnityEngine_Vector3.upVector);
			fVar13 = UVar16.w;
			fVar11 = UVar16.z;
			fVar9 = UVar16.y;
			fVar7 = UVar16.x;
			UVar16 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbfc90fdb));
			fVar14 = UVar16.w;
			fVar12 = UVar16.z;
			fVar10 = UVar16.y;
			fVar8 = UVar16.x;
			if (pUVar5 == null) goto LAB_02812d94;
			UVar16.w = ((fVar13 * fVar14 - fVar7 * fVar8) - fVar9 * fVar10) - fVar11 * fVar12;
			UVar16.z = (fVar7 * fVar10 + fVar13 * fVar12 + fVar11 * fVar14) - fVar9 * fVar8;
			UVar16.y = (fVar11 * fVar8 + fVar13 * fVar10 + fVar9 * fVar14) - fVar7 * fVar12;
			UVar16.x = (fVar9 * fVar12 + fVar13 * fVar8 + fVar7 * fVar14) - fVar11 * fVar10;
			UnityEngine_Transform.set_localRotation(pUVar5,UVar16);
			uVar4 = uVar4 + 1;
			method = extraout_x1_01;
		} while (uVar4 != 4);
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar2 != null) {
			fVar7 = (pWVar2.crateSize).x;
			uVar4 = 5;
			bVar6 = true;
			while (pUVar3 = this.boards, pUVar3 != null) {
				if ((uint)pUVar3.Length <= uVar4) {
		LAB_02812d98:
					ThrowIndexOutOfRangeException();
				}
				pUVar5 = pUVar3[uVar4];
				if (pUVar5 == null) break;
				UnityEngine_Transform.set_localRotation(pUVar5,UnityEngine_Quaternion.identityQuaternion);
				pUVar3 = this.boards;
				if (pUVar3 == null) break;
				if ((uint)pUVar3.Length <= uVar4) goto LAB_02812d98;
				pUVar5 = pUVar3[uVar4];
				fVar8 = Wardraft_Match_DropView.get_Wall(__this_00,method_00);
				if (pUVar5 == null) break;
				UVar15.y = fVar8 + 0.0125;
				fVar8 = fVar7 * 0.5;
				if (!bVar6) {
					fVar8 = -(fVar7 * 0.5);
				}
				UVar15.x = fVar8 * 0.5;
				UVar15.z = 0.0;
				UnityEngine_Transform.set_localPosition(pUVar5,UVar15);
				uVar4 = 6;
				bVar1 = !bVar6;
				bVar6 = false;
				if (bVar1) {
					return;
				}
			}
		}
		LAB_02812d94:
		ThrowNullReferenceException();
	}

	private static Vector3 Outward(int i)
	{
		UnityEngine_Vector3_o *pUVar1;
		float *pfVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float *pfVar4;
		UnityEngine_Vector3_o UVar5;

		if (i == 0) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.rightVector;
			pfVar2 = &(pUVar3.rightVector).y;
			pfVar4 = &(pUVar3.rightVector).z;
		}
		else if (i == 1) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.leftVector;
			pfVar2 = &(pUVar3.leftVector).y;
			pfVar4 = &(pUVar3.leftVector).z;
		}
		else if (i == 2) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.forwardVector;
			pfVar2 = &(pUVar3.forwardVector).y;
			pfVar4 = &(pUVar3.forwardVector).z;
		}
		else {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar1 = &pUVar3.backVector;
			pfVar2 = &(pUVar3.backVector).y;
			pfVar4 = &(pUVar3.backVector).z;
		}
		UVar5.z = *pfVar4;
		UVar5.y = *pfVar2;
		UVar5.x = pUVar1.x;
		return UVar5;
	}

	private Vector3 LidRest(int i)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar1 != null) {
			fVar5 = (pWVar1.crateSize).x;
			pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar1 != null) {
				fVar2 = (pWVar1.crateSize).z;
				fVar3 = Wardraft_Match_DropView.get_Wall(pWVar1,method_00);
				fVar4 = 1.0;
				if (i != 0) {
					fVar4 = -1.0;
				}
				UVar6.x = fVar4 * (fVar5 * 0.5 + fVar3 * 0.5);
				UVar6.z = fVar4 * (fVar2 * 0.5 + fVar3 * 0.5);
				UVar6.y = 0.0125;
				return UVar6;
			}
		}
		ThrowNullReferenceException();
	}

	public void HolesChanged()
	{
		return;
	}

	private void SetFade(float f)
	{
		uint uVar1;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		UnityEngine_Renderer_array *pUVar2;
		uint uVar3;

		pUVar2 = this.fadeRenderers;
		this.fade = f;
		if (pUVar2 != null) {
			uVar1 = (uint)pUVar2.Length;
			if (0 < (int)uVar1) {
				uVar3 = 0;
				do {
					__this_00 = pUVar2[(int)uVar3];
					if (__this_00 == null) goto LAB_02813898;
					UnityEngine_Renderer.GetPropertyBlock(__this_00,this.mpb);
					__this_01 = this.mpb;
					if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (__this_01 == null) goto LAB_02813898;
					UnityEngine_MaterialPropertyBlock.SetFloat(__this_01,Wardraft_Match_DropView.FadeId,f);
					UnityEngine_Renderer.SetPropertyBlock(__this_00,this.mpb);
					uVar1 = (uint)pUVar2.Length;
					uVar3 = uVar3 + 1;
				} while ((int)uVar3 < (int)uVar1);
			}
			return;
		}
		LAB_02813898:
		ThrowNullReferenceException();
	}

	public bool Tick(int now)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		int iVar3;
		int iVar4;
		uint uVar5;
		Wardraft_Match_DeathmatchSettings_o *pWVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_AudioClip_o *pUVar8;
		MethodInfo *in_x3;
		UnityEngine_Transform_array *pUVar9;
		Wardraft_Match_DropRecord_o *__this_00;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_AudioSource_o *__this_01;
		MethodInfo *method_00;
		ulong uVar11;
		undefined8 uVar12;
		double dVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		float fVar16;
		double dVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o value;
		double dStack_88;

		__this_00 = this._Record_k__BackingField;
		if (__this_00 == null) {
		LAB_02810628:
			bVar2 = false;
		}
		else {
			if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
			if (now - __this_00.planeStartMs < 0) {
				uVar5 = 0;
			}
			else {
				iVar3 = Wardraft_Match_DropRecord.get_PlaneEndMs(__this_00);
				uVar5 = (uint)(now - iVar3) >> 0x1f;
			}
			if ((this.plane == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.plane), pUVar7 == null)) goto LAB_02810654;
			bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar7);
			if (uVar5 != bVar2) {
				if ((this.plane == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.plane), pUVar7 == null)) goto LAB_02810654;
				UnityEngine_GameObject.SetActive(pUVar7,SUB41(uVar5,0));
			}
			fVar16 = (__this_00.planeTo).x;
			fVar18 = (__this_00.planeTo).y;
			fVar19 = (__this_00.planeFrom).x;
			fVar20 = (__this_00.planeFrom).y;
			fVar16 = fVar16 - fVar19;
			fVar18 = fVar18 - fVar20;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = SQRT(fVar16 * fVar16 + fVar18 * fVar18);
			if (fVar19 <= 1e-05) {
				fVar16 = (UnityEngine_Vector2.zeroVector).x;
				fVar18 = (UnityEngine_Vector2.zeroVector).y;
			}
			else {
				fVar16 = fVar16 / fVar19;
				fVar18 = fVar18 / fVar19;
			}
			UVar21.y = 0.0;
			UVar21.x = fVar16;
			UVar21.z = fVar18;
			rotation = UnityEngine_Quaternion.LookRotation(UVar21);
			if (uVar5 == 0) {
				if (this.planeAudio == null) goto LAB_02810654;
				bVar2 = UnityEngine_AudioSource.get_isPlaying(this.planeAudio);
				if (bVar2) {
					if (this.planeAudio == null) goto LAB_02810654;
					UnityEngine_AudioSource.Stop(this.planeAudio);
				}
			}
			else {
				pUVar10 = this.plane;
				UVar21 = Wardraft_Match_DropRecord.PlanePos(__this_00,now);
				if (pUVar10 == null) goto LAB_02810654;
				UnityEngine_Transform.SetPositionAndRotation(pUVar10,UVar21,rotation);
				fVar16 = (float)FUN_05699b10((float)now * 0.9,0x43b40000);
				uVar11 = 0;
				do {
					pUVar9 = this.propT;
					if (pUVar9 == null) goto LAB_02810654;
					pUVar10 = pUVar9[uVar11];
					fVar18 = 1.0;
					if ((uVar11 & 1) != 0) {
						fVar18 = -1.1;
					}
					auVar1._4_8_ = 0;
					auVar1._0_4_ = fVar16 * fVar18 * 0.017453292;
					value = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x40));
					if (pUVar10 == null) goto LAB_02810654;
					UnityEngine_Transform.set_localRotation(pUVar10,value);
					uVar11 = uVar11 + 1;
				} while (uVar11 != 4);
				iVar3 = __this_00.planeStartMs;
				iVar4 = Wardraft_Match_DropRecord.get_PlaneEndMs(__this_00);
				if (((pWVar6 == null) || (pWVar6.planeLoop == null)) || (this.planeAudio == null)) goto LAB_02810654;
				fVar18 = (float)(now - iVar3) / 1000.0;
				fVar16 = pWVar6.planeSoundFade;
				if (pWVar6.planeSoundFade <= 0.1) {
					fVar16 = 0.1;
				}
				uVar15 = NEON_fmov(0x3f800000,4);
				fVar19 = ((float)(iVar4 - __this_00.planeStartMs) / 1000.0 - fVar18) / fVar16;
				iVar3 = -(uint)(fVar19 < 0.0);
				iVar4 = -(uint)(fVar18 / fVar16 < 0.0);
				uVar12 = NEON_fmin(CONCAT44(fVar18 / fVar16,fVar19),uVar15,4);
				fVar16 = (float)CONCAT13((byte)((ulong)uVar12 >> 0x18) & ~(byte)((uint)iVar3 >> 0x18), CONCAT12((byte)((ulong)uVar12 >> 0x10) & ~(byte)((uint)iVar3 >> 0x10),CONCAT11((byte)((ulong)uVar12 >> 8) & ~(byte)((uint)iVar3 >> 8), (byte)uVar12 & ~(byte)iVar3)));
				uVar14 = NEON_fmov(0x40400000,4);
				fVar19 = (float)(CONCAT17((byte)((ulong)uVar12 >> 0x38) & ~(byte)((uint)iVar4 >> 0x18), CONCAT16((byte)((ulong)uVar12 >> 0x30) & ~(byte)((uint)iVar4 >> 0x10), CONCAT15((byte)((ulong)uVar12 >> 0x28) & ~(byte)((uint)iVar4 >> 8), CONCAT14((byte)((ulong)uVar12 >> 0x20) & ~(byte)iVar4,fVar16)))) >> 0x20);
				fVar16 = fVar16 * fVar16 * (float)uVar14 - fVar16 * fVar16 * (fVar16 + fVar16);
				fVar19 = fVar19 * fVar19 * (float)((ulong)uVar14 >> 0x20) - fVar19 * fVar19 * (fVar19 + fVar19);
				UnityEngine_AudioSource.set_volume(this.planeAudio, pWVar6.planeLoop.volume * (fVar19 + ((float)((ulong)uVar15 >> 0x20) - fVar19) * 0.0) * (fVar16 + ((float)uVar15 - fVar16) * 0.0));
				if (this.planeAudio == null) goto LAB_02810654;
				bVar2 = UnityEngine_AudioSource.get_isPlaying(this.planeAudio);
				if (!bVar2) {
					if (this.planeAudio == null) goto LAB_02810654;
					pUVar8 = UnityEngine_AudioSource.get_clip(this.planeAudio);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
					if (bVar2) {
						__this_01 = this.planeAudio;
						if ((__this_01 == null) || (pUVar8 = UnityEngine_AudioSource.get_clip(__this_01), pUVar8 == null)) goto LAB_02810654;
						fVar16 = UnityEngine_AudioClip.get_length(pUVar8);
						fVar18 = fVar18 - fVar16 * (float)(int)(fVar18 / fVar16);
						if (fVar18 <= fVar16) {
							fVar16 = fVar18;
						}
						if (fVar18 < 0.0) {
							fVar16 = 0.0;
						}
						UnityEngine_AudioSource.set_time(__this_01,fVar16);
						if (this.planeAudio == null) goto LAB_02810654;
						UnityEngine_AudioSource.Play(this.planeAudio);
					}
				}
			}
			uVar5 = Wardraft_Match_DropRecord.get_LandMs(__this_00);
			method_00 = (ulong)uVar5;
			Wardraft_Match_DropView.TickFlare(this,now,uVar5,in_x3);
			fVar16 = (float)(now - __this_00.releaseMs) / 1000.0;
			uVar5 = now - uVar5;
			if (-1.2 <= fVar16) {
				if (0.0 <= fVar16) {
					if ((int)uVar5 < 0) {
						Wardraft_Match_DropView.Fall(this,__this_00,now,rotation,fVar16,in_x3);
					}
					else {
						if (this._LandedShown_k__BackingField == false) {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar13 = (double)func_0x05699b50(0x40a4b40000000000,&dStack_88);
							dVar17 = 2650.0;
							if ((dVar13 == 0.5) && (dVar17 = dStack_88, ((long)dStack_88 & 1U) != 0)) {
								dVar17 = dStack_88 + 1.0;
							}
							iVar3 = -0x7ffffed4;
							if (dVar17 != INFINITY) {
								iVar3 = (int)dVar17 + 300;
							}
							Wardraft_Match_DropView.Land(this,iVar3 < (int)uVar5,method_00);
						}
						Wardraft_Match_DropView.Landed(this,__this_00,(float)(int)uVar5 / 1000.0,method_00);
					}
				}
				else {
					Wardraft_Match_DropView.SlideOut(this,__this_00,now,rotation,fVar16,in_x3);
				}
			}
			else {
				Wardraft_Match_DropView.SetFalling(this,false,false,in_x3);
			}
			if (((uint)(__this_00.emptiedMs != 0) & ~uVar5 >> 0x1f) != 0) {
				if (pWVar6 == null) {
		LAB_02810654:
					ThrowNullReferenceException();
				}
				if (pWVar6.crateDebrisAfterPickup <= (float)(now - __this_00.emptiedMs) / 1000.0) goto LAB_02810628;
			}
			bVar2 = true;
		}
		return bVar2;
	}

	private void TickFlare(int now, int land)
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Match_DeathmatchSettings_o *pWVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_AudioClip_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_04;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_AudioSource_o *pUVar9;
		Wardraft_Audio_SoundSet_o *set;
		byte bVar10;
		byte bVar11;
		byte bVar12;
		int iVar13;
		float fVar14;
		double dVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		double dVar19;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector3_o UVar20;
		double dStack_88;

		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar6 == null) goto LAB_028140a0;
		fVar18 = pWVar6.smokeLead;
		fVar18 = fVar18 * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar19 = (double)fVar18;
		dVar15 = (double)func_0x05699b50(dVar19,&dStack_88);
		if (0.0 <= fVar18) {
			if (dVar15 == 0.5) {
				dVar15 = 1.0;
				goto LAB_02813bac;
			}
			dVar19 = (double)(long)(dVar19 + 0.5);
		}
		else if (dVar15 == -0.5) {
			dVar15 = -1.0;
		LAB_02813bac:
			dVar19 = dStack_88;
			if (((long)dStack_88 & 1U) != 0) {
				dVar19 = dStack_88 + dVar15;
			}
		}
		else {
			dVar19 = (double)(long)(dVar19 + -0.5);
		}
		fVar18 = pWVar6.flareBurnAfterLanding;
		iVar5 = -0x80000000;
		if (dVar19 != INFINITY) {
			iVar5 = (int)dVar19;
		}
		fVar18 = fVar18 * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar19 = (double)fVar18;
		dVar15 = (double)func_0x05699b50(dVar19,&dStack_88);
		if (0.0 <= fVar18) {
			if (dVar15 == 0.5) {
				dVar15 = 1.0;
				goto LAB_02813c6c;
			}
			dStack_88 = (double)(long)(dVar19 + 0.5);
		}
		else if (dVar15 == -0.5) {
			dVar15 = -1.0;
		LAB_02813c6c:
			if (((long)dStack_88 & 1U) != 0) {
				dStack_88 = dStack_88 + dVar15;
			}
		}
		else {
			dStack_88 = (double)(long)(dVar19 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dStack_88 != INFINITY) {
			iVar1 = (int)dStack_88;
		}
		fVar18 = pWVar6.flareFadeOut;
		if (pWVar6.flareFadeOut <= 0.05) {
			fVar18 = 0.05;
		}
		if ((now - land) + iVar5 < 0) {
			iVar5 = 0;
			bVar10 = 0;
			bVar4 = false;
			bVar12 = 0;
			bVar11 = 1;
		LAB_02813e40:
			iVar13 = this.flareState;
			if (iVar5 == iVar13) {
				return;
			}
			bVar2 = false;
		}
		else {
			iVar5 = now - (iVar1 + land);
			if (iVar5 < 0) {
				if (this.flareFx == null) goto LAB_028140a0;
				iVar5 = UnityEngine_Object.GetInstanceID(this.flareFx);
				if (this.flareFx == null) goto LAB_028140a0;
				UVar20 = UnityEngine_Transform.get_position(this.flareFx);
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar14 = (pUVar8.upVector).x;
				fVar16 = (pUVar8.upVector).y;
				fVar17 = (pUVar8.upVector).z;
				if ((Wardraft_Effects_SmokeOcclusion_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				centre.y = UVar20.y + fVar16 * 2.5;
				centre.x = UVar20.x + fVar14 * 2.5;
				centre.z = UVar20.z + fVar17 * 2.5;
				Wardraft_Effects_SmokeOcclusion.Set(iVar5,centre,2.2,0.6);
				bVar11 = 0;
				bVar10 = 0;
				iVar5 = 1;
				bVar4 = true;
				bVar12 = 1;
				goto LAB_02813e40;
			}
			fVar14 = (float)iVar5 / 1000.0;
			if (fVar18 <= fVar14) {
				bVar11 = 0;
				bVar12 = 0;
				bVar10 = 1;
				iVar5 = 3;
				bVar4 = true;
				goto LAB_02813e40;
			}
			iVar13 = this.flareState;
			if (iVar13 == 2) {
				fVar18 = 1.0 - fVar14 / fVar18;
				if (fVar18 < 0.0) {
					fVar18 = 0.0;
				}
				if (this.glow != null) {
					UnityEngine_ParticleSystem.get_emission(this.glow);
					UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&stack0xffffffffffffffe8, fVar18 * this.glowRate);
					if (this.sparks != null) {
						UnityEngine_ParticleSystem.get_emission(this.sparks);
						UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&stack0xffffffffffffffe8, fVar18 * fVar18 * this.sparkRate);
						if (this.smoke != null) {
							UnityEngine_ParticleSystem.get_emission(this.smoke);
							UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&stack0xffffffffffffffe8, fVar18 * this.smokeRate);
							pUVar9 = this.flareAudio;
							if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
							if (((pWVar6 != null) && (pWVar6.flareLoop != null)) && (pUVar9 != null)) {
								UnityEngine_AudioSource.set_volume(pUVar9,fVar18 * fVar18 * pWVar6.flareLoop.volume);
								return;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
			bVar12 = 0;
			bVar10 = 0;
			bVar11 = 0;
			iVar5 = 2;
			bVar4 = true;
			bVar2 = true;
		}
		this.flareState = iVar5;
		if ((this.flare == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.flare), pUVar7 == null)) goto LAB_028140a0;
		bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar7);
		method_00 = extraout_x1;
		if (bVar4 != bVar3) {
			if ((this.flare == null) || (pUVar7 = UnityEngine_Component.get_gameObject(this.flare), pUVar7 == null)) goto LAB_028140a0;
			UnityEngine_GameObject.SetActive(pUVar7,bVar4);
			method_00 = extraout_x1_00;
		}
		if ((bool)(bVar12 | iVar13 == 0 & bVar2)) {
			Wardraft_Match_DropView.FlareLevel(this,1.0,method_00);
			if (this.glow == null) goto LAB_028140a0;
			UnityEngine_ParticleSystem.Play(this.glow);
			if (this.sparks == null) goto LAB_028140a0;
			UnityEngine_ParticleSystem.Play(this.sparks);
			if (this.smoke == null) goto LAB_028140a0;
			UnityEngine_ParticleSystem.Play(this.smoke);
			if (this.flareAudio == null) goto LAB_028140a0;
			x = UnityEngine_AudioSource.get_clip(this.flareAudio);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			method_00 = extraout_x1_01;
			if (bVar4) {
				if (this.flareAudio == null) goto LAB_028140a0;
				bVar4 = UnityEngine_AudioSource.get_isPlaying(this.flareAudio);
				method_00 = extraout_x1_02;
				if (!bVar4) {
					if (this.flareAudio == null) goto LAB_028140a0;
					UnityEngine_AudioSource.Play(this.flareAudio);
					method_00 = extraout_x1_03;
				}
			}
		}
		if (bVar2) {
			fVar14 = (float)(now - (iVar1 + land)) / 1000.0;
			if (fVar14 < 0.5) {
				if (this.flareFx == null) goto LAB_028140a0;
				set = pWVar6.flareSizzle;
				UVar20 = UnityEngine_Transform.get_position(this.flareFx);
				Wardraft_Audio_SfxPool.Play(set,UVar20,1.0,5);
				method_00 = extraout_x1_04;
			}
			Wardraft_Match_DropView.FlareLevel(this,1.0 - fVar14 / fVar18,method_00);
		}
		if (!(bool)(bVar10 | bVar11)) {
			return;
		}
		if (this.glow != null) {
			UnityEngine_ParticleSystem.Stop(this.glow,true,1);
			if (this.sparks != null) {
				UnityEngine_ParticleSystem.Stop(this.sparks,true,1);
				if (this.smoke != null) {
					UnityEngine_ParticleSystem.Stop(this.smoke,true,1);
					if (this.flareAudio != null) {
						bVar4 = UnityEngine_AudioSource.get_isPlaying(this.flareAudio);
						if (!bVar4) {
							return;
						}
						pUVar9 = this.flareAudio;
						if (pUVar9 != null) {
							if (pcRam0000000005e19738 == (code *)0x0) {
								pcRam0000000005e19738 = (code *)func_0x026009d0(&UNK_01182f9d /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
							}
							(*pcRam0000000005e19738)(pUVar9,1);
							return;
						}
					}
				}
			}
		}
		LAB_028140a0:
		ThrowNullReferenceException();
	}

	private void FlareLevel(float k)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		UnityEngine_AudioSource_o *__this_00;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_18;

		if (k < 0.0) {
			k = 0.0;
		}
		if (this.glow != null) {
			UStack_18 = UnityEngine_ParticleSystem.get_emission(this.glow);
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&UStack_18,k * this.glowRate);
			if (this.sparks != null) {
				UStack_18 = UnityEngine_ParticleSystem.get_emission(this.sparks);
				UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&UStack_18,k * k * this.sparkRate);
				if (this.smoke != null) {
					UStack_18 = UnityEngine_ParticleSystem.get_emission(this.smoke);
					UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&UStack_18,k * this.smokeRate);
					__this_00 = this.flareAudio;
					if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
					if (((pWVar1 != null) && (pWVar1.flareLoop != null)) && (__this_00 != null)) {
						UnityEngine_AudioSource.set_volume(__this_00,k * k * pWVar1.flareLoop.volume);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SetFalling(bool crateOn, bool chuteOn)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;

		if ((this.crate != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.crate), pUVar2 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 != crateOn) {
				if ((this.crate == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.crate), pUVar2 == null)) goto LAB_02812ea8;
				UnityEngine_GameObject.SetActive(pUVar2,crateOn);
			}
			if ((this.canopy != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.canopy), pUVar2 != null)) {
				bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
				if (bVar1 != chuteOn) {
					if ((this.canopy == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.canopy), pUVar2 == null)) goto LAB_02812ea8;
					UnityEngine_GameObject.SetActive(pUVar2,chuteOn);
				}
				if ((this.cords != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.cords), pUVar2 != null)) {
					bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
					if (bVar1 == chuteOn) {
						return;
					}
					if ((this.cords != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.cords), pUVar2 != null)) {
						if (pcRam0000000005e1ae08 == (code *)0x0) {
							pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
						}
						(*pcRam0000000005e1ae08)(pUVar2,chuteOn);
						return;
					}
				}
			}
		}
		LAB_02812ea8:
		ThrowNullReferenceException();
	}

	private void SlideOut(DropRecord d, int now, Quaternion planeRot, float t)
	{
		float fVar1;
		undefined1 auVar2 [12];
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		UnityEngine_Vector3_o euler;

		Wardraft_Match_DropView.SetFalling(this,true,false,method);
		fVar4 = (t + 1.2) / 1.2;
		fVar1 = fVar4;
		if (1.0 < fVar4) {
			fVar1 = 1.0;
		}
		if (fVar4 < 0.0) {
			fVar1 = 0.0;
		}
		if (d != null) {
			Wardraft_Match_DropRecord.PlanePos(d,now);
			fVar4 = fVar1 * fVar1;
			if (1.0 < fVar4) {
				fVar4 = 1.0;
			}
			auVar2._4_4_ = -(fVar4 * 3.5 + 9.0);
			auVar2._0_4_ = 0xc01ccccd;
			auVar2._8_4_ = 0;
			UnityEngine_Quaternion.op_Multiply(planeRot,(UnityEngine_Vector3_o)(auVar2 << 0x20));
			pUVar3 = this.crate;
			euler.x = fVar1 * fVar1 * 12.0 * 0.017453292;
			euler.y = 0.0;
			euler.z = 0.0;
			UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			if (pUVar3 != null) {
				if (pcRam0000000005e1b380 == (code *)0x0) {
					pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b380)(pUVar3,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Fall(DropRecord d, int now, Quaternion planeRot, float t)
	{
		float *pfVar1;
		UnityEngine_Vector3_array *farEnds;
		undefined1 auVar2 [12];
		bool bVar3;
		Wardraft_Match_DeathmatchSettings_o *pWVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Transform_o *__this_00;
		ulong uVar7;
		Wardraft_Match_ChuteLines_o *pWVar8;
		long lVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o half;
		UnityEngine_Quaternion_o UVar40;
		UnityEngine_Quaternion_o UVar41;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Matrix4x4_o UStack_1d0;
		UnityEngine_Matrix4x4_o UStack_190;
		UnityEngine_Matrix4x4_o UStack_150;
		UnityEngine_Matrix4x4_o UStack_110;
		UnityEngine_Matrix4x4_o UStack_d0;
		float fVar27;

		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
		Wardraft_Match_DropView.SetFalling(this,true,true,method);
		if ((d != null) && (fVar10 = Wardraft_Match_DropRecord.HeightAt(d,now), pWVar4 != null)) {
			fVar31 = t - pWVar4.freeFall;
			fVar23 = pWVar4.chuteOpenTime;
			if (pWVar4.chuteOpenTime <= 0.05) {
				fVar23 = 0.05;
			}
			fVar23 = fVar31 / fVar23;
			fVar22 = fVar23;
			if (1.0 < fVar23) {
				fVar22 = 1.0;
			}
			if (fVar23 < 0.0) {
				fVar22 = 0.0;
			}
			if (((pWVar4.freeFall <= t) && (this.chutePopped == false)) && (this.chutePopped = true, fVar31 < 0.5)) {
				if (this.crate == null) goto LAB_02814d68;
				set = pWVar4.chuteOpen;
				UVar38 = UnityEngine_Transform.get_position(this.crate);
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar23 = (pUVar5.upVector).x;
				fVar31 = (pUVar5.upVector).y;
				fVar24 = (pUVar5.upVector).z;
				UVar39.x = UVar38.x + fVar23 + fVar23;
				UVar39.y = UVar38.y + fVar31 + fVar31;
				UVar39.z = UVar38.z + fVar24 + fVar24;
				Wardraft_Audio_SfxPool.Play(set,UVar39,1.0,5);
				fVar31 = t - pWVar4.freeFall;
			}
			fVar24 = (fVar10 + -1.5) / 12.0;
			fVar23 = fVar24;
			if (1.0 < fVar24) {
				fVar23 = 1.0;
			}
			if (fVar31 <= 0.0) {
				fVar31 = 0.0;
			}
			if (fVar24 < 0.0) {
				fVar23 = 0.0;
			}
			fVar23 = fVar23 * fVar22;
			fVar33 = (float)d.id;
			fVar11 = (float)func_0x05699af0(fVar31 * 0.55 + fVar33);
			fVar12 = (float)func_0x05699b00(fVar33 + fVar33 + fVar31 * 0.43);
			fVar33 = (float)func_0x05699af0(fVar31 * 0.9 + fVar33);
			fVar31 = (float)func_0x05699b00(fVar31 * 0.75);
			UVar38.x = fVar23 * fVar33 * 7.0 * 0.017453292;
			UVar38.z = fVar23 * fVar31 * 7.0 * 0.017453292;
			UVar38.y = 0.0;
			UVar40 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar38);
			fVar28 = UVar40.w;
			fVar25 = UVar40.z;
			fVar20 = UVar40.y;
			fVar33 = UVar40.x;
			UVar38 = UnityEngine_Quaternion.Internal_ToEulerRad(planeRot);
			euler.x = UVar38.x * 57.29578;
			euler.y = UVar38.y * 57.29578;
			euler.z = UVar38.z * 57.29578;
			UVar38 = UnityEngine_Quaternion.Internal_MakePositive(euler);
			fVar21 = t / 5.0;
			fVar31 = fVar21;
			if (1.0 < fVar21) {
				fVar31 = 1.0;
			}
			if (fVar21 < 0.0) {
				fVar31 = 0.0;
			}
			fVar21 = d.yaw - UVar38.y;
			fVar31 = fVar31 * fVar31 * 3.0 - fVar31 * fVar31 * (fVar31 + fVar31);
			fVar21 = fVar21 + (float)(int)(fVar21 / 360.0) * -360.0;
			fVar31 = fVar31 + (1.0 - fVar31) * 0.0;
			if (fVar21 < 0.0) {
				fVar21 = 0.0;
			}
			fVar36 = t * 0.6;
			fVar15 = fVar21 + -360.0;
			if (fVar21 <= 180.0) {
				fVar15 = fVar21;
			}
			bVar3 = fVar31 < 0.0;
			if (1.0 < fVar31) {
				fVar31 = 1.0;
			}
			if (bVar3) {
				fVar31 = 0.0;
			}
			fVar21 = fVar36;
			if (1.0 < fVar36) {
				fVar21 = 1.0;
			}
			fVar13 = (float)func_0x05699af0(t * 6.0);
			fVar32 = 1.0 - fVar22;
			fVar21 = 1.0 - fVar21;
			fVar24 = 1.0 - fVar24;
			if (fVar36 < 0.0) {
				fVar21 = 1.0;
			}
			fVar36 = fVar24;
			if (1.0 < fVar24) {
				fVar36 = 1.0;
			}
			if (fVar24 < 0.0) {
				fVar36 = 0.0;
			}
			fVar31 = UVar38.y + fVar31 * fVar15;
			UVar38 = UnityEngine_Vector3.Slerp(UnityEngine_Vector3.upVector,d.landNormal,fVar36);
			if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar41 = Wardraft_Match_PhysicsMapProbe.Frame(UVar38,fVar31);
			fVar29 = UVar41.w;
			fVar26 = UVar41.z;
			fVar36 = UVar41.y;
			fVar24 = UVar41.x;
			euler_00.x = (fVar13 * 6.0 * fVar32 + fVar21 * fVar32 * 12.0) * 0.017453292;
			euler_00.y = 0.0;
			euler_00.z = 0.0;
			UVar41 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
			fVar30 = UVar41.w;
			fVar27 = UVar41.z;
			fVar13 = UVar41.y;
			fVar21 = UVar41.x;
			uVar14 = (d.land).x;
			uVar18 = (d.land).y;
			fVar15 = (d.land).z;
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar16 = (pUVar5.upVector).x;
			uVar19 = (pUVar5.upVector).y;
			fVar17 = (pUVar5.upVector).z;
			UVar38 = Wardraft_Match_DropRecord.DriftAt(d,t);
			if (this.crate != null) {
				if (fVar10 <= 0.0) {
					fVar10 = 0.0;
				}
				fVar34 = (fVar36 * fVar27 + fVar29 * fVar21 + fVar24 * fVar30) - fVar26 * fVar13;
				fVar37 = (fVar26 * fVar21 + fVar29 * fVar13 + fVar36 * fVar30) - fVar24 * fVar27;
				fVar35 = (fVar24 * fVar13 + fVar29 * fVar27 + fVar26 * fVar30) - fVar36 * fVar21;
				fVar21 = ((fVar29 * fVar30 - fVar24 * fVar21) - fVar36 * fVar13) - fVar26 * fVar27;
				fVar23 = fVar23 * 1.4;
				position.x = fVar11 * fVar23 + (float)uVar14 + (float)uVar16 * fVar10 + UVar38.x;
				fVar24 = fVar23 * 0.0 + (float)uVar18 + (float)uVar19 * fVar10 + UVar38.y;
				position.z = fVar23 * fVar12 + fVar15 + fVar10 * fVar17 + UVar38.z;
				UVar41.w = ((fVar28 * fVar21 - fVar33 * fVar34) - fVar20 * fVar37) - fVar25 * fVar35;
				UVar41.z = (fVar33 * fVar37 + fVar28 * fVar35 + fVar25 * fVar21) - fVar20 * fVar34;
				UVar41.y = (fVar25 * fVar34 + fVar28 * fVar37 + fVar20 * fVar21) - fVar33 * fVar35;
				UVar41.x = (fVar20 * fVar35 + fVar28 * fVar34 + fVar33 * fVar21) - fVar25 * fVar37;
				position.y = fVar24;
				UnityEngine_Transform.SetPositionAndRotation(this.crate,position,UVar41);
				rotation.y = fVar37;
				rotation.x = fVar34;
				rotation.w = fVar21;
				rotation.z = fVar35;
				UVar38 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.upVector);
				UVar38 = UnityEngine_Quaternion.op_Multiply(UVar40,UVar38);
				fVar23 = (pWVar4.crateSize).y;
				fVar10 = 0.0;
				if (0.0 < fVar22) {
					fVar10 = (float)func_0x05699af0(fVar22 * 3.1415927);
					fVar10 = fVar32 * fVar10 * 0.08 * 3.0 + 1.0;
				}
				__this_00 = this.canopy;
				fVar12 = 1.0 - fVar32 * fVar32;
				fVar11 = fVar12;
				if (1.0 < fVar12) {
					fVar11 = 1.0;
				}
				if (fVar12 < 0.0) {
					fVar11 = 0.0;
				}
				if (fVar22 <= 0.0) {
					fVar10 = 1.0;
				}
				UVar39 = UnityEngine_Quaternion.op_Multiply(UVar40,UnityEngine_Vector3.upVector);
				auVar2._4_8_ = 0;
				auVar2._0_4_ = fVar31 * 0.017453292;
				UVar40 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
				fVar21 = UVar40.w;
				fVar12 = UVar40.z;
				fVar22 = UVar40.y;
				fVar31 = UVar40.x;
				if (__this_00 != null) {
					UVar40.z = (fVar33 * fVar22 + fVar28 * fVar12 + fVar25 * fVar21) - fVar20 * fVar31;
					UVar40.y = (fVar25 * fVar31 + fVar28 * fVar22 + fVar20 * fVar21) - fVar33 * fVar12;
					UVar40.w = ((fVar28 * fVar21 - fVar33 * fVar31) - fVar20 * fVar22) - fVar25 * fVar12;
					UVar40.x = (fVar20 * fVar12 + fVar28 * fVar31 + fVar33 * fVar21) - fVar25 * fVar22;
					fVar31 = fVar11 * 2.75 + 0.45;
					position_00.z = position.z + UVar38.z * fVar23 + fVar31 * UVar39.z;
					position_00.y = fVar24 + UVar38.y * fVar23 + fVar31 * UVar39.y;
					position_00.x = position.x + UVar38.x * fVar23 + fVar31 * UVar39.x;
					UnityEngine_Transform.SetPositionAndRotation(__this_00,position_00,UVar40);
					if (this.canopy != null) {
						value.x = (fVar11 * 0.88 + 0.12) * fVar10;
						value.y = fVar11 * 0.82 + 0.18;
						value.z = value.x;
						UnityEngine_Transform.set_localScale(this.canopy,value);
						uVar7 = 0;
						lVar9 = 0x28;
						do {
							pUVar6 = this.cornerTop;
							if (pUVar6 == null) goto LAB_02814d68;
							if ((uint)pUVar6.Length <= uVar7) {
		LAB_02814d6c:
								ThrowIndexOutOfRangeException();
							}
							if (this.crate == null) goto LAB_02814d68;
							pfVar1 = (float *)((long)pUVar6.m_Items + lVar9 + -0x20);
							pUVar6 = this.endA;
							UVar38 = UnityEngine_Transform.TransformPoint(this.crate,pfVar1[-2],pfVar1[-1],*pfVar1);
							if (pUVar6 == null) goto LAB_02814d68;
							if ((uint)pUVar6.Length <= uVar7) goto LAB_02814d6c;
							pfVar1 = (float *)((long)pUVar6.m_Items + lVar9 + -0x20);
							pfVar1[-2] = UVar38.x;
							pfVar1[-1] = UVar38.y;
							*pfVar1 = UVar38.z;
							pUVar6 = this.rimLocal;
							if (pUVar6 == null) goto LAB_02814d68;
							if ((uint)pUVar6.Length <= uVar7) goto LAB_02814d6c;
							if (this.canopy == null) goto LAB_02814d68;
							pfVar1 = (float *)((long)pUVar6.m_Items + lVar9 + -0x20);
							pUVar6 = this.endB;
							UVar38 = UnityEngine_Transform.TransformPoint(this.canopy,pfVar1[-2],pfVar1[-1],*pfVar1);
							if (pUVar6 == null) goto LAB_02814d68;
							if ((uint)pUVar6.Length <= uVar7) goto LAB_02814d6c;
							pfVar1 = (float *)((long)pUVar6.m_Items + lVar9 + -0x20);
							lVar9 = lVar9 + 0xc;
							uVar7 = uVar7 + 1;
							pfVar1[-2] = UVar38.x;
							pfVar1[-1] = UVar38.y;
							*pfVar1 = UVar38.z;
						} while (lVar9 != 0x88);
						if (this.linesInit == false) {
							this.linesInit = true;
							if (this.lines == null) goto LAB_02814d68;
							Wardraft_Match_ChuteLines.Reset(this.lines,this.endA,this.endB,this.ropeLength,0.0);
						}
						if (this.crate != null) {
							pWVar8 = this.lines;
							UnityEngine_Transform.get_worldToLocalMatrix(&UStack_110,this.crate);
							UStack_d0.m20 = UStack_110.m20;
							UStack_d0.m30 = UStack_110.m30;
							UStack_d0.m00 = UStack_110.m00;
							UStack_d0.m10 = UStack_110.m10;
							UStack_d0.m21 = UStack_110.m21;
							UStack_d0.m31 = UStack_110.m31;
							UStack_d0.m01 = UStack_110.m01;
							UStack_d0.m11 = UStack_110.m11;
							UStack_d0.m22 = UStack_110.m22;
							UStack_d0.m32 = UStack_110.m32;
							UStack_d0.m02 = UStack_110.m02;
							UStack_d0.m12 = UStack_110.m12;
							UStack_d0.m23 = UStack_110.m23;
							UStack_d0.m33 = UStack_110.m33;
							UStack_d0.m03 = UStack_110.m03;
							UStack_d0.m13 = UStack_110.m13;
							if (pWVar8 != null) {
								half.z = (pWVar4.crateSize).z * 0.5;
								half.y = (pWVar4.crateSize).y * 0.5;
								half.x = (pWVar4.crateSize).x * 0.5;
								UStack_150.m20 = UStack_110.m20;
								UStack_150.m30 = UStack_110.m30;
								UStack_150.m00 = UStack_110.m00;
								UStack_150.m10 = UStack_110.m10;
								UStack_150.m21 = UStack_110.m21;
								UStack_150.m31 = UStack_110.m31;
								UStack_150.m01 = UStack_110.m01;
								UStack_150.m11 = UStack_110.m11;
								UStack_150.m22 = UStack_110.m22;
								UStack_150.m32 = UStack_110.m32;
								UStack_150.m02 = UStack_110.m02;
								UStack_150.m12 = UStack_110.m12;
								UStack_150.m23 = UStack_110.m23;
								UStack_150.m33 = UStack_110.m33;
								UStack_150.m03 = UStack_110.m03;
								UStack_150.m13 = UStack_110.m13;
								Wardraft_Match_ChuteLines.SetCrateBox(pWVar8,&UStack_150,half,true);
								if (this.lines != null) {
									Wardraft_Match_ChuteLines.SetGround(this.lines,d.land,d.landNormal);
									if (this.crate != null) {
										pWVar8 = this.lines;
										UnityEngine_Transform.get_worldToLocalMatrix(&UStack_190,this.crate);
										UStack_110.m20 = UStack_190.m20;
										UStack_110.m30 = UStack_190.m30;
										UStack_110.m00 = UStack_190.m00;
										UStack_110.m10 = UStack_190.m10;
										UStack_110.m21 = UStack_190.m21;
										UStack_110.m31 = UStack_190.m31;
										UStack_110.m01 = UStack_190.m01;
										UStack_110.m11 = UStack_190.m11;
										UStack_110.m22 = UStack_190.m22;
										UStack_110.m32 = UStack_190.m32;
										UStack_110.m02 = UStack_190.m02;
										UStack_110.m12 = UStack_190.m12;
										UStack_110.m23 = UStack_190.m23;
										UStack_110.m33 = UStack_190.m33;
										UStack_110.m03 = UStack_190.m03;
										UStack_110.m13 = UStack_190.m13;
										if (pWVar8 != null) {
											UStack_1d0.m20 = UStack_110.m20;
											UStack_1d0.m30 = UStack_110.m30;
											UStack_1d0.m00 = UStack_110.m00;
											UStack_1d0.m10 = UStack_110.m10;
											UStack_1d0.m21 = UStack_110.m21;
											UStack_1d0.m31 = UStack_110.m31;
											UStack_1d0.m01 = UStack_110.m01;
											UStack_1d0.m11 = UStack_110.m11;
											UStack_1d0.m22 = UStack_110.m22;
											UStack_1d0.m32 = UStack_110.m32;
											UStack_1d0.m02 = UStack_110.m02;
											UStack_1d0.m12 = UStack_110.m12;
											UStack_1d0.m23 = UStack_110.m23;
											UStack_1d0.m33 = UStack_110.m33;
											UStack_1d0.m03 = UStack_110.m03;
											UStack_1d0.m13 = UStack_110.m13;
											Wardraft_Match_ChuteLines.SetFootprint(pWVar8,&UStack_1d0, UnityEngine_Vector3.zeroVector,0.0,false);
											pWVar8 = this.lines;
											pUVar6 = this.endA;
											farEnds = this.endB;
											fVar10 = UnityEngine_Time.get_deltaTime();
											if (pWVar8 != null) {
												Wardraft_Match_ChuteLines.Step(pWVar8,pUVar6,farEnds,fVar10,false);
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
		LAB_02814d68:
		ThrowNullReferenceException();
	}

	private void Land(bool instant)
	{
		UnityEngine_Vector3_array *crateEnds;
		UnityEngine_Vector3_array *farEnds;
		undefined1 auVar1 [12];
		bool bVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		UnityEngine_GameObject_o *pUVar4;
		Wardraft_Match_ChuteLines_o *__this_00;
		UnityEngine_ParticleSystem_o *pUVar5;
		MethodInfo *method_00;
		Wardraft_Match_DropRecord_o *d;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		UnityEngine_BoxCollider_array *pUVar6;
		UnityEngine_Vector3_c *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Match_DropRecord_o *d_00;
		Wardraft_Audio_SoundSet_o *set;
		int iVar9;
		UnityEngine_Transform_o *pUVar10;
		ulong uVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar15;
		undefined8 uVar14;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Quaternion_o UVar35;

		d_00 = this._Record_k__BackingField;
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		this._LandedShown_k__BackingField = true;
		fVar12 = UnityEngine_Time.get_unscaledTime();
		this.landedAt = fVar12;
		if (((this.crate != null) && (pUVar4 = UnityEngine_Component.get_gameObject(this.crate), pUVar4 != null)) && (UnityEngine_GameObject.SetActive(pUVar4,true), d_00 != null)) {
			pUVar10 = this.crate;
			UVar34 = d_00.land;
			UVar33 = d_00.landNormal;
			fVar12 = d_00.yaw;
			if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar35 = Wardraft_Match_PhysicsMapProbe.Frame(UVar33,fVar12);
			if (pUVar10 != null) {
				UnityEngine_Transform.SetPositionAndRotation(pUVar10,UVar34,UVar35);
				uVar11 = 0;
				do {
					pUVar6 = this.boardCols;
					if (pUVar6 == null) goto LAB_02815454;
					if (pUVar6[uVar11] == null) goto LAB_02815454;
					UnityEngine_Collider.set_enabled(pUVar6[uVar11],true);
					uVar11 = uVar11 + 1;
				} while (uVar11 != 7);
				if ((this.cords != null) && (pUVar4 = UnityEngine_Component.get_gameObject(this.cords), pUVar4 != null)) {
					UnityEngine_GameObject.SetActive(pUVar4,true);
					fVar22 = 0.0;
					fVar12 = (d_00.chute).x - (d_00.land).x;
					fVar28 = (d_00.chute).z - (d_00.land).z;
					(this.sideDir).x = fVar12;
					(this.sideDir).z = fVar28;
					(this.sideDir).y = 0.0;
					if (fVar28 * fVar28 + fVar12 * fVar12 + 0.0 < 0.001) {
						UVar33 = d_00.landNormal;
						fVar12 = d_00.yaw;
						if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar35 = Wardraft_Match_PhysicsMapProbe.Frame(UVar33,fVar12);
						UVar33 = UnityEngine_Quaternion.op_Multiply(UVar35,UnityEngine_Vector3.rightVector);
						fVar28 = UVar33.z;
						fVar22 = UVar33.y;
						fVar12 = UVar33.x;
						(this.sideDir).x = fVar12;
						(this.sideDir).y = fVar22;
						(this.sideDir).z = fVar28;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar12 = SQRT(fVar28 * fVar28 + fVar12 * fVar12 + fVar22 * fVar22);
					if (fVar12 <= 1e-05) {
						pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar14._0_4_ = (pUVar8.zeroVector).x;
						uVar14._4_4_ = (pUVar8.zeroVector).y;
						fVar12 = (pUVar8.zeroVector).z;
					}
					else {
						uVar13 = (this.sideDir).x;
						uVar15 = (this.sideDir).y;
						uVar14 = CONCAT44((float)uVar15 / fVar12,(float)uVar13 / fVar12);
						fVar12 = (this.sideDir).z / fVar12;
					}
					pUVar10 = this.canopy;
					(this.sideDir).x = (float)(int)uVar14;
					(this.sideDir).y = (float)(int)((ulong)uVar14 >> 0x20);
					(this.sideDir).z = fVar12;
					if ((pUVar10 != null) && (pUVar4 = UnityEngine_Component.get_gameObject(pUVar10), pUVar4 != null)) {
						bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar4);
						if ((!bVar2) || (instant)) {
							auVar1._4_8_ = 0;
							auVar1._0_4_ = d_00.yaw * 0.017453292;
							UVar35 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
							(this.canopyLandRot).x = UVar35.x;
							(this.canopyLandRot).y = UVar35.y;
							(this.canopyLandRot).z = UVar35.z;
							(this.canopyLandRot).w = UVar35.w;
							if (pWVar3 == null) goto LAB_02815454;
							fVar12 = (d_00.landNormal).z;
							uVar16 = (d_00.landNormal).x;
							uVar19 = (d_00.landNormal).y;
							fVar28 = (pWVar3.crateSize).y;
							fVar22 = (d_00.land).z;
							uVar26 = (d_00.land).x;
							uVar27 = (d_00.land).y;
							pUVar7 = UnityEngine_Vector3_TypeInfo;
							pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar17 = (pUVar8.upVector).x;
							uVar20 = (pUVar8.upVector).y;
							fVar23 = (pUVar8.upVector).z;
							(this.canopyLandPos).x = (float)uVar26 + (float)uVar16 * fVar28 + (float)uVar17 * 3.2;
							(this.canopyLandPos).y = (float)uVar27 + (float)uVar19 * fVar28 + (float)uVar20 * 3.2;
							(this.canopyLandPos).z = fVar22 + fVar12 * fVar28 + fVar23 * 3.2;
							pUVar8 = pUVar7.static_fields;
							fVar12 = (pUVar8.oneVector).x;
							fVar22 = (pUVar8.oneVector).y;
							fVar28 = (pUVar8.oneVector).z;
						}
						else {
							if (this.canopy == null) goto LAB_02815454;
							UVar33 = UnityEngine_Transform.get_position(this.canopy);
							pUVar10 = this.canopy;
							(this.canopyLandPos).x = UVar33.x;
							(this.canopyLandPos).y = UVar33.y;
							(this.canopyLandPos).z = UVar33.z;
							if (pUVar10 == null) goto LAB_02815454;
							UVar35 = UnityEngine_Transform.get_rotation(pUVar10);
							pUVar10 = this.canopy;
							(this.canopyLandRot).x = UVar35.x;
							(this.canopyLandRot).y = UVar35.y;
							(this.canopyLandRot).z = UVar35.z;
							(this.canopyLandRot).w = UVar35.w;
							if (pUVar10 == null) goto LAB_02815454;
							UVar33 = UnityEngine_Transform.get_localScale(pUVar10);
							fVar28 = UVar33.z;
							fVar22 = UVar33.y;
							fVar12 = UVar33.x;
						}
						pUVar10 = this.canopy;
						(this.canopyLandScale).x = fVar12;
						(this.canopyLandScale).y = fVar22;
						(this.canopyLandScale).z = fVar28;
						if ((pUVar10 != null) && (pUVar4 = UnityEngine_Component.get_gameObject(pUVar10), pUVar4 != null)) {
							method_01 = 0x0;
							UnityEngine_GameObject.SetActive(pUVar4,true);
							this.canopySettled = false;
							Wardraft_Match_DropView.SetupLandedLines(this,d_00,method_01);
							if (instant) {
								this.openT = 1.0;
								Wardraft_Match_DropView.AnimateOpen(this,0.0,method_00);
								this.opened = true;
								Wardraft_Match_DropView.CollapsePose(this,d_00,1.0,method_01);
								this.canopySettled = true;
								Wardraft_Match_DropView.LineEnds(this,d,1.0,1.0,method_01);
								this.linesInit = true;
								if (this.lines != null) {
									Wardraft_Match_ChuteLines.Reset(this.lines,this.endA,this.endB,this.ropeLength,0.45);
									__this_00 = this.lines;
									if (__this_00 != null) {
										crateEnds = this.endA;
										farEnds = this.endB;
										iVar9 = 0xf0;
										do {
											if (__this_00.frozen != false) break;
											Wardraft_Match_ChuteLines.Step(__this_00,crateEnds,farEnds,0.016666668,true,in_x4);
											iVar9 = iVar9 + -1;
										} while (iVar9 != 0);
										__this_00.frozen = true;
										return;
									}
								}
							}
							else {
								this.animatedLanding = true;
								this.openT = -1.0;
								if (this.canopy != null) {
									UnityEngine_Transform.SetPositionAndRotation(this.canopy,this.canopyLandPos,this.canopyLandRot);
									if ((this.canopy != null) && (UnityEngine_Transform.set_localScale(this.canopy,this.canopyLandScale), pWVar3 != null)) {
										set = pWVar3.crateLand;
										uVar29 = (d_00.land).x;
										uVar31 = (d_00.land).y;
										fVar12 = (d_00.land).z;
										pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
										uVar18 = (pUVar8.upVector).x;
										uVar21 = (pUVar8.upVector).y;
										UVar33.x = (float)uVar29 + (float)uVar18 * 0.3;
										UVar33.z = fVar12 + (pUVar8.upVector).z * 0.3;
										UVar33.y = (float)uVar31 + (float)uVar21 * 0.3;
										Wardraft_Audio_SfxPool.Play(set,UVar33,1.0,5);
										if (this.dust != null) {
											pUVar10 = UnityEngine_Component.get_transform(this.dust);
											uVar30 = (d_00.land).x;
											uVar32 = (d_00.land).y;
											fVar12 = (d_00.land).z;
											if (pUVar10 != null) {
												pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
												uVar24 = (pUVar8.upVector).x;
												uVar25 = (pUVar8.upVector).y;
												UVar34.z = fVar12 + (pUVar8.upVector).z * 0.05;
												UVar34.x = (float)uVar30 + (float)uVar24 * 0.05;
												UVar34.y = (float)uVar32 + (float)uVar25 * 0.05;
												UnityEngine_Transform.set_position(pUVar10,UVar34);
												pUVar5 = this.dust;
												if (pUVar5 != null) {
													if (pcRam0000000005e1bf18 == (code *)0x0) {
														pcRam0000000005e1bf18 = (code *)func_0x026009d0(&UNK_0118f102 /* constant table: int[] {1953066581, 1735279993, 778399337, 1953653072} */);
													}
													(*pcRam0000000005e1bf18)(pUVar5,0x12);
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
		LAB_02815454:
		ThrowNullReferenceException();
	}

	private void SetupLandedLines(DropRecord d)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		Wardraft_Match_DropView_o *__this_00;
		Wardraft_Match_DropView_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Match_ChuteLines_o *__this_02;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o half;
		UnityEngine_Quaternion_o q;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Matrix4x4_o UStack_1f0;
		UnityEngine_Matrix4x4_o UStack_1b0;
		UnityEngine_Matrix4x4_o UStack_170;
		UnityEngine_Matrix4x4_o UStack_130;
		UnityEngine_Matrix4x4_o UStack_f0;
		UnityEngine_Matrix4x4_o UStack_b0;

		UStack_b0.m22 = 0.0;
		UStack_b0.m32 = 0.0;
		UStack_b0.m02 = 0.0;
		UStack_b0.m12 = 0.0;
		UStack_b0.m23 = 0.0;
		UStack_b0.m33 = 0.0;
		UStack_b0.m03 = 0.0;
		UStack_b0.m13 = 0.0;
		UStack_b0.m20 = 0.0;
		UStack_b0.m30 = 0.0;
		UStack_b0.m00 = 0.0;
		UStack_b0.m10 = 0.0;
		UStack_b0.m21 = 0.0;
		UStack_b0.m31 = 0.0;
		UStack_b0.m01 = 0.0;
		UStack_b0.m11 = 0.0;
		UStack_f0.m22 = 0.0;
		UStack_f0.m32 = 0.0;
		UStack_f0.m02 = 0.0;
		UStack_f0.m12 = 0.0;
		UStack_f0.m23 = 0.0;
		UStack_f0.m33 = 0.0;
		UStack_f0.m03 = 0.0;
		UStack_f0.m13 = 0.0;
		UStack_f0.m20 = 0.0;
		UStack_f0.m30 = 0.0;
		UStack_f0.m00 = 0.0;
		UStack_f0.m10 = 0.0;
		UStack_f0.m21 = 0.0;
		UStack_f0.m31 = 0.0;
		UStack_f0.m01 = 0.0;
		UStack_f0.m11 = 0.0;
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (d != null) {
			fVar8 = (d.landNormal).y;
			fVar9 = (d.landNormal).z;
			fVar10 = (d.landNormal).x;
			fVar4 = (d.chute).x - (d.land).x;
			fVar5 = (d.chute).y - (d.land).y;
			fVar7 = (d.chute).z - (d.land).z;
			fVar3 = fVar9 * fVar7 + fVar10 * fVar4 + fVar8 * fVar5;
			fVar4 = fVar4 - fVar10 * fVar3;
			fVar5 = fVar5 - fVar8 * fVar3;
			fVar7 = fVar7 - fVar9 * fVar3;
			fVar6 = fVar7 * fVar7 + fVar4 * fVar4 + fVar5 * fVar5;
			if (0.01 < fVar6) {
				fVar3 = fVar3 / fVar6;
				fVar10 = fVar10 - fVar4 * fVar3;
				fVar8 = fVar8 - fVar5 * fVar3;
				fVar9 = fVar9 - fVar7 * fVar3;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar3 = SQRT(fVar9 * fVar9 + fVar10 * fVar10 + fVar8 * fVar8);
				if (fVar3 <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar10 = (pUVar2.zeroVector).x;
					fVar8 = (pUVar2.zeroVector).y;
					fVar9 = (pUVar2.zeroVector).z;
				}
				else {
					fVar10 = fVar10 / fVar3;
					fVar8 = fVar8 / fVar3;
					fVar9 = fVar9 / fVar3;
				}
			}
			if (fVar8 < 0.2) {
				fVar10 = (d.landNormal).x;
				fVar8 = (d.landNormal).y;
				fVar9 = (d.landNormal).z;
			}
			if (this.lines != null) {
				UVar12.y = fVar8;
				UVar12.x = fVar10;
				UVar12.z = fVar9;
				Wardraft_Match_ChuteLines.SetGround(this.lines,d.land,UVar12);
				UVar11 = d.land;
				UVar12 = d.landNormal;
				fVar3 = d.yaw;
				if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				q = Wardraft_Match_PhysicsMapProbe.Frame(UVar12,fVar3);
				UnityEngine_Matrix4x4.TRS(&UStack_130,UVar11,q,UnityEngine_Vector3.oneVector);
				UStack_f0.m20 = UStack_130.m20;
				UStack_f0.m30 = UStack_130.m30;
				UStack_f0.m00 = UStack_130.m00;
				UStack_f0.m10 = UStack_130.m10;
				UStack_f0.m21 = UStack_130.m21;
				UStack_f0.m31 = UStack_130.m31;
				UStack_f0.m01 = UStack_130.m01;
				UStack_f0.m11 = UStack_130.m11;
				UStack_f0.m22 = UStack_130.m22;
				UStack_f0.m32 = UStack_130.m32;
				UStack_f0.m02 = UStack_130.m02;
				UStack_f0.m12 = UStack_130.m12;
				UStack_f0.m23 = UStack_130.m23;
				UStack_f0.m33 = UStack_130.m33;
				UStack_f0.m03 = UStack_130.m03;
				UStack_f0.m13 = UStack_130.m13;
				UnityEngine_Matrix4x4.get_inverse(&UStack_130,&UStack_f0);
				UStack_b0.m22 = UStack_130.m22;
				UStack_b0.m32 = UStack_130.m32;
				UStack_b0.m02 = UStack_130.m02;
				UStack_b0.m12 = UStack_130.m12;
				UStack_b0.m23 = UStack_130.m23;
				UStack_b0.m33 = UStack_130.m33;
				UStack_b0.m03 = UStack_130.m03;
				UStack_b0.m13 = UStack_130.m13;
				UStack_b0.m20 = UStack_130.m20;
				UStack_b0.m30 = UStack_130.m30;
				UStack_b0.m00 = UStack_130.m00;
				UStack_b0.m10 = UStack_130.m10;
				UStack_b0.m21 = UStack_130.m21;
				UStack_b0.m31 = UStack_130.m31;
				UStack_b0.m01 = UStack_130.m01;
				UStack_b0.m11 = UStack_130.m11;
				if ((pWVar1 != null) && (this.lines != null)) {
					UVar11.z = (pWVar1.crateSize).z * 0.5;
					UVar11.y = (pWVar1.crateSize).y * 0.5;
					UVar11.x = (pWVar1.crateSize).x * 0.5;
					UStack_170.m20 = UStack_130.m20;
					UStack_170.m30 = UStack_130.m30;
					UStack_170.m00 = UStack_130.m00;
					UStack_170.m10 = UStack_130.m10;
					UStack_170.m21 = UStack_130.m21;
					UStack_170.m31 = UStack_130.m31;
					UStack_170.m01 = UStack_130.m01;
					UStack_170.m11 = UStack_130.m11;
					UStack_170.m22 = UStack_130.m22;
					UStack_170.m32 = UStack_130.m32;
					UStack_170.m02 = UStack_130.m02;
					UStack_170.m12 = UStack_130.m12;
					UStack_170.m23 = UStack_130.m23;
					UStack_170.m33 = UStack_130.m33;
					UStack_170.m03 = UStack_130.m03;
					UStack_170.m13 = UStack_130.m13;
					Wardraft_Match_ChuteLines.SetCrateBox(this.lines,&UStack_170,UVar11,false);
					__this_02 = this.lines;
					UStack_1b0.m20 = UStack_b0.m20;
					UStack_1b0.m30 = UStack_b0.m30;
					UStack_1b0.m00 = UStack_b0.m00;
					UStack_1b0.m10 = UStack_b0.m10;
					UStack_1b0.m21 = UStack_b0.m21;
					UStack_1b0.m31 = UStack_b0.m31;
					UStack_1b0.m01 = UStack_b0.m01;
					UStack_1b0.m11 = UStack_b0.m11;
					UStack_1b0.m22 = UStack_b0.m22;
					UStack_1b0.m32 = UStack_b0.m32;
					UStack_1b0.m02 = UStack_b0.m02;
					UStack_1b0.m12 = UStack_b0.m12;
					UStack_1b0.m23 = UStack_b0.m23;
					UStack_1b0.m33 = UStack_b0.m33;
					UStack_1b0.m03 = UStack_b0.m03;
					UStack_1b0.m13 = UStack_b0.m13;
					fVar5 = (pWVar1.crateSize).x;
					fVar3 = Wardraft_Match_DropView.get_Wall(__this_00,method_00);
					fVar7 = (pWVar1.crateSize).z;
					fVar4 = Wardraft_Match_DropView.get_Wall(__this_01,method_01);
					if (__this_02 != null) {
						half.z = fVar7 * 0.5 + fVar4;
						half.x = fVar5 * 0.5 + fVar3;
						UStack_1f0.m20 = UStack_1b0.m20;
						UStack_1f0.m30 = UStack_1b0.m30;
						UStack_1f0.m00 = UStack_1b0.m00;
						UStack_1f0.m10 = UStack_1b0.m10;
						UStack_1f0.m21 = UStack_1b0.m21;
						UStack_1f0.m31 = UStack_1b0.m31;
						UStack_1f0.m01 = UStack_1b0.m01;
						UStack_1f0.m11 = UStack_1b0.m11;
						UStack_1f0.m22 = UStack_1b0.m22;
						UStack_1f0.m32 = UStack_1b0.m32;
						UStack_1f0.m02 = UStack_1b0.m02;
						UStack_1f0.m12 = UStack_1b0.m12;
						UStack_1f0.m23 = UStack_1b0.m23;
						UStack_1f0.m33 = UStack_1b0.m33;
						UStack_1f0.m03 = UStack_1b0.m03;
						UStack_1f0.m13 = UStack_1b0.m13;
						half.y = 0.0;
						Wardraft_Match_ChuteLines.SetFootprint(__this_02,&UStack_1f0,half,0.025,true);
						if (this.lines != null) {
							Wardraft_Match_ChuteLines.Unfreeze(this.lines);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Landed(DropRecord d, float since)
	{
		float *pfVar1;
		float *pfVar2;
		uint uVar3;
		bool bVar4;
		Wardraft_Match_DeathmatchSettings_o *pWVar5;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Match_DropRecord_o *d_00;
		long lVar6;
		UnityEngine_Vector3_array *pUVar7;
		long lVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		ulong uVar10;
		ulong uVar11;
		ulong uVar12;
		ulong uVar13;
		long lVar14;
		UnityEngine_Vector3_array *pUVar15;
		UnityEngine_Vector3_array *pUVar16;
		UnityEngine_Vector3_array *pUVar17;
		Wardraft_Match_ChuteLines_o *__this_01;
		Wardraft_Audio_SoundSet_o *set;
		int iVar18;
		long lVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined8 uVar25;
		float fVar26;
		undefined4 uVar27;
		undefined8 uVar28;
		float fVar29;
		undefined4 uVar30;
		float fVar31;
		undefined4 uVar32;
		float fVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o position;

		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
		if ((0.7 <= since) || (this.animatedLanding == false)) {
			if (this.crate == null) goto LAB_028156a8;
			UVar37 = UnityEngine_Transform.get_position(this.crate);
			if (d == null) goto LAB_028156a8;
			fVar20 = (d.land).x;
			fVar21 = (d.land).y;
			fVar22 = (d.land).z;
			fVar31 = UVar37.x - fVar20;
			fVar26 = UVar37.y - fVar21;
			fVar33 = UVar37.z - fVar22;
			if (9.9999994e-11 <= fVar33 * fVar33 + fVar31 * fVar31 + fVar26 * fVar26) {
				__this_00 = this.crate;
				if (__this_00 == null) goto LAB_028156a8;
				goto LAB_0281559c;
			}
		}
		else {
			fVar20 = (float)func_0x05699b80(since * -7.0);
			fVar21 = (float)func_0x05699af0(since * 13.0);
			if ((d == null) || (__this_00 = this.crate, __this_00 == null)) goto LAB_028156a8;
			uVar32 = (d.landNormal).x;
			uVar34 = (d.landNormal).y;
			uVar27 = (d.land).x;
			uVar30 = (d.land).y;
			fVar22 = fVar20 * 0.06 * ABS(fVar21);
			fVar20 = (float)uVar27 + (float)uVar32 * fVar22;
			fVar21 = (float)uVar30 + (float)uVar34 * fVar22;
			fVar22 = (d.land).z + fVar22 * (d.landNormal).z;
		LAB_0281559c:
			UVar37.y = fVar21;
			UVar37.x = fVar20;
			UVar37.z = fVar22;
			UnityEngine_Transform.set_position(__this_00,UVar37);
		}
		if ((0.32 < since) && (this.opened == false)) {
			this.opened = true;
			this.openT = 0.0;
			if (pWVar5 == null) {
		LAB_028156a8:
				ThrowNullReferenceException();
			}
			set = pWVar5.crateOpen;
			uVar35 = (d.land).x;
			uVar36 = (d.land).y;
			fVar20 = (d.land).z;
			method = 0x0;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar23 = (pUVar9.upVector).x;
			uVar24 = (pUVar9.upVector).y;
			position.x = (float)uVar35 + (float)uVar23 * 0.3;
			position.z = fVar20 + (pUVar9.upVector).z * 0.3;
			position.y = (float)uVar36 + (float)uVar24 * 0.3;
			Wardraft_Audio_SfxPool.Play(set,position,1.0,5);
		}
		if ((0.0 <= this.openT) && (this.openT < 1.0)) {
			fVar20 = UnityEngine_Time.get_deltaTime();
			Wardraft_Match_DropView.AnimateOpen(this,fVar20,method_02);
		}
		fVar20 = Wardraft_Match_DropView.Collapse(this,d,since,method);
		if (this.lines == null) {
		LAB_02816ab8:
			ThrowNullReferenceException();
		}
		if (this.lines.frozen != false) {
			return;
		}
		fVar22 = (since + -0.32) / 0.7;
		fVar21 = fVar22;
		if (1.0 < fVar22) {
			fVar21 = 1.0;
		}
		if (fVar22 < 0.0) {
			fVar21 = 0.0;
		}
		if (fVar20 <= 0.0) {
			fVar20 = 0.0;
		}
		Wardraft_Match_DropView.LineEnds(this,d_00,fVar21,fVar20,method);
		if (this.linesInit == false) {
			this.linesInit = true;
			if (this.lines == null) goto LAB_02816ab8;
			Wardraft_Match_ChuteLines.Reset(this.lines,this.endA,this.endB,this.ropeLength,0.3);
		}
		__this_01 = this.lines;
		pUVar7 = this.endA;
		pUVar15 = this.endB;
		fVar20 = UnityEngine_Time.get_deltaTime();
		if (__this_01 == null) goto LAB_02816ab8;
		bVar4 = this.canopySettled;
		if (__this_01.frozen != false) {
			return;
		}
		if (fVar20 < 0.001) {
			fVar20 = 0.001;
		}
		__this_01.simTime = fVar20 + __this_01.simTime;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar37 = UnityEngine_Physics.get_gravity();
		fVar21 = fVar20 * fVar20;
		fVar20 = (float)func_0x05699ba0(0x3f7c28f6,fVar20 * 90.0);
		lVar6 = 0;
		uVar12 = 1;
		uVar10 = 0;
		do {
			lVar14 = 0;
			uVar13 = uVar10 * 10;
			uVar11 = uVar12;
			do {
				pUVar16 = __this_01.p;
				if (pUVar16 == null) goto LAB_027a93e4;
				if ((uint)pUVar16.Length <= uVar11) goto LAB_027a93e8;
				pUVar17 = __this_01.prev;
				if (pUVar17 == null) goto LAB_027a93e4;
				if ((uint)pUVar17.Length <= uVar11) goto LAB_027a93e8;
				uVar25 = *(undefined8 *)((long)&pUVar16[1].x + lVar14 + lVar6);
				fVar22 = *(float *)((long)&pUVar16[1].z + lVar14 + lVar6);
				lVar19 = lVar14 + lVar6;
				uVar28 = *(undefined8 *)((long)&pUVar17[1].x + lVar19);
				fVar31 = *(float *)((long)&pUVar17[1].z + lVar19);
				*(undefined8 *)((long)&pUVar17[1].x + lVar19) = uVar25;
				*(float *)((long)&pUVar17[1].z + lVar19) = fVar22;
				pUVar16 = __this_01.p;
				if (pUVar16 == null) goto LAB_027a93e4;
				if ((uint)pUVar16.Length <= uVar11) goto LAB_027a93e8;
				fVar26 = (float)((ulong)uVar25 >> 0x20);
				lVar19 = lVar14 + lVar6;
				lVar14 = lVar14 + 0xc;
				uVar11 = uVar11 + 1;
				*(ulong *)((long)&pUVar16[1].x + lVar19) = CONCAT44(UVar37.y * fVar21 + fVar26 + fVar20 * (fVar26 - (float)((ulong)uVar28 >> 0x20)), UVar37.x * fVar21 + (float)uVar25 + fVar20 * ((float)uVar25 - (float)uVar28));
				*(float *)((long)&pUVar16[1].z + lVar19) = fVar21 * UVar37.z + fVar22 + fVar20 * (fVar22 - fVar31);
			} while (lVar14 != 0x60);
			pUVar16 = __this_01.p;
			if (pUVar16 == null) goto LAB_027a93e4;
			if ((uint)pUVar16.Length <= uVar13) goto LAB_027a93e8;
			pUVar17 = __this_01.prev;
			if (pUVar17 == null) goto LAB_027a93e4;
			if ((uint)pUVar17.Length <= uVar13) goto LAB_027a93e8;
			fVar22 = pUVar16[uVar10 * 10].y;
			fVar31 = pUVar16[uVar10 * 10].z;
			pUVar17[uVar10 * 10].x = pUVar16[uVar10 * 10].x;
			pUVar17[uVar10 * 10].y = fVar22;
			pUVar17[uVar10 * 10].z = fVar31;
			if (pUVar7 == null) goto LAB_027a93e4;
			if ((uint)pUVar7.Length <= uVar10) goto LAB_027a93e8;
			pUVar16 = __this_01.p;
			if (pUVar16 == null) goto LAB_027a93e4;
			if ((uint)pUVar16.Length <= uVar13) goto LAB_027a93e8;
			fVar22 = pUVar7[uVar10].y;
			fVar31 = pUVar7[uVar10].z;
			pUVar16[uVar10 * 10].x = pUVar7[uVar10].x;
			pUVar16[uVar10 * 10].y = fVar22;
			pUVar16[uVar10 * 10].z = fVar31;
			pUVar16 = __this_01.p;
			if (pUVar16 == null) goto LAB_027a93e4;
			uVar13 = uVar13 + 9;
			if ((uint)pUVar16.Length <= uVar13) goto LAB_027a93e8;
			pUVar17 = __this_01.prev;
			if (pUVar17 == null) goto LAB_027a93e4;
			if ((uint)pUVar17.Length <= uVar13) goto LAB_027a93e8;
			fVar22 = pUVar16[uVar10 * 10 + 9].y;
			fVar31 = pUVar16[uVar10 * 10 + 9].z;
			pUVar17[uVar10 * 10 + 9].x = pUVar16[uVar10 * 10 + 9].x;
			pUVar17[uVar10 * 10 + 9].y = fVar22;
			pUVar17[uVar10 * 10 + 9].z = fVar31;
			if (pUVar15 == null) goto LAB_027a93e4;
			if ((uint)pUVar15.Length <= uVar10) goto LAB_027a93e8;
			pUVar16 = __this_01.p;
			if (pUVar16 == null) goto LAB_027a93e4;
			if ((uint)pUVar16.Length <= uVar13) goto LAB_027a93e8;
			fVar22 = pUVar15[uVar10].y;
			fVar31 = pUVar15[uVar10].z;
			uVar11 = uVar10 + 1;
			uVar12 = uVar12 + 10;
			lVar6 = lVar6 + 0x78;
			pUVar16[uVar10 * 10 + 9].x = pUVar15[uVar10].x;
			pUVar16[uVar10 * 10 + 9].y = fVar22;
			pUVar16[uVar10 * 10 + 9].z = fVar31;
			uVar10 = uVar11;
		} while (uVar11 != 8);
		iVar18 = 0;
		method_00 = extraout_x1;
		do {
			lVar14 = 0;
			lVar6 = 0;
			uVar12 = 1;
			do {
				lVar19 = 0;
				uVar10 = uVar12;
				do {
					pUVar7 = __this_01.p;
					if (pUVar7 == null) goto LAB_027a93e4;
					if ((uint)pUVar7.Length <= uVar10) goto LAB_027a93e8;
					lVar8 = lVar19 + lVar14;
					fVar20 = *(float *)((long)&pUVar7[1].z + lVar8);
					uVar25 = *(undefined8 *)((long)&pUVar7[1].x + lVar8);
					uVar28 = *(undefined8 *)((long)&pUVar7[0].x + lVar8);
					fVar21 = *(float *)((long)&pUVar7[0].z + lVar8);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_01;
					}
					fVar22 = (float)uVar25 - (float)uVar28;
					fVar31 = (float)((ulong)uVar25 >> 0x20) - (float)((ulong)uVar28 >> 0x20);
					fVar20 = fVar20 - fVar21;
					fVar21 = SQRT(fVar22 * fVar22 + fVar31 * fVar31 + fVar20 * fVar20);
					if ((1e-06 <= fVar21) && (fVar21 = (fVar21 - __this_01.segment) / fVar21, 0.0 < fVar21)) {
						pUVar7 = __this_01.p;
						if (pUVar7 == null) goto LAB_027a93e4;
						uVar11 = (ulong)(uint)pUVar7.Length;
						if (lVar19 == 0) {
							if (uVar11 <= uVar10) goto LAB_027a93e8;
							lVar8 = (long)pUVar7.m_Items + lVar14 + -0x20;
							uVar25 = CONCAT44((float)((ulong)*(undefined8 *)(lVar8 + 0x2c) >> 0x20) - fVar31 * fVar21,(float)*(undefined8 *)(lVar8 + 0x2c) - fVar22 * fVar21);
							fVar20 = *(float *)(lVar8 + 0x34) - fVar20 * fVar21;
						}
						else {
							if (uVar11 <= uVar10 - 1) goto LAB_027a93e8;
							lVar8 = lVar19 + lVar14;
							uVar25 = *(undefined8 *)((long)&pUVar7[0].x + lVar8);
							fVar26 = *(float *)((long)&pUVar7[0].z + lVar8);
							fVar33 = (float)uVar25;
							fVar29 = (float)((ulong)uVar25 >> 0x20);
							if (lVar19 == 0x60) {
								*(ulong *)((long)&pUVar7[0].x + lVar8) = CONCAT44(fVar31 * fVar21 + fVar29,fVar22 * fVar21 + fVar33);
								*(float *)((long)&pUVar7[0].z + lVar8) = fVar20 * fVar21 + fVar26;
								break;
							}
							fVar21 = fVar21 * 0.5;
							*(ulong *)((long)&pUVar7[0].x + lVar8) = CONCAT44(fVar31 * fVar21 + fVar29,fVar22 * fVar21 + fVar33);
							*(float *)((long)&pUVar7[0].z + lVar8) = fVar20 * fVar21 + fVar26;
							pUVar7 = __this_01.p;
							if (pUVar7 == null) goto LAB_027a93e4;
							if ((uint)pUVar7.Length <= uVar10) goto LAB_027a93e8;
							lVar8 = (long)pUVar7.m_Items + lVar19 + lVar14 + -0x20;
							uVar25 = CONCAT44((float)((ulong)*(undefined8 *)(lVar8 + 0x2c) >> 0x20) - fVar31 * fVar21,(float)*(undefined8 *)(lVar8 + 0x2c) - fVar22 * fVar21);
							fVar20 = *(float *)(lVar8 + 0x34) - fVar20 * fVar21;
						}
						*(undefined8 *)(lVar8 + 0x2c) = uVar25;
						*(float *)(lVar8 + 0x34) = fVar20;
					}
					lVar19 = lVar19 + 0xc;
					uVar10 = uVar10 + 1;
				} while (lVar19 != 0x6c);
				lVar6 = lVar6 + 1;
				uVar12 = uVar12 + 10;
				lVar14 = lVar14 + 0x78;
			} while (lVar6 != 8);
			Wardraft_Match_ChuteLines.Collide(__this_01,method_00);
			iVar18 = iVar18 + 1;
			method_00 = method_01;
		} while (iVar18 != 6);
		pUVar7 = __this_01.p;
		if (pUVar7 == null) {
		LAB_027a93e4:
			ThrowNullReferenceException();
		}
		uVar3 = (uint)pUVar7.Length;
		if ((long)((ulong)uVar3 << 0x20) < 1) {
			fVar20 = 0.0;
		}
		else {
			lVar6 = 0;
			uVar12 = 0;
			fVar20 = 0.0;
			do {
				if (uVar3 <= uVar12) {
		LAB_027a93e8:
					ThrowIndexOutOfRangeException();
				}
				pUVar15 = __this_01.prev;
				if (pUVar15 == null) goto LAB_027a93e4;
				if ((uint)pUVar15.Length <= uVar12) goto LAB_027a93e8;
				pfVar1 = (float *)((long)&pUVar7[0].x + lVar6);
				uVar25 = *(undefined8 *)((long)&pUVar7[0].y + lVar6);
				pfVar2 = (float *)((long)&pUVar15[0].x + lVar6);
				uVar28 = *(undefined8 *)((long)&pUVar15[0].y + lVar6);
				uVar12 = uVar12 + 1;
				lVar6 = lVar6 + 0xc;
				fVar21 = *pfVar1 - *pfVar2;
				fVar22 = (float)uVar25 - (float)uVar28;
				fVar31 = (float)((ulong)uVar25 >> 0x20) - (float)((ulong)uVar28 >> 0x20);
				fVar21 = fVar21 * fVar21 + fVar22 * fVar22 + fVar31 * fVar31;
				if (fVar21 <= fVar20) {
					fVar21 = fVar20;
				}
				fVar20 = fVar21;
			} while ((long)uVar12 < (long)(int)uVar3);
		}
		Wardraft_Match_ChuteLines.Write(__this_01,method_01);
		if (since <= 1.1 || bVar4 == false) {
			return;
		}
		if (1.5999998e-07 <= fVar20) {
			__this_01.stillFrames = 0;
		}
		else {
			iVar18 = __this_01.stillFrames + 1;
			__this_01.stillFrames = iVar18;
			if (0x14 < iVar18) goto LAB_027a93ac;
		}
		if (__this_01.simTime <= 12.0) {
			return;
		}
		LAB_027a93ac:
		__this_01.frozen = true;
		return;
	}

	private float Collapse(DropRecord d, float since)
	{
		float k;
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		Wardraft_Audio_SoundSet_o *set;
		float fVar3;
		UnityEngine_Vector3_o position;

		fVar3 = 1.0;
		if ((this.canopySettled == false) && (fVar3 = (since + -0.25) / 2.4, 0.0 <= fVar3)) {
			if (this.rustled == false) {
				this.rustled = true;
				if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar2 == null) goto LAB_028169bc;
				method = 0x0;
				Wardraft_Audio_SfxPool.Play(pWVar2.chuteRustle,this.canopyLandPos,1.0,5);
			}
			k = fVar3;
			if (1.0 < fVar3) {
				k = 1.0;
			}
			Wardraft_Match_DropView.CollapsePose(this,d,k,method);
			bVar1 = 1.0 <= fVar3;
			fVar3 = k;
			if (bVar1) {
				this.canopySettled = true;
				if (this.lines != null) {
					Wardraft_Match_ChuteLines.Unfreeze(this.lines);
					if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
					if ((pWVar2 != null) && (this.canopy != null)) {
						set = pWVar2.chuteRustle;
						position = UnityEngine_Transform.get_position(this.canopy);
						Wardraft_Audio_SfxPool.Play(set,position,0.7,5);
						return k;
					}
				}
		LAB_028169bc:
				ThrowNullReferenceException();
			}
		}
		return fVar3;
	}

	private void CollapsePose(DropRecord d, float k)
	{
		float fVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Match_DropView_StaticFields *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar23;
		float fVar24;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar36;
		UnityEngine_Vector3_o UVar37;
		float fStack_68;
		float fStack_64;
		float fVar22;
		float fVar25;

		fVar34 = k * k * (3.0 - (k + k));
		fVar4 = k * 1.3;
		fVar18 = fVar4;
		if (1.0 < fVar4) {
			fVar18 = 1.0;
		}
		fVar20 = 0.0;
		fVar18 = fVar18 * 3.1415927;
		if (fVar4 < 0.0) {
			fVar18 = fVar20;
		}
		fVar4 = (float)func_0x05699af0(fVar18);
		fVar19 = (this.canopyLandScale).x;
		fVar12 = (this.canopyLandScale).y;
		fVar18 = fVar34;
		if (1.0 < fVar34) {
			fVar18 = 1.0;
		}
		if (fVar34 < 0.0) {
			fVar18 = fVar20;
		}
		fVar5 = k * 1.15;
		fVar1 = fVar5;
		if (1.0 < fVar5) {
			fVar1 = 1.0;
		}
		if (fVar5 < 0.0) {
			fVar1 = fVar20;
		}
		if (d != null) {
			fVar20 = (this.sideDir).x;
			fVar5 = (this.sideDir).y;
			fVar27 = (this.sideDir).z;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar31 = (pUVar2.upVector).x;
			fVar32 = (pUVar2.upVector).y;
			fVar33 = (pUVar2.upVector).z;
			UVar37 = pUVar2.upVector;
			UVar35 = UnityEngine_Vector3.Slerp(pUVar2.upVector,d.chuteNormal,fVar34);
			UVar36 = UnityEngine_Quaternion.FromToRotation(UVar37,UVar35);
			fVar24 = UVar36.w;
			fVar21 = UVar36.z;
			fVar13 = UVar36.y;
			fVar23 = UVar36.x;
			UVar37.y = fVar33 * fVar20 - fVar31 * fVar27;
			UVar37.x = fVar32 * fVar27 - fVar33 * fVar5;
			UVar37.z = fVar31 * fVar5 - fVar32 * fVar20;
			UVar36 = UnityEngine_Quaternion.AngleAxis(fVar4 * 35.0,UVar37);
			fVar25 = UVar36.w;
			fVar22 = UVar36.z;
			fVar14 = UVar36.y;
			fVar27 = UVar36.x;
			fVar31 = (this.canopyLandRot).y;
			fVar28 = (this.canopyLandRot).x;
			fVar15 = (this.canopyLandPos).z;
			fVar32 = (this.canopyLandRot).z;
			fVar33 = (d.chute).x;
			fVar29 = (this.canopyLandRot).w;
			fVar16 = (d.land).y;
			fVar6 = (d.chute).y;
			fVar7 = (d.chute).z;
			fVar8 = (d.chuteNormal).x;
			fVar9 = (d.chuteNormal).y;
			fVar10 = (d.chuteNormal).z;
			fVar30 = (this.canopyLandPos).x;
			fVar5 = (this.canopyLandPos).y;
			fVar11 = fVar34 * 1.2;
			fVar20 = fVar11;
			if (1.0 < fVar11) {
				fVar20 = 1.0;
			}
			if (fVar11 < 0.0) {
				fVar20 = 0.0;
			}
			if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DropView_TypeInfo.static_fields;
			fVar11 = pWVar3.RimY;
			func_0x05699b70(fVar4 * 35.0 * 0.017453292,&fStack_64,&fStack_68);
			if (this.canopy != null) {
				fVar34 = fVar34 * fVar34;
				if (1.0 < fVar34) {
					fVar34 = 1.0;
				}
				fVar26 = ((fVar24 * fVar25 - fVar23 * fVar27) - fVar13 * fVar14) - fVar21 * fVar22;
				fVar4 = (fVar21 * fVar14 + fVar23 * fVar25 + fVar24 * fVar27) - fVar13 * fVar22;
				fVar17 = (fVar23 * fVar22 + fVar13 * fVar25 + fVar24 * fVar14) - fVar21 * fVar27;
				fVar23 = (fVar13 * fVar27 + fVar21 * fVar25 + fVar24 * fVar22) - fVar23 * fVar14;
				fVar12 = fVar12 + fVar1 * (0.06 - fVar12);
				fVar19 = fVar19 + fVar18 * (0.36 - fVar19);
				UVar36.x = (fVar32 * fVar17 + fVar28 * fVar26 + fVar29 * fVar4) - fVar31 * fVar23;
				UVar36.y = (fVar28 * fVar23 + fVar31 * fVar26 + fVar29 * fVar17) - fVar32 * fVar4;
				UVar36.z = (fVar31 * fVar4 + fVar32 * fVar26 + fVar29 * fVar23) - fVar28 * fVar17;
				UVar36.w = ((fVar29 * fVar26 - fVar28 * fVar4) - fVar31 * fVar17) - fVar32 * fVar23;
				UVar35.x = fVar30 + fVar18 * ((fVar33 + fVar8 * 0.02) - fVar30);
				UVar35.z = fVar15 + fVar18 * ((fVar7 + fVar10 * 0.02) - fVar15);
				fVar5 = fVar5 + fVar34 * ((fVar6 + fVar9 * 0.02) - fVar5);
				fVar18 = (fVar16 + fVar20 * (fVar6 - fVar16) + 0.03) - (fStack_68 * fVar12 * fVar11 - fStack_64 * fVar19 * pWVar3.RimR);
				if (fVar5 <= fVar18) {
					fVar5 = fVar18;
				}
				UVar35.y = fVar5;
				UnityEngine_Transform.SetPositionAndRotation(this.canopy,UVar35,UVar36);
				if (this.canopy != null) {
					value.y = fVar12;
					value.x = fVar19;
					value.z = fVar19;
					UnityEngine_Transform.set_localScale(this.canopy,value);
					this.curSxz = fVar19;
					this.curSy = fVar12;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LineEnds(DropRecord d, float open, float collapse)
	{
		float *pfVar1;
		float *pfVar2;
		bool bVar3;
		Wardraft_Match_DropRecord_o *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		ulong uVar7;
		long lVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		undefined8 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined8 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;

		fVar9 = (collapse + -0.3) / 0.7;
		fVar13 = (this.sideDir).z;
		fVar19 = (this.sideDir).x;
		fVar17 = (this.sideDir).y;
		bVar3 = open < 0.0;
		if (1.0 < open) {
			open = 1.0;
		}
		if (bVar3) {
			open = 0.0;
		}
		fVar21 = fVar9;
		if (1.0 < fVar9) {
			fVar21 = 1.0;
		}
		if (fVar9 < 0.0) {
			fVar21 = 0.0;
		}
		if (this.canopy != null) {
			if (fVar21 <= 0.0) {
				fVar21 = 0.0;
			}
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar14 = open * open * 3.0 - open * open * (open + open);
			fVar9 = fVar21 * fVar21 * 3.0 - fVar21 * fVar21 * (fVar21 + fVar21);
			fVar23 = (pUVar4.upVector).y;
			fVar21 = (pUVar4.upVector).z;
			fVar22 = (pUVar4.upVector).x;
			fVar14 = fVar14 + (1.0 - fVar14) * 0.0;
			fVar9 = fVar9 + (1.0 - fVar9) * 0.0;
			UVar26 = UnityEngine_Transform.get_up(this.canopy);
			bVar3 = fVar14 < 0.0;
			if (1.0 < fVar14) {
				fVar14 = 1.0;
			}
			if (bVar3) {
				fVar14 = 0.0;
			}
			uVar7 = 0;
			fVar10 = fVar9;
			if (fVar9 < 0.0) {
				fVar10 = 0.0;
			}
			lVar8 = 0x28;
			while (pUVar5 = this.cornerTop, pUVar5 != null) {
				if ((uint)pUVar5.Length <= uVar7) {
		LAB_02816854:
					ThrowIndexOutOfRangeException();
				}
				pUVar6 = this.cornerFloor;
				if (pUVar6 == null) break;
				if ((uint)pUVar6.Length <= uVar7) goto LAB_02816854;
				if (this.crate == null) break;
				pfVar1 = (float *)((long)pUVar5.m_Items + lVar8 + -0x20);
				pfVar2 = (float *)((long)pUVar6.m_Items + lVar8 + -0x20);
				uVar12 = *(undefined8 *)(pfVar1 + -2);
				uVar20 = *(undefined8 *)(pfVar2 + -2);
				fVar15 = *pfVar1;
				fVar24 = (float)uVar12;
				fVar25 = (float)((ulong)uVar12 >> 0x20);
				pUVar5 = this.endA;
				UVar27 = UnityEngine_Transform.TransformPoint(this.crate,fVar24 + fVar14 * ((float)uVar20 - fVar24), fVar25 + fVar14 * ((float)((ulong)uVar20 >> 0x20) - fVar25), fVar15 + fVar14 * (*pfVar2 - fVar15));
				if (pUVar5 == null) break;
				if ((uint)pUVar5.Length <= uVar7) goto LAB_02816854;
				pfVar1 = (float *)((long)pUVar5.m_Items + lVar8 + -0x20);
				pfVar1[-2] = UVar27.x;
				pfVar1[-1] = UVar27.y;
				*pfVar1 = UVar27.z;
				pUVar5 = this.rimLocal;
				if (pUVar5 == null) break;
				if ((uint)pUVar5.Length <= uVar7) goto LAB_02816854;
				if (this.canopy == null) break;
				pfVar1 = (float *)((long)pUVar5.m_Items + lVar8 + -0x20);
				UVar27 = UnityEngine_Transform.TransformPoint(this.canopy,pfVar1[-2],pfVar1[-1],*pfVar1);
				fVar15 = UVar27.z;
				fVar25 = UVar27.y;
				fVar24 = UVar27.x;
				if (fVar9 <= 0.0) {
					pUVar5 = this.endB;
					if (pUVar5 == null) break;
					if ((uint)pUVar5.Length <= uVar7) goto LAB_02816854;
				}
				else {
					if (this.canopy == null) break;
					UVar27 = UnityEngine_Transform.get_position(this.canopy);
					if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = this.endB;
					if (pUVar5 == null) break;
					if ((uint)pUVar5.Length <= uVar7) goto LAB_02816854;
					fVar16 = ((float)(int)uVar7 + -3.5) * 0.07;
					fVar11 = Wardraft_Match_DropView.RimR * this.curSxz * 0.82;
					fVar18 = Wardraft_Match_DropView.RimY * this.curSy + 0.015;
					fVar15 = fVar15 + fVar10 * (((fVar19 * fVar23 - fVar17 * fVar22) * fVar16 + (UVar27.z - fVar13 * fVar11) + UVar26.z * fVar18) - fVar15);
					fVar25 = fVar25 + fVar10 * (((fVar13 * fVar22 - fVar19 * fVar21) * fVar16 + (UVar27.y - fVar17 * fVar11) + UVar26.y * fVar18) - fVar25);
					fVar24 = fVar24 + fVar10 * (((fVar17 * fVar21 - fVar13 * fVar23) * fVar16 + (UVar27.x - fVar19 * fVar11) + UVar26.x * fVar18) - fVar24);
				}
				pfVar1 = (float *)((long)pUVar5.m_Items + lVar8 + -0x20);
				lVar8 = lVar8 + 0xc;
				uVar7 = uVar7 + 1;
				pfVar1[-2] = fVar24;
				pfVar1[-1] = fVar25;
				*pfVar1 = fVar15;
				if (lVar8 == 0x88) {
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LinesLanded(DropRecord d, float since, float collapse)
	{
		float *pfVar1;
		float *pfVar2;
		uint uVar3;
		bool bVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		long lVar5;
		UnityEngine_Vector3_array *pUVar6;
		long lVar7;
		ulong uVar8;
		ulong uVar9;
		ulong uVar10;
		ulong uVar11;
		long lVar12;
		UnityEngine_Vector3_array *pUVar13;
		UnityEngine_Vector3_array *pUVar14;
		UnityEngine_Vector3_array *pUVar15;
		Wardraft_Match_ChuteLines_o *__this_00;
		int iVar16;
		long lVar17;
		float fVar18;
		float fVar19;
		undefined8 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		undefined8 uVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;

		if (this.lines == null) {
		LAB_02816ab8:
			ThrowNullReferenceException();
		}
		if (this.lines.frozen != false) {
			return;
		}
		fVar18 = (since + -0.32) / 0.7;
		fVar19 = fVar18;
		if (1.0 < fVar18) {
			fVar19 = 1.0;
		}
		if (fVar18 < 0.0) {
			fVar19 = 0.0;
		}
		if (collapse <= 0.0) {
			collapse = 0.0;
		}
		Wardraft_Match_DropView.LineEnds(this,d,fVar19,collapse,method);
		if (this.linesInit == false) {
			this.linesInit = true;
			if (this.lines == null) goto LAB_02816ab8;
			Wardraft_Match_ChuteLines.Reset(this.lines,this.endA,this.endB,this.ropeLength,0.3);
		}
		__this_00 = this.lines;
		pUVar6 = this.endA;
		pUVar13 = this.endB;
		fVar19 = UnityEngine_Time.get_deltaTime();
		if (__this_00 == null) goto LAB_02816ab8;
		bVar4 = this.canopySettled;
		if (__this_00.frozen != false) {
			return;
		}
		if (fVar19 < 0.001) {
			fVar19 = 0.001;
		}
		__this_00.simTime = fVar19 + __this_00.simTime;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar27 = UnityEngine_Physics.get_gravity();
		fVar18 = fVar19 * fVar19;
		fVar19 = (float)func_0x05699ba0(0x3f7c28f6,fVar19 * 90.0);
		lVar5 = 0;
		uVar10 = 1;
		uVar8 = 0;
		do {
			lVar12 = 0;
			uVar11 = uVar8 * 10;
			uVar9 = uVar10;
			do {
				pUVar14 = __this_00.p;
				if (pUVar14 == null) goto LAB_027a93e4;
				if ((uint)pUVar14.Length <= uVar9) goto LAB_027a93e8;
				pUVar15 = __this_00.prev;
				if (pUVar15 == null) goto LAB_027a93e4;
				if ((uint)pUVar15.Length <= uVar9) goto LAB_027a93e8;
				uVar20 = *(undefined8 *)((long)&pUVar14[1].x + lVar12 + lVar5);
				fVar21 = *(float *)((long)&pUVar14[1].z + lVar12 + lVar5);
				lVar17 = lVar12 + lVar5;
				uVar24 = *(undefined8 *)((long)&pUVar15[1].x + lVar17);
				fVar26 = *(float *)((long)&pUVar15[1].z + lVar17);
				*(undefined8 *)((long)&pUVar15[1].x + lVar17) = uVar20;
				*(float *)((long)&pUVar15[1].z + lVar17) = fVar21;
				pUVar14 = __this_00.p;
				if (pUVar14 == null) goto LAB_027a93e4;
				if ((uint)pUVar14.Length <= uVar9) goto LAB_027a93e8;
				fVar22 = (float)((ulong)uVar20 >> 0x20);
				lVar17 = lVar12 + lVar5;
				lVar12 = lVar12 + 0xc;
				uVar9 = uVar9 + 1;
				*(ulong *)((long)&pUVar14[1].x + lVar17) = CONCAT44(UVar27.y * fVar18 + fVar22 + fVar19 * (fVar22 - (float)((ulong)uVar24 >> 0x20)), UVar27.x * fVar18 + (float)uVar20 + fVar19 * ((float)uVar20 - (float)uVar24));
				*(float *)((long)&pUVar14[1].z + lVar17) = fVar18 * UVar27.z + fVar21 + fVar19 * (fVar21 - fVar26);
			} while (lVar12 != 0x60);
			pUVar14 = __this_00.p;
			if (pUVar14 == null) goto LAB_027a93e4;
			if ((uint)pUVar14.Length <= uVar11) goto LAB_027a93e8;
			pUVar15 = __this_00.prev;
			if (pUVar15 == null) goto LAB_027a93e4;
			if ((uint)pUVar15.Length <= uVar11) goto LAB_027a93e8;
			fVar21 = pUVar14[uVar8 * 10].y;
			fVar26 = pUVar14[uVar8 * 10].z;
			pUVar15[uVar8 * 10].x = pUVar14[uVar8 * 10].x;
			pUVar15[uVar8 * 10].y = fVar21;
			pUVar15[uVar8 * 10].z = fVar26;
			if (pUVar6 == null) goto LAB_027a93e4;
			if ((uint)pUVar6.Length <= uVar8) goto LAB_027a93e8;
			pUVar14 = __this_00.p;
			if (pUVar14 == null) goto LAB_027a93e4;
			if ((uint)pUVar14.Length <= uVar11) goto LAB_027a93e8;
			fVar21 = pUVar6[uVar8].y;
			fVar26 = pUVar6[uVar8].z;
			pUVar14[uVar8 * 10].x = pUVar6[uVar8].x;
			pUVar14[uVar8 * 10].y = fVar21;
			pUVar14[uVar8 * 10].z = fVar26;
			pUVar14 = __this_00.p;
			if (pUVar14 == null) goto LAB_027a93e4;
			uVar11 = uVar11 + 9;
			if ((uint)pUVar14.Length <= uVar11) goto LAB_027a93e8;
			pUVar15 = __this_00.prev;
			if (pUVar15 == null) goto LAB_027a93e4;
			if ((uint)pUVar15.Length <= uVar11) goto LAB_027a93e8;
			fVar21 = pUVar14[uVar8 * 10 + 9].y;
			fVar26 = pUVar14[uVar8 * 10 + 9].z;
			pUVar15[uVar8 * 10 + 9].x = pUVar14[uVar8 * 10 + 9].x;
			pUVar15[uVar8 * 10 + 9].y = fVar21;
			pUVar15[uVar8 * 10 + 9].z = fVar26;
			if (pUVar13 == null) goto LAB_027a93e4;
			if ((uint)pUVar13.Length <= uVar8) goto LAB_027a93e8;
			pUVar14 = __this_00.p;
			if (pUVar14 == null) goto LAB_027a93e4;
			if ((uint)pUVar14.Length <= uVar11) goto LAB_027a93e8;
			fVar21 = pUVar13[uVar8].y;
			fVar26 = pUVar13[uVar8].z;
			uVar9 = uVar8 + 1;
			uVar10 = uVar10 + 10;
			lVar5 = lVar5 + 0x78;
			pUVar14[uVar8 * 10 + 9].x = pUVar13[uVar8].x;
			pUVar14[uVar8 * 10 + 9].y = fVar21;
			pUVar14[uVar8 * 10 + 9].z = fVar26;
			uVar8 = uVar9;
		} while (uVar9 != 8);
		iVar16 = 0;
		method_00 = extraout_x1;
		do {
			lVar12 = 0;
			lVar5 = 0;
			uVar10 = 1;
			do {
				lVar17 = 0;
				uVar8 = uVar10;
				do {
					pUVar6 = __this_00.p;
					if (pUVar6 == null) goto LAB_027a93e4;
					if ((uint)pUVar6.Length <= uVar8) goto LAB_027a93e8;
					lVar7 = lVar17 + lVar12;
					fVar19 = *(float *)((long)&pUVar6[1].z + lVar7);
					uVar20 = *(undefined8 *)((long)&pUVar6[1].x + lVar7);
					uVar24 = *(undefined8 *)((long)&pUVar6[0].x + lVar7);
					fVar18 = *(float *)((long)&pUVar6[0].z + lVar7);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_01;
					}
					fVar21 = (float)uVar20 - (float)uVar24;
					fVar26 = (float)((ulong)uVar20 >> 0x20) - (float)((ulong)uVar24 >> 0x20);
					fVar19 = fVar19 - fVar18;
					fVar18 = SQRT(fVar21 * fVar21 + fVar26 * fVar26 + fVar19 * fVar19);
					if ((1e-06 <= fVar18) && (fVar18 = (fVar18 - __this_00.segment) / fVar18, 0.0 < fVar18)) {
						pUVar6 = __this_00.p;
						if (pUVar6 == null) goto LAB_027a93e4;
						uVar9 = (ulong)(uint)pUVar6.Length;
						if (lVar17 == 0) {
							if (uVar9 <= uVar8) goto LAB_027a93e8;
							lVar7 = (long)pUVar6.m_Items + lVar12 + -0x20;
							uVar20 = CONCAT44((float)((ulong)*(undefined8 *)(lVar7 + 0x2c) >> 0x20) - fVar26 * fVar18,(float)*(undefined8 *)(lVar7 + 0x2c) - fVar21 * fVar18);
							fVar19 = *(float *)(lVar7 + 0x34) - fVar19 * fVar18;
						}
						else {
							if (uVar9 <= uVar8 - 1) goto LAB_027a93e8;
							lVar7 = lVar17 + lVar12;
							uVar20 = *(undefined8 *)((long)&pUVar6[0].x + lVar7);
							fVar22 = *(float *)((long)&pUVar6[0].z + lVar7);
							fVar23 = (float)uVar20;
							fVar25 = (float)((ulong)uVar20 >> 0x20);
							if (lVar17 == 0x60) {
								*(ulong *)((long)&pUVar6[0].x + lVar7) = CONCAT44(fVar26 * fVar18 + fVar25,fVar21 * fVar18 + fVar23);
								*(float *)((long)&pUVar6[0].z + lVar7) = fVar19 * fVar18 + fVar22;
								break;
							}
							fVar18 = fVar18 * 0.5;
							*(ulong *)((long)&pUVar6[0].x + lVar7) = CONCAT44(fVar26 * fVar18 + fVar25,fVar21 * fVar18 + fVar23);
							*(float *)((long)&pUVar6[0].z + lVar7) = fVar19 * fVar18 + fVar22;
							pUVar6 = __this_00.p;
							if (pUVar6 == null) goto LAB_027a93e4;
							if ((uint)pUVar6.Length <= uVar8) goto LAB_027a93e8;
							lVar7 = (long)pUVar6.m_Items + lVar17 + lVar12 + -0x20;
							uVar20 = CONCAT44((float)((ulong)*(undefined8 *)(lVar7 + 0x2c) >> 0x20) - fVar26 * fVar18,(float)*(undefined8 *)(lVar7 + 0x2c) - fVar21 * fVar18);
							fVar19 = *(float *)(lVar7 + 0x34) - fVar19 * fVar18;
						}
						*(undefined8 *)(lVar7 + 0x2c) = uVar20;
						*(float *)(lVar7 + 0x34) = fVar19;
					}
					lVar17 = lVar17 + 0xc;
					uVar8 = uVar8 + 1;
				} while (lVar17 != 0x6c);
				lVar5 = lVar5 + 1;
				uVar10 = uVar10 + 10;
				lVar12 = lVar12 + 0x78;
			} while (lVar5 != 8);
			Wardraft_Match_ChuteLines.Collide(__this_00,method_00);
			iVar16 = iVar16 + 1;
			method_00 = method_01;
		} while (iVar16 != 6);
		pUVar6 = __this_00.p;
		if (pUVar6 == null) {
		LAB_027a93e4:
			ThrowNullReferenceException();
		}
		uVar3 = (uint)pUVar6.Length;
		if ((long)((ulong)uVar3 << 0x20) < 1) {
			fVar19 = 0.0;
		}
		else {
			lVar5 = 0;
			uVar10 = 0;
			fVar19 = 0.0;
			do {
				if (uVar3 <= uVar10) {
		LAB_027a93e8:
					ThrowIndexOutOfRangeException();
				}
				pUVar13 = __this_00.prev;
				if (pUVar13 == null) goto LAB_027a93e4;
				if ((uint)pUVar13.Length <= uVar10) goto LAB_027a93e8;
				pfVar1 = (float *)((long)&pUVar6[0].x + lVar5);
				uVar20 = *(undefined8 *)((long)&pUVar6[0].y + lVar5);
				pfVar2 = (float *)((long)&pUVar13[0].x + lVar5);
				uVar24 = *(undefined8 *)((long)&pUVar13[0].y + lVar5);
				uVar10 = uVar10 + 1;
				lVar5 = lVar5 + 0xc;
				fVar18 = *pfVar1 - *pfVar2;
				fVar21 = (float)uVar20 - (float)uVar24;
				fVar26 = (float)((ulong)uVar20 >> 0x20) - (float)((ulong)uVar24 >> 0x20);
				fVar18 = fVar18 * fVar18 + fVar21 * fVar21 + fVar26 * fVar26;
				if (fVar18 <= fVar19) {
					fVar18 = fVar19;
				}
				fVar19 = fVar18;
			} while ((long)uVar10 < (long)(int)uVar3);
		}
		Wardraft_Match_ChuteLines.Write(__this_00,method_01);
		if (since <= 1.1 || bVar4 == false) {
			return;
		}
		if (1.5999998e-07 <= fVar19) {
			__this_00.stillFrames = 0;
		}
		else {
			iVar16 = __this_00.stillFrames + 1;
			__this_00.stillFrames = iVar16;
			if (0x14 < iVar16) goto LAB_027a93ac;
		}
		if (__this_00.simTime <= 12.0) {
			return;
		}
		LAB_027a93ac:
		__this_00.frozen = true;
		return;
	}

	private void AnimateOpen(float dt)
	{
		undefined1 auVar1 [12];
		Wardraft_Match_DeathmatchSettings_o *__this_00;
		Wardraft_Match_DropView_o *__this_01;
		Wardraft_Match_DeathmatchSettings_o *extraout_x0;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x2;
		UnityEngine_Transform_array *pUVar2;
		uint i;
		long lVar3;
		UnityEngine_Transform_o *pUVar4;
		long lVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar16;
		float fVar12;

		fVar6 = dt / 0.7 + this.openT;
		if (1.0 < fVar6) {
			fVar6 = 1.0;
		}
		this.openT = fVar6;
		fVar6 = fVar6 * fVar6;
		lVar3 = 0;
		do {
			i = (uint)lVar3;
			pUVar2 = this.hinges;
			fVar7 = fVar6 * 1.25 + (float)(int)i * -0.06;
			if (fVar7 < 0.0) {
				fVar7 = 0.0;
			}
			if (pUVar2 == null) goto LAB_02815f84;
			if ((uint)pUVar2.Length <= i) goto LAB_02815f88;
			pUVar4 = pUVar2[lVar3];
			if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			UVar15 = Wardraft_Match_DropView.Outward(i,method);
			UVar16 = UnityEngine_Quaternion.LookRotation(UVar15,UnityEngine_Vector3.upVector);
			fVar12 = UVar16.w;
			fVar14 = UVar16.z;
			fVar8 = UVar16.y;
			fVar10 = UVar16.x;
			UVar15.x = (fVar7 * 90.0 + -90.0) * 0.017453292;
			UVar15.y = 0.0;
			UVar15.z = 0.0;
			UVar16 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar15);
			fVar13 = UVar16.w;
			fVar11 = UVar16.z;
			fVar9 = UVar16.y;
			fVar7 = UVar16.x;
			if (pUVar4 == null) goto LAB_02815f84;
			UVar16.w = ((fVar12 * fVar13 - fVar10 * fVar7) - fVar8 * fVar9) - fVar14 * fVar11;
			UVar16.z = (fVar10 * fVar9 + fVar12 * fVar11 + fVar14 * fVar13) - fVar8 * fVar7;
			UVar16.y = (fVar14 * fVar7 + fVar12 * fVar9 + fVar8 * fVar13) - fVar10 * fVar11;
			UVar16.x = (fVar8 * fVar11 + fVar12 * fVar7 + fVar10 * fVar13) - fVar14 * fVar9;
			UnityEngine_Transform.set_localRotation(pUVar4,UVar16);
			lVar3 = lVar3 + 1;
			method = extraout_x1_01;
		} while ((int)lVar3 != 4);
		if ((Wardraft_Match_DropView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_DeathmatchSettings.Get();
		if (__this_00 != null) {
			fVar7 = (__this_00.crateSize).x;
			lVar3 = 0;
			lVar5 = 0x48;
			if (1.0 < fVar6) {
				fVar6 = 1.0;
			}
			method_00 = extraout_x1_02;
			while( true ) {
				fVar8 = Wardraft_Match_DropView.get_Wall(__this_00,method_00);
				fVar10 = fVar7 * 0.5;
				if (lVar5 != 0x48) {
					fVar10 = -(fVar7 * 0.5);
				}
				UVar15 = Wardraft_Match_DropView.LidRest(__this_01,(int)lVar3,in_x2);
				fVar14 = this.openT;
				fVar9 = (float)func_0x05699af0(fVar14 * 3.1415927);
				pUVar2 = this.boards;
				if (pUVar2 == null) break;
				if ((ulong)(uint)pUVar2.Length <= lVar3 + 5U) {
		LAB_02815f88:
					ThrowIndexOutOfRangeException();
				}
				pUVar4 = *(UnityEngine_Transform_o **)((long)pUVar2.m_Items + lVar5 + -0x20);
				if (pUVar4 == null) break;
				fVar11 = fVar6 * UVar15.z + 0.0;
				fVar8 = fVar8 + 0.0125 + fVar6 * (UVar15.y - (fVar8 + 0.0125)) + fVar9 * 0.25;
				fVar10 = fVar10 * 0.5 + fVar6 * (UVar15.x - fVar10 * 0.5);
				if (1.0 <= fVar14) {
					fVar11 = UVar15.z;
					fVar8 = UVar15.y;
					fVar10 = UVar15.x;
				}
				value.y = fVar8;
				value.x = fVar10;
				value.z = fVar11;
				UnityEngine_Transform.set_localPosition(pUVar4,value);
				pUVar2 = this.boards;
				if (pUVar2 == null) break;
				if ((ulong)(uint)pUVar2.Length <= lVar3 + 5U) goto LAB_02815f88;
				pUVar4 = *(UnityEngine_Transform_o **)((long)pUVar2.m_Items + lVar5 + -0x20);
				fVar10 = (float)func_0x05699af0(this.openT * 3.1415927);
				fVar8 = 20.0;
				if (lVar5 != 0x48) {
					fVar8 = -15.0;
				}
				fVar9 = -25.0;
				if (lVar5 != 0x48) {
					fVar9 = 25.0;
				}
				auVar1._4_4_ = fVar9 * fVar10 * 0.017453292;
				auVar1._0_4_ = (fVar6 * fVar8 + 0.0) * 0.017453292;
				auVar1._8_4_ = 0;
				UVar16 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
				if (pUVar4 == null) break;
				UnityEngine_Transform.set_localRotation(pUVar4,UVar16);
				lVar3 = lVar3 + 1;
				lVar5 = lVar5 + 8;
				__this_00 = extraout_x0;
				method_00 = extraout_x1_03;
				if (lVar3 == 2) {
					return;
				}
			}
		}
		LAB_02815f84:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_Match_DropView_StaticFields *pWVar2;

		iVar1 = UnityEngine_Shader.PropertyToID("_Fade");
		pWVar2 = Wardraft_Match_DropView_TypeInfo.static_fields;
		pWVar2.FadeId = iVar1;
		pWVar2.RimR = 2.4727468;
		pWVar2.RimY = 0.64275527;
		return;
	}
}

