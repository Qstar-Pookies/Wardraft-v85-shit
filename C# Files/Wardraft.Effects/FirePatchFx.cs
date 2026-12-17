// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public class FirePatchFx : MonoBehaviour // TypeDefIndex: 720
{
	// Fields
	private ParticleSystem flames; // 0x20
	private ParticleSystem smoke; // 0x28
	private ParticleSystem embers; // 0x30
	private AudioSource crackle; // 0x38
	private float radius; // 0x40
	[CompilerGenerated]
	private bool <InUse>k__BackingField; // 0x44
	private const float FlameRate = 26;
	private const float SmokeRate = 5;
	private const float EmberRate = 9;

	// Properties
	public bool InUse { get; set; }
	public int ParticleCount { get; }
	public int FlameParticles { get; }
	public float FlameRateNow { get; }

	// Methods

	[CompilerGenerated]
	public bool get_InUse()
	{
		return this._InUse_k__BackingField;
	}

	[CompilerGenerated]
	public void set_InUse(bool value)
	{
		this._InUse_k__BackingField = value;
		return;
	}

	public static FirePatchFx Create(Transform parent)
	{
		uint uVar1;
		int iVar2;
		UnityEngine_Color_o end;
		UnityEngine_Color_o end_00;
		UnityEngine_Color_o end_01;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Effects_FirePatchFx_o *pWVar5;
		UnityEngine_ParticleSystem_o *pUVar6;
		MethodInfo *method_00;
		UnityEngine_Vector2_array *pUVar7;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_AudioSource_o *pUVar8;
		MethodInfo *pMVar9;
		MethodInfo *method_03;
		MethodInfo *in_x5;
		UnityEngine_AudioSource_o **ppUVar10;
		UnityEngine_ParticleSystem_o **ppUVar11;
		UnityEngine_Color_o start;
		UnityEngine_Color_o start_00;
		UnityEngine_Color_o min;
		UnityEngine_Color_o start_01;
		undefined1 auVar12 [16];
		UnityEngine_Color_o mid;
		UnityEngine_Color_o mid_00;
		UnityEngine_Color_o max;
		UnityEngine_Color_o mid_01;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_520;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_4e0;
		undefined1 auStack_4a0 [32];
		undefined1 auStack_480 [32];
		undefined1 auStack_460 [32];
		undefined1 auStack_440 [40];
		UnityEngine_Gradient_o *pUStack_418;
		UnityEngine_Gradient_o *pUStack_410;
		UnityEngine_Color_o UStack_408;
		UnityEngine_Color_o UStack_3f8;
		undefined1 auStack_3e0 [32];
		undefined1 auStack_3c0 [32];
		undefined1 auStack_3a0 [32];
		undefined1 auStack_380 [40];
		UnityEngine_Gradient_o *pUStack_358;
		UnityEngine_Gradient_o *pUStack_350;
		UnityEngine_Color_o UStack_348;
		UnityEngine_Color_o UStack_338;
		undefined1 auStack_320 [32];
		undefined1 auStack_300 [32];
		undefined1 auStack_2e0 [32];
		undefined1 auStack_2c0 [32];
		undefined1 auStack_2a0 [32];
		undefined1 auStack_280 [32];
		undefined1 auStack_260 [32];
		undefined1 auStack_240 [40];
		UnityEngine_Gradient_o *pUStack_218;
		UnityEngine_Gradient_o *pUStack_210;
		UnityEngine_Color_o UStack_208;
		UnityEngine_Color_o UStack_1f8;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_1e0;
		undefined1 auStack_1a0 [32];
		undefined1 auStack_180 [32];
		undefined1 auStack_160 [32];
		undefined1 auStack_140 [32];
		undefined1 auStack_120 [32];
		undefined1 auStack_100 [32];
		undefined1 auStack_e0 [32];
		undefined1 auStack_c0 [40];
		UnityEngine_ParticleSystem_NoiseModule_o UStack_98;
		UnityEngine_ParticleSystem_VelocityOverLifetimeModule_o UStack_90;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_88;
		UnityEngine_ParticleSystem_MainModule_o UStack_48;

		UStack_88.m_ParticleSystem = 0x0;
		UStack_90.m_ParticleSystem = 0x0;
		UStack_98.m_ParticleSystem = 0x0;
		pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get();
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"FirePatchFx");
		if ((this != null) && (pUVar4 = UnityEngine_GameObject.get_transform(this), pUVar4 != null)) {
			UnityEngine_Transform.SetParent(pUVar4,parent,false);
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<FirePatchFx>__);
			pUVar4 = UnityEngine_GameObject.get_transform(this);
			if ((pWVar3 != null) && (pUVar6 = Wardraft_Effects_FxUtil.System(pUVar4,"Flames",pWVar3.flameMaterial,0x28,0,in_x5), pWVar5 != null)) {
				ppUVar11 = &pWVar5.flames;
				*ppUVar11 = pUVar6;
				func_0x026009b8(ppUVar11,pUVar6);
				if (*ppUVar11 != null) {
					UStack_48 = UnityEngine_ParticleSystem.get_main(*ppUVar11);
					UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_48,true);
					UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_48,5.0);
					UStack_1e0.m_GradientMin = 0x0;
					UStack_1e0.m_Mode = 0;
					UStack_1e0._4_4_ = 0;
					UStack_1e0.m_ColorMin.r = 0.0;
					UStack_1e0.m_ColorMin.g = 0.0;
					UStack_1e0.m_GradientMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,0.55,1.05);
					auStack_c0._8_8_ = UStack_1e0.m_GradientMin;
					auStack_c0._0_8_ = UStack_1e0._0_8_;
					auStack_c0._24_4_ = UStack_1e0.m_ColorMin.r;
					auStack_c0._28_4_ = UStack_1e0.m_ColorMin.g;
					auStack_c0._16_8_ = UStack_1e0.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_48,auStack_c0);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1e0,0.0);
					auStack_e0._8_8_ = UStack_1e0.m_GradientMin;
					auStack_e0._0_8_ = UStack_1e0._0_8_;
					auStack_e0._24_4_ = UStack_1e0.m_ColorMin.r;
					auStack_e0._28_4_ = UStack_1e0.m_ColorMin.g;
					auStack_e0._16_8_ = UStack_1e0.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_48,auStack_e0);
					UStack_1e0.m_GradientMin = 0x0;
					UStack_1e0.m_Mode = 0;
					UStack_1e0._4_4_ = 0;
					UStack_1e0.m_ColorMin.r = 0.0;
					UStack_1e0.m_ColorMin.g = 0.0;
					UStack_1e0.m_GradientMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,0.55,1.25);
					auStack_100._8_8_ = UStack_1e0.m_GradientMin;
					auStack_100._0_8_ = UStack_1e0._0_8_;
					auStack_100._24_4_ = UStack_1e0.m_ColorMin.r;
					auStack_100._28_4_ = UStack_1e0.m_ColorMin.g;
					auStack_100._16_8_ = UStack_1e0.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_48,auStack_100);
					UStack_1e0.m_GradientMin = 0x0;
					UStack_1e0.m_Mode = 0;
					UStack_1e0._4_4_ = 0;
					UStack_1e0.m_ColorMin.r = 0.0;
					UStack_1e0.m_ColorMin.g = 0.0;
					UStack_1e0.m_GradientMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,-0.4,0.4);
					auStack_120._8_8_ = UStack_1e0.m_GradientMin;
					auStack_120._0_8_ = UStack_1e0._0_8_;
					auStack_120._24_4_ = UStack_1e0.m_ColorMin.r;
					auStack_120._28_4_ = UStack_1e0.m_ColorMin.g;
					auStack_120._16_8_ = UStack_1e0.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_48,auStack_120);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1e0,-0.12);
					auStack_140._8_8_ = UStack_1e0.m_GradientMin;
					auStack_140._0_8_ = UStack_1e0._0_8_;
					auStack_140._24_4_ = UStack_1e0.m_ColorMin.r;
					auStack_140._28_4_ = UStack_1e0.m_ColorMin.g;
					auStack_140._16_8_ = UStack_1e0.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_48,auStack_140);
					if (*ppUVar11 != null) {
						UStack_88 = UnityEngine_ParticleSystem.get_shape(*ppUVar11);
						UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_88,10);
						UnityEngine_ParticleSystem_ShapeModule.set_radiusThickness(&UStack_88,1.0);
						UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_88,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
						if (*ppUVar11 != null) {
							UStack_90 = UnityEngine_ParticleSystem.get_velocityOverLifetime(*ppUVar11);
							UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_enabled(&UStack_90,true);
							UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_space(&UStack_90,1);
							UStack_1e0.m_GradientMin = 0x0;
							UStack_1e0.m_Mode = 0;
							UStack_1e0._4_4_ = 0;
							UStack_1e0.m_ColorMin.r = 0.0;
							UStack_1e0.m_ColorMin.g = 0.0;
							UStack_1e0.m_GradientMax = 0x0;
							UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,-0.15,0.15);
							auStack_160._8_8_ = UStack_1e0.m_GradientMin;
							auStack_160._0_8_ = UStack_1e0._0_8_;
							auStack_160._24_4_ = UStack_1e0.m_ColorMin.r;
							auStack_160._28_4_ = UStack_1e0.m_ColorMin.g;
							auStack_160._16_8_ = UStack_1e0.m_GradientMax;
							UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_x(&UStack_90,auStack_160);
							UStack_1e0.m_GradientMin = 0x0;
							UStack_1e0.m_Mode = 0;
							UStack_1e0._4_4_ = 0;
							UStack_1e0.m_ColorMin.r = 0.0;
							UStack_1e0.m_ColorMin.g = 0.0;
							UStack_1e0.m_GradientMax = 0x0;
							UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,0.6,1.5);
							auStack_180._8_8_ = UStack_1e0.m_GradientMin;
							auStack_180._0_8_ = UStack_1e0._0_8_;
							auStack_180._24_4_ = UStack_1e0.m_ColorMin.r;
							auStack_180._28_4_ = UStack_1e0.m_ColorMin.g;
							auStack_180._16_8_ = UStack_1e0.m_GradientMax;
							UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_y(&UStack_90,auStack_180);
							UStack_1e0.m_GradientMin = 0x0;
							UStack_1e0.m_Mode = 0;
							UStack_1e0._4_4_ = 0;
							UStack_1e0.m_ColorMin.r = 0.0;
							UStack_1e0.m_ColorMin.g = 0.0;
							UStack_1e0.m_GradientMax = 0x0;
							UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,-0.15,0.15);
							pMVar9 = 0x0;
							auStack_1a0._8_8_ = UStack_1e0.m_GradientMin;
							auStack_1a0._0_8_ = UStack_1e0._0_8_;
							auStack_1a0._24_4_ = UStack_1e0.m_ColorMin.r;
							auStack_1a0._28_4_ = UStack_1e0.m_ColorMin.g;
							auStack_1a0._16_8_ = UStack_1e0.m_GradientMax;
							UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_z(&UStack_90,auStack_1a0);
							pUVar6 = *ppUVar11;
							end.b = 0.03;
							end.a = 0.0;
							end.r = 0.6;
							end.g = 0.1;
							start.b = 0.45;
							start.a = 0.95;
							start.r = 1.0;
							start.g = 0.85;
							mid.b = 0.1;
							mid.a = 0.8;
							mid.r = 1.0;
							mid.g = 0.45;
							Wardraft_Effects_FxUtil.Fade(&UStack_1e0,start,mid,end,0.4,method_00);
							pUStack_218 = UStack_1e0.m_GradientMin;
							auStack_240._32_8_ = UStack_1e0._0_8_;
							UStack_208.r = UStack_1e0.m_ColorMin.r;
							UStack_208.g = UStack_1e0.m_ColorMin.g;
							pUStack_210 = UStack_1e0.m_GradientMax;
							UStack_1f8.r = UStack_1e0.m_ColorMax.r;
							UStack_1f8.g = UStack_1e0.m_ColorMax.g;
							UStack_208.b = UStack_1e0.m_ColorMin.b;
							UStack_208.a = UStack_1e0.m_ColorMin.a;
							UStack_1f8.b = UStack_1e0.m_ColorMax.b;
							UStack_1f8.a = UStack_1e0.m_ColorMax.a;
							Wardraft_Effects_FxUtil.ColorOverLife(pUVar6,(auStack_240 + 0x20), pMVar9);
							pUVar6 = *ppUVar11;
							auVar12 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,3);
							pUVar7 = auVar12._0_8_;
							if (pUVar7 != null) {
								uVar1 = (uint)pUVar7.Length;
								if (uVar1 != 0) {
									pUVar7[0].x = 0.0;
									pUVar7[0].y = 0.7;
									if (uVar1 != 1) {
										pUVar7[1].x = 0.25;
										pUVar7[1].y = 1.0;
										if (2 < uVar1) {
											pUVar7[2].x = 1.0;
											pUVar7[2].y = 0.3;
											Wardraft_Effects_FxUtil.Curve(&UStack_1e0,pUVar7, auVar12._8_8_);
											auStack_240._8_8_ = UStack_1e0.m_GradientMin;
											auStack_240._0_8_ = UStack_1e0._0_8_;
											auStack_240._24_4_ = UStack_1e0.m_ColorMin.r;
											auStack_240._28_4_ = UStack_1e0.m_ColorMin.g;
											auStack_240._16_8_ = UStack_1e0.m_GradientMax;
											Wardraft_Effects_FxUtil.SizeOverLife(pUVar6,auStack_240,pMVar9);
											pUVar6 = Wardraft_Effects_FxUtil.System(pUVar4,"Smoke",pWVar3.smokeMaterial,0x18,0, in_x5);
											ppUVar11 = &pWVar5.smoke;
											*ppUVar11 = pUVar6;
											func_0x026009b8(ppUVar11,pUVar6);
											if (*ppUVar11 != null) {
												UStack_48 = UnityEngine_ParticleSystem.get_main(*ppUVar11);
												UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_48,true);
												UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_48,5.0);
												UStack_1e0.m_GradientMin = 0x0;
												UStack_1e0.m_Mode = 0;
												UStack_1e0._4_4_ = 0;
												UStack_1e0.m_ColorMin.r = 0.0;
												UStack_1e0.m_ColorMin.g = 0.0;
												UStack_1e0.m_GradientMax = 0x0;
												UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,3.0,5.0);
												auStack_260._8_8_ = UStack_1e0.m_GradientMin;
												auStack_260._0_8_ = UStack_1e0._0_8_;
												auStack_260._24_4_ = UStack_1e0.m_ColorMin.r;
												auStack_260._28_4_ = UStack_1e0.m_ColorMin.g;
												auStack_260._16_8_ = UStack_1e0.m_GradientMax;
												UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_48,auStack_260);
												UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1e0,0.0);
												auStack_280._8_8_ = UStack_1e0.m_GradientMin;
												auStack_280._0_8_ = UStack_1e0._0_8_;
												auStack_280._24_4_ = UStack_1e0.m_ColorMin.r;
												auStack_280._28_4_ = UStack_1e0.m_ColorMin.g;
												auStack_280._16_8_ = UStack_1e0.m_GradientMax;
												UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_48,auStack_280);
												UStack_1e0.m_GradientMin = 0x0;
												UStack_1e0.m_Mode = 0;
												UStack_1e0._4_4_ = 0;
												UStack_1e0.m_ColorMin.r = 0.0;
												UStack_1e0.m_ColorMin.g = 0.0;
												UStack_1e0.m_GradientMax = 0x0;
												UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,1.3,2.6);
												auStack_2a0._8_8_ = UStack_1e0.m_GradientMin;
												auStack_2a0._0_8_ = UStack_1e0._0_8_;
												auStack_2a0._24_4_ = UStack_1e0.m_ColorMin.r;
												auStack_2a0._28_4_ = UStack_1e0.m_ColorMin.g;
												auStack_2a0._16_8_ = UStack_1e0.m_GradientMax;
												UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_48,auStack_2a0);
												UStack_1e0.m_GradientMin = 0x0;
												UStack_1e0.m_Mode = 0;
												UStack_1e0._4_4_ = 0;
												UStack_1e0.m_ColorMin.r = 0.0;
												UStack_1e0.m_ColorMin.g = 0.0;
												UStack_1e0.m_GradientMax = 0x0;
												UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,0.0,6.28);
												auStack_2c0._8_8_ = UStack_1e0.m_GradientMin;
												auStack_2c0._0_8_ = UStack_1e0._0_8_;
												auStack_2c0._24_4_ = UStack_1e0.m_ColorMin.r;
												auStack_2c0._28_4_ = UStack_1e0.m_ColorMin.g;
												auStack_2c0._16_8_ = UStack_1e0.m_GradientMax;
												UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_48,auStack_2c0);
												if (*ppUVar11 != null) {
													UStack_88 = UnityEngine_ParticleSystem.get_shape(*ppUVar11);
													UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_88,10);
													UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_88,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
													if (*ppUVar11 != null) {
														UStack_90 = UnityEngine_ParticleSystem.get_velocityOverLifetime(*ppUVar11);
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_enabled(&UStack_90,true);
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_space(&UStack_90,1);
														UStack_1e0.m_GradientMin = 0x0;
														UStack_1e0.m_Mode = 0;
														UStack_1e0._4_4_ = 0;
														UStack_1e0.m_ColorMin.r = 0.0;
														UStack_1e0.m_ColorMin.g = 0.0;
														UStack_1e0.m_GradientMax = 0x0;
														UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,-0.2, 0.25);
														auStack_2e0._8_8_ = UStack_1e0.m_GradientMin;
														auStack_2e0._0_8_ = UStack_1e0._0_8_;
														auStack_2e0._24_4_ = UStack_1e0.m_ColorMin.r;
														auStack_2e0._28_4_ = UStack_1e0.m_ColorMin.g;
														auStack_2e0._16_8_ = UStack_1e0.m_GradientMax;
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_x(&UStack_90, auStack_2e0);
														UStack_1e0.m_GradientMin = 0x0;
														UStack_1e0.m_Mode = 0;
														UStack_1e0._4_4_ = 0;
														UStack_1e0.m_ColorMin.r = 0.0;
														UStack_1e0.m_ColorMin.g = 0.0;
														UStack_1e0.m_GradientMax = 0x0;
														UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,0.6,1.1);
														auStack_300._8_8_ = UStack_1e0.m_GradientMin;
														auStack_300._0_8_ = UStack_1e0._0_8_;
														auStack_300._24_4_ = UStack_1e0.m_ColorMin.r;
														auStack_300._28_4_ = UStack_1e0.m_ColorMin.g;
														auStack_300._16_8_ = UStack_1e0.m_GradientMax;
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_y(&UStack_90, auStack_300);
														UStack_1e0.m_GradientMin = 0x0;
														UStack_1e0.m_Mode = 0;
														UStack_1e0._4_4_ = 0;
														UStack_1e0.m_ColorMin.r = 0.0;
														UStack_1e0.m_ColorMin.g = 0.0;
														UStack_1e0.m_GradientMax = 0x0;
														UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,-0.2, 0.2);
														pMVar9 = 0x0;
														auStack_320._8_8_ = UStack_1e0.m_GradientMin;
														auStack_320._0_8_ = UStack_1e0._0_8_;
														auStack_320._24_4_ = UStack_1e0.m_ColorMin.r;
														auStack_320._28_4_ = UStack_1e0.m_ColorMin.g;
														auStack_320._16_8_ = UStack_1e0.m_GradientMax;
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_z(&UStack_90, auStack_320);
														pUVar6 = *ppUVar11;
														end_00.b = 0.5;
														end_00.a = 0.0;
														end_00.r = 0.45;
														end_00.g = 0.47;
														start_00.b = 0.18;
														start_00.r = 0.2;
														start_00.g = 0.19;
														start_00.a = 0.0;
														mid_00.b = 0.23;
														mid_00.a = 0.5;
														mid_00.r = 0.22;
														mid_00.g = 0.22;
														Wardraft_Effects_FxUtil.Fade(&UStack_1e0,start_00,mid_00,end_00,0.2,method_01);
														pUStack_358 = UStack_1e0.m_GradientMin;
														auStack_380._32_8_ = UStack_1e0._0_8_;
														UStack_348.r = UStack_1e0.m_ColorMin.r;
														UStack_348.g = UStack_1e0.m_ColorMin.g;
														pUStack_350 = UStack_1e0.m_GradientMax;
														UStack_338.r = UStack_1e0.m_ColorMax.r;
														UStack_338.g = UStack_1e0.m_ColorMax.g;
														UStack_348.b = UStack_1e0.m_ColorMin.b;
														UStack_348.a = UStack_1e0.m_ColorMin.a;
														UStack_338.b = UStack_1e0.m_ColorMax.b;
														UStack_338.a = UStack_1e0.m_ColorMax.a;
														Wardraft_Effects_FxUtil.ColorOverLife(pUVar6, (auStack_380 + 0x20),pMVar9);
														pUVar6 = *ppUVar11;
														auVar12 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,2);
														pUVar7 = auVar12._0_8_;
														if (pUVar7 != null) {
															iVar2 = (int)pUVar7.Length;
															if (iVar2 != 0) {
																pUVar7[0].x = 0.0;
																pUVar7[0].y = 0.6;
																if (iVar2 != 1) {
																	pUVar7[1].x = 1.0;
																	pUVar7[1].y = 2.2;
																	Wardraft_Effects_FxUtil.Curve(&UStack_1e0, pUVar7,auVar12._8_8_);
																	auStack_380._8_8_ = UStack_1e0.m_GradientMin;
																	auStack_380._0_8_ = UStack_1e0._0_8_;
																	auStack_380._24_4_ = UStack_1e0.m_ColorMin.r;
																	auStack_380._28_4_ = UStack_1e0.m_ColorMin.g;
																	auStack_380._16_8_ = UStack_1e0.m_GradientMax;
																	Wardraft_Effects_FxUtil.SizeOverLife(pUVar6, auStack_380,pMVar9);
																	pMVar9 = 0x18;
																	pUVar6 = Wardraft_Effects_FxUtil.System(pUVar4,"Embers", pWVar3.sparkMaterial,0x18,0,in_x5);
																	ppUVar11 = &pWVar5.embers;
																	*ppUVar11 = pUVar6;
																	func_0x026009b8(ppUVar11,pUVar6);
																	if (*ppUVar11 != null) {
																		UStack_48 = UnityEngine_ParticleSystem.get_main(*ppUVar11);
																		UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_48,true);
																		UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_48,5.0);
																		UStack_1e0.m_GradientMin = 0x0;
																		UStack_1e0.m_Mode = 0;
																		UStack_1e0._4_4_ = 0;
																		UStack_1e0.m_ColorMin.r = 0.0;
																		UStack_1e0.m_ColorMin.g = 0.0;
																		UStack_1e0.m_GradientMax = 0x0;
																		UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,1.2,2.4);
																		auStack_3a0._8_8_ = UStack_1e0.m_GradientMin;
																		auStack_3a0._0_8_ = UStack_1e0._0_8_;
																		auStack_3a0._24_4_ = UStack_1e0.m_ColorMin.r;
																		auStack_3a0._28_4_ = UStack_1e0.m_ColorMin.g;
																		auStack_3a0._16_8_ = UStack_1e0.m_GradientMax;
																		UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_48, auStack_3a0);
																		UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1e0,0.0);
																		auStack_3c0._8_8_ = UStack_1e0.m_GradientMin;
																		auStack_3c0._0_8_ = UStack_1e0._0_8_;
																		auStack_3c0._24_4_ = UStack_1e0.m_ColorMin.r;
																		auStack_3c0._28_4_ = UStack_1e0.m_ColorMin.g;
																		auStack_3c0._16_8_ = UStack_1e0.m_GradientMax;
																		UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_48, auStack_3c0);
																		UStack_1e0.m_GradientMin = 0x0;
																		UStack_1e0.m_Mode = 0;
																		UStack_1e0._4_4_ = 0;
																		UStack_1e0.m_ColorMin.r = 0.0;
																		UStack_1e0.m_ColorMin.g = 0.0;
																		UStack_1e0.m_GradientMax = 0x0;
																		UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1e0,0.02,0.045);
																		auStack_3e0._8_8_ = UStack_1e0.m_GradientMin;
																		auStack_3e0._0_8_ = UStack_1e0._0_8_;
																		auStack_3e0._24_4_ = UStack_1e0.m_ColorMin.r;
																		auStack_3e0._28_4_ = UStack_1e0.m_ColorMin.g;
																		auStack_3e0._16_8_ = UStack_1e0.m_GradientMax;
																		UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_48, auStack_3e0);
																		UStack_1e0.m_ColorMin.r = 0.0;
																		UStack_1e0.m_ColorMin.g = 0.0;
																		UStack_1e0.m_GradientMax = 0x0;
																		UStack_1e0.m_ColorMax.r = 0.0;
																		UStack_1e0.m_ColorMax.g = 0.0;
																		UStack_1e0.m_ColorMin.b = 0.0;
																		UStack_1e0.m_ColorMin.a = 0.0;
																		UStack_1e0.m_GradientMin = 0x0;
																		UStack_1e0.m_Mode = 0;
																		UStack_1e0._4_4_ = 0;
																		UStack_1e0.m_ColorMax.b = 0.0;
																		UStack_1e0.m_ColorMax.a = 0.0;
																		min.b = 0.25;
																		min.a = 1.0;
																		min.r = 1.0;
																		min.g = 0.65;
																		max.b = 0.1;
																		max.a = 1.0;
																		max.r = 1.0;
																		max.g = 0.35;
																		UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_1e0,min,max);
																		pUStack_418 = UStack_1e0.m_GradientMin;
																		auStack_440._32_8_ = UStack_1e0._0_8_;
																		UStack_408.r = UStack_1e0.m_ColorMin.r;
																		UStack_408.g = UStack_1e0.m_ColorMin.g;
																		pUStack_410 = UStack_1e0.m_GradientMax;
																		UStack_3f8.r = UStack_1e0.m_ColorMax.r;
																		UStack_3f8.g = UStack_1e0.m_ColorMax.g;
																		UStack_408.b = UStack_1e0.m_ColorMin.b;
																		UStack_408.a = UStack_1e0.m_ColorMin.a;
																		UStack_3f8.b = UStack_1e0.m_ColorMax.b;
																		UStack_3f8.a = UStack_1e0.m_ColorMax.a;
																		UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_48,  (auStack_440 + 0x20));
																		if (*ppUVar11 != null) {
																			UStack_88 = UnityEngine_ParticleSystem.get_shape(*ppUVar11);
																			UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_88,10);
																			UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_88,(UnityEngine_Vector3_o)ZEXT412(0xc2b40000));
																			if (*ppUVar11 != null) {
																				UStack_90 = UnityEngine_ParticleSystem.get_velocityOverLifetime(*ppUVar11);
																				UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_enabled(&UStack_90,true);
																				UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_space(&UStack_90,1);
																				UStack_4e0.m_GradientMin = 0x0;
																				UStack_4e0.m_Mode = 0;
																				UStack_4e0._4_4_ = 0;
																				UStack_4e0.m_ColorMin.r = 0.0;
																				UStack_4e0.m_ColorMin.g = 0.0;
																				UStack_4e0.m_GradientMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor( &UStack_4e0,-0.3,0.3);
																				auStack_440._8_8_ = UStack_4e0.m_GradientMin;
																				auStack_440._0_8_ = UStack_4e0._0_8_;
																				auStack_440._24_4_ = UStack_4e0.m_ColorMin.r;
																				auStack_440._28_4_ = UStack_4e0.m_ColorMin.g;
																				auStack_440._16_8_ = UStack_4e0.m_GradientMax;
																				UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_x(&UStack_90,  auStack_440);
																				UStack_4e0.m_GradientMin = 0x0;
																				UStack_4e0.m_Mode = 0;
																				UStack_4e0._4_4_ = 0;
																				UStack_4e0.m_ColorMin.r = 0.0;
																				UStack_4e0.m_ColorMin.g = 0.0;
																				UStack_4e0.m_GradientMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor( &UStack_4e0,0.8,2.2);
																				auStack_460._8_8_ = UStack_4e0.m_GradientMin;
																				auStack_460._0_8_ = UStack_4e0._0_8_;
																				auStack_460._24_4_ = UStack_4e0.m_ColorMin.r;
																				auStack_460._28_4_ = UStack_4e0.m_ColorMin.g;
																				auStack_460._16_8_ = UStack_4e0.m_GradientMax;
																				UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_y(&UStack_90,  auStack_460);
																				UStack_4e0.m_GradientMin = 0x0;
																				UStack_4e0.m_Mode = 0;
																				UStack_4e0._4_4_ = 0;
																				UStack_4e0.m_ColorMin.r = 0.0;
																				UStack_4e0.m_ColorMin.g = 0.0;
																				UStack_4e0.m_GradientMax = 0x0;
																				UnityEngine_ParticleSystem_MinMaxCurve.ctor( &UStack_4e0,-0.3,0.3);
																				auStack_480._8_8_ = UStack_4e0.m_GradientMin;
																				auStack_480._0_8_ = UStack_4e0._0_8_;
																				auStack_480._24_4_ = UStack_4e0.m_ColorMin.r;
																				auStack_480._28_4_ = UStack_4e0.m_ColorMin.g;
																				auStack_480._16_8_ = UStack_4e0.m_GradientMax;
																				UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_z(&UStack_90,  auStack_480);
																				if (*ppUVar11 != null) {
																					UStack_98 = UnityEngine_ParticleSystem.get_noise(*ppUVar11);
																					UnityEngine_ParticleSystem_NoiseModule.set_enabled(&UStack_98,true);
																					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit( &UStack_4e0,0.6);
																					auStack_4a0._8_8_ = UStack_4e0.m_GradientMin;
																					auStack_4a0._0_8_ = UStack_4e0._0_8_;
																					auStack_4a0._24_4_ = UStack_4e0.m_ColorMin.r;
																					auStack_4a0._28_4_ = UStack_4e0.m_ColorMin.g;
																					auStack_4a0._16_8_ = UStack_4e0.m_GradientMax;
																					UnityEngine_ParticleSystem_NoiseModule.set_strength(&UStack_98,  auStack_4a0);
																					UnityEngine_ParticleSystem_NoiseModule.set_frequency(&UStack_98,0.8);
																					method_03 = 0x0;
																					UnityEngine_ParticleSystem_NoiseModule.set_quality(&UStack_98,0);
																					pUVar6 = pWVar5.embers;
																					end_01.b = 0.05;
																					end_01.a = 0.0;
																					end_01.r = 1.0;
																					end_01.g = 0.2;
																					start_01.b = 1.0;
																					start_01.a = 1.0;
																					start_01.r = 1.0;
																					start_01.g = 1.0;
																					mid_01.b = 0.4;
																					mid_01.a = 1.0;
																					mid_01.r = 1.0;
																					mid_01.g = 0.7;
																					Wardraft_Effects_FxUtil.Fade(&UStack_4e0,start_01,mid_01,end_01,0.5,method_02);
																					UStack_520.m_GradientMin = UStack_4e0.m_GradientMin;
																					UStack_520.m_Mode = UStack_4e0.m_Mode;
																					UStack_520._4_4_ = UStack_4e0._4_4_;
																					UStack_520.m_ColorMin.r = UStack_4e0.m_ColorMin.r;
																					UStack_520.m_ColorMin.g = UStack_4e0.m_ColorMin.g;
																					UStack_520.m_GradientMax = UStack_4e0.m_GradientMax;
																					UStack_520.m_ColorMax.r = UStack_4e0.m_ColorMax.r;
																					UStack_520.m_ColorMax.g = UStack_4e0.m_ColorMax.g;
																					UStack_520.m_ColorMin.b = UStack_4e0.m_ColorMin.b;
																					UStack_520.m_ColorMin.a = UStack_4e0.m_ColorMin.a;
																					UStack_520.m_ColorMax.b = UStack_4e0.m_ColorMax.b;
																					UStack_520.m_ColorMax.a = UStack_4e0.m_ColorMax.a;
																					Wardraft_Effects_FxUtil.ColorOverLife(pUVar6,&UStack_520,method_03);
																					pUVar8 = Wardraft_Effects_FxUtil.Audio(pUVar4,"Crackle",true,pMVar9);
																					ppUVar10 = &pWVar5.crackle;
																					*ppUVar10 = pUVar8;
																					func_0x026009b8(ppUVar10,pUVar8);
																					pUVar8 = *ppUVar10;
																					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					Wardraft_Audio_AudioMix.Route(pUVar8,1);
																					Wardraft_Audio_AudioMix.ApplyRolloff(pWVar5.crackle,pWVar3.fireRolloff);
																					UnityEngine_GameObject.SetActive(this,false);
																					return pWVar5;
																				}
																			}
																		}
																	}
																	goto LAB_0288f134;
																}
															}
															goto LAB_0288f138;
														}
													}
												}
											}
											goto LAB_0288f134;
										}
									}
								}
		LAB_0288f138:
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
			}
		}
		LAB_0288f134:
		ThrowNullReferenceException();
	}

	public void Begin(Vector3 point, Vector3 normal, float fireRadius)
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		long lVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		undefined8 uVar4;
		UnityEngine_AudioClip_o *x;
		UnityEngine_AudioSource_o *__this_02;
		UnityEngine_ParticleSystem_o *__this_03;
		long lVar5;
		float fVar6;
		UnityEngine_Vector3_o position;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.Get();
		this.radius = fireRadius;
		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			UnityEngine_GameObject.SetActive(__this_00,true);
			__this_01 = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				position.x = point.x + normal.x * 0.05;
				position.y = point.y + normal.y * 0.05;
				position.z = point.z + normal.z * 0.05;
				UnityEngine_Transform.SetPositionAndRotation(__this_01,position, UnityEngine_Quaternion.identityQuaternion);
				lVar3 = func_0x02600adc(UnityEngine_ParticleSystem___TypeInfo,3);
				if (lVar3 != 0) {
					if (*(int *)(lVar3 + 0x18) != 0) {
						*(undefined8 *)(lVar3 + 0x20) = this.flames;
						func_0x026009b8((undefined8 *)(lVar3 + 0x20));
						if (1 < *(uint *)(lVar3 + 0x18)) {
							*(undefined8 *)(lVar3 + 0x28) = this.smoke;
							func_0x026009b8((undefined8 *)(lVar3 + 0x28));
							if (2 < *(uint *)(lVar3 + 0x18)) {
								*(undefined8 *)(lVar3 + 0x30) = this.embers;
								func_0x026009b8((undefined8 *)(lVar3 + 0x30));
								uVar4 = *(undefined8 *)(lVar3 + 0x18);
								if (0 < (int)uVar4) {
									lVar5 = 0;
									do {
										if ((uint)uVar4 <= (uint)lVar5) goto LAB_0288ff18;
										__this_03 = *(UnityEngine_ParticleSystem_o **)(lVar3 + 0x20 + lVar5 * 8);
										if (__this_03 == null) goto LAB_0288ff14;
										UnityEngine_ParticleSystem.Clear(__this_03,true);
										UnityEngine_ParticleSystem.Play(__this_03,true);
										uVar4 = *(undefined8 *)(lVar3 + 0x18);
										lVar5 = lVar5 + 1;
									} while ((int)lVar5 < (int)uVar4);
								}
								if (pWVar2 != null) {
									x = pWVar2.fireLoop;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(x,null);
									method_00 = extraout_x1;
									if (!bVar1) {
		LAB_0288fed8:
										Wardraft_Effects_FirePatchFx.SetStrength(this,1.0,1.0,method_00);
										this._InUse_k__BackingField = true;
										return;
									}
									if (this.crackle != null) {
										UnityEngine_AudioSource.set_clip(this.crackle,pWVar2.fireLoop);
										if (pWVar2.fireLoop != null) {
											__this_02 = this.crackle;
											fVar6 = UnityEngine_AudioClip.get_length(pWVar2.fireLoop);
											fVar6 = UnityEngine_Random.Range(0.0,fVar6 * 0.9);
											if (__this_02 != null) {
												UnityEngine_AudioSource.set_time(__this_02,fVar6);
												if (this.crackle != null) {
													UnityEngine_AudioSource.set_volume(this.crackle,pWVar2.fireLoopVolume);
													if (this.crackle != null) {
														UnityEngine_AudioSource.Play(this.crackle);
														method_00 = extraout_x1_00;
														goto LAB_0288fed8;
													}
												}
											}
										}
									}
								}
								goto LAB_0288ff14;
							}
						}
					}
		LAB_0288ff18:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_0288ff14:
		ThrowNullReferenceException();
	}

	public void SetStrength(float flame, float smokeAmount)
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;
		UnityEngine_AudioSource_o *__this_00;
		float fVar3;
		float fVar4;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_90;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_68;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_48;
		UnityEngine_ParticleSystem_MainModule_o UStack_40;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_38;

		UStack_48.m_ParticleSystem = 0x0;
		UStack_40.m_ParticleSystem = 0x0;
		if (this.flames != null) {
			UStack_38 = UnityEngine_ParticleSystem.get_emission(this.flames);
			fVar3 = this.radius / 3.0;
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_68,fVar3 * flame * 26.0 * fVar3);
			UStack_90.m_CurveMin = UStack_68.m_CurveMin;
			UStack_90.m_Mode = UStack_68.m_Mode;
			UStack_90.m_CurveMultiplier = UStack_68.m_CurveMultiplier;
			UStack_90.m_ConstantMin = UStack_68.m_ConstantMin;
			UStack_90.m_ConstantMax = UStack_68.m_ConstantMax;
			UStack_90.m_CurveMax = UStack_68.m_CurveMax;
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_38,&UStack_90);
			if (this.flames != null) {
				UStack_40 = UnityEngine_ParticleSystem.get_main(this.flames);
				fVar3 = flame;
				if (flame < 0.0) {
					fVar3 = 0.0;
				}
				UnityEngine_ParticleSystem_MainModule.set_startSizeMultiplier(&UStack_40,fVar3 * 0.7 + 0.3);
				if (this.flames != null) {
					UStack_48 = UnityEngine_ParticleSystem.get_shape(this.flames);
					UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_48,(fVar3 * 0.65 + 0.35) * this.radius);
					if (this.smoke != null) {
						UStack_38 = UnityEngine_ParticleSystem.get_emission(this.smoke);
						UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_68,smokeAmount * 5.0);
						UStack_b0.m_CurveMin = UStack_68.m_CurveMin;
						UStack_b0.m_Mode = UStack_68.m_Mode;
						UStack_b0.m_CurveMultiplier = UStack_68.m_CurveMultiplier;
						UStack_b0.m_ConstantMin = UStack_68.m_ConstantMin;
						UStack_b0.m_ConstantMax = UStack_68.m_ConstantMax;
						UStack_b0.m_CurveMax = UStack_68.m_CurveMax;
						UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_38,&UStack_b0);
						if (this.smoke != null) {
							UStack_48 = UnityEngine_ParticleSystem.get_shape(this.smoke);
							UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_48,(fVar3 * 0.4 + 0.4) * this.radius);
							if (this.embers != null) {
								UStack_38 = UnityEngine_ParticleSystem.get_emission(this.embers);
								fVar4 = flame;
								if (flame <= smokeAmount * 0.5) {
									fVar4 = smokeAmount * 0.5;
								}
								UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_68,fVar4 * 9.0);
								UStack_d0.m_CurveMin = UStack_68.m_CurveMin;
								UStack_d0.m_Mode = UStack_68.m_Mode;
								UStack_d0.m_CurveMultiplier = UStack_68.m_CurveMultiplier;
								UStack_d0.m_ConstantMin = UStack_68.m_ConstantMin;
								UStack_d0.m_ConstantMax = UStack_68.m_ConstantMax;
								UStack_d0.m_CurveMax = UStack_68.m_CurveMax;
								UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_38,&UStack_d0);
								if (this.embers != null) {
									UStack_48 = UnityEngine_ParticleSystem.get_shape(this.embers);
									UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_48,(fVar3 * 0.59999996 + 0.3) * this.radius);
									if (this.crackle != null) {
										bVar1 = UnityEngine_AudioSource.get_isPlaying(this.crackle);
										if (bVar1) {
											__this_00 = this.crackle;
											pWVar2 = Wardraft_Weapons_ExplosiveSettings.Get();
											if ((pWVar2 == null) || (__this_00 == null)) goto LAB_02890198;
											fVar3 = flame * 1.2;
											if (fVar3 < 0.0) {
												fVar3 = 0.0;
											}
											UnityEngine_AudioSource.set_volume(__this_00,fVar3 * pWVar2.fireLoopVolume);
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
		LAB_02890198:
		ThrowNullReferenceException();
	}

	public void End()
	{
		UnityEngine_GameObject_o *pUVar1;

		this._InUse_k__BackingField = false;
		if (this.crackle != null) {
			UnityEngine_AudioSource.Stop(this.crackle);
			pUVar1 = UnityEngine_Component.get_gameObject(this);
			if (pUVar1 != null) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar1,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public int get_ParticleCount()
	{
		int iVar1;
		int iVar2;
		int iVar3;

		if (this.flames != null) {
			iVar1 = UnityEngine_ParticleSystem.get_particleCount(this.flames);
			if (this.smoke != null) {
				iVar2 = UnityEngine_ParticleSystem.get_particleCount(this.smoke);
				if (this.embers != null) {
					iVar3 = UnityEngine_ParticleSystem.get_particleCount(this.embers);
					return iVar2 + iVar1 + iVar3;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public int get_FlameParticles()
	{
		int iVar1;
		UnityEngine_ParticleSystem_o *pUVar2;

		pUVar2 = this.flames;
		if (pUVar2 != null) {
			if (pcRam0000000005e1bee0 == (code *)0x0) {
				pcRam0000000005e1bee0 = (code *)func_0x026009d0(&UNK_011663fd /* constant table: int[] {1953066581, 1735279993, 778399337, 1953653072} */);
			}
			iVar1 = (*pcRam0000000005e1bee0)(pUVar2);
			return iVar1;
		}
		ThrowNullReferenceException();
	}

	public float get_FlameRateNow()
	{
		float fVar1;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_50;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_30;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_8;

		UStack_30.m_CurveMin = 0x0;
		UStack_30.m_Mode = 0;
		UStack_30.m_CurveMultiplier = 0.0;
		UStack_30.m_ConstantMin = 0.0;
		UStack_30.m_ConstantMax = 0.0;
		UStack_30.m_CurveMax = 0x0;
		if (this.flames != null) {
			UStack_8 = UnityEngine_ParticleSystem.get_emission(this.flames);
			UnityEngine_ParticleSystem_EmissionModule.get_rateOverTime(&UStack_50,&UStack_8);
			UStack_30.m_CurveMin = UStack_50.m_CurveMin;
			UStack_30.m_Mode = UStack_50.m_Mode;
			UStack_30.m_CurveMultiplier = UStack_50.m_CurveMultiplier;
			UStack_30.m_ConstantMin = UStack_50.m_ConstantMin;
			UStack_30.m_ConstantMax = UStack_50.m_ConstantMax;
			UStack_30.m_CurveMax = UStack_50.m_CurveMax;
			fVar1 = UnityEngine_ParticleSystem_MinMaxCurve.get_constant(&UStack_30);
			return fVar1;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.radius = 3.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

