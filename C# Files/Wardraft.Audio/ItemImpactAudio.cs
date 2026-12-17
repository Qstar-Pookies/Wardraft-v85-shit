// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class ItemImpactAudio.SurfaceSounds // TypeDefIndex: 1919
{
	// Fields
	public SurfaceType surface; // 0x10
	[Tooltip("The main hit sound on this surface.")]
	public SoundSet main; // 0x18
	[Tooltip("Optional second sound played at the same time (e.g. the item's own rattle). Empty = none.")]
	public SoundSet layer; // 0x20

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
		this.main = pWVar1;
		func_0x026009b8(&this.main,pWVar1);
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		pWVar1.minDistance = 0.5;
		pWVar1.maxDistance = 12.0;
		pWVar1.pitch = 1.0;
		pWVar1.pitchRandom = 0.08;
		pWVar1.volume = 0.3;
		pWVar1.volumeRandom = 0.2;
		pWVar1.last = -1;
		System_Object.ctor(pWVar1);
		this.layer = pWVar1;
		func_0x026009b8(&this.layer,pWVar1);
		return;
	}
}

// Namespace: 
[Serializable]
public class ItemImpactAudio.ItemSounds // TypeDefIndex: 1920
{
	// Fields
	public ItemSoundType type; // 0x10
	[Tooltip("One entry per surface. A surface without an entry uses the first one.")]
	public ItemImpactAudio.SurfaceSounds[] surfaces; // 0x18

	// Methods

	public ItemImpactAudio.SurfaceSounds Find(SurfaceType s)
	{
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_o *pWVar1;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_array *pWVar2;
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
						if (pWVar1.surface == s) {
							return pWVar1;
						}
						iVar4 = iVar4 + 1;
					} while (iVar3 != iVar4);
				}
				if (7 < s - 5U) {
					if (iVar3 != 0) {
						return pWVar2[0];
					}
					ThrowIndexOutOfRangeException();
				}
				s = *(int *)(&UNK_0119114c /* constant table: int[] {3, 1, 4, 6} */ + (long)(int)(s - 5U) * 4);
			}
		}
		return 0x0;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Audio
[CreateAssetMenu(menuName = "WARDRAFT/Item Impact Audio", fileName = "ItemImpactAudio")]
public class ItemImpactAudio : ScriptableObject // TypeDefIndex: 1921
{
	// Fields
	[Tooltip("Sounds per item type. A type without an entry uses the first one (None is always silent).")]
	public ItemImpactAudio.ItemSounds[] items; // 0x18
	[Header("Impact speed")]
	[Tooltip("Hits slower than this (m/s, into the surface) are silent: resting, sliding, jitter.")]
	public float minImpactSpeed; // 0x20
	[Tooltip("Hits this fast (m/s) or faster play at full volume (a hard throw).")]
	public float fullImpactSpeed; // 0x24
	[Tooltip("Volume of the softest audible hit (fraction of full).")]
	[Range(0, 1)]
	public float minVolume; // 0x28
	[Tooltip("Pitch at the softest hit -> at the hardest hit (multiplies the sound's own random pitch).")]
	public Vector2 speedPitch; // 0x2C
	[Header("No spam")]
	[Tooltip("The same item can't make another impact sound for this long (s).")]
	public float cooldown; // 0x34
	[Tooltip("Hits within this time (s) after the previous one count as bounces...")]
	public float bounceWindow; // 0x38
	[Range(0, 1)]
	[Tooltip("...and are this much quieter.")]
	public float bounceVolume; // 0x3C
	[Tooltip("At most this many impacts per second are sent over the network (the rest only play locally).")]
	public int maxNetworkImpactsPerSecond; // 0x40
	private static ItemImpactAudio cached; // 0x0
	private static bool preloaded; // 0x8

	// Methods

	public static ItemImpactAudio Get()
	{
		bool bVar1;
		Wardraft_Audio_ItemImpactAudio_o *pWVar2;

		pWVar2 = Wardraft_Audio_ItemImpactAudio.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ItemImpactAudio", Method_UnityEngine_Resources_Load<ItemImpactAudio>__);
			Wardraft_Audio_ItemImpactAudio.cached = pWVar2;
			func_0x026009b8(Wardraft_Audio_ItemImpactAudio_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Audio_ItemImpactAudio.cached;
	}

	public ItemImpactAudio.ItemSounds Find(ItemSoundType type)
	{
		Wardraft_Audio_ItemImpactAudio_ItemSounds_o *pWVar1;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_array *pWVar2;
		int iVar3;
		int iVar4;

		if (((type == 0) || (pWVar2 = this.items, pWVar2 == null)) || (pWVar2.Length == 0)) {
			pWVar1 = 0x0;
		}
		else {
			iVar3 = (int)pWVar2.Length;
			if (0 < iVar3) {
				iVar4 = 0;
				do {
					pWVar1 = pWVar2[iVar4];
					if (pWVar1.type == type) {
						return pWVar1;
					}
					iVar4 = iVar4 + 1;
				} while (iVar3 != iVar4);
			}
			pWVar1 = pWVar2[0];
		}
		return pWVar1;
	}

	public float Intensity(float speed)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar2 = this.minImpactSpeed;
		fVar1 = -1.0;
		if (fVar2 <= speed) {
			fVar3 = fVar2 + 0.01;
			if (fVar2 + 0.01 <= this.fullImpactSpeed) {
				fVar3 = this.fullImpactSpeed;
			}
			fVar1 = 0.0;
			if (((fVar2 != fVar3) && (fVar2 = (speed - fVar2) / (fVar3 - fVar2), 0.0 <= fVar2)) && (fVar1 = 1.0, fVar2 <= 1.0)) {
				fVar1 = fVar2;
			}
		}
		return fVar1;
	}

	public static bool Play(ItemSoundType type, SurfaceType surface, Vector3 position, float intensity)
	{
		bool bVar1;
		bool bVar2;
		MethodInfo *pMVar3;
		Wardraft_Audio_ItemImpactAudio_o *this;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_o *__this_00;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_o *pWVar4;
		Wardraft_Audio_SoundSet_o *set;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		pMVar3 = (ulong)(uint)type;
		this = Wardraft_Audio_ItemImpactAudio.Get(pMVar3);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar3 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		bVar2 = false;
		if ((0.0 <= intensity) && (!bVar1)) {
			if (this == null) {
		LAB_02c808b8:
				ThrowNullReferenceException();
			}
			__this_00 = Wardraft_Audio_ItemImpactAudio.Find(this,type,pMVar3);
			if ((__this_00 == null) || (pWVar4 = Wardraft_Audio_ItemImpactAudio_ItemSounds.Find(__this_00,surface,pMVar3), pWVar4 == null)) {
				bVar2 = false;
			}
			else {
				fVar8 = this.minVolume;
				if (1.0 < intensity) {
					intensity = 1.0;
				}
				fVar5 = (float)func_0x05699ba0(intensity,0x3f4ccccd);
				fVar7 = (this.speedPitch).x;
				fVar6 = fVar5;
				if (1.0 < fVar5) {
					fVar6 = 1.0;
				}
				if (fVar5 < 0.0) {
					fVar6 = 0.0;
				}
				fVar8 = fVar8 + fVar6 * (1.0 - fVar8);
				fVar7 = fVar7 + intensity * ((this.speedPitch).y - fVar7);
				bVar2 = Wardraft_Audio_SfxPool.Play(pWVar4.main,position,fVar8,1,fVar7,pMVar3);
				set = pWVar4.layer;
				if (set == null) goto LAB_02c808b8;
				if ((set.clips != null) && ((int)set.clips.Length != 0))
				{
					bVar1 = Wardraft_Audio_SfxPool.Play(set,position,fVar8,1,fVar7,pMVar3);
					bVar2 = bVar2 || bVar1;
				}
			}
		}
		return bVar2;
	}

	public static void PreloadAll()
	{
		bool bVar1;
		Wardraft_Audio_ItemImpactAudio_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		ulonglong uVar2;
		uint uVar3;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_array *pWVar4;
		uint uVar5;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_array *pWVar6;
		long lVar7;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_o *pWVar8;

		if (Wardraft_Audio_ItemImpactAudio.preloaded == false) {
			x = Wardraft_Audio_ItemImpactAudio.Get(method);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (x == null) {
		LAB_02c80c04:
					ThrowNullReferenceException();
				}
				pWVar4 = x.items;
				if (pWVar4 != null) {
					Wardraft_Audio_ItemImpactAudio.preloaded = true;
					uVar2 = pWVar4.Length;
					if (0 < (int)uVar2) {
						uVar5 = 0;
						method_00 = extraout_x1;
						do {
							if ((uint)uVar2 <= uVar5) {
		LAB_02c80c08:
								ThrowIndexOutOfRangeException();
							}
							if (pWVar4[(int)uVar5] == null) goto LAB_02c80c04;
							pWVar6 = pWVar4[(int)uVar5].surfaces;
							if ((pWVar6 != null) && (uVar3 = (uint)pWVar6.Length, 0 < (int)uVar3)) {
								lVar7 = 0;
								do {
									if (uVar3 <= (uint)lVar7) goto LAB_02c80c08;
									pWVar8 = pWVar6[lVar7];
									if (pWVar8 == null) goto LAB_02c80c04;
									Wardraft_Audio_ItemImpactAudio.<PreloadAll>g__Load_17_0(pWVar8.main,method_00);
									Wardraft_Audio_ItemImpactAudio.<PreloadAll>g__Load_17_0(pWVar8.layer,method_01);
									uVar3 = (uint)pWVar6.Length;
									lVar7 = lVar7 + 1;
									method_00 = extraout_x1_00;
								} while ((int)lVar7 < (int)uVar3);
								uVar2 = pWVar4.Length;
							}
							uVar5 = uVar5 + 1;
						} while ((int)uVar5 < (int)uVar2);
					}
				}
			}
		}
		return;
	}

	public void .ctor()
	{
		this.minImpactSpeed = 0.7;
		this.fullImpactSpeed = 6.0;
		this.minVolume = 0.15;
		(this.speedPitch).x = 1.05;
		(this.speedPitch).y = 0.95;
		this.cooldown = 0.09;
		this.bounceWindow = 0.4;
		this.bounceVolume = 0.6;
		this.maxNetworkImpactsPerSecond = 0x14;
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

	[CompilerGenerated]
	internal static void <PreloadAll>g__Load|17_0(SoundSet set)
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

