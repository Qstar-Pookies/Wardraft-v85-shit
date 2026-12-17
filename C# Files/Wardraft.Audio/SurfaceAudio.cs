// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class SurfaceAudio.Entry // TypeDefIndex: 1929
{
	// Fields
	public SurfaceType surface; // 0x10
	[Tooltip("Hand slapping / pushing off this surface. Keep it QUIET (Gorilla Tag level).")]
	public SoundSet tap; // 0x18
	[Tooltip("A bullet hitting this surface.")]
	public SoundSet impact; // 0x20

	// Methods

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
		this.tap = pWVar1;
		func_0x026009b8(&this.tap,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		this.impact = pWVar1;
		func_0x026009b8(&this.impact,pWVar1);
		return;
	}
}

// Namespace: Wardraft.Audio
[CreateAssetMenu(menuName = "WARDRAFT/Surface Audio", fileName = "SurfaceAudio")]
public class SurfaceAudio : ScriptableObject // TypeDefIndex: 1930
{
	// Fields
	public SurfaceAudio.Entry[] surfaces; // 0x18
	[Tooltip("A bullet hitting a player's body (soft, not gory).")]
	public SoundSet fleshImpact; // 0x20
	[Tooltip("Hand speed (m/s) for a full-volume tap. Slower taps are quieter.")]
	[Header("Hand taps")]
	public float fullTapSpeed; // 0x28
	[Tooltip("Taps slower than this (m/s) make no sound (resting a hand on the floor).")]
	public float minTapSpeed; // 0x2C
	[Tooltip("The same hand can't tap again for this long (s).")]
	public float tapCooldown; // 0x30
	private static SurfaceAudio cached; // 0x0
	private static bool preloaded; // 0x8
	private static float lastImpactTime; // 0xC
	private static Vector3 lastImpactPos; // 0x10
	private static SurfaceType lastImpactType; // 0x1C
	[CompilerGenerated]
	private static int <FleshImpactsPlayed>k__BackingField; // 0x20
	private static float lastFleshTime; // 0x24
	private static Vector3 lastFleshPos; // 0x28

	// Properties
	public static int FleshImpactsPlayed { get; set; }

	// Methods

	public static SurfaceAudio Get()
	{
		bool bVar1;
		Wardraft_Audio_SurfaceAudio_o *pWVar2;

		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Audio_SurfaceAudio.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("SurfaceAudio", Method_UnityEngine_Resources_Load<SurfaceAudio>__);
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Audio_SurfaceAudio_TypeInfo);
			}
			Wardraft_Audio_SurfaceAudio.cached = pWVar2;
			func_0x026009b8(Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields,pWVar2);
		}
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_SurfaceAudio.cached;
	}

	public SurfaceAudio.Entry Find(SurfaceType type)
	{
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar1;
		Wardraft_Audio_SurfaceAudio_Entry_array *pWVar2;
		int iVar3;
		int iVar4;

		pWVar2 = this.surfaces;
		if (pWVar2 != null) {
			while (pWVar2.Length != 0) {
				iVar3 = (int)pWVar2.Length;
				if (0 < iVar3) {
					iVar4 = 0;
					do {
						pWVar1 = pWVar2[iVar4];
						if (pWVar1.surface == type) {
							return pWVar1;
						}
						iVar4 = iVar4 + 1;
					} while (iVar3 != iVar4);
				}
				if (7 < type - 5U) {
					if (iVar3 != 0) {
						return pWVar2[0];
					}
					ThrowIndexOutOfRangeException();
				}
				type = *(int *)(&UNK_0119114c /* constant table: int[] {3, 1, 4, 6} */ + (long)(int)(type - 5U) * 4);
			}
		}
		return 0x0;
	}

	public static bool PlayTap(SurfaceType type, Vector3 position, float speed, bool remote = False)
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		Wardraft_Audio_SurfaceAudio_c *method_00;
		Wardraft_Audio_SurfaceAudio_o *this;
		Wardraft_Audio_SurfaceAudio_Entry_o *method_01;
		Wardraft_Audio_PlayerAudioSettings_o *pWVar3;
		UnityEngine_AnimationCurve_o *method_02;
		MethodInfo *method_03;
		UnityEngine_AnimationCurve_o *metersCurve;
		System_Action_AudioSource__SoundSet__o *pSVar4;
		Wardraft_Audio_SoundSet_o *pWVar5;
		float fVar6;
		float fVar7;

		method_00 = Wardraft_Audio_SurfaceAudio_TypeInfo;
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		this = Wardraft_Audio_SurfaceAudio.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_03 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (bVar1) {
			return false;
		}
		if (this != null) {
			if (speed < this.minTapSpeed) {
				return false;
			}
			method_01 = Wardraft_Audio_SurfaceAudio.Find(this,type,method_03);
			if (method_01 == null) {
				return false;
			}
			fVar6 = this.minTapSpeed * 0.5;
			fVar7 = 0.0;
			if (fVar6 != this.fullTapSpeed) {
				fVar6 = (speed - fVar6) / (this.fullTapSpeed - fVar6);
				fVar7 = 0.0;
				if ((0.0 <= fVar6) && (fVar7 = 1.0, fVar6 <= 1.0)) {
					fVar7 = fVar6;
				}
			}
			fVar7 = fVar7 * 0.65 + 0.35;
			if (!remote) {
				pWVar5 = method_01.tap;
				pUVar2 =  Wardraft_Audio_SfxPool.Prepare(pWVar5,position,fVar7,1,method_03);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
				if (bVar1) {
					return false;
				}
				if (pUVar2 != null) {
					fVar7 = UnityEngine_AudioSource.get_pitch(pUVar2);
					UnityEngine_AudioSource.set_pitch(pUVar2,fVar7 * 1.0);
					UnityEngine_AudioSource.set_rolloffMode(pUVar2,0);
					if (pWVar5 != null) {
						UnityEngine_AudioSource.set_minDistance(pUVar2,pWVar5.minDistance);
						UnityEngine_AudioSource.set_maxDistance(pUVar2,pWVar5.maxDistance);
						UnityEngine_AudioSource.Play(pUVar2);
						pSVar4 = Wardraft_Audio_SfxPool.Played;
						if (pSVar4 != null) {
							(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pUVar2,pWVar5,pSVar4.method);
						}
						return true;
					}
				}
				ThrowNullReferenceException();
			}
			pWVar3 = Wardraft_Audio_PlayerAudioSettings.Get(method_01);
			if (pWVar3 != null) {
				fVar6 = pWVar3.remoteTapVolume;
				pWVar5 = method_01.tap;
				metersCurve = pWVar3.remoteTapRolloff;
				method_02 = metersCurve;
				pUVar2 =  Wardraft_Audio_SfxPool.Prepare(pWVar5,position,fVar7 * fVar6,1,method_02);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
				if (bVar1) {
					bVar1 = false;
				}
				else {
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Audio_AudioMix.ApplyRolloff(pUVar2,metersCurve);
					UnityEngine_AudioSource.Play(pUVar2);
					pSVar4 = Wardraft_Audio_SfxPool.Played;
					if (pSVar4 != null) {
						(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pUVar2,pWVar5,pSVar4.method);
					}
					bVar1 = true;
				}
				return bVar1;
			}
		}
		ThrowNullReferenceException();
	}

	public static void PreloadAll()
	{
		bool bVar1;
		uint uVar2;
		Wardraft_Audio_SurfaceAudio_c *pWVar3;
		Wardraft_Audio_SurfaceAudio_o *x;
		Wardraft_Audio_SoundSet_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		ulong uVar5;
		UnityEngine_AudioClip_o *this;
		Wardraft_Audio_SoundSet_o *pWVar6;
		UnityEngine_AudioClip_array *pUVar7;
		ulong uVar8;
		Wardraft_Audio_SurfaceAudio_Entry_array *pWVar9;
		long lVar10;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar11;

		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Audio_SurfaceAudio.preloaded == false) {
			pWVar3 = Wardraft_Audio_SurfaceAudio_TypeInfo;
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			x = Wardraft_Audio_SurfaceAudio.Get(pWVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				method_00 = extraout_x1;
				if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				pWVar3 = Wardraft_Audio_SurfaceAudio_TypeInfo;
				Wardraft_Audio_SurfaceAudio.preloaded = true;
				if (x == null) {
		LAB_02c83efc:
					ThrowNullReferenceException();
				}
				pWVar9 = x.surfaces;
				if ((pWVar9 != null) && (uVar2 = (uint)pWVar9.Length, 0 < (int)uVar2)) {
					lVar10 = 0;
					do {
						pWVar11 = pWVar9[lVar10];
						if (pWVar11 == null) goto LAB_02c83efc;
						pWVar6 = pWVar11.tap;
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_01;
						}
						Wardraft_Audio_SurfaceAudio.<PreloadAll>g__Load_11_0(pWVar6,method_00);
						Wardraft_Audio_SurfaceAudio.<PreloadAll>g__Load_11_0(pWVar11.impact,method_01);
						uVar2 = (uint)pWVar9.Length;
						lVar10 = lVar10 + 1;
						pWVar3 = Wardraft_Audio_SurfaceAudio_TypeInfo;
						method_00 = extraout_x1_02;
					} while ((int)lVar10 < (int)uVar2);
				}
				pWVar6 = x.fleshImpact;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = pWVar6;
				if (((pWVar6 != null) && (pUVar7 = pWVar6.clips, pUVar7 != null)) && (0 < (int)pUVar7.Length)) {
					uVar8 = 0;
					uVar5 = pUVar7.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar8) {
							ThrowIndexOutOfRangeException(pWVar4);
						}
						this = pUVar7[uVar8];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(this,null);
						pWVar4 = (ulong)bVar1;
						if (bVar1) {
							uVar2 = UnityEngine_AudioClip.get_loadState(this);
							pWVar4 = (ulong)uVar2;
							if (uVar2 == 0) {
								bVar1 = UnityEngine_AudioClip.LoadAudioData(this);
								pWVar4 = (ulong)bVar1;
							}
						}
						uVar2 = (uint)pUVar7.Length;
						uVar5 = (ulong)uVar2;
						uVar8 = uVar8 + 1;
					} while ((long)uVar8 < (long)(int)uVar2);
				}
				return;
			}
		}
		return;
	}

	public static void PlayImpact(SurfaceType type, Vector3 position)
	{
		Wardraft_Audio_SurfaceAudio_c *method_00;
		bool bVar1;
		UnityEngine_Object_o *x;
		Wardraft_Audio_SurfaceAudio_o *this;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar2;
		Wardraft_Audio_SoundSet_o *set;
		MethodInfo *method_01;
		System_Action_AudioSource__SoundSet__o *pSVar3;
		Wardraft_Audio_SurfaceAudio_StaticFields *pWVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar5 = UnityEngine_Time.get_time();
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
		if (0.0 <= pWVar4.lastImpactTime) {
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
			}
			if (pWVar4.lastImpactType == type) {
				if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
				}
				if (fVar5 - pWVar4.lastImpactTime < 0.04) {
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
					}
					fVar6 = position.x - (pWVar4.lastImpactPos).x;
					fVar7 = position.y - (pWVar4.lastImpactPos).y;
					fVar8 = position.z - (pWVar4.lastImpactPos).z;
					if (fVar6 * fVar6 + fVar7 * fVar7 + fVar8 * fVar8 < 2.25) {
						return;
					}
				}
			}
		}
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = Wardraft_Audio_SurfaceAudio_TypeInfo;
		pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
		pWVar4.lastImpactTime = fVar5;
		(pWVar4.lastImpactPos).x = position.x;
		(pWVar4.lastImpactPos).y = position.y;
		(pWVar4.lastImpactPos).z = position.z;
		method_00.static_fields.lastImpactType = type;
		this = Wardraft_Audio_SurfaceAudio.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			pWVar2 = Wardraft_Audio_SurfaceAudio.Find(this,type,method_01);
			if (pWVar2 != null) {
				set = pWVar2.impact;
				x = Wardraft_Audio_SfxPool.Prepare(set,position,1.0,5,method_01);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if (x != null) {
						fVar5 = UnityEngine_AudioSource.get_pitch(x);
						UnityEngine_AudioSource.set_pitch(x,fVar5 * 1.0);
						UnityEngine_AudioSource.set_rolloffMode(x,0);
						if (set != null) {
							UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
							UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
							UnityEngine_AudioSource.Play(x);
							pSVar3 = Wardraft_Audio_SfxPool.Played;
							if (pSVar3 == null) {
								return;
							}
							(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,x,set,pSVar3.method);
							return;
						}
					}
					ThrowNullReferenceException();
				}
				return;
			}
		}
		return;
	}

	[CompilerGenerated]
	public static int get_FleshImpactsPlayed()
	{
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_SurfaceAudio._FleshImpactsPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FleshImpactsPlayed(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_SurfaceAudio_TypeInfo,method);
		}
		Wardraft_Audio_SurfaceAudio._FleshImpactsPlayed_k__BackingField = value;
		return;
	}

	public static void PlayFleshImpact(Vector3 position)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_Audio_SurfaceAudio_c *method_00;
		Wardraft_Audio_SurfaceAudio_o *x_00;
		Wardraft_Audio_SoundSet_o *set;
		MethodInfo *method_01;
		System_Action_AudioSource__SoundSet__o *pSVar3;
		Wardraft_Audio_SurfaceAudio_StaticFields *pWVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar5 = UnityEngine_Time.get_time();
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
		fVar6 = pWVar4.lastFleshTime;
		if (0.0 <= fVar6) {
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
				fVar6 = pWVar4.lastFleshTime;
			}
			if (fVar5 - fVar6 < 0.04) {
				if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
				}
				fVar6 = position.x - (pWVar4.lastFleshPos).x;
				fVar7 = position.y - (pWVar4.lastFleshPos).y;
				fVar8 = position.z - (pWVar4.lastFleshPos).z;
				if (fVar6 * fVar6 + fVar7 * fVar7 + fVar8 * fVar8 < 2.25) {
					return;
				}
			}
		}
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = Wardraft_Audio_SurfaceAudio_TypeInfo;
		pWVar4 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
		pWVar4.lastFleshTime = fVar5;
		(pWVar4.lastFleshPos).x = position.x;
		(pWVar4.lastFleshPos).y = position.y;
		(pWVar4.lastFleshPos).z = position.z;
		if ((method_00._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = Wardraft_Audio_SurfaceAudio_TypeInfo;
		}
		iVar1 = method_00.static_fields._FleshImpactsPlayed_k__BackingField;
		if ((method_00._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = Wardraft_Audio_SurfaceAudio_TypeInfo;
		}
		method_00.static_fields._FleshImpactsPlayed_k__BackingField = iVar1 + 1;
		x_00 = Wardraft_Audio_SurfaceAudio.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			set = x_00.fleshImpact;
			x = Wardraft_Audio_SfxPool.Prepare(set,position,1.0,5,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				if (x != null) {
					fVar5 = UnityEngine_AudioSource.get_pitch(x);
					UnityEngine_AudioSource.set_pitch(x,fVar5 * 1.0);
					UnityEngine_AudioSource.set_rolloffMode(x,0);
					if (set != null) {
						UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
						UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
						UnityEngine_AudioSource.Play(x);
						pSVar3 = Wardraft_Audio_SfxPool.Played;
						if (pSVar3 == null) {
							return;
						}
						(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,x,set,pSVar3.method);
						return;
					}
				}
				ThrowNullReferenceException();
			}
			return;
		}
		return;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		__this_00.pitch = 1.0;
		__this_00.pitchRandom = 0.08;
		__this_00.volume = 0.3;
		__this_00.volumeRandom = 0.2;
		__this_00.minDistance = 0.5;
		__this_00.maxDistance = 12.0;
		__this_00.last = -1;
		System_Object.ctor(__this_00);
		this.fleshImpact = __this_00;
		func_0x026009b8(&this.fleshImpact,__this_00);
		this.tapCooldown = 0.12;
		this.fullTapSpeed = 3.0;
		this.minTapSpeed = 0.35;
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

	private static void .cctor()
	{
		Wardraft_Audio_SurfaceAudio_StaticFields *pWVar1;

		pWVar1 = Wardraft_Audio_SurfaceAudio_TypeInfo.static_fields;
		pWVar1.lastImpactTime = -1.0;
		pWVar1.lastFleshTime = -1.0;
		return;
	}

	[CompilerGenerated]
	internal static void <PreloadAll>g__Load|11_0(SoundSet set)
	{
		bool bVar1;
		uint uVar2;
		Wardraft_Audio_SoundSet_o *pWVar3;
		ulong uVar4;
		UnityEngine_AudioClip_o *this;
		UnityEngine_AudioClip_array *pUVar5;
		ulong uVar6;

		pWVar3 = set;
		if (((set != null) && (pUVar5 = set.clips, pUVar5 != null)) && (0 < (int)pUVar5.Length)) {
			uVar6 = 0;
			uVar4 = pUVar5.Length & 0xffffffff;
			do {
				if (uVar4 <= uVar6) {
					ThrowIndexOutOfRangeException(pWVar3);
				}
				this = pUVar5[uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(this,null);
				pWVar3 = (ulong)bVar1;
				if (bVar1) {
					uVar2 = UnityEngine_AudioClip.get_loadState(this);
					pWVar3 = (ulong)uVar2;
					if (uVar2 == 0) {
						bVar1 = UnityEngine_AudioClip.LoadAudioData(this);
						pWVar3 = (ulong)bVar1;
					}
				}
				uVar2 = (uint)pUVar5.Length;
				uVar4 = (ulong)uVar2;
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar2);
		}
		return;
	}
}

