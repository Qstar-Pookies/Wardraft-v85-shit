// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
public static class UiSounds // TypeDefIndex: 1931
{
	// Fields
	public const string TabletTapResource = "UiSounds/TabletTap";
	private static SoundSet tabletTap; // 0x0
	public const string TabletBootResource = "UiSounds/TabletBoot";
	public const string TabletOffResource = "UiSounds/TabletOff";
	private static SoundSet tabletBoot; // 0x8
	private static SoundSet tabletOff; // 0x10

	// Properties
	public static SoundSet TabletTap { get; }
	public static SoundSet TabletBoot { get; }
	public static SoundSet TabletOff { get; }

	// Methods

	public static SoundSet get_TabletTap()
	{
		bool bVar1;
		Wardraft_Audio_SoundSet_o *pWVar2;
		UnityEngine_AudioClip_o *x;
		UnityEngine_AudioClip_array *pUVar3;

		pWVar2 = Wardraft_Audio_UiSounds.tabletTap;
		if (pWVar2 == null) {
			x =  UnityEngine_Resources.Load<object>("UiSounds/TabletTap", Method_UnityEngine_Resources_Load<AudioClip>__);
			pWVar2 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			pWVar2.pitch = 1.0;
			pWVar2.pitchRandom = 0.08;
			pWVar2.volume = 0.3;
			pWVar2.volumeRandom = 0.2;
			pWVar2.minDistance = 0.5;
			pWVar2.maxDistance = 12.0;
			pWVar2.last = -1;
			System_Object.ctor(pWVar2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				pUVar3 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
				pUVar3[0] = x;
				func_0x026009b8(pUVar3.m_Items,x);
			}
			else {
				pUVar3 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,0);
			}
			pWVar2.clips = pUVar3;
			func_0x026009b8(&pWVar2.clips,pUVar3);
			pWVar2.pitch = 1.0;
			pWVar2.pitchRandom = 0.025;
			pWVar2.volume = 0.6;
			pWVar2.volumeRandom = 0.05;
			pWVar2.minDistance = 0.6;
			pWVar2.maxDistance = 8.0;
			Wardraft_Audio_UiSounds.tabletTap = pWVar2;
			func_0x026009b8(Wardraft_Audio_UiSounds_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Audio_UiSounds.tabletTap;
		}
		return pWVar2;
	}

	public static void PlayTabletTap(Vector3 position, float volume = 1)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		Wardraft_Audio_SoundSet_o *set;
		MethodInfo *in_x2;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;

		set = Wardraft_Audio_UiSounds.get_TabletTap(method);
		x = Wardraft_Audio_SfxPool.Prepare(set,position,volume,2,in_x2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (x != null) {
			fVar3 = UnityEngine_AudioSource.get_pitch(x);
			UnityEngine_AudioSource.set_pitch(x,fVar3 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
				UnityEngine_AudioSource.Play(x);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 == null) {
					return;
				}
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x,set,pSVar2.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static SoundSet Load(string res, float vol)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_AudioClip_o *this;
		Wardraft_Audio_SoundSet_o *__this_00;
		UnityEngine_AudioClip_array *pUVar3;

		this =  UnityEngine_Resources.Load<object>(res,Method_UnityEngine_Resources_Load<AudioClip>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			if (this == null) goto LAB_02c849e8;
			iVar2 = UnityEngine_AudioClip.get_loadState(this);
			if (iVar2 == 0) {
				UnityEngine_AudioClip.LoadAudioData(this);
			}
		}
		__this_00 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		__this_00.pitch = 1.0;
		__this_00.pitchRandom = 0.08;
		__this_00.volume = 0.3;
		__this_00.volumeRandom = 0.2;
		__this_00.minDistance = 0.5;
		__this_00.maxDistance = 12.0;
		__this_00.last = -1;
		System_Object.ctor(__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			pUVar3 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
			if (pUVar3 == null) {
		LAB_02c849e8:
				ThrowNullReferenceException();
			}
			pUVar3[0] = this;
			func_0x026009b8(pUVar3.m_Items,this);
		}
		else {
			pUVar3 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,0);
		}
		__this_00.clips = pUVar3;
		func_0x026009b8(&__this_00.clips,pUVar3);
		__this_00.volume = vol;
		__this_00.maxDistance = 6.0;
		__this_00.pitchRandom = 0.0;
		__this_00.minDistance = 0.8;
		__this_00.volumeRandom = 0.0;
		__this_00.pitch = 1.0;
		return __this_00;
	}

	public static SoundSet get_TabletBoot()
	{
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		Wardraft_Audio_SoundSet_o **ppWVar1;
		Wardraft_Audio_SoundSet_o *pWVar2;

		pWVar2 = Wardraft_Audio_UiSounds.tabletBoot;
		if (pWVar2 == null) {
			pWVar2 = Wardraft_Audio_UiSounds.Load("UiSounds/TabletBoot",0.55,in_x1);
			ppWVar1 = &Wardraft_Audio_UiSounds.tabletBoot;
			*ppWVar1 = pWVar2;
			func_0x026009b8(ppWVar1,pWVar2);
		}
		return pWVar2;
	}

	public static SoundSet get_TabletOff()
	{
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		Wardraft_Audio_SoundSet_o **ppWVar1;
		Wardraft_Audio_SoundSet_o *pWVar2;

		pWVar2 = Wardraft_Audio_UiSounds.tabletOff;
		if (pWVar2 == null) {
			pWVar2 = Wardraft_Audio_UiSounds.Load("UiSounds/TabletOff",0.5,in_x1);
			ppWVar1 = &Wardraft_Audio_UiSounds.tabletOff;
			*ppWVar1 = pWVar2;
			func_0x026009b8(ppWVar1,pWVar2);
		}
		return pWVar2;
	}

	public static void WarmTablet()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		Wardraft_Audio_SoundSet_o **ppWVar2;

		Wardraft_Audio_UiSounds.get_TabletBoot(method);
		method_00 = extraout_x1_00;
		if (Wardraft_Audio_UiSounds.tabletOff == null) {
			pWVar1 = Wardraft_Audio_UiSounds.Load("UiSounds/TabletOff",0.5,method_00);
			ppWVar2 = &Wardraft_Audio_UiSounds.tabletOff;
			*ppWVar2 = pWVar1;
			func_0x026009b8(ppWVar2,pWVar1);
		}
		return;
	}

	public static void PlayTabletBoot(Vector3 position)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		Wardraft_Audio_SoundSet_o *set;
		MethodInfo *in_x2;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;

		set = Wardraft_Audio_UiSounds.get_TabletBoot(method);
		x = Wardraft_Audio_SfxPool.Prepare(set,position,1.0,2,in_x2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (x != null) {
			fVar3 = UnityEngine_AudioSource.get_pitch(x);
			UnityEngine_AudioSource.set_pitch(x,fVar3 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
				UnityEngine_AudioSource.Play(x);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 == null) {
					return;
				}
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x,set,pSVar2.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void PlayTabletOff(Vector3 position)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		Wardraft_Audio_SoundSet_o *set;
		MethodInfo *in_x2;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;

		set = Wardraft_Audio_UiSounds.get_TabletOff(method);
		x = Wardraft_Audio_SfxPool.Prepare(set,position,1.0,2,in_x2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (x != null) {
			fVar3 = UnityEngine_AudioSource.get_pitch(x);
			UnityEngine_AudioSource.set_pitch(x,fVar3 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
				UnityEngine_AudioSource.Play(x);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 == null) {
					return;
				}
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x,set,pSVar2.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

