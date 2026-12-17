// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class GoreAudio.<Prewarm>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1916
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private GoreAudio <g>5__2; // 0x20
	private FieldInfo[] <>7__wrap2; // 0x28
	private int <>7__wrap3; // 0x30
	private AudioClip[] <>7__wrap4; // 0x38
	private int <>7__wrap5; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		byte bVar2;
		Il2CppType *handle;
		bool bVar3;
		int iVar4;
		MethodInfo *method_00;
		Wardraft_Audio_GoreAudio_o *pWVar5;
		System_Type_o *__this_00;
		System_Reflection_FieldInfo_array *pSVar6;
		System_Reflection_FieldInfo_o *pSVar7;
		long *plVar8;
		UnityEngine_AudioClip_array **ppUVar9;
		System_Reflection_FieldInfo_array **ppSVar10;
		uint uVar11;
		Wardraft_Audio_GoreAudio_StaticFields *pWVar12;
		UnityEngine_AudioClip_array *pUVar13;
		Wardraft_Audio_GoreAudio_o **ppWVar14;
		UnityEngine_AudioClip_o *__this_01;
		undefined1 auVar15 [16];

		auVar15._8_8_ = method;
		auVar15._0_8_ = this;
		method_00 = auVar15._0_8_;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			goto LAB_02c803ec;
		}
		if (this.__1__state == 0) {
			this.__1__state = -1;
			pWVar12 = Wardraft_Audio_GoreAudio_TypeInfo.static_fields;
			if (pWVar12.LegacyNoPrewarm == false) {
				if (cRam0000000005e0b622 == '\0') {
					method_00 = func_0x02600a0c(&Wardraft_Audio_GoreAudio_TypeInfo,auVar15._8_8_);
					cRam0000000005e0b622 = '\x01';
					pWVar12 = Wardraft_Audio_GoreAudio_TypeInfo.static_fields;
				}
				if (pWVar12._PrewarmDone_k__BackingField == false) {
					pWVar5 = Wardraft_Audio_GoreAudio.Get(method_00);
					ppWVar14 = &this._g_5__2;
					*ppWVar14 = pWVar5;
					func_0x026009b8(ppWVar14,pWVar5);
					pWVar5 = *ppWVar14;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
					handle = Wardraft_Audio_GoreAudio_var;
					if (!bVar3) {
						if ((System_Type_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
						if (__this_00 != null) {
							pSVar6 = System_Type.GetFields(__this_00);
							this.__7__wrap2 = pSVar6;
							func_0x026009b8(&this.__7__wrap2,pSVar6);
							uVar11 = 0;
							this.__7__wrap3 = 0;
							while( true ) {
								ppSVar10 = &this.__7__wrap2;
								pSVar6 = *ppSVar10;
								if (pSVar6 == null) break;
								uVar1 = (uint)pSVar6.Length;
								if ((int)uVar1 <= (int)uVar11) {
									*ppSVar10 = 0x0;
									func_0x026009b8(ppSVar10,0);
									Wardraft_Audio_GoreAudio._PrewarmDone_k__BackingField = true;
									return false;
								}
								if (uVar1 <= uVar11) {
		LAB_02c8053c:
									ThrowIndexOutOfRangeException();
								}
								pSVar7 = pSVar6[(int)uVar11];
								if (pSVar7 == null) break;
								plVar8 = (long *)(*(pSVar7.klass.vtable)._25_unknown.methodPtr) (pSVar7,this._g_5__2, (pSVar7.klass.vtable)._25_unknown.method);
								if (plVar8 != (long *)0x0) {
									bVar2 = (Wardraft_Audio_SoundSet_TypeInfo._2).naturalAligment;
									if (((bVar2 <= *(byte *)(*plVar8 + 0x130)) && (*(Wardraft_Audio_SoundSet_c **) (*(long *)(*plVar8 + 200) + (ulong)bVar2 * 8 + -8) == Wardraft_Audio_SoundSet_TypeInfo)) && (plVar8[2] != null))
									{
										this.__7__wrap4 = plVar8[2];
										func_0x026009b8(&this.__7__wrap4);
										uVar11 = 0;
										this.__7__wrap5 = 0;
										while( true ) {
											ppUVar9 = &this.__7__wrap4;
											pUVar13 = *ppUVar9;
											if (pUVar13 == null) goto LAB_02c80538;
											uVar1 = (uint)pUVar13.Length;
											if ((int)uVar1 <= (int)uVar11) break;
											if (uVar1 <= uVar11) goto LAB_02c8053c;
											__this_01 = pUVar13[(int)uVar11];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
											if (!bVar3) {
												if (__this_01 != null) {
													iVar4 = UnityEngine_AudioClip.get_loadState(__this_01);
													if (iVar4 != 2) {
														UnityEngine_AudioClip.LoadAudioData(__this_01);
													}
													pWVar12 = Wardraft_Audio_GoreAudio_TypeInfo.static_fields;
													iVar4 = pWVar12._PrewarmedClips_k__BackingField;
													if (cRam0000000005e0b624 == '\0') {
														func_0x02600a0c(&Wardraft_Audio_GoreAudio_TypeInfo);
														cRam0000000005e0b624 = '\x01';
														pWVar12 = Wardraft_Audio_GoreAudio_TypeInfo.static_fields;
													}
													pWVar12._PrewarmedClips_k__BackingField = iVar4 + 1;
													this.__2__current = 0x0;
													func_0x026009b8(&this.__2__current,0);
													this.__1__state = 1;
													return true;
												}
												goto LAB_02c80538;
											}
		LAB_02c803ec:
											uVar11 = this.__7__wrap5 + 1;
											this.__7__wrap5 = uVar11;
										}
										*ppUVar9 = 0x0;
										func_0x026009b8(ppUVar9,0);
									}
								}
								uVar11 = this.__7__wrap3 + 1;
								this.__7__wrap3 = uVar11;
							}
						}
		LAB_02c80538:
						ThrowNullReferenceException();
					}
				}
			}
		}
		return false;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Audio_GoreAudio_<Prewarm>d__31_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Audio
[CreateAssetMenu(menuName = "WARDRAFT/Gore Audio", fileName = "GoreAudio")]
public class GoreAudio : ScriptableObject // TypeDefIndex: 1917
{
	// Fields
	[Tooltip("Self headshot (own bullet through the own head). Pitch 1 +/- 5% = 0.95-1.05.")]
	public SoundSet selfHeadshot; // 0x18
	[Header("Head gore (gore_1119): the SAME for every player, gore pack or not")]
	[Tooltip("A small head hit: a crack + a short wet pop (a region damaged).")]
	public SoundSet popSmall; // 0x20
	[Tooltip("A big wet burst (a region / the head blown off).")]
	public SoundSet popBig; // 0x28
	[Tooltip("Chunks landing after a burst (wet splatter).")]
	public SoundSet splat; // 0x30
	[Tooltip("A bullet / blade into a dead body's head.")]
	public SoundSet corpseHit; // 0x38
	[Tooltip("SHOOTER ONLY (2D): a punchy headshot-kill confirm.")]
	public SoundSet headshotConfirm; // 0x40
	[Tooltip("VICTIM ONLY (2D): the muffled ringing after a fatal head hit.")]
	public SoundSet victimRing; // 0x48
	[Tooltip("The neck spurting (decapitation), 3D at the neck.")]
	public SoundSet neckSpurt; // 0x50
	public static int PopsPlayed; // 0x0
	public static int ConfirmsPlayed; // 0x4
	public static int RingsPlayed; // 0x8
	private static GoreAudio cached; // 0x10
	[CompilerGenerated]
	private static int <SelfHeadshotsPlayed>k__BackingField; // 0x18
	public static bool LegacyNoPrewarm; // 0x1C
	[CompilerGenerated]
	private static int <PrewarmedClips>k__BackingField; // 0x20
	[CompilerGenerated]
	private static bool <PrewarmDone>k__BackingField; // 0x24

	// Properties
	public static int SelfHeadshotsPlayed { get; set; }
	public static int PrewarmedClips { get; set; }
	public static bool PrewarmDone { get; set; }

	// Methods

	public static void PlayHeadBreak(Vector3 at, float strength, bool anyGone)
	{
		bool bVar1;
		MethodInfo *pMVar2;
		Wardraft_Audio_GoreAudio_o *x;
		UnityEngine_Object_o *x_00;
		int channel;
		UnityEngine_Vector3_StaticFields *pUVar3;
		System_Action_AudioSource__SoundSet__o *pSVar4;
		Wardraft_Audio_SoundSet_o *set;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o position;

		fVar8 = at.z;
		fVar7 = at.y;
		fVar6 = at.x;
		pMVar2 = (ulong)anyGone;
		x = Wardraft_Audio_GoreAudio.Get(pMVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar2 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		Wardraft_Audio_GoreAudio.PopsPlayed = Wardraft_Audio_GoreAudio.PopsPlayed + 1;
		if (anyGone) {
			fVar5 = strength * 0.25 + 0.75;
			if (strength < 0.0) {
				fVar5 = 0.75;
			}
			Wardraft_Audio_SfxPool.Play(x.popBig,at,fVar5,0,1.0,pMVar2);
			set = x.splat;
			channel = 1;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = 0.8;
			fVar6 = fVar6 + (pUVar3.downVector).x * 0.5;
			fVar7 = fVar7 + (pUVar3.downVector).y * 0.5;
			fVar8 = fVar8 + (pUVar3.downVector).z * 0.5;
		}
		else {
			set = x.popSmall;
			fVar5 = strength * 0.3 + 0.7;
			if (strength < 0.0) {
				fVar5 = 0.7;
			}
			channel = 0;
		}
		position.y = fVar7;
		position.x = fVar6;
		position.z = fVar8;
		x_00 = Wardraft_Audio_SfxPool.Prepare(set,position,fVar5,channel,pMVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		if (x_00 != null) {
			fVar6 = UnityEngine_AudioSource.get_pitch(x_00);
			UnityEngine_AudioSource.set_pitch(x_00,fVar6 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x_00,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x_00,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x_00,set.maxDistance);
				UnityEngine_AudioSource.Play(x_00);
				pSVar4 = Wardraft_Audio_SfxPool.Played;
				if (pSVar4 == null) {
					return;
				}
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,x_00,set,pSVar4.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void PlayCorpseHit(Vector3 at)
	{
		bool bVar1;
		Wardraft_Audio_GoreAudio_o *x;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Object_o *x_00;
		MethodInfo *method_00;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;

		x = Wardraft_Audio_GoreAudio.Get(method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		set = x.corpseHit;
		x_00 = Wardraft_Audio_SfxPool.Prepare(set,at,1.0,1,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		if (x_00 != null) {
			fVar3 = UnityEngine_AudioSource.get_pitch(x_00);
			UnityEngine_AudioSource.set_pitch(x_00,fVar3 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x_00,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x_00,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x_00,set.maxDistance);
				UnityEngine_AudioSource.Play(x_00);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 == null) {
					return;
				}
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x_00,set,pSVar2.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void PlayHeadshotConfirm()
	{
		bool bVar1;
		Wardraft_Audio_GoreAudio_o *x;
		Wardraft_Audio_SoundSet_o *this;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;
		float fVar4;

		x = Wardraft_Audio_GoreAudio.Get(method);
		Wardraft_Audio_GoreAudio.ConfirmsPlayed = Wardraft_Audio_GoreAudio.ConfirmsPlayed + 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		this = x.headshotConfirm;
		method_00 = 0x2;
		if (this != null) {
			value = Wardraft_Audio_SoundSet.Pick(this,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar1) {
				__this_00 = Wardraft_Audio_SfxPool.Next();
				UnityEngine_AudioSource.set_spatialBlend(__this_00,0.0);
				UnityEngine_AudioSource.set_panStereo(__this_00,0.0);
				UnityEngine_AudioSource.set_clip(__this_00,value);
				fVar4 = this.pitch;
				fVar3 = UnityEngine_Random.Range(-this.pitchRandom,this.pitchRandom);
				UnityEngine_AudioSource.set_pitch(__this_00,fVar4 * (fVar3 + 1.0));
				fVar4 = this.volume;
				fVar3 = UnityEngine_Random.Range(0.0,this.volumeRandom);
				fVar3 = fVar4 * 1.0 * (1.0 - fVar3);
				if (1.0 < fVar3) {
					fVar3 = 1.0;
				}
				UnityEngine_AudioSource.set_volume(__this_00,fVar3);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(__this_00,2);
				UnityEngine_AudioSource.Play(__this_00);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,__this_00,this,pSVar2.method);
					return;
				}
			}
		}
		return;
	}

	public static void PlayVictimRing()
	{
		bool bVar1;
		Wardraft_Audio_GoreAudio_o *x;
		Wardraft_Audio_SoundSet_o *this;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;
		float fVar4;

		x = Wardraft_Audio_GoreAudio.Get(method);
		Wardraft_Audio_GoreAudio.RingsPlayed = Wardraft_Audio_GoreAudio.RingsPlayed + 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		this = x.victimRing;
		method_00 = 0x2;
		if (this != null) {
			value = Wardraft_Audio_SoundSet.Pick(this,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar1) {
				__this_00 = Wardraft_Audio_SfxPool.Next();
				UnityEngine_AudioSource.set_spatialBlend(__this_00,0.0);
				UnityEngine_AudioSource.set_panStereo(__this_00,0.0);
				UnityEngine_AudioSource.set_clip(__this_00,value);
				fVar4 = this.pitch;
				fVar3 = UnityEngine_Random.Range(-this.pitchRandom,this.pitchRandom);
				UnityEngine_AudioSource.set_pitch(__this_00,fVar4 * (fVar3 + 1.0));
				fVar4 = this.volume;
				fVar3 = UnityEngine_Random.Range(0.0,this.volumeRandom);
				fVar3 = fVar4 * 1.0 * (1.0 - fVar3);
				if (1.0 < fVar3) {
					fVar3 = 1.0;
				}
				UnityEngine_AudioSource.set_volume(__this_00,fVar3);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(__this_00,2);
				UnityEngine_AudioSource.Play(__this_00);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,__this_00,this,pSVar2.method);
					return;
				}
			}
		}
		return;
	}

	public static void PlayNeckSpurt(Vector3 at)
	{
		bool bVar1;
		Wardraft_Audio_GoreAudio_o *x;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Object_o *x_00;
		MethodInfo *method_00;
		System_Action_AudioSource__SoundSet__o *pSVar2;
		float fVar3;

		x = Wardraft_Audio_GoreAudio.Get(method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		set = x.neckSpurt;
		x_00 = Wardraft_Audio_SfxPool.Prepare(set,at,1.0,1,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		if (x_00 != null) {
			fVar3 = UnityEngine_AudioSource.get_pitch(x_00);
			UnityEngine_AudioSource.set_pitch(x_00,fVar3 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x_00,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x_00,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x_00,set.maxDistance);
				UnityEngine_AudioSource.Play(x_00);
				pSVar2 = Wardraft_Audio_SfxPool.Played;
				if (pSVar2 == null) {
					return;
				}
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,x_00,set,pSVar2.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_SelfHeadshotsPlayed()
	{
		return Wardraft_Audio_GoreAudio._SelfHeadshotsPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SelfHeadshotsPlayed(int value)
	{
		Wardraft_Audio_GoreAudio._SelfHeadshotsPlayed_k__BackingField = value;
		return;
	}

	public static GoreAudio Get()
	{
		bool bVar1;
		Wardraft_Audio_GoreAudio_o **ppWVar2;
		Wardraft_Audio_GoreAudio_o *pWVar3;

		pWVar3 = Wardraft_Audio_GoreAudio.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (bVar1) {
			pWVar3 =  UnityEngine_Resources.Load<object>("GoreAudio", Method_UnityEngine_Resources_Load<GoreAudio>__);
			ppWVar2 = &Wardraft_Audio_GoreAudio.cached;
			*ppWVar2 = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
			pWVar3 = Wardraft_Audio_GoreAudio.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (bVar1) {
				pWVar3 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<GoreAudio>__);
				ppWVar2 = &Wardraft_Audio_GoreAudio.cached;
				*ppWVar2 = pWVar3;
				func_0x026009b8(ppWVar2,pWVar3);
			}
		}
		return Wardraft_Audio_GoreAudio.cached;
	}

	[CompilerGenerated]
	public static int get_PrewarmedClips()
	{
		return Wardraft_Audio_GoreAudio._PrewarmedClips_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_PrewarmedClips(int value)
	{
		Wardraft_Audio_GoreAudio._PrewarmedClips_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_PrewarmDone()
	{
		return Wardraft_Audio_GoreAudio._PrewarmDone_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_PrewarmDone(bool value)
	{
		Wardraft_Audio_GoreAudio._PrewarmDone_k__BackingField = value;
		return;
	}

	[IteratorStateMachine(typeof(GoreAudio.<Prewarm>d__31))]
	public static IEnumerator Prewarm()
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Audio_GoreAudio_<Prewarm>d__31_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		return this;
	}

	public static void PlaySelfHeadshot(Vector3 headPosition)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Audio_GoreAudio_o *x;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Object_o *x_00;
		MethodInfo *method_00;
		Wardraft_Audio_GoreAudio_StaticFields *pWVar3;
		System_Action_AudioSource__SoundSet__o *pSVar4;
		float fVar5;

		pWVar3 = Wardraft_Audio_GoreAudio_TypeInfo.static_fields;
		iVar1 = pWVar3._SelfHeadshotsPlayed_k__BackingField;
		if (cRam0000000005e0b621 == '\0') {
			method = func_0x02600a0c(&Wardraft_Audio_GoreAudio_TypeInfo);
			cRam0000000005e0b621 = '\x01';
			pWVar3 = Wardraft_Audio_GoreAudio_TypeInfo.static_fields;
		}
		pWVar3._SelfHeadshotsPlayed_k__BackingField = iVar1 + 1;
		x = Wardraft_Audio_GoreAudio.Get(method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			return;
		}
		set = x.selfHeadshot;
		x_00 = Wardraft_Audio_SfxPool.Prepare(set,headPosition,1.0,0,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar2) {
			return;
		}
		if (x_00 != null) {
			fVar5 = UnityEngine_AudioSource.get_pitch(x_00);
			UnityEngine_AudioSource.set_pitch(x_00,fVar5 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x_00,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x_00,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x_00,set.maxDistance);
				UnityEngine_AudioSource.Play(x_00);
				pSVar4 = Wardraft_Audio_SfxPool.Played;
				if (pSVar4 == null) {
					return;
				}
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,x_00,set,pSVar4.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		MethodInfo *extraout_x1;

		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.05;
		pWVar1.volume = 1.0;
		pWVar1.volumeRandom = 0.0;
		pWVar1.minDistance = 4.0;
		pWVar1.maxDistance = 40.0;
		this.selfHeadshot = pWVar1;
		func_0x026009b8(&this.selfHeadshot,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitchRandom = 0.06;
		pWVar1.minDistance = 3.0;
		pWVar1.maxDistance = 40.0;
		pWVar1.volume = 0.85;
		pWVar1.volumeRandom = 0.1;
		this.popSmall = pWVar1;
		func_0x026009b8(&this.popSmall,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitchRandom = 0.05;
		pWVar1.minDistance = 4.0;
		pWVar1.maxDistance = 50.0;
		pWVar1.volume = 1.0;
		pWVar1.volumeRandom = 0.05;
		this.popBig = pWVar1;
		func_0x026009b8(&this.popBig,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitchRandom = 0.08;
		pWVar1.minDistance = 2.0;
		pWVar1.maxDistance = 25.0;
		pWVar1.volume = 0.55;
		pWVar1.volumeRandom = 0.2;
		this.splat = pWVar1;
		func_0x026009b8(&this.splat,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitchRandom = 0.07;
		pWVar1.minDistance = 2.5;
		pWVar1.maxDistance = 30.0;
		pWVar1.volume = 0.75;
		pWVar1.volumeRandom = 0.15;
		this.corpseHit = pWVar1;
		func_0x026009b8(&this.corpseHit,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitchRandom = 0.03;
		pWVar1.volume = 0.7;
		pWVar1.volumeRandom = 0.0;
		this.headshotConfirm = pWVar1;
		func_0x026009b8(&this.headshotConfirm,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitchRandom = 0.0;
		pWVar1.volume = 0.6;
		pWVar1.volumeRandom = 0.0;
		this.victimRing = pWVar1;
		func_0x026009b8(&this.victimRing,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		pWVar1.pitchRandom = 0.05;
		pWVar1.minDistance = 2.0;
		pWVar1.maxDistance = 20.0;
		pWVar1.volume = 0.6;
		pWVar1.volumeRandom = 0.1;
		this.neckSpurt = pWVar1;
		func_0x026009b8(&this.neckSpurt,pWVar1);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

