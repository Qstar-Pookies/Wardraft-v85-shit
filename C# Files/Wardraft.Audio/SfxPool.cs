// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
public static class SfxPool // TypeDefIndex: 1927
{
	// Fields
	private const int Voices = 24;
	private static AudioSource[] sources; // 0x0
	private static float[] startTimes; // 0x8
	private static Transform root; // 0x10
	[CompilerGenerated]
	private static Action<AudioSource, SoundSet> Played; // 0x18

	// Methods

	private static void Ensure()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Object_o *target;
		UnityEngine_AudioSource_array *pUVar3;
		System_Single_array *pSVar4;
		System_String_o *pSVar5;
		UnityEngine_AudioSource_o *this;
		UnityEngine_Transform_o **ppUVar6;
		System_Single_array **ppSVar7;
		UnityEngine_Transform_o *pUVar8;
		uint uStack_34;

		pUVar8 = Wardraft_Audio_SfxPool.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			return;
		}
		pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar2,"[SfxPool]");
		if (pUVar2 != null) {
			pUVar8 = UnityEngine_GameObject.get_transform(pUVar2);
			ppUVar6 = &Wardraft_Audio_SfxPool.root;
			*ppUVar6 = pUVar8;
			func_0x026009b8(ppUVar6,pUVar8);
			pUVar8 = Wardraft_Audio_SfxPool.root;
			if (pUVar8 != null) {
				target =  UnityEngine_Component.get_gameObject(pUVar8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.DontDestroyOnLoad(target);
				pUVar3 =  func_0x02600adc(UnityEngine_AudioSource___TypeInfo,0x18);
				Wardraft_Audio_SfxPool.sources = pUVar3;
				func_0x026009b8(Wardraft_Audio_SfxPool_TypeInfo.static_fields,pUVar3);
				pSVar4 = func_0x02600adc(float___TypeInfo,0x18);
				ppSVar7 = &Wardraft_Audio_SfxPool.startTimes;
				*ppSVar7 = pSVar4;
				func_0x026009b8(ppSVar7,pSVar4);
				uStack_34 = 0;
				while( true ) {
					pSVar5 = System_Int32.ToString((int)&uStack_34);
					pSVar5 = System_String.Concat("Voice",pSVar5);
					pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar2,pSVar5);
					if ((pUVar2 == null) || (pUVar8 = UnityEngine_GameObject.get_transform(pUVar2), pUVar8 == null)) break;
					UnityEngine_Transform.SetParent(pUVar8,Wardraft_Audio_SfxPool.root,false);
					this =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
					if (this == null) break;
					UnityEngine_AudioSource.set_playOnAwake(this,false);
					UnityEngine_AudioSource.set_spatialBlend(this,1.0);
					UnityEngine_AudioSource.set_rolloffMode(this,0);
					UnityEngine_AudioSource.set_dopplerLevel(this,0.0);
					pUVar3 = Wardraft_Audio_SfxPool.sources;
					if (pUVar3 == null) break;
					pUVar3[(int)uStack_34] = this;
					func_0x026009b8(pUVar3.m_Items + (int)uStack_34,this);
					uStack_34 = uStack_34 + 1;
					if (0x17 < (int)uStack_34) {
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static AudioSource Next()
	{
		float fVar1;
		bool bVar2;
		UnityEngine_AudioSource_array *pUVar3;
		uint uVar4;
		uint uVar5;
		ulong uVar6;
		System_Single_array *pSVar7;
		float fVar8;

		Wardraft_Audio_SfxPool.Ensure(method);
		uVar6 = 0;
		uVar4 = 0;
		fVar8 = 3.4028235e+38;
		do {
			pUVar3 = Wardraft_Audio_SfxPool.sources;
			if (pUVar3 == null) goto LAB_02c832f0;
			if ((uint)pUVar3.Length <= uVar6) goto LAB_02c832f4;
			if (pUVar3[uVar6] == null) goto LAB_02c832f0;
			bVar2 = UnityEngine_AudioSource.get_isPlaying(pUVar3[uVar6]);
			uVar5 = (uint)uVar6;
			if (!bVar2) {
				pSVar7 = Wardraft_Audio_SfxPool.startTimes;
				fVar8 = UnityEngine_Time.get_unscaledTime();
				if (pSVar7 == null) goto LAB_02c832f0;
				goto LAB_02c832a0;
			}
			pSVar7 = Wardraft_Audio_SfxPool.startTimes;
			if (pSVar7 == null) goto LAB_02c832f0;
			if ((uint)pSVar7.Length <= uVar6) goto LAB_02c832f4;
			fVar1 = pSVar7[uVar6];
			if (fVar8 <= pSVar7[uVar6]) {
				fVar1 = fVar8;
				uVar5 = uVar4;
			}
			uVar4 = uVar5;
			fVar8 = fVar1;
			uVar6 = uVar6 + 1;
		} while (uVar6 != 0x18);
		fVar8 = UnityEngine_Time.get_unscaledTime();
		uVar5 = uVar4;
		LAB_02c832a0:
		if (uVar5 < (uint)pSVar7.Length) {
			pSVar7[(int)uVar5] = fVar8;
			pUVar3 = Wardraft_Audio_SfxPool.sources;
			if (pUVar3 == null) {
		LAB_02c832f0:
				ThrowNullReferenceException();
			}
			if (uVar5 < (uint)pUVar3.Length) {
				return pUVar3[(int)uVar5];
			}
		}
		LAB_02c832f4:
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	public static void add_Played(Action<AudioSource, SoundSet> value)
	{
		System_Action_AudioSource__SoundSet__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_AudioSource__SoundSet__o *pSVar5;
		System_Action_AudioSource__SoundSet__o *a;

		a = Wardraft_Audio_SfxPool.Played;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<AudioSource,_SoundSet>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<AudioSource,_SoundSet>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Audio_SfxPool.Played,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Played(Action<AudioSource, SoundSet> value)
	{
		System_Action_AudioSource__SoundSet__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_AudioSource__SoundSet__o *pSVar5;
		System_Action_AudioSource__SoundSet__o *source;

		source = Wardraft_Audio_SfxPool.Played;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<AudioSource,_SoundSet>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<AudioSource,_SoundSet>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Audio_SfxPool.Played,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public static void Prewarm()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Object_o *target;
		UnityEngine_AudioSource_array *pUVar3;
		System_Single_array *pSVar4;
		System_String_o *pSVar5;
		UnityEngine_AudioSource_o *this;
		UnityEngine_Transform_o **ppUVar6;
		System_Single_array **ppSVar7;
		UnityEngine_Transform_o *pUVar8;
		uint uStack_34;

		pUVar8 = Wardraft_Audio_SfxPool.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			return;
		}
		pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar2,"[SfxPool]");
		if (pUVar2 != null) {
			pUVar8 = UnityEngine_GameObject.get_transform(pUVar2);
			ppUVar6 = &Wardraft_Audio_SfxPool.root;
			*ppUVar6 = pUVar8;
			func_0x026009b8(ppUVar6,pUVar8);
			pUVar8 = Wardraft_Audio_SfxPool.root;
			if (pUVar8 != null) {
				target =  UnityEngine_Component.get_gameObject(pUVar8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.DontDestroyOnLoad(target);
				pUVar3 =  func_0x02600adc(UnityEngine_AudioSource___TypeInfo,0x18);
				Wardraft_Audio_SfxPool.sources = pUVar3;
				func_0x026009b8(Wardraft_Audio_SfxPool_TypeInfo.static_fields,pUVar3);
				pSVar4 = func_0x02600adc(float___TypeInfo,0x18);
				ppSVar7 = &Wardraft_Audio_SfxPool.startTimes;
				*ppSVar7 = pSVar4;
				func_0x026009b8(ppSVar7,pSVar4);
				uStack_34 = 0;
				while( true ) {
					pSVar5 = System_Int32.ToString((int)&uStack_34);
					pSVar5 = System_String.Concat("Voice",pSVar5);
					pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar2,pSVar5);
					if ((pUVar2 == null) || (pUVar8 = UnityEngine_GameObject.get_transform(pUVar2), pUVar8 == null)) break;
					UnityEngine_Transform.SetParent(pUVar8,Wardraft_Audio_SfxPool.root,false);
					this =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
					if (this == null) break;
					UnityEngine_AudioSource.set_playOnAwake(this,false);
					UnityEngine_AudioSource.set_spatialBlend(this,1.0);
					UnityEngine_AudioSource.set_rolloffMode(this,0);
					UnityEngine_AudioSource.set_dopplerLevel(this,0.0);
					pUVar3 = Wardraft_Audio_SfxPool.sources;
					if (pUVar3 == null) break;
					pUVar3[(int)uStack_34] = this;
					func_0x026009b8(pUVar3.m_Items + (int)uStack_34,this);
					uStack_34 = uStack_34 + 1;
					if (0x17 < (int)uStack_34) {
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static bool Play(SoundSet set, Vector3 position, float volumeScale = 1, AudioChannel channel = 1)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;

		x =  Wardraft_Audio_SfxPool.Prepare(set,position,volumeScale,channel,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (x != null) {
				fVar3 = UnityEngine_AudioSource.get_pitch(x);
				UnityEngine_AudioSource.set_pitch(x,fVar3 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(x,0);
				if (set != null) {
					UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
					UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
					UnityEngine_AudioSource.Play(x);
					pSVar2 = Wardraft_Audio_SfxPool.Played;
					if (pSVar2 != null) {
						(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x,set,pSVar2.method);
					}
					return true;
				}
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public static bool Play(SoundSet set, Vector3 position, float volumeScale, AudioChannel channel, float pitchScale)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;

		x =  Wardraft_Audio_SfxPool.Prepare(set,position,volumeScale,channel,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (x != null) {
				fVar3 = UnityEngine_AudioSource.get_pitch(x);
				UnityEngine_AudioSource.set_pitch(x,fVar3 * pitchScale);
				UnityEngine_AudioSource.set_rolloffMode(x,0);
				if (set != null) {
					UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
					UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
					UnityEngine_AudioSource.Play(x);
					pSVar2 = Wardraft_Audio_SfxPool.Played;
					if (pSVar2 != null) {
						(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x,set,pSVar2.method);
					}
					return true;
				}
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public static bool PlayWithRolloff(SoundSet set, Vector3 position, float volumeScale, AudioChannel channel, AnimationCurve metersCurve)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_AnimationCurve_o *method_00;
		System_Action_AudioSource__SoundSet__o *pSVar2;

		method_00 = metersCurve;
		x =  Wardraft_Audio_SfxPool.Prepare(set,position,volumeScale,channel,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioMix.ApplyRolloff(x,metersCurve);
			UnityEngine_AudioSource.Play(x);
			pSVar2 = Wardraft_Audio_SfxPool.Played;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x,set,pSVar2.method);
			}
			bVar1 = true;
		}
		return bVar1;
	}

	private static AudioSource Prepare(SoundSet set, Vector3 position, float volumeScale, AudioChannel channel)
	{
		bool bVar1;
		UnityEngine_AudioClip_o *value;
		UnityEngine_Transform_o *this;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		UnityEngine_AudioSource_o *__this_00;
		float fVar2;
		float fVar3;

		method_00 = (ulong)(uint)channel;
		if (set == null) {
			__this_00 = 0x0;
		}
		else {
			value = Wardraft_Audio_SoundSet.Pick(set,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			__this_00 = 0x0;
			if (!bVar1) {
				__this_00 = Wardraft_Audio_SfxPool.Next();
				UnityEngine_Transform.set_position(this,position);
				UnityEngine_AudioSource.set_spatialBlend(__this_00,1.0);
				UnityEngine_AudioSource.set_spread(__this_00,0.0);
				UnityEngine_AudioSource.set_clip(__this_00,value);
				fVar3 = set.pitch;
				fVar2 = UnityEngine_Random.Range(-set.pitchRandom,set.pitchRandom);
				UnityEngine_AudioSource.set_pitch(__this_00,fVar3 * (fVar2 + 1.0));
				fVar3 = set.volume;
				fVar2 = UnityEngine_Random.Range(0.0,set.volumeRandom);
				fVar2 = fVar3 * volumeScale * (1.0 - fVar2);
				if (1.0 < fVar2) {
					fVar2 = 1.0;
				}
				UnityEngine_AudioSource.set_volume(__this_00,fVar2);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(__this_00,channel);
			}
		}
		return __this_00;
	}

	public static void Play2D(SoundSet set, float volumeScale = 1, AudioChannel channel = 2)
	{
		bool bVar1;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *this;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;
		float fVar4;

		method_00 = (ulong)(uint)channel;
		if (set != null) {
			value = Wardraft_Audio_SoundSet.Pick(set,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar1) {
				this = Wardraft_Audio_SfxPool.Next();
				UnityEngine_AudioSource.set_spatialBlend(this,0.0);
				UnityEngine_AudioSource.set_panStereo(this,0.0);
				UnityEngine_AudioSource.set_clip(this,value);
				fVar4 = set.pitch;
				fVar3 = UnityEngine_Random.Range(-set.pitchRandom,set.pitchRandom);
				UnityEngine_AudioSource.set_pitch(this,fVar4 * (fVar3 + 1.0));
				fVar4 = set.volume;
				fVar3 = UnityEngine_Random.Range(0.0,set.volumeRandom);
				fVar3 = fVar4 * volumeScale * (1.0 - fVar3);
				if (1.0 < fVar3) {
					fVar3 = 1.0;
				}
				UnityEngine_AudioSource.set_volume(this,fVar3);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(this,channel);
				UnityEngine_AudioSource.Play(this);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,this,set,pSVar2.method);
					return;
				}
			}
		}
		return;
	}

	public static void Play2DPanned(SoundSet set, float pan, float volumeScale = 1, AudioChannel channel = 2)
	{
		bool bVar1;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *this;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;
		float fVar4;

		method_00 = (ulong)(uint)channel;
		if (set != null) {
			value = Wardraft_Audio_SoundSet.Pick(set,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar1) {
				this = Wardraft_Audio_SfxPool.Next();
				UnityEngine_AudioSource.set_spatialBlend(this,0.0);
				fVar3 = pan;
				if (1.0 < pan) {
					fVar3 = 1.0;
				}
				if (pan < -1.0) {
					fVar3 = -1.0;
				}
				UnityEngine_AudioSource.set_panStereo(this,fVar3);
				UnityEngine_AudioSource.set_clip(this,value);
				fVar4 = set.pitch;
				fVar3 = UnityEngine_Random.Range(-set.pitchRandom,set.pitchRandom);
				UnityEngine_AudioSource.set_pitch(this,fVar4 * (fVar3 + 1.0));
				fVar4 = set.volume;
				fVar3 = UnityEngine_Random.Range(0.0,set.volumeRandom);
				fVar3 = fVar4 * volumeScale * (1.0 - fVar3);
				if (1.0 < fVar3) {
					fVar3 = 1.0;
				}
				UnityEngine_AudioSource.set_volume(this,fVar3);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(this,channel);
				UnityEngine_AudioSource.Play(this);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,this,set,pSVar2.method);
					return;
				}
			}
		}
		return;
	}
}

