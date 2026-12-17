// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
public sealed class LobbyMusic : MonoBehaviour // TypeDefIndex: 1922
{
	// Fields
	[CompilerGenerated]
	private static LobbyMusic <Instance>k__BackingField; // 0x0
	public static Nullable<bool> TestWant; // 0x8
	private AudioSource src; // 0x20
	private LobbyMusicSettings s; // 0x28
	private float fade; // 0x30
	private bool started; // 0x34
	private bool pausedByUs; // 0x35
	private float lastTime; // 0x38
	public static int Restarts; // 0xC

	// Properties
	public static LobbyMusic Instance { get; set; }
	public static float Gain { get; }
	public static bool Playing { get; }
	public static AudioSource Source { get; }

	// Methods

	[CompilerGenerated]
	public static LobbyMusic get_Instance()
	{
		return Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(LobbyMusic value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Audio_LobbyMusic_StaticFields *pWVar4;

		Wardraft_Audio_LobbyMusic._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Audio_LobbyMusic_TypeInfo.static_fields;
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

	public static float get_Gain()
	{
		bool bVar1;
		Wardraft_Audio_LobbyMusic_o *pWVar2;
		float fVar3;

		pWVar2 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		fVar3 = 0.0;
		if (bVar1) {
			pWVar2 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
			fVar3 = pWVar2.fade;
		}
		return fVar3;
	}

	public static bool get_Playing()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_AudioSource_o *pUVar3;
		Wardraft_Audio_LobbyMusic_o *pWVar4;
		UnityEngine_Object_o *x;

		pWVar4 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (!bVar1) {
			return false;
		}
		pWVar4 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
		if (pWVar4 != null) {
			x = pWVar4.src;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				return false;
			}
			pWVar4 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
			if ((pWVar4 != null) && (pUVar3 = pWVar4.src, pUVar3 != null)) {
				if (pcRam0000000005e197c0 == (code *)0x0) {
					pcRam0000000005e197c0 = (code *)func_0x026009d0(&UNK_0115f5d5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				uVar2 = (*pcRam0000000005e197c0)(pUVar3);
				return (bool)uVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioSource get_Source()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		Wardraft_Audio_LobbyMusic_o *pWVar3;

		pWVar3 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar2 = 0x0;
		if (bVar1) {
			pWVar3 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
			pUVar2 = pWVar3.src;
		}
		return pUVar2;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		System_String_o *pSVar3;
		bool bVar4;
		Wardraft_Audio_LobbyMusicSettings_o *x;
		UnityEngine_Object_o *target;
		Wardraft_Audio_LobbyMusic_StaticFields *pWVar5;
		undefined8 *puVar6;
		undefined8 uVar7;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Audio_LobbyMusic_o *pWVar11;
		UnityEngine_AudioClip_o *x_00;
		UnityEngine_ILogger_o *pUVar12;

		pWVar11 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar11,null);
		if (bVar4) {
			return;
		}
		x = Wardraft_Audio_LobbyMusicSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar4) {
			if (x != null) {
				x_00 = x.clip;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar4) goto LAB_02c812b4;
				target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(target,"[LobbyMusic]");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DontDestroyOnLoad(target);
				if (target != null) {
					pWVar11 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<LobbyMusic>__);
					Wardraft_Audio_LobbyMusic._Instance_k__BackingField = pWVar11;
					pWVar5 = Wardraft_Audio_LobbyMusic_TypeInfo.static_fields;
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar2 = '\x01';
							bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar4) {
								*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
								cVar2 = ExclusiveMonitorsStatus();
							}
						} while (cVar2 != '\0');
					}
					return;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02c812b4:
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = "[Music] no LobbyMusicSettings / clip: no lobby music.";
		uVar7 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar7 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar12 = UnityEngine_Debug.s_Logger;
		lVar8 = *(long *)pUVar12;
		uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
		if (uVar9 != 0) {
			piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar10 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar6 = (undefined8 *)(lVar8 + (long)(*piVar10 + 3) * 0x10 + 0x138);
					goto LAB_05439808;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pUVar12,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
		(*(code *)*puVar6)(pUVar12,2,pSVar3,puVar6[1]);
		return;
	}

	private void Awake()
	{
		bool bVar1;
		Wardraft_Audio_LobbyMusic_o *method_00;
		Wardraft_Audio_LobbyMusicSettings_o *pWVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_AudioSource_o *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Audio_AudioMixerGroup_array *pUVar4;
		undefined8 uVar5;
		UnityEngine_AudioSource_o **ppUVar6;

		method_00 = this;
		pWVar2 = Wardraft_Audio_LobbyMusicSettings.Get(method_00);
		this.s = pWVar2;
		func_0x026009b8();
		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			pUVar3 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			ppUVar6 = &this.src;
			*ppUVar6 = pUVar3;
			func_0x026009b8(ppUVar6,pUVar3);
			if ((this.s != null) && (*ppUVar6 != null)) {
				UnityEngine_AudioSource.set_clip(*ppUVar6,this.s.clip);
				if (*ppUVar6 != null) {
					UnityEngine_AudioSource.set_loop(*ppUVar6,true);
					if (*ppUVar6 != null) {
						UnityEngine_AudioSource.set_playOnAwake(*ppUVar6,false);
						if (*ppUVar6 != null) {
							UnityEngine_AudioSource.set_spatialBlend(*ppUVar6,0.0);
							if (*ppUVar6 != null) {
								UnityEngine_AudioSource.set_dopplerLevel(*ppUVar6,0.0);
								if (*ppUVar6 != null) {
									UnityEngine_AudioSource.set_bypassReverbZones(*ppUVar6,true);
									if (*ppUVar6 != null) {
										UnityEngine_AudioSource.set_priority(*ppUVar6,8);
										if (*ppUVar6 != null) {
											UnityEngine_AudioSource.set_volume(*ppUVar6,0.0);
											if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											x =  Wardraft_Audio_AudioMix.get_Mixer();
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar1 = UnityEngine_Object.op_Inequality(x,null);
											if (!bVar1) {
												return;
											}
											if (x != null) {
												pUVar4 = UnityEngine_Audio_AudioMixer.FindMatchingGroups(x,"Master");
												if (pUVar4 == null) {
													return;
												}
												if (*(long *)(pUVar4 + 0x18) == 0) {
													return;
												}
												pUVar3 = *ppUVar6;
												if (pUVar3 != null) {
													uVar5 = *(undefined8 *)(pUVar4 + 0x20);
													if (pcRam0000000005e197a0 == (code *)0x0) {
														pcRam0000000005e197a0 = (code *)func_0x026009d0(&UNK_0115f57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
													}
													(*pcRam0000000005e197a0)(pUVar3,uVar5);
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
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Audio_LobbyMusic_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Audio_LobbyMusic_o *x;

		x = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_Audio_LobbyMusic._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Audio_LobbyMusic_TypeInfo.static_fields;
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
		return;
	}

	private static bool Calm()
	{
		bool bVar1;
		Wardraft_Audio_LobbyMusic_StaticFields *pWVar2;
		System_Nullable_bool__o *pSVar3;

		pWVar2 = Wardraft_Audio_LobbyMusic_TypeInfo.static_fields;
		pSVar3 = &pWVar2.TestWant;
		if (pSVar3.hasValue != false) {
			if (pSVar3.hasValue == false) {
				FUN_04b71cf0(0,Method_System_Nullable<bool>_get_Value__);
			}
			return (pWVar2.TestWant).value;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
			if (!bVar1) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Jumping();
				if (!bVar1) {
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Loading_LoadingScreen.get_Active();
					return (bool)(~bVar1 & 1);
				}
			}
		}
		return false;
	}

	private void Update()
	{
		long lVar1;
		bool bVar2;
		Wardraft_Audio_LobbyMusic_o *method_00;
		UnityEngine_AudioSource_o *__this_00;
		UnityEngine_AudioClip_o *pUVar3;
		Il2CppObject *arg0;
		System_String_o *message;
		Wardraft_Audio_LobbyMusicSettings_o *pWVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fStack_24;

		method_00 = this;
		bVar2 = Wardraft_Audio_LobbyMusic.Calm(method_00);
		if (bVar2) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
			if (!bVar2) goto LAB_02c81930;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = Wardraft_CargoPlane_TabletSettings.get_Music();
			bVar2 = 0.001 < fVar5;
		}
		else {
		LAB_02c81930:
			bVar2 = false;
		}
		fVar5 = UnityEngine_Time.get_unscaledDeltaTime();
		pWVar4 = this.s;
		if (pWVar4 != null) {
			lVar1 = 0x24;
			if (bVar2) {
				lVar1 = 0x28;
			}
			fVar8 = 0.0;
			if (bVar2) {
				fVar8 = 1.0;
			}
			fVar6 = this.fade;
			fVar5 = fVar5 / *(float *)((long)&pWVar4.klass + lVar1);
			fVar7 = fVar5;
			if (fVar8 - fVar6 < 0.0) {
				fVar7 = -fVar5;
			}
			fVar7 = fVar6 + fVar7;
			if (ABS(fVar8 - fVar6) <= fVar5) {
				fVar7 = fVar8;
			}
			this.fade = fVar7;
			fVar5 = pWVar4.baseVolume;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = Wardraft_CargoPlane_TabletSettings.get_Music();
			if (this.src != null) {
				fVar7 = this.fade;
				UnityEngine_AudioSource.set_volume(this.src,fVar7 * fVar5 * fVar8 * fVar7 * (3.0 - (fVar7 + fVar7)));
				if (this.fade <= 0.0) {
					if (this.src == null) goto LAB_02c81bd0;
					bVar2 = UnityEngine_AudioSource.get_isPlaying(this.src);
					if (bVar2) {
						if (this.src == null) goto LAB_02c81bd0;
						UnityEngine_AudioSource.Pause(this.src);
						this.pausedByUs = true;
					}
				}
				else {
					__this_00 = this.src;
					if (__this_00 == null) goto LAB_02c81bd0;
					if (this.started == false) {
						UnityEngine_AudioSource.Play(__this_00);
						this.started = true;
						this.pausedByUs = false;
					}
					else {
						bVar2 = UnityEngine_AudioSource.get_isPlaying(__this_00);
						if (!bVar2) {
							if (this.pausedByUs != false) {
								if (this.src == null) goto LAB_02c81bd0;
								UnityEngine_AudioSource.UnPause(this.src);
								this.pausedByUs = false;
							}
							if (this.src == null) goto LAB_02c81bd0;
							bVar2 = UnityEngine_AudioSource.get_isPlaying(this.src);
							if (!bVar2) {
								if (this.src == null) goto LAB_02c81bd0;
								fVar5 = this.lastTime;
								UnityEngine_AudioSource.Play(this.src);
								if (this.src == null) goto LAB_02c81bd0;
								pUVar3 = UnityEngine_AudioSource.get_clip(this.src);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
								if ((0.0 < fVar5) && (bVar2)) {
									if ((this.src == null) || (pUVar3 = UnityEngine_AudioSource.get_clip(this.src), pUVar3 == null)) goto LAB_02c81bd0;
									fVar8 = UnityEngine_AudioClip.get_length(pUVar3);
									if (fVar5 < fVar8) {
										if (this.src == null) goto LAB_02c81bd0;
										UnityEngine_AudioSource.set_time(this.src,fVar5);
									}
								}
								Wardraft_Audio_LobbyMusic.Restarts = Wardraft_Audio_LobbyMusic.Restarts + 1;
								fStack_24 = fVar5;
								arg0 = func_0x02600b74(float_TypeInfo,&fStack_24);
								message = System_String.Format("[Music] the music source had been stopped (audio output re-opened?): playing again at {0:F1} s",arg0);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(message);
							}
						}
					}
					if (this.src == null) goto LAB_02c81bd0;
					bVar2 = UnityEngine_AudioSource.get_isPlaying(this.src);
					if (bVar2) {
						if (this.src == null) goto LAB_02c81bd0;
						fVar5 = UnityEngine_AudioSource.get_time(this.src);
						this.lastTime = fVar5;
					}
				}
				return;
			}
		}
		LAB_02c81bd0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

