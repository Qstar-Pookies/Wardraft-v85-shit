// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
[CreateAssetMenu(menuName = "WARDRAFT/Player Audio Settings", fileName = "PlayerAudioSettings")]
public class PlayerAudioSettings : ScriptableObject // TypeDefIndex: 1925
{
	// Fields
	[Header("Other players' hand taps")]
	[Range(0.2, 4)]
	[Tooltip("Their taps are this much louder than your own (your own tap volume is on SurfaceAudio).")]
	public float remoteTapVolume; // 0x18
	[Tooltip("Distance (m) → volume. Clear within ~3-5 m, faint out to ~15-20 m.")]
	public AnimationCurve remoteTapRolloff; // 0x20
	[Header("Other players moving fast (cloth / air whoosh)")]
	[Tooltip("Silent below this speed (m/s): standing still / slow moves make no sound.")]
	public float movementMinSpeed; // 0x28
	[Tooltip("Full movement volume at this speed (m/s) and above.")]
	public float movementFullSpeed; // 0x2C
	[Tooltip("Volume at full speed. Keep it subtle.")]
	[Range(0, 1)]
	public float movementVolume; // 0x30
	[Tooltip("Pitch at the minimum / full speed.")]
	public Vector2 movementPitch; // 0x34
	public AnimationCurve movementRolloff; // 0x40
	[Header("Other players' guns: reloads, mags, slides, charging handles, dry fire")]
	[Tooltip("Their gun handling sounds are this much louder than the gun's own volume (yours stay the same).")]
	[Range(1, 4)]
	public float remoteMechanicalVolume; // 0x48
	[Tooltip("Distance (m) → volume. Audible at mid range, so a careful listener hears a reload nearby.")]
	public AnimationCurve remoteMechanicalRolloff; // 0x50
	[Header("Other players grabbing / dropping items")]
	public SoundSet remoteGrab; // 0x58
	public SoundSet remoteDrop; // 0x60
	private static PlayerAudioSettings cached; // 0x0

	// Methods

	public static PlayerAudioSettings Get()
	{
		bool bVar1;
		Wardraft_Audio_PlayerAudioSettings_o *pWVar2;

		pWVar2 = Wardraft_Audio_PlayerAudioSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("PlayerAudioSettings",  Method_UnityEngine_Resources_Load<PlayerAudioSettings>__);
			Wardraft_Audio_PlayerAudioSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Audio_PlayerAudioSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Audio_PlayerAudioSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<PlayerAudioSettings>__);
				Wardraft_Audio_PlayerAudioSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Audio_PlayerAudioSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Audio_PlayerAudioSettings.cached;
	}

	private void OnValidate()
	{
		int length;
		System_Collections_Generic_Dictionary_AnimationCurve__ValueTuple_float__AnimationCurve___o *pSVar1;
		System_Array_o *array;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo,method);
		}
		pSVar1 = Wardraft_Audio_AudioMix.normalizedCache;
		if (pSVar1 != null) {
			length = *(int *)(pSVar1 + 0x20);
			if (0 < length) {
				array = *(System_Array_o **)(pSVar1 + 0x10);
				if (array == null) {
					ThrowNullReferenceException(0, Method_System_Collections_Generic_Dictionary<AnimationCurve,_ValueTuple<float,_AnimationCurve>>_Clear__);
				}
				System_Array.Clear(array,0,*(int *)(array + 0x18));
				*(undefined8 *)(pSVar1 + 0x20) = 0xffffffff00000000;
				*(undefined4 *)(pSVar1 + 0x28) = 0;
				System_Array.Clear(*(System_Array_o **)(pSVar1 + 0x18),0,length);
			}
			*(int *)(pSVar1 + 0x2c) = *(int *)(pSVar1 + 0x2c) + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		uint uVar1;
		UnityEngine_Vector2_array *pUVar2;
		UnityEngine_AnimationCurve_o *pUVar3;
		Wardraft_Audio_SoundSet_o *pWVar4;
		UnityEngine_Vector2_o UVar5;

		this.remoteTapVolume = 2.2;
		pUVar2 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,8);
		if (pUVar2 == null) goto LAB_02c82d6c;
		uVar1 = (uint)pUVar2.Length;
		if (uVar1 != 0) {
			pUVar2[0].x = 0.0;
			pUVar2[0].y = 1.0;
			if (uVar1 != 1) {
				pUVar2[1].x = 1.5;
				pUVar2[1].y = 1.0;
				if (2 < uVar1) {
					pUVar2[2].x = 3.0;
					pUVar2[2].y = 0.85;
					if (uVar1 != 3) {
						pUVar2[3].x = 5.0;
						pUVar2[3].y = 0.6;
						if (4 < uVar1) {
							pUVar2[4].x = 8.0;
							pUVar2[4].y = 0.32;
							if (uVar1 != 5) {
								pUVar2[5].x = 12.0;
								pUVar2[5].y = 0.15;
								if (6 < uVar1) {
									pUVar2[6].x = 16.0;
									pUVar2[6].y = 0.06;
									if (uVar1 != 7) {
										pUVar2[7].x = 20.0;
										pUVar2[7].y = 0.0;
										if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar3 = Wardraft_Audio_AudioMix.Curve(pUVar2);
										this.remoteTapRolloff = pUVar3;
										func_0x026009b8(&this.remoteTapRolloff,pUVar3);
										this.movementVolume = 0.32;
										this.movementMinSpeed = 1.6;
										this.movementFullSpeed = 6.5;
										(this.movementPitch).x = 0.85;
										(this.movementPitch).y = 1.25;
										pUVar2 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,6);
										if (pUVar2 == null) {
		LAB_02c82d6c:
											ThrowNullReferenceException();
										}
										uVar1 = (uint)pUVar2.Length;
										if ((uVar1 != 0) && (pUVar2[0].x = 0.0, pUVar2[0].y = 1.0, uVar1 != 1)) {
											UVar5 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
											pUVar2[1] = UVar5;
											if (2 < uVar1) {
												pUVar2[2].x = 3.0;
												pUVar2[2].y = 0.7;
												if (uVar1 != 3) {
													pUVar2[3].x = 6.0;
													pUVar2[3].y = 0.35;
													if (4 < uVar1) {
														pUVar2[4].x = 10.0;
														pUVar2[4].y = 0.12;
														if (uVar1 != 5) {
															pUVar2[5].x = 15.0;
															pUVar2[5].y = 0.0;
															pUVar3 = Wardraft_Audio_AudioMix.Curve(pUVar2);
															this.movementRolloff = pUVar3;
															func_0x026009b8(&this.movementRolloff,pUVar3);
															this.remoteMechanicalVolume = 2.0;
															pUVar2 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,7);
															if (pUVar2 == null) goto LAB_02c82d6c;
															uVar1 = (uint)pUVar2.Length;
															if ((uVar1 != 0) && (pUVar2[0].x = 0.0, pUVar2[0].y = 1.0, uVar1 != 1))
															{
																pUVar2[1].x = 2.0;
																pUVar2[1].y = 1.0;
																if (2 < uVar1) {
																	pUVar2[2].x = 5.0;
																	pUVar2[2].y = 0.75;
																	if (uVar1 != 3) {
																		pUVar2[3].x = 10.0;
																		pUVar2[3].y = 0.42;
																		if (4 < uVar1) {
																			pUVar2[4].x = 15.0;
																			pUVar2[4].y = 0.2;
																			if (uVar1 != 5) {
																				pUVar2[5].x = 20.0;
																				pUVar2[5].y = 0.08;
																				if (6 < uVar1) {
																					pUVar2[6].x = 25.0;
																					pUVar2[6].y = 0.0;
																					pUVar3 = Wardraft_Audio_AudioMix.Curve(pUVar2);
																					this.remoteMechanicalRolloff = pUVar3;
																					func_0x026009b8();
																					pWVar4 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																					pWVar4.pitch = 1.0;
																					pWVar4.pitchRandom = 0.08;
																					pWVar4.volume = 0.3;
																					pWVar4.volumeRandom = 0.2;
																					pWVar4.minDistance = 0.5;
																					pWVar4.maxDistance = 12.0;
																					pWVar4.last = -1;
																					System_Object.ctor(pWVar4);
																					pWVar4.volume = 0.45;
																					pWVar4.pitch = 1.1;
																					pWVar4.pitchRandom = 0.1;
																					this.remoteGrab = pWVar4;
																					func_0x026009b8(&this.remoteGrab,pWVar4);
																					pWVar4 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																					pWVar4.minDistance = 0.5;
																					pWVar4.maxDistance = 12.0;
																					pWVar4.pitch = 1.0;
																					pWVar4.pitchRandom = 0.08;
																					pWVar4.volume = 0.3;
																					pWVar4.volumeRandom = 0.2;
																					pWVar4.last = -1;
																					System_Object.ctor(pWVar4);
																					pWVar4.volume = 0.4;
																					pWVar4.pitch = 0.9;
																					pWVar4.pitchRandom = 0.1;
																					this.remoteDrop = pWVar4;
																					func_0x026009b8(&this.remoteDrop,pWVar4);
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
		ThrowIndexOutOfRangeException();
	}
}

