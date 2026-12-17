// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public class ExplosionFx : MonoBehaviour // TypeDefIndex: 718
{
	// Fields
	private ParticleSystem fireball; // 0x20
	private ParticleSystem smoke; // 0x28
	private ParticleSystem sparks; // 0x30
	private ParticleSystem dust; // 0x38
	private Light flash; // 0x40
	private AudioSource near; // 0x48
	private AudioSource far; // 0x50
	private AudioLowPassFilter nearFilter; // 0x58
	private float startedAt; // 0x60

	// Properties
	public bool Busy { get; }
	public float StartedAt { get; }
	public int ParticleCount { get; }
	public bool LightOn { get; }

	// Methods

	public bool get_Busy()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		return fVar1 - this.startedAt < 7.0;
	}

	public float get_StartedAt()
	{
		return this.startedAt;
	}

	public static ExplosionFx Create(Transform parent)
	{
		uint uVar1;
		int iVar2;
		UnityEngine_Color_o end;
		UnityEngine_Color_o end_00;
		UnityEngine_Color_o end_01;
		UnityEngine_Color_o end_02;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Effects_ExplosionFx_o *pWVar5;
		UnityEngine_ParticleSystem_o *pUVar6;
		MethodInfo *method_00;
		UnityEngine_Vector2_array *pUVar7;
		MethodInfo *method_01;
		UnityEngine_ParticleSystemRenderer_o *__this_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Light_o *pUVar10;
		UnityEngine_AudioSource_o *pUVar11;
		UnityEngine_AudioLowPassFilter_o *pUVar12;
		MethodInfo *pMVar13;
		MethodInfo *in_x5;
		UnityEngine_Vector3_StaticFields *pUVar14;
		UnityEngine_ParticleSystem_o **ppUVar15;
		UnityEngine_Light_o **ppUVar16;
		UnityEngine_AudioSource_o **ppUVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o start;
		UnityEngine_Color_o start_00;
		UnityEngine_Color_o min;
		UnityEngine_Color_o start_01;
		UnityEngine_Color_o start_02;
		undefined1 auVar18 [16];
		UnityEngine_Color_o mid;
		UnityEngine_Color_o mid_00;
		UnityEngine_Color_o max;
		UnityEngine_Color_o mid_01;
		UnityEngine_Color_o mid_02;
		undefined1 auStack_570 [32];
		undefined1 auStack_550 [40];
		UnityEngine_Gradient_o *pUStack_528;
		UnityEngine_Gradient_o *pUStack_520;
		UnityEngine_Color_o UStack_518;
		UnityEngine_Color_o UStack_508;
		undefined1 auStack_4f0 [32];
		undefined1 auStack_4d0 [32];
		undefined1 auStack_4b0 [32];
		undefined1 auStack_490 [32];
		undefined1 auStack_470 [40];
		UnityEngine_Gradient_o *pUStack_448;
		UnityEngine_Gradient_o *pUStack_440;
		UnityEngine_Color_o UStack_438;
		UnityEngine_Color_o UStack_428;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_410;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_3d0;
		undefined1 auStack_390 [32];
		undefined1 auStack_370 [32];
		undefined1 auStack_350 [32];
		undefined1 auStack_330 [32];
		undefined1 auStack_310 [32];
		undefined1 auStack_2f0 [40];
		UnityEngine_Gradient_o *pUStack_2c8;
		UnityEngine_Gradient_o *pUStack_2c0;
		UnityEngine_Color_o UStack_2b8;
		UnityEngine_Color_o UStack_2a8;
		undefined1 auStack_290 [32];
		undefined1 auStack_270 [32];
		undefined1 auStack_250 [32];
		undefined1 auStack_230 [32];
		undefined1 auStack_210 [32];
		undefined1 auStack_1f0 [40];
		UnityEngine_Gradient_o *pUStack_1c8;
		UnityEngine_Gradient_o *pUStack_1c0;
		UnityEngine_Color_o UStack_1b8;
		UnityEngine_Color_o UStack_1a8;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_190;
		undefined1 auStack_150 [32];
		undefined1 auStack_130 [32];
		undefined1 auStack_110 [32];
		undefined1 auStack_f0 [32];
		undefined1 auStack_d0 [40];
		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule_o UStack_a8;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_a0;
		UnityEngine_ParticleSystem_MainModule_o UStack_98;

		UStack_a0.m_ParticleSystem = 0x0;
		UStack_a8.m_ParticleSystem = 0x0;
		pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get();
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"ExplosionFx");
		if ((this != null) && (pUVar4 = UnityEngine_GameObject.get_transform(this), pUVar4 != null)) {
			UnityEngine_Transform.SetParent(pUVar4,parent,false);
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<ExplosionFx>__);
			pUVar4 = UnityEngine_GameObject.get_transform(this);
			if ((pWVar3 != null) && (pUVar6 = Wardraft_Effects_FxUtil.System(pUVar4,"Fireball",pWVar3.flameMaterial,0x12,0,in_x5), pWVar5 != null)) {
				ppUVar15 = &pWVar5.fireball;
				*ppUVar15 = pUVar6;
				func_0x026009b8(ppUVar15,pUVar6);
				if (*ppUVar15 != null) {
					UStack_98 = UnityEngine_ParticleSystem.get_main(*ppUVar15);
					UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_98,1.0);
					UStack_190.m_ColorMin.r = 0.0;
					UStack_190.m_ColorMin.g = 0.0;
					UStack_190.m_GradientMax = 0x0;
					UStack_190.m_GradientMin = 0x0;
					UStack_190.m_Mode = 0;
					UStack_190._4_4_ = 0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,0.35,0.6);
					auStack_d0._8_8_ = UStack_190.m_GradientMin;
					auStack_d0._0_8_ = UStack_190._0_8_;
					auStack_d0._24_4_ = UStack_190.m_ColorMin.r;
					auStack_d0._28_4_ = UStack_190.m_ColorMin.g;
					auStack_d0._16_8_ = UStack_190.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_98,auStack_d0);
					UStack_190.m_ColorMin.r = 0.0;
					UStack_190.m_ColorMin.g = 0.0;
					UStack_190.m_GradientMax = 0x0;
					UStack_190.m_GradientMin = 0x0;
					UStack_190.m_Mode = 0;
					UStack_190._4_4_ = 0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,1.5,5.5);
					auStack_f0._8_8_ = UStack_190.m_GradientMin;
					auStack_f0._0_8_ = UStack_190._0_8_;
					auStack_f0._24_4_ = UStack_190.m_ColorMin.r;
					auStack_f0._28_4_ = UStack_190.m_ColorMin.g;
					auStack_f0._16_8_ = UStack_190.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_98,auStack_f0);
					UStack_190.m_ColorMin.r = 0.0;
					UStack_190.m_ColorMin.g = 0.0;
					UStack_190.m_GradientMax = 0x0;
					UStack_190.m_GradientMin = 0x0;
					UStack_190.m_Mode = 0;
					UStack_190._4_4_ = 0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,1.1,2.2);
					auStack_110._8_8_ = UStack_190.m_GradientMin;
					auStack_110._0_8_ = UStack_190._0_8_;
					auStack_110._24_4_ = UStack_190.m_ColorMin.r;
					auStack_110._28_4_ = UStack_190.m_ColorMin.g;
					auStack_110._16_8_ = UStack_190.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_98,auStack_110);
					UStack_190.m_ColorMin.r = 0.0;
					UStack_190.m_ColorMin.g = 0.0;
					UStack_190.m_GradientMax = 0x0;
					UStack_190.m_GradientMin = 0x0;
					UStack_190.m_Mode = 0;
					UStack_190._4_4_ = 0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,0.0,6.28);
					auStack_130._8_8_ = UStack_190.m_GradientMin;
					auStack_130._0_8_ = UStack_190._0_8_;
					auStack_130._24_4_ = UStack_190.m_ColorMin.r;
					auStack_130._28_4_ = UStack_190.m_ColorMin.g;
					auStack_130._16_8_ = UStack_190.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_98,auStack_130);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_190,-0.15);
					pMVar13 = 0x0;
					auStack_150._8_8_ = UStack_190.m_GradientMin;
					auStack_150._0_8_ = UStack_190._0_8_;
					auStack_150._24_4_ = UStack_190.m_ColorMin.r;
					auStack_150._28_4_ = UStack_190.m_ColorMin.g;
					auStack_150._16_8_ = UStack_190.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_98,auStack_150);
					Wardraft_Effects_FxUtil.Burst(*ppUVar15,0x10,pMVar13);
					if (*ppUVar15 != null) {
						UStack_a0 = UnityEngine_ParticleSystem.get_shape(*ppUVar15);
						pMVar13 = 0x0;
						UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_a0,0);
						UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_a0,0.35);
						pUVar6 = *ppUVar15;
						end.b = 0.02;
						end.a = 0.0;
						end.r = 0.55;
						end.g = 0.08;
						start.b = 0.65;
						start.a = 1.0;
						start.r = 1.0;
						start.g = 0.92;
						mid.b = 0.12;
						mid.a = 0.9;
						mid.r = 1.0;
						mid.g = 0.45;
						Wardraft_Effects_FxUtil.Fade(&UStack_190,start,mid,end,0.3,method_00);
						pUStack_1c8 = UStack_190.m_GradientMin;
						auStack_1f0._32_8_ = UStack_190._0_8_;
						UStack_1b8.r = UStack_190.m_ColorMin.r;
						UStack_1b8.g = UStack_190.m_ColorMin.g;
						pUStack_1c0 = UStack_190.m_GradientMax;
						UStack_1a8.r = UStack_190.m_ColorMax.r;
						UStack_1a8.g = UStack_190.m_ColorMax.g;
						UStack_1b8.b = UStack_190.m_ColorMin.b;
						UStack_1b8.a = UStack_190.m_ColorMin.a;
						UStack_1a8.b = UStack_190.m_ColorMax.b;
						UStack_1a8.a = UStack_190.m_ColorMax.a;
						Wardraft_Effects_FxUtil.ColorOverLife(pUVar6,(auStack_1f0 + 0x20), pMVar13);
						pUVar6 = *ppUVar15;
						auVar18 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,3);
						pUVar7 = auVar18._0_8_;
						if (pUVar7 != null) {
							uVar1 = (uint)pUVar7.Length;
							if (uVar1 != 0) {
								pUVar7[0].x = 0.0;
								pUVar7[0].y = 0.6;
								if (uVar1 != 1) {
									pUVar7[1].x = 0.3;
									pUVar7[1].y = 1.0;
									if (2 < uVar1) {
										pUVar7[2].x = 1.0;
										pUVar7[2].y = 1.45;
										Wardraft_Effects_FxUtil.Curve(&UStack_190,pUVar7, auVar18._8_8_);
										auStack_1f0._8_8_ = UStack_190.m_GradientMin;
										auStack_1f0._0_8_ = UStack_190._0_8_;
										auStack_1f0._24_4_ = UStack_190.m_ColorMin.r;
										auStack_1f0._28_4_ = UStack_190.m_ColorMin.g;
										auStack_1f0._16_8_ = UStack_190.m_GradientMax;
										Wardraft_Effects_FxUtil.SizeOverLife(pUVar6,auStack_1f0,pMVar13);
										pUVar6 = Wardraft_Effects_FxUtil.System(pUVar4,"Smoke",pWVar3.smokeMaterial,0x10,0, in_x5);
										ppUVar15 = &pWVar5.smoke;
										*ppUVar15 = pUVar6;
										func_0x026009b8(ppUVar15,pUVar6);
										if (*ppUVar15 != null) {
											UStack_98 = UnityEngine_ParticleSystem.get_main(*ppUVar15);
											UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_98,1.0);
											UStack_190.m_ColorMin.r = 0.0;
											UStack_190.m_ColorMin.g = 0.0;
											UStack_190.m_GradientMax = 0x0;
											UStack_190.m_GradientMin = 0x0;
											UStack_190.m_Mode = 0;
											UStack_190._4_4_ = 0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,2.6,4.2);
											auStack_210._8_8_ = UStack_190.m_GradientMin;
											auStack_210._0_8_ = UStack_190._0_8_;
											auStack_210._24_4_ = UStack_190.m_ColorMin.r;
											auStack_210._28_4_ = UStack_190.m_ColorMin.g;
											auStack_210._16_8_ = UStack_190.m_GradientMax;
											UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_98,auStack_210);
											UStack_190.m_ColorMin.r = 0.0;
											UStack_190.m_ColorMin.g = 0.0;
											UStack_190.m_GradientMax = 0x0;
											UStack_190.m_GradientMin = 0x0;
											UStack_190.m_Mode = 0;
											UStack_190._4_4_ = 0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,0.8,2.6);
											auStack_230._8_8_ = UStack_190.m_GradientMin;
											auStack_230._0_8_ = UStack_190._0_8_;
											auStack_230._24_4_ = UStack_190.m_ColorMin.r;
											auStack_230._28_4_ = UStack_190.m_ColorMin.g;
											auStack_230._16_8_ = UStack_190.m_GradientMax;
											UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_98,auStack_230);
											UStack_190.m_ColorMin.r = 0.0;
											UStack_190.m_ColorMin.g = 0.0;
											UStack_190.m_GradientMax = 0x0;
											UStack_190.m_GradientMin = 0x0;
											UStack_190.m_Mode = 0;
											UStack_190._4_4_ = 0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,1.4,2.6);
											auStack_250._8_8_ = UStack_190.m_GradientMin;
											auStack_250._0_8_ = UStack_190._0_8_;
											auStack_250._24_4_ = UStack_190.m_ColorMin.r;
											auStack_250._28_4_ = UStack_190.m_ColorMin.g;
											auStack_250._16_8_ = UStack_190.m_GradientMax;
											UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_98,auStack_250);
											UStack_190.m_ColorMin.r = 0.0;
											UStack_190.m_ColorMin.g = 0.0;
											UStack_190.m_GradientMax = 0x0;
											UStack_190.m_GradientMin = 0x0;
											UStack_190.m_Mode = 0;
											UStack_190._4_4_ = 0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190,0.0,6.28);
											auStack_270._8_8_ = UStack_190.m_GradientMin;
											auStack_270._0_8_ = UStack_190._0_8_;
											auStack_270._24_4_ = UStack_190.m_ColorMin.r;
											auStack_270._28_4_ = UStack_190.m_ColorMin.g;
											auStack_270._16_8_ = UStack_190.m_GradientMax;
											UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_98,auStack_270);
											UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_190,-0.06);
											pMVar13 = 0x0;
											auStack_290._8_8_ = UStack_190.m_GradientMin;
											auStack_290._0_8_ = UStack_190._0_8_;
											auStack_290._24_4_ = UStack_190.m_ColorMin.r;
											auStack_290._28_4_ = UStack_190.m_ColorMin.g;
											auStack_290._16_8_ = UStack_190.m_GradientMax;
											UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_98,auStack_290);
											Wardraft_Effects_FxUtil.Burst(*ppUVar15,0xe,pMVar13);
											if (*ppUVar15 != null) {
												UStack_a0 = UnityEngine_ParticleSystem.get_shape(*ppUVar15);
												pMVar13 = 0x0;
												UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_a0,2);
												UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_a0,0.6);
												UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_a0,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
												pUVar6 = *ppUVar15;
												end_00.b = 0.5;
												end_00.a = 0.0;
												end_00.r = 0.45;
												end_00.g = 0.47;
												start_00.b = 0.14;
												start_00.a = 0.85;
												start_00.r = 0.16;
												start_00.g = 0.15;
												mid_00.b = 0.29;
												mid_00.a = 0.55;
												mid_00.r = 0.28;
												mid_00.g = 0.28;
												Wardraft_Effects_FxUtil.Fade(&UStack_190,start_00,mid_00,end_00,0.25,method_01);
												pUStack_2c8 = UStack_190.m_GradientMin;
												auStack_2f0._32_8_ = UStack_190._0_8_;
												UStack_2b8.r = UStack_190.m_ColorMin.r;
												UStack_2b8.g = UStack_190.m_ColorMin.g;
												pUStack_2c0 = UStack_190.m_GradientMax;
												UStack_2a8.r = UStack_190.m_ColorMax.r;
												UStack_2a8.g = UStack_190.m_ColorMax.g;
												UStack_2b8.b = UStack_190.m_ColorMin.b;
												UStack_2b8.a = UStack_190.m_ColorMin.a;
												UStack_2a8.b = UStack_190.m_ColorMax.b;
												UStack_2a8.a = UStack_190.m_ColorMax.a;
												Wardraft_Effects_FxUtil.ColorOverLife(pUVar6, (auStack_2f0 + 0x20),pMVar13);
												pUVar6 = *ppUVar15;
												auVar18 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,2);
												pUVar7 = auVar18._0_8_;
												if (pUVar7 != null) {
													iVar2 = (int)pUVar7.Length;
													if (iVar2 != 0) {
														pUVar7[0].x = 0.0;
														pUVar7[0].y = 0.5;
														if (iVar2 != 1) {
															pUVar7[1].x = 1.0;
															pUVar7[1].y = 2.4;
															Wardraft_Effects_FxUtil.Curve(&UStack_190, pUVar7,auVar18._8_8_);
															auStack_2f0._8_8_ = UStack_190.m_GradientMin;
															auStack_2f0._0_8_ = UStack_190._0_8_;
															auStack_2f0._24_4_ = UStack_190.m_ColorMin.r;
															auStack_2f0._28_4_ = UStack_190.m_ColorMin.g;
															auStack_2f0._16_8_ = UStack_190.m_GradientMax;
															Wardraft_Effects_FxUtil.SizeOverLife(pUVar6, auStack_2f0,pMVar13);
															if (*ppUVar15 != null) {
																UStack_a8 = UnityEngine_ParticleSystem.get_limitVelocityOverLifetime(*ppUVar15);
																UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_enabled(&UStack_a8,true);
																UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_190,1.6);
																auStack_310._8_8_ = UStack_190.m_GradientMin;
																auStack_310._0_8_ = UStack_190._0_8_;
																auStack_310._24_4_ = UStack_190.m_ColorMin.r;
																auStack_310._28_4_ = UStack_190.m_ColorMin.g;
																auStack_310._16_8_ = UStack_190.m_GradientMax;
																UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_drag(&UStack_a8, auStack_310);
																pUVar6 = Wardraft_Effects_FxUtil.System(pUVar4,"Debris",pWVar3.sparkMaterial,0x20,1,in_x5);
																ppUVar15 = &pWVar5.sparks;
																*ppUVar15 = pUVar6;
																func_0x026009b8(ppUVar15,pUVar6);
																if (*ppUVar15 != null) {
																	UStack_98 = UnityEngine_ParticleSystem.get_main(*ppUVar15);
																	UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_98,1.0);
																	UStack_190.m_ColorMin.r = 0.0;
																	UStack_190.m_ColorMin.g = 0.0;
																	UStack_190.m_GradientMax = 0x0;
																	UStack_190.m_GradientMin = 0x0;
																	UStack_190.m_Mode = 0;
																	UStack_190._4_4_ = 0;
																	UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190, 0.35,0.9);
																	auStack_330._8_8_ = UStack_190.m_GradientMin;
																	auStack_330._0_8_ = UStack_190._0_8_;
																	auStack_330._24_4_ = UStack_190.m_ColorMin.r;
																	auStack_330._28_4_ = UStack_190.m_ColorMin.g;
																	auStack_330._16_8_ = UStack_190.m_GradientMax;
																	UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_98, auStack_330);
																	UStack_190.m_ColorMin.r = 0.0;
																	UStack_190.m_ColorMin.g = 0.0;
																	UStack_190.m_GradientMax = 0x0;
																	UStack_190.m_GradientMin = 0x0;
																	UStack_190.m_Mode = 0;
																	UStack_190._4_4_ = 0;
																	UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190, 7.0,17.0);
																	auStack_350._8_8_ = UStack_190.m_GradientMin;
																	auStack_350._0_8_ = UStack_190._0_8_;
																	auStack_350._24_4_ = UStack_190.m_ColorMin.r;
																	auStack_350._28_4_ = UStack_190.m_ColorMin.g;
																	auStack_350._16_8_ = UStack_190.m_GradientMax;
																	UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_98, auStack_350);
																	UStack_190.m_ColorMin.r = 0.0;
																	UStack_190.m_ColorMin.g = 0.0;
																	UStack_190.m_GradientMax = 0x0;
																	UStack_190.m_GradientMin = 0x0;
																	UStack_190.m_Mode = 0;
																	UStack_190._4_4_ = 0;
																	UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_190, 0.03,0.07);
																	auStack_370._8_8_ = UStack_190.m_GradientMin;
																	auStack_370._0_8_ = UStack_190._0_8_;
																	auStack_370._24_4_ = UStack_190.m_ColorMin.r;
																	auStack_370._28_4_ = UStack_190.m_ColorMin.g;
																	auStack_370._16_8_ = UStack_190.m_GradientMax;
																	UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_98, auStack_370);
																	UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_190, 1.4);
																	auStack_390._8_8_ = UStack_190.m_GradientMin;
																	auStack_390._0_8_ = UStack_190._0_8_;
																	auStack_390._24_4_ = UStack_190.m_ColorMin.r;
																	auStack_390._28_4_ = UStack_190.m_ColorMin.g;
																	auStack_390._16_8_ = UStack_190.m_GradientMax;
																	UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_98, auStack_390);
																	UStack_190.m_ColorMax.r = 0.0;
																	UStack_190.m_ColorMax.g = 0.0;
																	UStack_190.m_ColorMin.b = 0.0;
																	UStack_190.m_ColorMin.a = 0.0;
																	UStack_190.m_ColorMin.r = 0.0;
																	UStack_190.m_ColorMin.g = 0.0;
																	UStack_190.m_GradientMax = 0x0;
																	UStack_190.m_GradientMin = 0x0;
																	UStack_190.m_Mode = 0;
																	UStack_190._4_4_ = 0;
																	UStack_190.m_ColorMax.b = 0.0;
																	UStack_190.m_ColorMax.a = 0.0;
																	min.b = 0.45;
																	min.a = 1.0;
																	min.r = 1.0;
																	min.g = 0.8;
																	max.b = 0.15;
																	max.a = 1.0;
																	max.r = 1.0;
																	max.g = 0.5;
																	UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_190,min,max);
																	pMVar13 = 0x0;
																	UStack_3d0.m_GradientMin = UStack_190.m_GradientMin;
																	UStack_3d0.m_Mode = UStack_190.m_Mode;
																	UStack_3d0._4_4_ = UStack_190._4_4_;
																	UStack_3d0.m_ColorMin.r = UStack_190.m_ColorMin.r;
																	UStack_3d0.m_ColorMin.g = UStack_190.m_ColorMin.g;
																	UStack_3d0.m_GradientMax = UStack_190.m_GradientMax;
																	UStack_3d0.m_ColorMax.r = UStack_190.m_ColorMax.r;
																	UStack_3d0.m_ColorMax.g = UStack_190.m_ColorMax.g;
																	UStack_3d0.m_ColorMin.b = UStack_190.m_ColorMin.b;
																	UStack_3d0.m_ColorMin.a = UStack_190.m_ColorMin.a;
																	UStack_3d0.m_ColorMax.b = UStack_190.m_ColorMax.b;
																	UStack_3d0.m_ColorMax.a = UStack_190.m_ColorMax.a;
																	UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_98,&UStack_3d0);
																	Wardraft_Effects_FxUtil.Burst(*ppUVar15,0x1e,pMVar13);
																	if (*ppUVar15 != null) {
																		UStack_a0 = UnityEngine_ParticleSystem.get_shape(*ppUVar15);
																		pMVar13 = 0x0;
																		UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_a0,2);
																		UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_a0,0.2);
																		UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_a0,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
																		if ((*ppUVar15 != null) && (__this_00 =  UnityEngine_Component.GetComponent<object>(*ppUVar15, 

																										Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__), __this_00 != null)) {
																			UnityEngine_ParticleSystemRenderer.set_velocityScale(__this_00,0.03);
																			UnityEngine_ParticleSystemRenderer.set_lengthScale(__this_00,2.0);
																			pUVar6 = pWVar5.sparks;
																			end_01.b = 0.1;
																			end_01.a = 0.0;
																			end_01.r = 1.0;
																			end_01.g = 0.3;
																			start_01.b = 1.0;
																			start_01.a = 1.0;
																			start_01.r = 1.0;
																			start_01.g = 1.0;
																			mid_01.b = 0.6;
																			mid_01.a = 1.0;
																			mid_01.r = 1.0;
																			mid_01.g = 0.8;
																			Wardraft_Effects_FxUtil.Fade(&UStack_410,start_01,mid_01,end_01,0.5,method_02);
																			pUStack_448 = UStack_410.m_GradientMin;
																			auStack_470._32_8_ = UStack_410._0_8_;
																			UStack_438.r = UStack_410.m_ColorMin.r;
																			UStack_438.g = UStack_410.m_ColorMin.g;
																			pUStack_440 = UStack_410.m_GradientMax;
																			UStack_428.r = UStack_410.m_ColorMax.r;
																			UStack_428.g = UStack_410.m_ColorMax.g;
																			UStack_438.b = UStack_410.m_ColorMin.b;
																			UStack_438.a = UStack_410.m_ColorMin.a;
																			UStack_428.b = UStack_410.m_ColorMax.b;
																			UStack_428.a = UStack_410.m_ColorMax.a;
																			Wardraft_Effects_FxUtil.ColorOverLife(pUVar6,(auStack_470 + 0x20),pMVar13);
																			pUVar6 = Wardraft_Effects_FxUtil.System(pUVar4,"Dust", pWVar3.smokeMaterial,0xc,0,in_x5);
																			ppUVar15 = &pWVar5.dust;
																			*ppUVar15 = pUVar6;
																			func_0x026009b8(ppUVar15,pUVar6);
																			if (*ppUVar15 != null) {
																				UStack_98 = UnityEngine_ParticleSystem.get_main(*ppUVar15);
																				UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_98,1.0);
																				UStack_410.m_GradientMin = 0x0;
																				UStack_410.m_Mode = 0;
																				UStack_410._4_4_ = 0;
																				UStack_410.m_ColorMin.r = 0.0;
																				UStack_410.m_ColorMin.g = 0.0;
																				UStack_410.m_GradientMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor( &UStack_410,1.3,2.3);
																				auStack_470._8_8_ = UStack_410.m_GradientMin;
																				auStack_470._0_8_ = UStack_410._0_8_;
																				auStack_470._24_4_ = UStack_410.m_ColorMin.r;
																				auStack_470._28_4_ = UStack_410.m_ColorMin.g;
																				auStack_470._16_8_ = UStack_410.m_GradientMax;
																				UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_98,  auStack_470);
																				UStack_410.m_GradientMin = 0x0;
																				UStack_410.m_Mode = 0;
																				UStack_410._4_4_ = 0;
																				UStack_410.m_ColorMin.r = 0.0;
																				UStack_410.m_ColorMin.g = 0.0;
																				UStack_410.m_GradientMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor( &UStack_410,4.0,7.0);
																				auStack_490._8_8_ = UStack_410.m_GradientMin;
																				auStack_490._0_8_ = UStack_410._0_8_;
																				auStack_490._24_4_ = UStack_410.m_ColorMin.r;
																				auStack_490._28_4_ = UStack_410.m_ColorMin.g;
																				auStack_490._16_8_ = UStack_410.m_GradientMax;
																				UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_98,  auStack_490);
																				UStack_410.m_GradientMin = 0x0;
																				UStack_410.m_Mode = 0;
																				UStack_410._4_4_ = 0;
																				UStack_410.m_ColorMin.r = 0.0;
																				UStack_410.m_ColorMin.g = 0.0;
																				UStack_410.m_GradientMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor( &UStack_410,0.9,1.7);
																				auStack_4b0._8_8_ = UStack_410.m_GradientMin;
																				auStack_4b0._0_8_ = UStack_410._0_8_;
																				auStack_4b0._24_4_ = UStack_410.m_ColorMin.r;
																				auStack_4b0._28_4_ = UStack_410.m_ColorMin.g;
																				auStack_4b0._16_8_ = UStack_410.m_GradientMax;
																				UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_98,  auStack_4b0);
																				UStack_410.m_GradientMin = 0x0;
																				UStack_410.m_Mode = 0;
																				UStack_410._4_4_ = 0;
																				UStack_410.m_ColorMin.r = 0.0;
																				UStack_410.m_ColorMin.g = 0.0;
																				UStack_410.m_GradientMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor( &UStack_410,0.0,6.28);
																				auStack_4d0._8_8_ = UStack_410.m_GradientMin;
																				auStack_4d0._0_8_ = UStack_410._0_8_;
																				auStack_4d0._24_4_ = UStack_410.m_ColorMin.r;
																				auStack_4d0._28_4_ = UStack_410.m_ColorMin.g;
																				auStack_4d0._16_8_ = UStack_410.m_GradientMax;
																				UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_98,  auStack_4d0);
																				UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit( &UStack_410,0.05);
																				pMVar13 = 0x0;
																				auStack_4f0._8_8_ = UStack_410.m_GradientMin;
																				auStack_4f0._0_8_ = UStack_410._0_8_;
																				auStack_4f0._24_4_ = UStack_410.m_ColorMin.r;
																				auStack_4f0._28_4_ = UStack_410.m_ColorMin.g;
																				auStack_4f0._16_8_ = UStack_410.m_GradientMax;
																				UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_98,  auStack_4f0);
																				Wardraft_Effects_FxUtil.Burst(*ppUVar15,0xc,pMVar13);
																				if (*ppUVar15 != null) {
																					UStack_a0 = UnityEngine_ParticleSystem.get_shape(*ppUVar15);
																					pMVar13 = 0x0;
																					UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_a0,10);
																					UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_a0,0.4);
																					UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_a0, (UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
																					pUVar6 = *ppUVar15;
																					end_02.b = 0.76;
																					end_02.a = 0.0;
																					end_02.r = 0.7;
																					end_02.g = 0.72;
																					start_02.b = 0.84;
																					start_02.a = 0.6;
																					start_02.r = 0.78;
																					start_02.g = 0.8;
																					mid_02.b = 0.76;
																					mid_02.a = 0.35;
																					mid_02.r = 0.7;
																					mid_02.g = 0.72;
																					Wardraft_Effects_FxUtil.Fade(&UStack_410,start_02,mid_02,end_02,0.4,method_03);
																					pUStack_528 = UStack_410.m_GradientMin;
																					auStack_550._32_8_ = UStack_410._0_8_;
																					UStack_518.r = UStack_410.m_ColorMin.r;
																					UStack_518.g = UStack_410.m_ColorMin.g;
																					pUStack_520 = UStack_410.m_GradientMax;
																					UStack_508.r = UStack_410.m_ColorMax.r;
																					UStack_508.g = UStack_410.m_ColorMax.g;
																					UStack_518.b = UStack_410.m_ColorMin.b;
																					UStack_518.a = UStack_410.m_ColorMin.a;
																					UStack_508.b = UStack_410.m_ColorMax.b;
																					UStack_508.a = UStack_410.m_ColorMax.a;
																					Wardraft_Effects_FxUtil.ColorOverLife(pUVar6, (auStack_550 + 0x20),pMVar13);
																					pUVar6 = *ppUVar15;
																					auVar18 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,2);
																					pUVar7 = auVar18._0_8_;
																					if (pUVar7 != null) {
																						iVar2 = (int)pUVar7.Length;
																						if ((iVar2 == 0) || (pUVar7[0].x = 0.0, pUVar7[0].y = 0.6, iVar2 == 1)) goto LAB_0288d82c;
																						pUVar7[1].x = 1.0;
																						pUVar7[1].y = 2.0;
																						Wardraft_Effects_FxUtil.Curve( &UStack_410,pUVar7,auVar18._8_8_);
																						auStack_550._8_8_ = UStack_410.m_GradientMin;
																						auStack_550._0_8_ = UStack_410._0_8_;
																						auStack_550._24_4_ = UStack_410.m_ColorMin.r;
																						auStack_550._28_4_ = UStack_410.m_ColorMin.g;
																						auStack_550._16_8_ = UStack_410.m_GradientMax;
																						Wardraft_Effects_FxUtil.SizeOverLife(pUVar6, auStack_550,pMVar13);
																						if (*ppUVar15 != null) {
																							UStack_a8 = UnityEngine_ParticleSystem.get_limitVelocityOverLifetime(*ppUVar15);
																							UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_enabled(&UStack_a8,true);
																							UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit( &UStack_410,3.0);
																							auStack_570._8_8_ = UStack_410.m_GradientMin;
																							auStack_570._0_8_ = UStack_410._0_8_;
																							auStack_570._24_4_ = UStack_410.m_ColorMin.r;
																							auStack_570._28_4_ = UStack_410.m_ColorMin.g;
																							auStack_570._16_8_ = UStack_410.m_GradientMax;
																							UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_drag(&UStack_a8,  auStack_570);
																							pUVar8 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																							UnityEngine_GameObject.ctor(pUVar8,"Flash");
																							if ((pUVar8 != null) && (pUVar9 = UnityEngine_GameObject.get_transform(pUVar8), pUVar9 != null)) {
																								pMVar13 = 0x0;
																								UnityEngine_Transform.SetParent(pUVar9,pUVar4,false);
																								pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
																								if (pUVar9 != null) {
																									pUVar14 = UnityEngine_Vector3_TypeInfo. static_fields;
																									value.z = (pUVar14.upVector).z * 0.6;
																									value.y = (pUVar14.upVector).y * 0.6;
																									value.x = (pUVar14.upVector).x * 0.6;
																									UnityEngine_Transform.set_localPosition(pUVar9,value);
																									pUVar10 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar8,

																										Method_UnityEngine_GameObject_AddComponent<Light>__);
																									ppUVar16 = &pWVar5.flash;
																									*ppUVar16 = pUVar10;
																									func_0x026009b8(ppUVar16,pUVar10);
																									if (*ppUVar16 != null) {
																										UnityEngine_Light.set_type(*ppUVar16,2);
																										if (*ppUVar16 != null) {
																											UnityEngine_Light.set_color(*ppUVar16,pWVar3.flashColor);
																											if (*ppUVar16 != null) {
																												UnityEngine_Light.set_range(*ppUVar16,pWVar3.flashRange);
																												if (*ppUVar16 != null) {
																													UnityEngine_Light.set_shadows(*ppUVar16,0);
																													if (*ppUVar16 != null)
																													{
																														UnityEngine_Light.set_renderMode(*ppUVar16,1);
																														if (*ppUVar16 != null) {
																															UnityEngine_Behaviour.set_enabled( *ppUVar16,false);
																															pUVar11 = Wardraft_Effects_FxUtil.Audio(pUVar4, "Blast",false,pMVar13);
																										ppUVar17 = &pWVar5._near_;
																										*ppUVar17 = pUVar11;
																										func_0x026009b8(ppUVar17,pUVar11);
																										if ((*ppUVar17 != null) && (pUVar8 = UnityEngine_Component.get_gameObject(*ppUVar17), pUVar8 != null)) {
																											pUVar12 = 

																										UnityEngine_GameObject.AddComponent<object>(pUVar8,

																										Method_UnityEngine_GameObject_AddComponent<AudioLowPassFilter>__);
																										pWVar5.nearFilter = pUVar12;
																										func_0x026009b8();
																										pUVar11 = Wardraft_Effects_FxUtil.Audio(pUVar4,"FarBoom", false,pMVar13);
																										pWVar5._far_ = pUVar11;
																										func_0x026009b8(&pWVar5._far_,pUVar11);
																										pUVar11 = pWVar5._near_;
																										if ((Wardraft_Audio_AudioMix_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Audio_AudioMix.Route(pUVar11,4);
																										Wardraft_Audio_AudioMix.Route(pWVar5._far_,0);
																										Wardraft_Audio_AudioMix.ApplyRolloff(pWVar5._near_,pWVar3.explosionRolloff);
																										Wardraft_Audio_AudioMix.ApplyRolloff(pWVar5._far_, pWVar3.explosionFarRolloff);
																										UnityEngine_GameObject.SetActive(this,false);
																										return pWVar5;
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
															goto LAB_0288d828;
														}
													}
													goto LAB_0288d82c;
												}
											}
										}
										goto LAB_0288d828;
									}
								}
							}
		LAB_0288d82c:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_0288d828:
		ThrowNullReferenceException();
	}

	public void Play(Vector3 position)
	{
		bool bVar1;
		int key;
		uint uVar2;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		long lVar5;
		UnityEngine_Camera_o *x;
		undefined8 uVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		UnityEngine_AudioSource_o *pUVar8;
		UnityEngine_AudioClip_o *x_00;
		UnityEngine_ParticleSystem_o *__this_01;
		long lVar9;
		UnityEngine_AudioClip_array *pUVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;

		pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get();
		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			UnityEngine_GameObject.SetActive(__this_00,true);
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,UnityEngine_Quaternion.identityQuaternion);
				fVar11 = UnityEngine_Time.get_time();
				this.startedAt = fVar11;
				lVar5 = func_0x02600adc(UnityEngine_ParticleSystem___TypeInfo,4);
				if (lVar5 != 0) {
					if (*(int *)(lVar5 + 0x18) != 0) {
						*(undefined8 *)(lVar5 + 0x20) = this.fireball;
						func_0x026009b8((undefined8 *)(lVar5 + 0x20));
						if (1 < *(uint *)(lVar5 + 0x18)) {
							*(undefined8 *)(lVar5 + 0x28) = this.smoke;
							func_0x026009b8((undefined8 *)(lVar5 + 0x28));
							if (2 < *(uint *)(lVar5 + 0x18)) {
								*(undefined8 *)(lVar5 + 0x30) = this.sparks;
								func_0x026009b8((undefined8 *)(lVar5 + 0x30));
								if (3 < *(uint *)(lVar5 + 0x18)) {
									*(undefined8 *)(lVar5 + 0x38) = this.dust;
									func_0x026009b8((undefined8 *)(lVar5 + 0x38));
									uVar6 = *(undefined8 *)(lVar5 + 0x18);
									if (0 < (int)uVar6) {
										lVar9 = 0;
										do {
											if ((uint)uVar6 <= (uint)lVar9) goto LAB_0288de60;
											__this_01 = *(UnityEngine_ParticleSystem_o **)(lVar5 + 0x20 + lVar9 * 8);
											if (__this_01 == null) goto LAB_0288de5c;
											UnityEngine_ParticleSystem.Clear(__this_01,true);
											UnityEngine_ParticleSystem.Play(__this_01,true);
											uVar6 = *(undefined8 *)(lVar5 + 0x18);
											lVar9 = lVar9 + 1;
										} while ((int)lVar9 < (int)uVar6);
									}
									if (((this.flash != null) && (UnityEngine_Behaviour.set_enabled(this.flash,true), pWVar3 != null)) && (this.flash != null)) {
										UnityEngine_Light.set_intensity(this.flash,pWVar3.flashIntensity);
										key = UnityEngine_Object.GetInstanceID(this);
										pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar11 = (pUVar7.upVector).x;
										fVar12 = (pUVar7.upVector).y;
										fVar13 = (pUVar7.upVector).z;
										if ((Wardraft_Effects_SmokeOcclusion_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UVar14.y = position.y + fVar12 * 1.8;
										UVar14.x = position.x + fVar11 * 1.8;
										UVar14.z = position.z + fVar13 * 1.8;
										Wardraft_Effects_SmokeOcclusion.Set(key,UVar14,2.6,4.0);
										x = UnityEngine_Camera.get_main();
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar1 = UnityEngine_Object.op_Inequality(x,null);
										fVar11 = 0.0;
										if (bVar1) {
											if ((x == null) || (pUVar4 = UnityEngine_Component.get_transform(x), pUVar4 == null)) goto LAB_0288de5c;
											UVar14 = UnityEngine_Transform.get_position(pUVar4);
											fVar13 = UVar14.x - position.x;
											fVar12 = UVar14.y - position.y;
											fVar11 = UVar14.z - position.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar11 = SQRT(fVar11 * fVar11 + fVar13 * fVar13 + fVar12 * fVar12);
										}
										fVar12 = fVar11 / 160.0;
										if (fVar11 / 160.0 < 0.0) {
											fVar12 = 0.0;
										}
										if (this.nearFilter != null) {
											if (fVar12 <= 0.0) {
												fVar12 = 0.0;
											}
											UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.nearFilter,fVar12 * -20200.0 + 22000.0);
											pUVar10 = pWVar3.explosionNear;
											if ((pUVar10 != null) && (pUVar10.Length != 0)) {
												pUVar8 = this._near_;
												uVar2 = UnityEngine_Random.Range(0,(int)pUVar10.Length);
												if ((uint)pUVar10.Length <= uVar2) goto LAB_0288de60;
												if (pUVar8 == null) goto LAB_0288de5c;
												UnityEngine_AudioSource.set_clip(pUVar8,pUVar10[(int)uVar2]);
												if (this._near_ == null) goto LAB_0288de5c;
												UnityEngine_AudioSource.set_volume(this._near_,pWVar3.explosionVolume);
												pUVar8 = this._near_;
												fVar11 = UnityEngine_Random.Range(0.94,1.04);
												if (pUVar8 == null) goto LAB_0288de5c;
												UnityEngine_AudioSource.set_pitch(pUVar8,fVar11);
												if (this._near_ == null) goto LAB_0288de5c;
												UnityEngine_AudioSource.Play(this._near_);
											}
											x_00 = pWVar3.explosionFar;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
											if (!bVar1) {
												return;
											}
											if (this._far_ != null) {
												UnityEngine_AudioSource.set_clip(this._far_,pWVar3.explosionFar);
												if (this._far_ != null) {
													UnityEngine_AudioSource.set_volume(this._far_,pWVar3.explosionFarVolume);
													pUVar8 = this._far_;
													fVar11 = UnityEngine_Random.Range(0.95,1.03);
													if (pUVar8 != null) {
														UnityEngine_AudioSource.set_pitch(pUVar8,fVar11);
														pUVar8 = this._far_;
														if (pUVar8 != null) {
															if (pcRam0000000005e19728 == (code *)0x0) {
																pcRam0000000005e19728 = (code *)func_0x026009d0(&UNK_01168f44 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
															}
															(*pcRam0000000005e19728)(pUVar8,0);
															return;
														}
													}
												}
											}
										}
									}
									goto LAB_0288de5c;
								}
							}
						}
					}
		LAB_0288de60:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_0288de5c:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;
		UnityEngine_Light_o *__this_00;
		UnityEngine_GameObject_o *pUVar3;
		float fVar4;
		float fVar5;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.Get();
		fVar4 = UnityEngine_Time.get_time();
		if (this.flash != null) {
			fVar4 = fVar4 - this.startedAt;
			bVar1 = UnityEngine_Behaviour.get_enabled(this.flash);
			if (bVar1) {
				if (pWVar2 == null) goto LAB_0288df40;
				__this_00 = this.flash;
				fVar5 = pWVar2.flashSeconds;
				if (pWVar2.flashSeconds <= 0.01) {
					fVar5 = 0.01;
				}
				fVar5 = 1.0 - fVar4 / fVar5;
				if (fVar5 <= 0.0) {
					if (__this_00 == null) goto LAB_0288df40;
					UnityEngine_Behaviour.set_enabled(__this_00,false);
				}
				else {
					if (__this_00 == null) goto LAB_0288df40;
					UnityEngine_Light.set_intensity(__this_00,fVar5 * fVar5 * pWVar2.flashIntensity);
				}
			}
			if (fVar4 <= 7.0) {
				return;
			}
			pUVar3 = UnityEngine_Component.get_gameObject(this);
			if (pUVar3 != null) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar3,0);
				return;
			}
		}
		LAB_0288df40:
		ThrowNullReferenceException();
	}

	public int get_ParticleCount()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;

		if (this.fireball != null) {
			iVar1 = UnityEngine_ParticleSystem.get_particleCount(this.fireball);
			if (this.smoke != null) {
				iVar2 = UnityEngine_ParticleSystem.get_particleCount(this.smoke);
				if (this.sparks != null) {
					iVar3 = UnityEngine_ParticleSystem.get_particleCount(this.sparks);
					if (this.dust != null) {
						iVar4 = UnityEngine_ParticleSystem.get_particleCount(this.dust);
						return iVar2 + iVar1 + iVar3 + iVar4;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_LightOn()
	{
		bool bVar1;
		undefined1 uVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Light_o *pUVar3;

		pUVar3 = this.flash;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.flash;
			if (pUVar3 != null) {
				if (pcRam0000000005e1ad20 == (code *)0x0) {
					pcRam0000000005e1ad20 = (code *)func_0x026009d0(&UNK_011614c8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				uVar2 = (*pcRam0000000005e1ad20)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public void .ctor()
	{
		this.startedAt = -100.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

