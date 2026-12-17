// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public static class FxUtil // TypeDefIndex: 722
{
	// Methods

	public static ParticleSystem System(Transform parent, string name, Material material, int maxParticles, ParticleSystemRenderMode mode = 0)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_90;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_70;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_50;
		UnityEngine_ParticleSystem_MainModule_o UStack_48;

		UStack_50.m_ParticleSystem = 0x0;
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
			if (__this_01 != null) {
				UnityEngine_ParticleSystem.Stop(__this_01,true,0);
				UStack_48 = UnityEngine_ParticleSystem.get_main(__this_01);
				UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_48,false);
				UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_48,false);
				UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_48,maxParticles);
				UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_48,1);
				UnityEngine_ParticleSystem_MainModule.set_scalingMode(&UStack_48,0);
				UStack_50 = UnityEngine_ParticleSystem.get_emission(__this_01);
				UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_70,0.0);
				UStack_90.m_CurveMin = UStack_70.m_CurveMin;
				UStack_90.m_Mode = UStack_70.m_Mode;
				UStack_90.m_CurveMultiplier = UStack_70.m_CurveMultiplier;
				UStack_90.m_ConstantMin = UStack_70.m_ConstantMin;
				UStack_90.m_ConstantMax = UStack_70.m_ConstantMax;
				UStack_90.m_CurveMax = UStack_70.m_CurveMax;
				UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_50,&UStack_90);
				__this_02 =  UnityEngine_GameObject.GetComponent<object>(this, Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
				if (__this_02 != null) {
					UnityEngine_Renderer.set_sharedMaterial(__this_02,material);
					UnityEngine_ParticleSystemRenderer.set_renderMode(__this_02,mode);
					UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
					UnityEngine_Renderer.set_receiveShadows(__this_02,false);
					UnityEngine_ParticleSystemRenderer.set_sortMode(__this_02,0);
					UnityEngine_ParticleSystemRenderer.set_maxParticleSize(__this_02,2.0);
					return __this_01;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void Burst(ParticleSystem ps, int count)
	{
		UnityEngine_ParticleSystem_Burst_array *bursts;
		UnityEngine_ParticleSystem_Burst_o UStack_60;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_28;

		if (ps != null) {
			UStack_28 = UnityEngine_ParticleSystem.get_emission(ps);
			bursts =  func_0x02600adc(UnityEngine_ParticleSystem_Burst___TypeInfo,1);
			UStack_60.m_Count.m_CurveMax = 0x0;
			UStack_60.m_Count.m_CurveMin = 0x0;
			UStack_60.m_RepeatCount = 0;
			UStack_60.m_RepeatInterval = 0.0;
			UStack_60.m_Count.m_ConstantMin = 0.0;
			UStack_60.m_Count.m_ConstantMax = 0.0;
			UStack_60.m_Count.m_Mode = 0;
			UStack_60.m_Count.m_CurveMultiplier = 0.0;
			UStack_60.m_Time = 0.0;
			UStack_60._4_4_ = 0;
			UStack_60.m_InvProbability = 0.0;
			UStack_60._52_4_ = 0;
			UnityEngine_ParticleSystem_Burst.ctor(&UStack_60,0.0,(short)count);
			if (bursts != null) {
				if (*(int *)(bursts + 0x18) != 0) {
					*(undefined8 *)(bursts + 0x50) = UStack_60._48_8_;
					*(UnityEngine_AnimationCurve_o **)(bursts + 0x38) = UStack_60.m_Count.m_CurveMax;
					*(UnityEngine_AnimationCurve_o **)(bursts + 0x30) = UStack_60.m_Count.m_CurveMin;
					*(undefined8 *)(bursts + 0x48) = UStack_60._40_8_;
					*(undefined8 *)(bursts + 0x40) = UStack_60.m_Count._24_8_;
					*(undefined8 *)(bursts + 0x28) = UStack_60.m_Count._0_8_;
					*(undefined8 *)(bursts + 0x20) = UStack_60._0_8_;
					func_0x026009b8(bursts + 0x30,0);
					UnityEngine_ParticleSystem_EmissionModule.SetBursts(&UStack_28,bursts);
					return;
				}
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	public static ParticleSystem.MinMaxCurve Range(float a, float b)
	{
		__return_storage_ptr__.m_CurveMin = 0x0;
		__return_storage_ptr__.m_Mode = 0;
		__return_storage_ptr__.m_CurveMultiplier = 0.0;
		__return_storage_ptr__.m_ConstantMin = 0.0;
		__return_storage_ptr__.m_ConstantMax = 0.0;
		__return_storage_ptr__.m_CurveMax = 0x0;
		__return_storage_ptr__.m_Mode = 3;
		__return_storage_ptr__.m_CurveMultiplier = 0.0;
		__return_storage_ptr__.m_CurveMin = 0x0;
		func_0x026009b8(&__return_storage_ptr__.m_CurveMin,0);
		__return_storage_ptr__.m_CurveMax = 0x0;
		func_0x026009b8(&__return_storage_ptr__.m_CurveMax,0);
		__return_storage_ptr__.m_ConstantMin = a;
		__return_storage_ptr__.m_ConstantMax = b;
		return;
	}

	public static ParticleSystem.MinMaxGradient Fade(Color start, Color mid, Color end, float midAt = 0.35)
	{
		UnityEngine_Gradient_o *this;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		UnityEngine_GradientAlphaKey_o UStack_118;
		UnityEngine_GradientAlphaKey_o UStack_110;
		UnityEngine_GradientAlphaKey_o UStack_108;
		UnityEngine_Color_o UStack_100;
		float fStack_f0;
		UnityEngine_GradientColorKey_o UStack_e8;
		UnityEngine_Color_o UStack_d0;
		float fStack_c0;
		UnityEngine_GradientColorKey_o UStack_b8;
		UnityEngine_Color_o UStack_a0;
		float fStack_90;
		UnityEngine_GradientColorKey_o UStack_88;

		this = func_0x02600c80(UnityEngine_Gradient_TypeInfo);
		UnityEngine_Gradient.ctor(this);
		colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,3);
		UStack_88.color.r = 0.0;
		UStack_88.color.g = 0.0;
		UStack_88.color.b = 0.0;
		UStack_88.color.a = 0.0;
		UStack_88.time = 0.0;
		UnityEngine_GradientColorKey.ctor(&UStack_88,start,0.0);
		if (colorKeys == null) goto LAB_0288b280;
		UStack_a0.b = UStack_88.color.b;
		UStack_a0.a = UStack_88.color.a;
		UStack_a0.r = UStack_88.color.r;
		UStack_a0.g = UStack_88.color.g;
		fStack_90 = UStack_88.time;
		if (*(int *)(colorKeys + 0x18) != 0) {
			*(undefined8 *)(colorKeys + 0x28) = UStack_88.color._8_8_;
			*(undefined8 *)(colorKeys + 0x20) = UStack_88.color._0_8_;
			*(float *)(colorKeys + 0x30) = UStack_88.time;
			UStack_b8.color.r = 0.0;
			UStack_b8.color.g = 0.0;
			UStack_b8.color.b = 0.0;
			UStack_b8.color.a = 0.0;
			UStack_b8.time = 0.0;
			UnityEngine_GradientColorKey.ctor(&UStack_b8,mid,midAt);
			fStack_c0 = UStack_b8.time;
			UStack_d0.b = UStack_b8.color.b;
			UStack_d0.a = UStack_b8.color.a;
			UStack_d0.r = UStack_b8.color.r;
			UStack_d0.g = UStack_b8.color.g;
			if (1 < *(uint *)(colorKeys + 0x18)) {
				*(undefined8 *)(colorKeys + 0x3c) = UStack_b8.color._8_8_;
				*(undefined8 *)(colorKeys + 0x34) = UStack_b8.color._0_8_;
				*(float *)(colorKeys + 0x44) = UStack_b8.time;
				UStack_e8.color.r = 0.0;
				UStack_e8.color.g = 0.0;
				UStack_e8.color.b = 0.0;
				UStack_e8.color.a = 0.0;
				UStack_e8.time = 0.0;
				UnityEngine_GradientColorKey.ctor(&UStack_e8,end,1.0);
				fStack_f0 = UStack_e8.time;
				UStack_100.b = UStack_e8.color.b;
				UStack_100.a = UStack_e8.color.a;
				UStack_100.r = UStack_e8.color.r;
				UStack_100.g = UStack_e8.color.g;
				if (2 < *(uint *)(colorKeys + 0x18)) {
					*(float *)(colorKeys + 0x58) = UStack_e8.time;
					*(undefined8 *)(colorKeys + 0x50) = UStack_e8.color._8_8_;
					*(undefined8 *)(colorKeys + 0x48) = UStack_e8.color._0_8_;
					alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,3);
					UStack_108.alpha = 0.0;
					UStack_108.time = 0.0;
					UnityEngine_GradientAlphaKey.ctor(&UStack_108,start.a,0.0);
					if (alphaKeys == null) {
		LAB_0288b280:
						ThrowNullReferenceException();
					}
					if (*(int *)(alphaKeys + 0x18) != 0) {
						*(alphaKeys + 0x20) = UStack_108;
						UStack_110.alpha = 0.0;
						UStack_110.time = 0.0;
						UnityEngine_GradientAlphaKey.ctor(&UStack_110,mid.a,midAt);
						if (1 < *(uint *)(alphaKeys + 0x18)) {
							*(alphaKeys + 0x28) = UStack_110;
							UStack_118.alpha = 0.0;
							UStack_118.time = 0.0;
							UnityEngine_GradientAlphaKey.ctor(&UStack_118,0.0,1.0);
							if (2 < *(uint *)(alphaKeys + 0x18)) {
								*(alphaKeys + 0x30) = UStack_118;
								if (this != null) {
									UnityEngine_Gradient.SetKeys(this,colorKeys,alphaKeys);
									(__return_storage_ptr__.m_ColorMax).b = 0.0;
									(__return_storage_ptr__.m_ColorMax).a = 0.0;
									(__return_storage_ptr__.m_ColorMin).r = 0.0;
									(__return_storage_ptr__.m_ColorMin).g = 0.0;
									__return_storage_ptr__.m_GradientMax = 0x0;
									(__return_storage_ptr__.m_ColorMax).r = 0.0;
									(__return_storage_ptr__.m_ColorMax).g = 0.0;
									(__return_storage_ptr__.m_ColorMin).b = 0.0;
									(__return_storage_ptr__.m_ColorMin).a = 0.0;
									__return_storage_ptr__.m_GradientMin = 0x0;
									*(undefined8 *)__return_storage_ptr__ = 0;
									UnityEngine_ParticleSystem_MinMaxGradient.ctor(__return_storage_ptr__,this);
									return;
								}
								goto LAB_0288b280;
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static ParticleSystem.MinMaxCurve Curve(Vector2[] keys)
	{
		uint uVar1;
		UnityEngine_AnimationCurve_o *this;
		MethodInfo *extraout_x1;
		ulong uVar2;
		ulong uVar3;
		float *pfVar4;

		this =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo,method);
		UnityEngine_AnimationCurve.ctor(this);
		if (keys != null) {
			if (0 < (int)keys.Length) {
				uVar3 = 0;
				uVar2 = keys.Length & 0xffffffff;
				pfVar4 = &keys[0].y;
				do {
					if (this == null) goto LAB_0288b3b0;
					UnityEngine_AnimationCurve.AddKey(this,((pfVar4 + -1)).x,*pfVar4);
					uVar1 = (uint)keys.Length;
					uVar2 = (ulong)uVar1;
					uVar3 = uVar3 + 1;
					pfVar4 = pfVar4 + 2;
				} while ((long)uVar3 < (long)(int)uVar1);
			}
			__return_storage_ptr__.m_CurveMin = 0x0;
			__return_storage_ptr__.m_Mode = 0;
			__return_storage_ptr__.m_CurveMultiplier = 0.0;
			__return_storage_ptr__.m_ConstantMin = 0.0;
			__return_storage_ptr__.m_ConstantMax = 0.0;
			__return_storage_ptr__.m_CurveMax = 0x0;
			__return_storage_ptr__.m_CurveMultiplier = 1.0;
			__return_storage_ptr__.m_Mode = 1;
			__return_storage_ptr__.m_CurveMin = 0x0;
			func_0x026009b8(&__return_storage_ptr__.m_CurveMin,0,0);
			__return_storage_ptr__.m_CurveMax = this;
			func_0x026009b8(&__return_storage_ptr__.m_CurveMax,this);
			__return_storage_ptr__.m_ConstantMin = 0.0;
			__return_storage_ptr__.m_ConstantMax = 0.0;
			return;
		}
		LAB_0288b3b0:
		ThrowNullReferenceException();
	}

	public static void ColorOverLife(ParticleSystem ps, ParticleSystem.MinMaxGradient g)
	{
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_50;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_18;

		if (ps != null) {
			UStack_18 = UnityEngine_ParticleSystem.get_colorOverLifetime(ps);
			UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_18,true);
			UStack_50.m_ColorMax.b = (g.m_ColorMax).b;
			UStack_50.m_ColorMax.a = (g.m_ColorMax).a;
			UStack_50.m_ColorMin.r = (g.m_ColorMin).r;
			UStack_50.m_ColorMin.g = (g.m_ColorMin).g;
			UStack_50.m_GradientMax = g.m_GradientMax;
			UStack_50.m_ColorMax.r = (g.m_ColorMax).r;
			UStack_50.m_ColorMax.g = (g.m_ColorMax).g;
			UStack_50.m_ColorMin.b = (g.m_ColorMin).b;
			UStack_50.m_ColorMin.a = (g.m_ColorMin).a;
			UStack_50.m_GradientMin = g.m_GradientMin;
			UStack_50.m_Mode = g.m_Mode;
			UStack_50._4_4_ = *(undefined4 *)&g.field_0x4;
			UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_18,&UStack_50);
			return;
		}
		ThrowNullReferenceException();
	}

	public static void SizeOverLife(ParticleSystem ps, ParticleSystem.MinMaxCurve c)
	{
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_40;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_18;

		if (ps != null) {
			UStack_18 = UnityEngine_ParticleSystem.get_sizeOverLifetime(ps);
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_18,true);
			UStack_40.m_CurveMin = c.m_CurveMin;
			UStack_40.m_Mode = c.m_Mode;
			UStack_40.m_CurveMultiplier = c.m_CurveMultiplier;
			UStack_40.m_ConstantMin = c.m_ConstantMin;
			UStack_40.m_ConstantMax = c.m_ConstantMax;
			UStack_40.m_CurveMax = c.m_CurveMax;
			UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_18,&UStack_40);
			return;
		}
		ThrowNullReferenceException();
	}

	public static AudioSource Audio(Transform parent, string name, bool loop)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_AudioSource_o *__this_01;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			if (__this_01 != null) {
				UnityEngine_AudioSource.set_playOnAwake(__this_01,false);
				UnityEngine_AudioSource.set_loop(__this_01,loop);
				UnityEngine_AudioSource.set_spatialBlend(__this_01,1.0);
				UnityEngine_AudioSource.set_dopplerLevel(__this_01,0.0);
				return __this_01;
			}
		}
		ThrowNullReferenceException();
	}
}

