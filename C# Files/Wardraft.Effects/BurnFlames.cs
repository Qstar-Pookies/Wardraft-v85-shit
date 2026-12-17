// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
[DefaultExecutionOrder(1150)]
public class BurnFlames : MonoBehaviour // TypeDefIndex: 717
{
	// Fields
	private static readonly int[] Parts; // 0x0
	private PlayerCombatState state; // 0x20
	private ParticleSystem[] systems; // 0x28
	private AudioSource loop; // 0x30
	private bool built; // 0x38
	private bool on; // 0x39
	private float offSince; // 0x3C
	private float corpseBurnUntil; // 0x40
	private bool wasCorpse; // 0x44
	private static readonly int[] CorpseProbe; // 0x8

	// Properties
	public bool Showing { get; }
	public int ArmFlameParticles { get; }
	public float LoopVolume { get; }
	public float LoopSpatial { get; }
	public bool OnCorpse { get; }
	private CorpseView ShownCorpse { get; }

	// Methods

	public bool get_Showing()
	{
		return this.on;
	}

	public int get_ArmFlameParticles()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_ParticleSystem_array *pUVar4;
		int iVar5;
		UnityEngine_Object_o *x;
		long lVar6;
		ulong uVar7;

		pUVar4 = this.systems;
		if (pUVar4 == null) {
			return 0;
		}
		iVar5 = 0;
		lVar6 = 5;
		do {
			uVar1 = (uint)pUVar4.Length;
			uVar7 = lVar6 - 4;
			if ((long)(int)uVar1 <= (long)uVar7) {
				return iVar5;
			}
			if (uVar1 <= uVar7) {
		LAB_0288a358:
				ThrowIndexOutOfRangeException();
			}
			x = pUVar4[lVar6 + -4];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				pUVar4 = this.systems;
				if (pUVar4 == null) break;
				if ((uint)pUVar4.Length <= uVar7) goto LAB_0288a358;
				if ((pUVar4[lVar6 + -4] == null) || (__this_00 = UnityEngine_Component.get_gameObject(pUVar4[lVar6 + -4]), __this_00 == null)) break;
				bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
				if (bVar2) {
					pUVar4 = this.systems;
					if (pUVar4 == null) break;
					if ((uint)pUVar4.Length <= uVar7) goto LAB_0288a358;
					if (pUVar4[lVar6 + -4] == null) break;
					iVar3 = UnityEngine_ParticleSystem.get_particleCount(pUVar4[lVar6 + -4]);
					iVar5 = iVar3 + iVar5;
				}
			}
			pUVar4 = this.systems;
			lVar6 = lVar6 + 1;
		} while (pUVar4 != null);
		ThrowNullReferenceException();
	}

	public float get_LoopVolume()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar3;

		x = this.loop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return 0.0;
		}
		if (this.loop != null) {
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.loop);
			if (!bVar1) {
				return 0.0;
			}
			pUVar2 = this.loop;
			if (pUVar2 != null) {
				if (pcRam0000000005e19758 == (code *)0x0) {
					pcRam0000000005e19758 = (code *)func_0x026009d0(&UNK_0117fd56 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				fVar3 = (float)(*pcRam0000000005e19758)(pUVar2);
				return fVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public float get_LoopSpatial()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar3;

		x = this.loop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.loop;
			if (pUVar2 != null) {
				if (pcRam0000000005e197f0 == (code *)0x0) {
					pcRam0000000005e197f0 = (code *)func_0x026009d0(&UNK_01184bd9 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				fVar3 = (float)(*pcRam0000000005e197f0)(pUVar2);
				return fVar3;
			}
			ThrowNullReferenceException();
		}
		return 1.0;
	}

	public ParticleSystem FlameSystem(int i)
	{
		uint uVar1;
		UnityEngine_ParticleSystem_o *pUVar2;
		UnityEngine_ParticleSystem_array *pUVar3;

		pUVar2 = 0x0;
		if ((-1 < i) && (pUVar3 = this.systems, pUVar3 != null)) {
			uVar1 = (uint)pUVar3.Length;
			if (i < (int)uVar1) {
				pUVar2 = pUVar3[(uint)i];
			}
			else {
				pUVar2 = 0x0;
			}
		}
		return pUVar2;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_PlayerCombatState_o *pWVar4;
		Wardraft_Combat_PlayerCombatState_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
		ppWVar5 = &this.state;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Build()
	{
		undefined8 *puVar1;
		System_String_o **ppSVar2;
		System_String_o **ppSVar3;
		uint uVar4;
		UnityEngine_Color_o end;
		bool bVar5;
		int value;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar6;
		UnityEngine_ParticleSystem_array *pUVar7;
		System_String_o *str1;
		UnityEngine_ParticleSystem_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Vector2_array *keys;
		UnityEngine_GameObject_o *pUVar8;
		Wardraft_Effects_BurnFlames_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_AudioSource_o *pUVar9;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		uint maxParticles;
		System_Int32_array *pSVar10;
		UnityEngine_AudioSource_o **ppUVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_AudioClip_o *x;
		Wardraft_Combat_PlayerCombatState_o *x_00;
		Wardraft_Combat_PlayerHitboxes_o *x_01;
		UnityEngine_ParticleSystem_array **ppUVar13;
		System_String_o *pSVar14;
		ulong uVar15;
		long lVar16;
		float max;
		float fVar17;
		UnityEngine_Color_o start;
		undefined1 auVar18 [16];
		UnityEngine_Color_o mid;
		float fStack_2b4;
		float fStack_2b0;
		float fStack_2ac;
		float fStack_28c;
		undefined1 auStack_280 [40];
		UnityEngine_Gradient_o *pUStack_258;
		UnityEngine_Gradient_o *pUStack_250;
		UnityEngine_Color_o UStack_248;
		UnityEngine_Color_o UStack_238;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_220;
		undefined1 auStack_1e0 [32];
		undefined1 auStack_1c0 [32];
		undefined1 auStack_1a0 [32];
		undefined1 auStack_180 [32];
		undefined1 auStack_160 [32];
		undefined1 auStack_140 [32];
		undefined1 auStack_120 [32];
		undefined1 auStack_100 [40];
		UnityEngine_Gradient_o *pUStack_d8;
		UnityEngine_Gradient_o *pUStack_d0;
		undefined1 auStack_c8 [8];
		UnityEngine_ParticleSystem_EmissionModule_o UStack_c0;
		UnityEngine_ParticleSystem_VelocityOverLifetimeModule_o UStack_b8;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_b0;
		UnityEngine_ParticleSystem_MainModule_o UStack_a8;

		UStack_a8.m_ParticleSystem = 0x0;
		UStack_b0.m_ParticleSystem = 0x0;
		UStack_b8.m_ParticleSystem = 0x0;
		UStack_c0.m_ParticleSystem = 0x0;
		pUStack_d8 = 0x0;
		auStack_100._32_8_ = 0;
		auStack_c8._0_4_ = 0.0;
		auStack_c8._4_4_ = 0.0;
		pUStack_d0 = 0x0;
		this.built = true;
		pWVar6 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar6 == null) {
		LAB_0288adb4:
			ThrowNullReferenceException();
		}
		pUVar12 = pWVar6.burnFlameMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar12,null);
		lVar16 = 0xf0;
		if (!bVar5) {
			lVar16 = 0x178;
		}
		pUVar12 = *(UnityEngine_Object_o **)((long)&pWVar6.klass + lVar16);
		x_00 = this.state;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(x_00,null);
		if (!bVar5) {
			if (this.state == null) goto LAB_0288adb4;
			x_01 = this.state.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(x_01,null);
			if (!bVar5) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pUVar12,null);
				if (!bVar5) {
					if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_Effects_BurnFlames.Parts;
					if (pSVar10 == null) goto LAB_0288adb4;
					pUVar7 =  func_0x02600adc(UnityEngine_ParticleSystem_.TypeInfo,(int)pSVar10.Length);
					ppUVar13 = &this.systems;
					*ppUVar13 = pUVar7;
					func_0x026009b8(ppUVar13,pUVar7);
					value = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
					fStack_28c = 0.13;
					uVar15 = 0;
					lVar16 = 0x20;
					fStack_2ac = 0.16;
					fStack_2b0 = 0.1;
					fStack_2b4 = 0.2;
					while( true ) {
						if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_Effects_BurnFlames.Parts;
						if (pSVar10 == null) goto LAB_0288adb4;
						if ((long)(int)pSVar10.Length <= (long)uVar15) break;
						uVar4 = (int)uVar15 - 1;
						ppSVar2 = &"BurnForearm_";
						if (uVar4 < 2) {
							ppSVar2 = &"BurnHand_";
						}
						ppSVar3 = &"BurnBody_";
						if (uVar15 != 0) {
							ppSVar3 = ppSVar2;
						}
						pSVar14 = *ppSVar3;
						maxParticles = 0x12;
						if (uVar15 != 0) {
							maxParticles = 0x18;
						}
						str1 = UnityEngine_Object.get_name(this);
						pSVar14 = System_String.Concat(pSVar14,str1);
						in_x3 = (ulong)maxParticles;
						__this_00 = Wardraft_Effects_FxUtil.System(0x0,pSVar14, pUVar12,maxParticles,0,in_x5);
						if (__this_00 == null) goto LAB_0288adb4;
						UStack_a8 = UnityEngine_ParticleSystem.get_main(__this_00);
						UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_a8,true);
						UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_a8,2.0);
						UStack_220.m_GradientMin = 0x0;
						UStack_220.m_Mode = 0;
						UStack_220._4_4_ = 0;
						UStack_220.m_ColorMin.r = 0.0;
						UStack_220.m_ColorMin.g = 0.0;
						UStack_220.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_220,0.3,0.55);
						auStack_100._8_8_ = UStack_220.m_GradientMin;
						auStack_100._0_8_ = UStack_220._0_8_;
						auStack_100._24_4_ = UStack_220.m_ColorMin.r;
						auStack_100._28_4_ = UStack_220.m_ColorMin.g;
						auStack_100._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_a8,auStack_100);
						UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_220,0.0);
						auStack_120._8_8_ = UStack_220.m_GradientMin;
						auStack_120._0_8_ = UStack_220._0_8_;
						auStack_120._24_4_ = UStack_220.m_ColorMin.r;
						auStack_120._28_4_ = UStack_220.m_ColorMin.g;
						auStack_120._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_a8,auStack_120);
						if (uVar15 == 0) {
							max = 0.32;
							fVar17 = 0.18;
						}
						else {
							fVar17 = fStack_2b0;
							max = fStack_2b4;
							if (1 < uVar4) {
								fVar17 = 0.08;
								max = fStack_2ac;
							}
						}
						UStack_220.m_ColorMin.r = 0.0;
						UStack_220.m_ColorMin.g = 0.0;
						UStack_220.m_GradientMax = 0x0;
						UStack_220.m_GradientMin = 0x0;
						UStack_220.m_Mode = 0;
						UStack_220._4_4_ = 0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_220,fVar17,max);
						pUStack_d8 = UStack_220.m_GradientMin;
						auStack_100._32_8_ = UStack_220._0_8_;
						auStack_c8._0_4_ = UStack_220.m_ColorMin.r;
						auStack_c8._4_4_ = UStack_220.m_ColorMin.g;
						pUStack_d0 = UStack_220.m_GradientMax;
						auStack_140._8_8_ = UStack_220.m_GradientMin;
						auStack_140._0_8_ = UStack_220._0_8_;
						auStack_140._24_4_ = UStack_220.m_ColorMin.r;
						auStack_140._28_4_ = UStack_220.m_ColorMin.g;
						auStack_140._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_a8,auStack_140);
						UStack_220.m_GradientMin = 0x0;
						UStack_220.m_Mode = 0;
						UStack_220._4_4_ = 0;
						UStack_220.m_ColorMin.r = 0.0;
						UStack_220.m_ColorMin.g = 0.0;
						UStack_220.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_220,-0.3,0.3);
						auStack_160._8_8_ = UStack_220.m_GradientMin;
						auStack_160._0_8_ = UStack_220._0_8_;
						auStack_160._24_4_ = UStack_220.m_ColorMin.r;
						auStack_160._28_4_ = UStack_220.m_ColorMin.g;
						auStack_160._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_a8,auStack_160);
						UStack_b0 = UnityEngine_ParticleSystem.get_shape(__this_00);
						UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_b0,0);
						fVar17 = fStack_28c;
						if (uVar15 != 0) {
							fVar17 = *(float *)(&UNK_01157fa0 /* constant table: float[] {0.05, 0.07, 0, 0.6} or int[] {1028443341, 1032805417, 0, 1058642330} */ + (ulong)(1 < uVar4) * 4);
						}
						UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_b0,fVar17);
						UStack_b8 = UnityEngine_ParticleSystem.get_velocityOverLifetime(__this_00);
						UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_enabled(&UStack_b8,true);
						UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_space(&UStack_b8,1);
						UStack_220.m_GradientMin = 0x0;
						UStack_220.m_Mode = 0;
						UStack_220._4_4_ = 0;
						UStack_220.m_ColorMin.r = 0.0;
						UStack_220.m_ColorMin.g = 0.0;
						UStack_220.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_220,-0.05,0.05);
						auStack_180._8_8_ = UStack_220.m_GradientMin;
						auStack_180._0_8_ = UStack_220._0_8_;
						auStack_180._24_4_ = UStack_220.m_ColorMin.r;
						auStack_180._28_4_ = UStack_220.m_ColorMin.g;
						auStack_180._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_x(&UStack_b8,auStack_180);
						UStack_220.m_GradientMin = 0x0;
						UStack_220.m_Mode = 0;
						UStack_220._4_4_ = 0;
						UStack_220.m_ColorMin.r = 0.0;
						UStack_220.m_ColorMin.g = 0.0;
						UStack_220.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_220,0.5,1.1);
						auStack_1a0._8_8_ = UStack_220.m_GradientMin;
						auStack_1a0._0_8_ = UStack_220._0_8_;
						auStack_1a0._24_4_ = UStack_220.m_ColorMin.r;
						auStack_1a0._28_4_ = UStack_220.m_ColorMin.g;
						auStack_1a0._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_y(&UStack_b8,auStack_1a0);
						UStack_220.m_GradientMin = 0x0;
						UStack_220.m_Mode = 0;
						UStack_220._4_4_ = 0;
						UStack_220.m_ColorMin.r = 0.0;
						UStack_220.m_ColorMin.g = 0.0;
						UStack_220.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_220,-0.05,0.05);
						auStack_1c0._8_8_ = UStack_220.m_GradientMin;
						auStack_1c0._0_8_ = UStack_220._0_8_;
						auStack_1c0._24_4_ = UStack_220.m_ColorMin.r;
						auStack_1c0._28_4_ = UStack_220.m_ColorMin.g;
						auStack_1c0._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_z(&UStack_b8,auStack_1c0);
						UStack_c0 = UnityEngine_ParticleSystem.get_emission(__this_00);
						fVar17 = 22.0;
						if (uVar15 != 0 && 1 >= uVar4) {
							fVar17 = 28.0;
						}
						UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_220,fVar17);
						method_01 = 0x0;
						auStack_1e0._8_8_ = UStack_220.m_GradientMin;
						auStack_1e0._0_8_ = UStack_220._0_8_;
						auStack_1e0._24_4_ = UStack_220.m_ColorMin.r;
						auStack_1e0._28_4_ = UStack_220.m_ColorMin.g;
						auStack_1e0._16_8_ = UStack_220.m_GradientMax;
						UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_c0,auStack_1e0);
						end.b = 0.02;
						end.a = 0.0;
						end.r = 0.5;
						end.g = 0.08;
						start.b = 0.4;
						start.a = 0.95;
						start.r = 1.0;
						start.g = 0.82;
						mid.b = 0.08;
						mid.a = 0.85;
						mid.r = 1.0;
						mid.g = 0.42;
						Wardraft_Effects_FxUtil.Fade(&UStack_220,start,mid,end,0.4,method_00);
						pUStack_258 = UStack_220.m_GradientMin;
						auStack_280._32_8_ = UStack_220._0_8_;
						UStack_248.r = UStack_220.m_ColorMin.r;
						UStack_248.g = UStack_220.m_ColorMin.g;
						pUStack_250 = UStack_220.m_GradientMax;
						UStack_238.r = UStack_220.m_ColorMax.r;
						UStack_238.g = UStack_220.m_ColorMax.g;
						UStack_248.b = UStack_220.m_ColorMin.b;
						UStack_248.a = UStack_220.m_ColorMin.a;
						UStack_238.b = UStack_220.m_ColorMax.b;
						UStack_238.a = UStack_220.m_ColorMax.a;
						Wardraft_Effects_FxUtil.ColorOverLife(__this_00,(auStack_280 + 0x20), method_01);
						auVar18 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,3);
						keys = auVar18._0_8_;
						if (keys == null) goto LAB_0288adb4;
						uVar4 = (uint)keys.Length;
						if (((uVar4 == 0) || (keys[0].x = 0.0, keys[0].y = 0.8, uVar4 == 1)) || (keys[1].x = 0.3, keys[1].y = 1.0, uVar4 < 3)) goto LAB_0288adb8;
						keys[2].x = 1.0;
						keys[2].y = 0.2;
						Wardraft_Effects_FxUtil.Curve(&UStack_220,keys,auVar18._8_8_);
						auStack_280._8_8_ = UStack_220.m_GradientMin;
						auStack_280._0_8_ = UStack_220._0_8_;
						auStack_280._24_4_ = UStack_220.m_ColorMin.r;
						auStack_280._28_4_ = UStack_220.m_ColorMin.g;
						auStack_280._16_8_ = UStack_220.m_GradientMax;
						Wardraft_Effects_FxUtil.SizeOverLife(__this_00,auStack_280,method_01);
						if ((-1 < value) && (uVar15 == 0)) {
							pUVar8 = UnityEngine_Component.get_gameObject(__this_00);
							if (pUVar8 == null) goto LAB_0288adb4;
							UnityEngine_GameObject.set_layer(pUVar8,value);
						}
						pUVar8 = UnityEngine_Component.get_gameObject(__this_00);
						if (pUVar8 == null) goto LAB_0288adb4;
						UnityEngine_GameObject.SetActive(pUVar8,false);
						pUVar7 = *ppUVar13;
						if (pUVar7 == null) goto LAB_0288adb4;
						if ((uint)pUVar7.Length <= uVar15) goto LAB_0288adb8;
						puVar1 = (undefined8 *)((long)pUVar7.m_Items + lVar16 + -0x20);
						*puVar1 = __this_00;
						func_0x026009b8(puVar1,__this_00);
						uVar15 = uVar15 + 1;
						lVar16 = lVar16 + 8;
					}
					x = pWVar6.burnLoop;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar5) {
						return;
					}
					pUVar7 = *ppUVar13;
					if (pUVar7 == null) goto LAB_0288adb4;
					if ((int)pUVar7.Length == 0) {
		LAB_0288adb8:
						ThrowIndexOutOfRangeException();
					}
					pUVar12 = pUVar7[0];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar12,null);
					__this_01 = this;
					if (bVar5) {
						pUVar7 = *ppUVar13;
						if (pUVar7 == null) goto LAB_0288adb4;
						if ((int)pUVar7.Length == 0) goto LAB_0288adb8;
						__this_01 = pUVar7[0];
						if (pUVar7[0] == null) goto LAB_0288adb4;
					}
					parent = UnityEngine_Component.get_transform(__this_01);
					pUVar9 = Wardraft_Effects_FxUtil.Audio(parent,"BurnLoop",true,in_x3);
					ppUVar11 = &this.loop;
					*ppUVar11 = pUVar9;
					func_0x026009b8(ppUVar11,pUVar9);
					if (*ppUVar11 != null) {
						UnityEngine_AudioSource.set_clip(*ppUVar11,pWVar6.burnLoop);
						if (*ppUVar11 != null) {
							UnityEngine_AudioSource.set_volume(*ppUVar11,pWVar6.burnLoopVolume);
							pUVar9 = *ppUVar11;
							if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Audio_AudioMix.Route(pUVar9,1);
							Wardraft_Audio_AudioMix.ApplyRolloff(*ppUVar11,pWVar6.burnRolloff);
							return;
						}
					}
					goto LAB_0288adb4;
				}
			}
		}
		return;
	}

	private void OnDestroy()
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_ParticleSystem_array *pUVar5;
		ulong uVar6;

		pUVar5 = this.systems;
		if ((pUVar5 != null) && (0 < (int)pUVar5.Length)) {
			uVar6 = 0;
			uVar3 = pUVar5.Length & 0xffffffff;
			do {
				pUVar4 = pUVar5[uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar2) {
					pUVar4 =  UnityEngine_Component.get_gameObject(pUVar4);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar4);
				}
				uVar1 = (uint)pUVar5.Length;
				uVar3 = (ulong)uVar1;
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		return;
	}

	public bool get_OnCorpse()
	{
		if (this.on != false) {
			return this.wasCorpse != false;
		}
		return false;
	}

	private CorpseView get_ShownCorpse()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Combat_PlayerCombatState_o *pWVar2;
		Wardraft_Combat_CorpseView_o *pWVar3;

		pWVar2 = this.state;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = this.state;
			if (pWVar2 == null) {
		LAB_0288b6c8:
				ThrowNullReferenceException();
			}
			if (pWVar2._IsDead_k__BackingField != false) {
				pWVar3 = pWVar2.corpse;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar1) {
					if ((this.state != null) && (pWVar3 = this.state.corpse, pWVar3 != null)) {
						if (pWVar3.active == false) {
							return 0x0;
						}
						return pWVar3;
					}
					goto LAB_0288b6c8;
				}
			}
		}
		return 0x0;
	}

	private bool CorpseBurning(CorpseView c)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		undefined8 *puVar4;
		UnityEngine_Transform_o *pUVar5;
		long lVar6;
		System_Int32_array *pSVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Combat_PlayerHitboxes_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *core;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar10;
		float fVar11;
		UnityEngine_Vector3_o point;
		Wardraft_Combat_FireSystem_Patch_o *pWStack_78;

		pWStack_78 = 0x0;
		pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (this.state != null) {
			__this_00 = this.state.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar1) {
				return false;
			}
			if ((this.wasCorpse == false) && (this.on != false)) {
				fVar11 = UnityEngine_Time.get_time();
				if (pWVar3 == null) goto LAB_0288b9e4;
				this.corpseBurnUntil = fVar11 + pWVar3.afterburnSeconds;
			}
			if (this.state != null) {
				core = this.state._Network_k__BackingField;
				if (core != null) {
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_Combat_FireSystem.patches;
					if (pSVar10 == null) goto LAB_0288b9e4;
					lVar6 = *(long *)pSVar10;
					uVar8 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IReadOnlyCollection_FireSystem_Patch__c **) (piVar9 + -2) == System_Collections_Generic_IReadOnlyCollection<FireSystem_Patch>_TypeInfo) {
								puVar4 = (undefined8 *)(lVar6 + (long)*piVar9 * 0x10 + 0x138);
								goto LAB_0288b870;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					puVar4 = (undefined8 *) func_0x025e35b8(pSVar10, System_Collections_Generic_IReadOnlyCollection<FireSystem_Patch>_TypeInfo,0);
		LAB_0288b870:
					iVar2 = (*(code *)*puVar4)(pSVar10,puVar4[1]);
					if (0 < iVar2) {
						uVar8 = 0;
						do {
							if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar7 = Wardraft_Effects_BurnFlames.CorpseProbe;
							if (pSVar7 == null) goto LAB_0288b9e4;
							if ((long)(int)pSVar7.Length <= (long)uVar8) break;
							if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pSVar7 = Wardraft_Effects_BurnFlames.CorpseProbe;
								if (pSVar7 == null) goto LAB_0288b9e4;
							}
							if ((__this_00 == null) || (pUVar5 = Wardraft_Combat_PlayerHitboxes.Bone(__this_00,pSVar7[uVar8]), c == null)) goto LAB_0288b9e4;
							pUVar5 = Wardraft_Combat_CorpseView.MapBone(c,pUVar5);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (bVar1) {
								if (pUVar5 == null) goto LAB_0288b9e4;
								point = UnityEngine_Transform.get_position(pUVar5);
								if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = Wardraft_Combat_FireSystem.InFire(core,point,&pWStack_78);
								if (bVar1) goto LAB_0288b990;
							}
							uVar8 = uVar8 + 1;
						} while( true );
					}
				}
		LAB_0288b9a8:
				fVar11 = UnityEngine_Time.get_time();
				return fVar11 < this.corpseBurnUntil;
			}
		}
		LAB_0288b9e4:
		ThrowNullReferenceException();
		LAB_0288b990:
		fVar11 = UnityEngine_Time.get_time();
		if (pWVar3 != null) {
			this.corpseBurnUntil = fVar11 + pWVar3.afterburnSeconds;
			goto LAB_0288b9a8;
		}
		goto LAB_0288b9e4;
	}

	private void LateUpdate()
	{
		long lVar1;
		uint uVar2;
		bool bVar3;
		char cVar4;
		int iVar5;
		Wardraft_Combat_CorpseView_o *pWVar6;
		UnityEngine_GameObject_o *pUVar7;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar8;
		UnityEngine_AudioSource_o *__this_00;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Transform_o *pUVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *pMVar11;
		UnityEngine_ParticleSystem_array *pUVar12;
		ulong uVar13;
		float *pfVar14;
		System_Int32_array *pSVar15;
		UnityEngine_Vector3_StaticFields *pUVar16;
		Wardraft_Combat_PlayerHitboxes_o *__this_01;
		UnityEngine_Object_o *pUVar17;
		Wardraft_Combat_PlayerCombatState_o *pWVar18;
		ulong uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		pWVar6 = Wardraft_Effects_BurnFlames.get_ShownCorpse(this,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar11 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar3) {
			cVar4 = Wardraft_Effects_BurnFlames.CorpseBurning(this,pWVar6,pMVar11);
		}
		else {
			pWVar18 = this.state;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (bVar3) {
				if (this.state == null) goto LAB_0288c11c;
				cVar4 = Wardraft_Combat_PlayerCombatState.get_IsBurning(this.state);
			}
			else {
				cVar4 = false;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar6,null);
		if ((bVar3) && (this.wasCorpse != false)) {
			this.corpseBurnUntil = -1.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
		pMVar11 = extraout_x1_00;
		if (this.wasCorpse != bVar3) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
			pUVar12 = this.systems;
			this.wasCorpse = bVar3;
			if (pUVar12 != null) {
				if ((int)pUVar12.Length == 0) goto LAB_0288c118;
				pUVar17 = pUVar12[0];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
				if (bVar3) {
					iVar5 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
					pUVar12 = this.systems;
					if (pUVar12 == null) goto LAB_0288c11c;
					if ((int)pUVar12.Length == 0) goto LAB_0288c118;
					if ((pUVar12[0] == null) || (pUVar7 = UnityEngine_Component.get_gameObject(pUVar12[0]), pUVar7 == null)) goto LAB_0288c11c;
					if (iVar5 < 1 || this.wasCorpse != false) {
						iVar5 = 0;
					}
					UnityEngine_GameObject.set_layer(pUVar7,iVar5);
				}
			}
			pUVar17 = this.loop;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
			pMVar11 = extraout_x1_01;
			if (bVar3) {
				pWVar18 = this.state;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar18,null);
				pMVar11 = extraout_x1_02;
				if (bVar3) {
					if (this.state == null) goto LAB_0288c11c;
					if ((this.state._IsLocal_k__BackingField != false) && (this.on != false)) {
						pWVar8 = Wardraft_Weapons_ExplosiveSettings.Get();
						fVar20 = 1.0;
						if (this.wasCorpse == false) {
							if (pWVar8 == null) goto LAB_0288c11c;
							fVar20 = pWVar8.localBurnSpatial;
						}
						if (((this.loop == null) || (UnityEngine_AudioSource.set_spatialBlend(this.loop,fVar20), pWVar8 == null)) || (this.loop == null)) goto LAB_0288c11c;
						lVar1 = 0xe4;
						if (this.wasCorpse != false) {
							lVar1 = 0x168;
						}
						UnityEngine_AudioSource.set_volume(this.loop,*(float *)((long)&pWVar8.klass + lVar1));
						pMVar11 = extraout_x1_03;
					}
				}
			}
		}
		if (((bool)cVar4 != false) && (this.built == false)) {
			Wardraft_Effects_BurnFlames.Build(this,pMVar11);
		}
		if (this.systems == null) {
			return;
		}
		pWVar8 = Wardraft_Weapons_ExplosiveSettings.Get();
		pMVar11 = extraout_x1_04;
		if (this.on != (bool)cVar4) {
			this.on = (bool)cVar4;
			if ((bool)cVar4 == false) {
				fVar20 = UnityEngine_Time.get_time();
				pUVar12 = this.systems;
				this.offSince = fVar20;
				if (pUVar12 == null) goto LAB_0288c11c;
				pMVar11 = extraout_x1_06;
				if (0 < (int)pUVar12.Length) {
					uVar19 = 0;
					uVar13 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar13 <= uVar19) goto LAB_0288c118;
						pUVar17 = pUVar12[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
						pMVar11 = extraout_x1_07;
						if (bVar3) {
							if (pUVar17 == null) goto LAB_0288c11c;
							UnityEngine_ParticleSystem.Stop(pUVar17,true,1);
							pMVar11 = extraout_x1_08;
						}
						uVar2 = (uint)pUVar12.Length;
						uVar13 = (ulong)uVar2;
						uVar19 = uVar19 + 1;
					} while ((long)uVar19 < (long)(int)uVar2);
				}
			}
			else {
				pUVar12 = this.systems;
				this.offSince = -1.0;
				if (pUVar12 == null) goto LAB_0288c11c;
				if ((int)pUVar12.Length == 0) {
		LAB_0288c118:
					ThrowIndexOutOfRangeException();
				}
				pUVar17 = pUVar12[0];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
				if (bVar3) {
					iVar5 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
					pUVar12 = this.systems;
					if (pUVar12 == null) goto LAB_0288c11c;
					if ((int)pUVar12.Length == 0) goto LAB_0288c118;
					if ((pUVar12[0] == null) || (pUVar7 = UnityEngine_Component.get_gameObject(pUVar12[0]), pUVar7 == null)) goto LAB_0288c11c;
					if (iVar5 < 1 || this.wasCorpse != false) {
						iVar5 = 0;
					}
					UnityEngine_GameObject.set_layer(pUVar7,iVar5);
				}
				pUVar12 = this.systems;
				if (pUVar12 == null) goto LAB_0288c11c;
				if (0 < (int)pUVar12.Length) {
					uVar19 = 0;
					uVar13 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar13 <= uVar19) goto LAB_0288c118;
						pUVar17 = pUVar12[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar17,null);
						if (!bVar3) {
							if ((pUVar17 == null) || (pUVar7 = UnityEngine_Component.get_gameObject(pUVar17), pUVar7 == null)) goto LAB_0288c11c;
							UnityEngine_GameObject.SetActive(pUVar7,true);
							UnityEngine_ParticleSystem.Play(pUVar17,true);
						}
						uVar2 = (uint)pUVar12.Length;
						uVar13 = (ulong)uVar2;
						uVar19 = uVar19 + 1;
					} while ((long)uVar19 < (long)(int)uVar2);
				}
				pUVar17 = this.loop;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
				pMVar11 = extraout_x1_05;
				if (!bVar3) goto LAB_0288bf48;
				if (this.state == null) goto LAB_0288c11c;
				if (this.state._IsLocal_k__BackingField == false) {
					__this_00 = this.loop;
		LAB_0288bee8:
					fVar20 = 1.0;
					bVar3 = true;
				}
				else {
					__this_00 = this.loop;
					if (this.wasCorpse == true) goto LAB_0288bee8;
					if (pWVar8 == null) goto LAB_0288c11c;
					fVar20 = pWVar8.localBurnSpatial;
					bVar3 = false;
				}
				if (((__this_00 == null) || (UnityEngine_AudioSource.set_spatialBlend(__this_00,fVar20), pWVar8 == null)) || (this.loop == null)) goto LAB_0288c11c;
				lVar1 = 0x168;
				if (!bVar3) {
					lVar1 = 0xe4;
				}
				UnityEngine_AudioSource.set_volume(this.loop,*(float *)((long)&pWVar8.klass + lVar1));
				if (this.loop == null) goto LAB_0288c11c;
				bVar3 = UnityEngine_AudioSource.get_isPlaying(this.loop);
				pMVar11 = extraout_x1_09;
				if (!bVar3) {
					if (this.loop == null) goto LAB_0288c11c;
					UnityEngine_AudioSource.Play(this.loop);
					pMVar11 = extraout_x1_10;
				}
			}
		LAB_0288bf48:
			cVar4 = this.on;
		}
		if ((cVar4 == '\0') && (0.0 <= this.offSince)) {
			fVar20 = UnityEngine_Time.get_time();
			if (pWVar8 == null) goto LAB_0288c11c;
			fVar22 = this.offSince;
			fVar21 = pWVar8.burnFadeOut;
			pUVar17 = this.loop;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar20 = fVar20 - fVar22;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
			pMVar11 = extraout_x1_11;
			if (bVar3) {
				if (this.loop == null) goto LAB_0288c11c;
				bVar3 = UnityEngine_AudioSource.get_isPlaying(this.loop);
				pMVar11 = extraout_x1_12;
				if (bVar3) {
					if (this.state == null) goto LAB_0288c11c;
					if ((this.state._IsLocal_k__BackingField == false) || (this.wasCorpse != false)) {
						pfVar14 = &pWVar8.burnLoopVolume;
					}
					else {
						pfVar14 = &pWVar8.localBurnLoopVolume;
					}
					if (this.loop == null) goto LAB_0288c11c;
					if (fVar21 <= 0.05) {
						fVar21 = 0.05;
					}
					fVar22 = 1.0 - fVar20 / fVar21;
					if (fVar22 < 0.0) {
						fVar22 = 0.0;
					}
					UnityEngine_AudioSource.set_volume(this.loop,fVar22 * *pfVar14);
					pMVar11 = extraout_x1_13;
					if (fVar21 <= fVar20) {
						if (this.loop == null) goto LAB_0288c11c;
						UnityEngine_AudioSource.Stop(this.loop);
						pMVar11 = extraout_x1_14;
					}
				}
			}
			if (0.6 < fVar20) {
				pUVar12 = this.systems;
				if (pUVar12 == null) {
		LAB_0288c11c:
					ThrowNullReferenceException();
				}
				if (0 < (int)pUVar12.Length) {
					uVar19 = 0;
					uVar13 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar13 <= uVar19) goto LAB_0288c118;
						pUVar17 = pUVar12[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
						pMVar11 = extraout_x1_15;
						if (bVar3) {
							if ((pUVar17 == null) || (pUVar7 = UnityEngine_Component.get_gameObject(pUVar17), pUVar7 == null)) goto LAB_0288c11c;
							UnityEngine_GameObject.SetActive(pUVar7,false);
							pMVar11 = extraout_x1_16;
						}
						uVar2 = (uint)pUVar12.Length;
						uVar13 = (ulong)uVar2;
						uVar19 = uVar19 + 1;
					} while ((long)uVar19 < (long)(int)uVar2);
				}
				this.offSince = -1.0;
			}
		}
		if ((this.on == false) && (this.offSince < 0.0)) {
			return;
		}
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		if (this.state != null) {
			__this_01 = this.state.hitboxes;
			if (this.wasCorpse == false) {
				pWVar6 = 0x0;
			}
			else {
				pWVar6 = Wardraft_Effects_BurnFlames.get_ShownCorpse(this,pMVar11);
			}
			pUVar12 = this.systems;
			if (pUVar12 != null) {
				uVar19 = 0;
				do {
					uVar2 = (uint)pUVar12.Length;
					if ((long)(int)uVar2 <= (long)uVar19) {
						return;
					}
					if (uVar2 <= uVar19) goto LAB_0288c718;
					pUVar17 = pUVar12[uVar19];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar17,null);
					if (!bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (bVar3) {
							if (uVar19 == 0) {
								if ((__this_01 == null) || (pUVar9 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,1), pWVar6 == null)) break;
								pUVar9 = Wardraft_Combat_CorpseView.MapBone(pWVar6,pUVar9);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
								if (!bVar3) {
									if (pUVar9 == null) break;
									UVar24 = UnityEngine_Transform.get_position(pUVar9);
									fVar20 = UVar24.z;
									fVar22 = UVar24.y;
									fVar21 = UVar24.x;
		LAB_0288c698:
									pUVar12 = this.systems;
									if (pUVar12 == null) break;
									if ((uint)pUVar12.Length <= uVar19) goto LAB_0288c718;
									if ((pUVar12[uVar19] == null) || (pUVar9 = UnityEngine_Component.get_transform(pUVar12[uVar19]), pUVar9 == null)) break;
		LAB_0288c6d0:
									UVar24.y = fVar22;
									UVar24.x = fVar21;
									UVar24.z = fVar20;
									UnityEngine_Transform.set_position(pUVar9,UVar24);
								}
							}
							else {
								if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar15 = Wardraft_Effects_BurnFlames.Parts;
								if (pSVar15 == null) break;
								if ((uint)pSVar15.Length <= uVar19) goto LAB_0288c718;
								if (__this_01 == null) break;
								iVar5 = pSVar15[uVar19];
								pUVar9 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,iVar5 + (uint)(iVar5 != 4 && iVar5 != 7));
								if (pWVar6 == null) break;
								pUVar9 = Wardraft_Combat_CorpseView.MapBone(pWVar6,pUVar9);
								pUVar10 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,iVar5 - (uint)(iVar5 == 4 || iVar5 == 7));
								pUVar10 = Wardraft_Combat_CorpseView.MapBone(pWVar6,pUVar10);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
								if (!bVar3) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar10,null);
									if (!bVar3) {
										if (pUVar9 != null) {
											UVar24 = UnityEngine_Transform.get_position(pUVar9);
											if (pUVar10 != null) {
												UVar25 = UnityEngine_Transform.get_position(pUVar10);
												if ((iVar5 == 4) || (iVar5 == 7)) {
													fVar21 = UVar24.x - UVar25.x;
													fVar22 = UVar24.y - UVar25.y;
													fVar20 = UVar24.z - UVar25.z;
													UVar24 = UnityEngine_Transform.get_position(pUVar9);
													fVar23 = fVar20 * fVar20 + fVar21 * fVar21 + fVar22 * fVar22;
													if (fVar23 <= 1e-06) {
														pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
														fVar21 = (pUVar16.zeroVector).x;
														fVar22 = (pUVar16.zeroVector).y;
														fVar20 = (pUVar16.zeroVector).z;
													}
													else {
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														fVar23 = SQRT(fVar23);
														if (fVar23 <= 1e-05) {
															pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
															fVar21 = (pUVar16.zeroVector).x;
															fVar22 = (pUVar16.zeroVector).y;
															fVar20 = (pUVar16.zeroVector).z;
														}
														else {
															fVar21 = fVar21 / fVar23;
															fVar22 = fVar22 / fVar23;
															fVar20 = fVar20 / fVar23;
														}
														fVar21 = fVar21 * 0.05;
														fVar22 = fVar22 * 0.05;
														fVar20 = fVar20 * 0.05;
													}
													fVar21 = UVar24.x + fVar21;
													fVar22 = UVar24.y + fVar22;
													fVar20 = UVar24.z + fVar20;
												}
												else {
													UVar24 = UnityEngine_Transform.get_position(pUVar10);
													UVar25 = UnityEngine_Transform.get_position(pUVar9);
													fVar21 = (UVar24.x + UVar25.x) * 0.5;
													fVar22 = (UVar24.y + UVar25.y) * 0.5;
													fVar20 = (UVar24.z + UVar25.z) * 0.5;
												}
												goto LAB_0288c698;
											}
										}
										break;
									}
								}
							}
						}
						else if (uVar19 == 0) {
							if (__this_01 == null) break;
							pUVar9 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,1);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
							if (!bVar3) {
								if (pUVar9 != null) {
									UVar24 = UnityEngine_Transform.get_position(pUVar9);
									fVar20 = UVar24.z;
									fVar22 = UVar24.y;
									fVar21 = UVar24.x;
		LAB_0288c590:
									pUVar12 = this.systems;
									if (pUVar12 != null) {
										if ((uint)pUVar12.Length <= uVar19) {
		LAB_0288c718:
											ThrowIndexOutOfRangeException();
										}
										if ((pUVar12[uVar19] != null) && (pUVar9 = UnityEngine_Component.get_transform(pUVar12[uVar19]), pUVar9 != null)) goto LAB_0288c6d0;
									}
								}
								break;
							}
						}
						else {
							if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar15 = Wardraft_Effects_BurnFlames.Parts;
							if (pSVar15 == null) break;
							if ((uint)pSVar15.Length <= uVar19) goto LAB_0288c718;
							if (__this_01 == null) break;
							bVar3 = Wardraft_Combat_PlayerHitboxes.GetPart(__this_01,pSVar15[uVar19],&UStack_b0,&UStack_c0,&fStack_c4);
							if (bVar3) {
								fVar21 = (UStack_b0.x + UStack_c0.x) * 0.5;
								fVar22 = (UStack_b0.y + UStack_c0.y) * 0.5;
								fVar20 = (UStack_b0.z + UStack_c0.z) * 0.5;
								goto LAB_0288c590;
							}
						}
					}
					pUVar12 = this.systems;
					uVar19 = uVar19 + 1;
				} while (pUVar12 != null);
			}
		}
		ThrowNullReferenceException();
	}

	private void Follow()
	{
		uint uVar1;
		int iVar2;
		bool bVar3;
		Wardraft_Combat_CorpseView_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		UnityEngine_ParticleSystem_array *pUVar6;
		System_Int32_array *pSVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Combat_PlayerHitboxes_o *__this_01;
		UnityEngine_Object_o *x;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		if (this.state != null) {
			__this_01 = this.state.hitboxes;
			if (this.wasCorpse == false) {
				__this_00 = 0x0;
			}
			else {
				__this_00 = Wardraft_Effects_BurnFlames.get_ShownCorpse(this,method);
			}
			pUVar6 = this.systems;
			if (pUVar6 != null) {
				uVar9 = 0;
				do {
					uVar1 = (uint)pUVar6.Length;
					if ((long)(int)uVar1 <= (long)uVar9) {
						return;
					}
					if (uVar1 <= uVar9) goto LAB_0288c718;
					x = pUVar6[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar3) {
							if (uVar9 == 0) {
								if ((__this_01 == null) || (pUVar4 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,1), __this_00 == null)) break;
								pUVar4 = Wardraft_Combat_CorpseView.MapBone(__this_00,pUVar4);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
								if (!bVar3) {
									if (pUVar4 == null) break;
									UVar14 = UnityEngine_Transform.get_position(pUVar4);
									fVar10 = UVar14.z;
									fVar13 = UVar14.y;
									fVar11 = UVar14.x;
		LAB_0288c698:
									pUVar6 = this.systems;
									if (pUVar6 == null) break;
									if ((uint)pUVar6.Length <= uVar9) goto LAB_0288c718;
									if ((pUVar6[uVar9] == null) || (pUVar4 = UnityEngine_Component.get_transform(pUVar6[uVar9]), pUVar4 == null)) break;
		LAB_0288c6d0:
									UVar14.y = fVar13;
									UVar14.x = fVar11;
									UVar14.z = fVar10;
									UnityEngine_Transform.set_position(pUVar4,UVar14);
								}
							}
							else {
								if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Effects_BurnFlames.Parts;
								if (pSVar7 == null) break;
								if ((uint)pSVar7.Length <= uVar9) goto LAB_0288c718;
								if (__this_01 == null) break;
								iVar2 = pSVar7[uVar9];
								pUVar4 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,iVar2 + (uint)(iVar2 != 4 && iVar2 != 7));
								if (__this_00 == null) break;
								pUVar4 = Wardraft_Combat_CorpseView.MapBone(__this_00,pUVar4);
								pUVar5 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,iVar2 - (uint)(iVar2 == 4 || iVar2 == 7));
								pUVar5 = Wardraft_Combat_CorpseView.MapBone(__this_00,pUVar5);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
								if (!bVar3) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
									if (!bVar3) {
										if (pUVar4 != null) {
											UVar14 = UnityEngine_Transform.get_position(pUVar4);
											if (pUVar5 != null) {
												UVar15 = UnityEngine_Transform.get_position(pUVar5);
												if ((iVar2 == 4) || (iVar2 == 7)) {
													fVar11 = UVar14.x - UVar15.x;
													fVar13 = UVar14.y - UVar15.y;
													fVar10 = UVar14.z - UVar15.z;
													UVar14 = UnityEngine_Transform.get_position(pUVar4);
													fVar12 = fVar10 * fVar10 + fVar11 * fVar11 + fVar13 * fVar13;
													if (fVar12 <= 1e-06) {
														pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
														fVar11 = (pUVar8.zeroVector).x;
														fVar13 = (pUVar8.zeroVector).y;
														fVar10 = (pUVar8.zeroVector).z;
													}
													else {
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														fVar12 = SQRT(fVar12);
														if (fVar12 <= 1e-05) {
															pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
															fVar11 = (pUVar8.zeroVector).x;
															fVar13 = (pUVar8.zeroVector).y;
															fVar10 = (pUVar8.zeroVector).z;
														}
														else {
															fVar11 = fVar11 / fVar12;
															fVar13 = fVar13 / fVar12;
															fVar10 = fVar10 / fVar12;
														}
														fVar11 = fVar11 * 0.05;
														fVar13 = fVar13 * 0.05;
														fVar10 = fVar10 * 0.05;
													}
													fVar11 = UVar14.x + fVar11;
													fVar13 = UVar14.y + fVar13;
													fVar10 = UVar14.z + fVar10;
												}
												else {
													UVar14 = UnityEngine_Transform.get_position(pUVar5);
													UVar15 = UnityEngine_Transform.get_position(pUVar4);
													fVar11 = (UVar14.x + UVar15.x) * 0.5;
													fVar13 = (UVar14.y + UVar15.y) * 0.5;
													fVar10 = (UVar14.z + UVar15.z) * 0.5;
												}
												goto LAB_0288c698;
											}
										}
										break;
									}
								}
							}
						}
						else if (uVar9 == 0) {
							if (__this_01 == null) break;
							pUVar4 = Wardraft_Combat_PlayerHitboxes.Bone(__this_01,1);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
							if (!bVar3) {
								if (pUVar4 != null) {
									UVar14 = UnityEngine_Transform.get_position(pUVar4);
									fVar10 = UVar14.z;
									fVar13 = UVar14.y;
									fVar11 = UVar14.x;
		LAB_0288c590:
									pUVar6 = this.systems;
									if (pUVar6 != null) {
										if ((uint)pUVar6.Length <= uVar9) {
		LAB_0288c718:
											ThrowIndexOutOfRangeException();
										}
										if ((pUVar6[uVar9] != null) && (pUVar4 = UnityEngine_Component.get_transform(pUVar6[uVar9]), pUVar4 != null)) goto LAB_0288c6d0;
									}
								}
								break;
							}
						}
						else {
							if ((Wardraft_Effects_BurnFlames_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar7 = Wardraft_Effects_BurnFlames.Parts;
							if (pSVar7 == null) break;
							if ((uint)pSVar7.Length <= uVar9) goto LAB_0288c718;
							if (__this_01 == null) break;
							bVar3 = Wardraft_Combat_PlayerHitboxes.GetPart(__this_01,pSVar7[uVar9],&UStack_b0,&UStack_c0,&fStack_c4);
							if (bVar3) {
								fVar11 = (UStack_b0.x + UStack_c0.x) * 0.5;
								fVar13 = (UStack_b0.y + UStack_c0.y) * 0.5;
								fVar10 = (UStack_b0.z + UStack_c0.z) * 0.5;
								goto LAB_0288c590;
							}
						}
					}
					pUVar6 = this.systems;
					uVar9 = uVar9 + 1;
				} while (pUVar6 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		undefined8 uVar1;

		uVar1 = NEON_fmov(0xbf800000,4);
		this.offSince = (float)(int)uVar1;
		this.corpseBurnUntil = (float)(int)((ulong)uVar1 >> 0x20);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array *array;
		Wardraft_Effects_BurnFlames_StaticFields *pWVar4;

		array = func_0x02600adc(int___TypeInfo,5);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_7361B3AB713C04A184538E11C6C53E3CBD382401EAFA9C34FC54FE834EA5EA79);
		Wardraft_Effects_BurnFlames.Parts = array;
		pWVar4 = Wardraft_Effects_BurnFlames_TypeInfo.static_fields;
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
}

