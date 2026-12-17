// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class CloudFall : MonoBehaviour // TypeDefIndex: 264
{
	// Fields
	private static CloudFall instance; // 0x0
	private AudioSource wind; // 0x20
	private AudioLowPassFilter lp; // 0x28
	private Camera cam; // 0x30
	private int savedMask; // 0x38
	private CameraClearFlags savedClear; // 0x3C
	private Color savedBg; // 0x40
	private bool masked; // 0x50
	private bool active; // 0x51
	private bool releasing; // 0x52
	private float begunAt; // 0x54
	private float target; // 0x58
	private float rate; // 0x5C

	// Properties
	public bool Dense { get; }
	public static bool Active { get; }

	// Methods

	public bool get_Dense()
	{
		if (this.active != false) {
			return this.releasing == false;
		}
		return false;
	}

	public static bool get_Active()
	{
		bool bVar1;
		Wardraft_CargoPlane_CloudFall_o *pWVar2;

		pWVar2 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = Wardraft_CargoPlane_CloudFall.instance;
			bVar1 = pWVar2.active != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static CloudFall Ensure()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Wardraft_CargoPlane_CloudFall_o *pWVar2;

		pWVar2 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[CloudFall]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			pWVar2 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<CloudFall>__);
			Wardraft_CargoPlane_CloudFall.instance = pWVar2;
			func_0x026009b8(Wardraft_CargoPlane_CloudFall_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_CargoPlane_CloudFall.instance;
	}

	private void Build()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_AudioSource_o *pUVar2;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioLowPassFilter_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_AudioLowPassFilter_o **ppUVar4;
		UnityEngine_AudioSource_o **ppUVar5;
		UnityEngine_Object_o *x;

		ppUVar5 = &this.wind;
		x = *ppUVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			return;
		}
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,"FallWind");
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				pUVar2 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
				*ppUVar5 = pUVar2;
				func_0x026009b8(ppUVar5,pUVar2);
				pUVar2 = *ppUVar5;
				value =  UnityEngine_Resources.Load<object>("Plane/FallWind", Method_UnityEngine_Resources_Load<AudioClip>__);
				if (pUVar2 != null) {
					UnityEngine_AudioSource.set_clip(pUVar2,value);
					if (*ppUVar5 != null) {
						UnityEngine_AudioSource.set_loop(*ppUVar5,true);
						if (*ppUVar5 != null) {
							UnityEngine_AudioSource.set_playOnAwake(*ppUVar5,false);
							if (*ppUVar5 != null) {
								UnityEngine_AudioSource.set_spatialBlend(*ppUVar5,0.0);
								if (*ppUVar5 != null) {
									UnityEngine_AudioSource.set_dopplerLevel(*ppUVar5,0.0);
									if (*ppUVar5 != null) {
										UnityEngine_AudioSource.set_volume(*ppUVar5,0.0);
										if (*ppUVar5 != null) {
											UnityEngine_AudioSource.set_priority(*ppUVar5,0x14);
											pUVar2 = *ppUVar5;
											if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Audio_AudioMix.Route(pUVar2,6);
											pUVar3 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioLowPassFilter>__);
											ppUVar4 = &this.lp;
											*ppUVar4 = pUVar3;
											func_0x026009b8(ppUVar4,pUVar3);
											pUVar3 = *ppUVar4;
											if (pUVar3 != null) {
												if (pcRam0000000005e19870 == (code *)0x0) {
													pcRam0000000005e19870 = (code *)func_0x026009d0(&UNK_0118e81e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
												}
												(*pcRam0000000005e19870)(0x44e10000,pUVar3);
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
		ThrowNullReferenceException();
	}

	public void HoldBlack(AudioClip diveClip, float volume, float time, float pitch)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Combat_ScreenFx_o *__this_00;
		UnityEngine_AudioClip_o *pUVar3;
		Wardraft_CargoPlane_CloudFall_o *__this_01;
		Wardraft_CargoPlane_CloudFall_o *extraout_x0;
		Wardraft_CargoPlane_CloudFall_o *extraout_x0_00;
		Wardraft_CargoPlane_CloudFall_o *extraout_x0_01;
		UnityEngine_AudioClip_o *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		float fVar4;

		pUVar3 = diveClip;
		Wardraft_CargoPlane_CloudFall.Build(this,pUVar3);
		this.active = true;
		this.releasing = false;
		fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
		this.begunAt = fVar4;
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02cabc64;
			Wardraft_Combat_ScreenFx.SetFadeInstant(__this_00,1.0);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(diveClip,null);
		if (bVar1) {
			if (this.wind == null) goto LAB_02cabc64;
			pUVar3 = UnityEngine_AudioSource.get_clip(this.wind);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,diveClip);
			if (bVar1) {
				if (this.wind == null) goto LAB_02cabc64;
				UnityEngine_AudioSource.set_clip(this.wind,diveClip);
			}
		}
		if (this.wind != null) {
			pUVar3 = UnityEngine_AudioSource.get_clip(this.wind);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			__this_01 = (ulong)bVar1;
			method_00 = extraout_x1_00;
			if (!bVar1) goto LAB_02cabc30;
			if ((this.wind != null) && (pUVar3 = UnityEngine_AudioSource.get_clip(this.wind), pUVar3 != null)) {
				iVar2 = UnityEngine_AudioClip.get_loadState(pUVar3);
				if (iVar2 != 2) {
					if ((this.wind == null) || (pUVar3 = UnityEngine_AudioSource.get_clip(this.wind), pUVar3 == null)) goto LAB_02cabc64;
					UnityEngine_AudioClip.LoadAudioData(pUVar3);
				}
				if (this.wind != null) {
					if (volume < 0.0) {
						volume = 0.0;
					}
					UnityEngine_AudioSource.set_volume(this.wind,volume);
					if (this.wind != null) {
						UnityEngine_AudioSource.set_pitch(this.wind,pitch);
						if (this.wind != null) {
							bVar1 = UnityEngine_AudioSource.get_isPlaying(this.wind);
							__this_01 = (ulong)bVar1;
							method_00 = extraout_x1_01;
							if (!bVar1) {
								if (this.wind == null) goto LAB_02cabc64;
								UnityEngine_AudioSource.Play(this.wind);
								__this_01 = extraout_x0;
								method_00 = extraout_x1_02;
							}
							if (0.0 < time) {
								if ((this.wind == null) || (pUVar3 = UnityEngine_AudioSource.get_clip(this.wind), pUVar3 == null)) goto LAB_02cabc64;
								fVar4 = UnityEngine_AudioClip.get_length(pUVar3);
								__this_01 = extraout_x0_00;
								method_00 = extraout_x1_03;
								if (time < fVar4) {
									if (this.wind == null) goto LAB_02cabc64;
									UnityEngine_AudioSource.set_time(this.wind,time);
									__this_01 = extraout_x0_01;
									method_00 = extraout_x1_04;
								}
							}
		LAB_02cabc30:
							this.target = 0.32;
							this.rate = 0.35;
							Wardraft_CargoPlane_CloudFall.MaskCamera(__this_01,method_00);
							if (pcRam0000000005e1ad28 == (code *)0x0) {
								pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
							}
							(*pcRam0000000005e1ad28)(this,1);
							return;
						}
					}
				}
			}
		}
		LAB_02cabc64:
		ThrowNullReferenceException();
	}

	public void Begin()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Combat_ScreenFx_o *__this_00;
		UnityEngine_AudioClip_o *pUVar3;
		Wardraft_CargoPlane_CloudFall_o *__this_01;
		Wardraft_CargoPlane_CloudFall_o *extraout_x0;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar4;
		float fVar5;

		pMVar4 = 0x0;
		Wardraft_CargoPlane_CloudFall.Build(this,pMVar4);
		this.active = true;
		this.releasing = false;
		fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
		this.begunAt = fVar5;
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02cabc64;
			Wardraft_Combat_ScreenFx.SetFadeInstant(__this_00,1.0);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(0x0,null);
		if (bVar1) {
			if (this.wind == null) goto LAB_02cabc64;
			pUVar3 = UnityEngine_AudioSource.get_clip(this.wind);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.wind == null) goto LAB_02cabc64;
				UnityEngine_AudioSource.set_clip(this.wind,null);
			}
		}
		if (this.wind != null) {
			pUVar3 = UnityEngine_AudioSource.get_clip(this.wind);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			__this_01 = (ulong)bVar1;
			pMVar4 = extraout_x1_00;
			if (!bVar1) goto LAB_02cabc30;
			if ((this.wind != null) && (pUVar3 = UnityEngine_AudioSource.get_clip(this.wind), pUVar3 != null)) {
				iVar2 = UnityEngine_AudioClip.get_loadState(pUVar3);
				if (iVar2 != 2) {
					if ((this.wind == null) || (pUVar3 = UnityEngine_AudioSource.get_clip(this.wind), pUVar3 == null)) goto LAB_02cabc64;
					UnityEngine_AudioClip.LoadAudioData(pUVar3);
				}
				if (this.wind != null) {
					UnityEngine_AudioSource.set_volume(this.wind,0.3);
					if (this.wind != null) {
						UnityEngine_AudioSource.set_pitch(this.wind,1.0);
						if (this.wind != null) {
							bVar1 = UnityEngine_AudioSource.get_isPlaying(this.wind);
							__this_01 = (ulong)bVar1;
							pMVar4 = extraout_x1_01;
							if (!bVar1) {
								if (this.wind == null) goto LAB_02cabc64;
								UnityEngine_AudioSource.Play(this.wind);
								__this_01 = extraout_x0;
								pMVar4 = extraout_x1_02;
							}
		LAB_02cabc30:
							this.target = 0.32;
							this.rate = 0.35;
							Wardraft_CargoPlane_CloudFall.MaskCamera(__this_01,pMVar4);
							if (pcRam0000000005e1ad28 == (code *)0x0) {
								pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
							}
							(*pcRam0000000005e1ad28)(this,1);
							return;
						}
					}
				}
			}
		}
		LAB_02cabc64:
		ThrowNullReferenceException();
	}

	public void Release(float seconds = 1.4)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar2;
		float fVar3;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		if (this.active == false) {
			return;
		}
		this.releasing = true;
		this.target = 0.0;
		x = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			fVar3 = UnityEngine_AudioSource.get_volume(this.wind);
		}
		else {
			fVar3 = 0.3;
		}
		if (seconds <= 0.05) {
			seconds = 0.05;
		}
		if (fVar3 <= 0.05) {
			fVar3 = 0.05;
		}
		this.rate = fVar3 / seconds;
		if (this.masked != false) {
			this.masked = false;
			pUVar2 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if (this.cam != null) {
					UnityEngine_Camera.set_cullingMask(this.cam,this.savedMask);
					if (this.cam != null) {
						UnityEngine_Camera.set_clearFlags(this.cam,this.savedClear);
						pUVar2 = this.cam;
						if (pUVar2 != null) {
							fStack_28 = (this.savedBg).b;
							fStack_24 = (this.savedBg).a;
							fStack_30 = (this.savedBg).r;
							fStack_2c = (this.savedBg).g;
							if (pcRam0000000005e19cd8 == (code *)0x0) {
								pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
							}
							(*pcRam0000000005e19cd8)(pUVar2,&fStack_30);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void ReleaseIfActive(float seconds = 1.4)
	{
		bool bVar1;
		Wardraft_CargoPlane_CloudFall_o *pWVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar3;
		float fVar4;

		pWVar2 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = Wardraft_CargoPlane_CloudFall.instance;
			if (pWVar2.active != false) {
				if (pWVar2.active == false) {
					return;
				}
				pWVar2.releasing = true;
				pWVar2.target = 0.0;
				x = pWVar2.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					fVar4 = UnityEngine_AudioSource.get_volume(pWVar2.wind);
				}
				else {
					fVar4 = 0.3;
				}
				if (seconds <= 0.05) {
					seconds = 0.05;
				}
				if (fVar4 <= 0.05) {
					fVar4 = 0.05;
				}
				pWVar2.rate = fVar4 / seconds;
				if (pWVar2.masked != false) {
					pWVar2.masked = false;
					pUVar3 = pWVar2.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
					if (!bVar1) {
						if (pWVar2.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar2.cam,pWVar2.savedMask);
							if (pWVar2.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar2.cam,pWVar2.savedClear);
								pUVar3 = pWVar2.cam;
								if (pUVar3 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar3,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_Camera_o *y;
		Wardraft_CargoPlane_CloudFall_o *__this_00;
		Wardraft_Combat_ScreenFx_o *pWVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		UnityEngine_Camera_o *x;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_AudioSource_o *__this_01;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		if (this.active != false) {
			if (this.masked != false) {
				x = this.cam;
				y = UnityEngine_Camera.get_main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,y);
				if (bVar1) {
					Wardraft_CargoPlane_CloudFall.RestoreCamera(this,method_00);
					Wardraft_CargoPlane_CloudFall.MaskCamera(__this_00,method_01);
				}
			}
			pUVar3 = this.wind;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.wind == null) goto LAB_02cac330;
				fVar4 = UnityEngine_AudioSource.get_volume(this.wind);
				fVar8 = this.target;
				fVar9 = this.rate;
				fVar5 = UnityEngine_Time.get_unscaledDeltaTime();
				fVar7 = fVar9 * fVar5;
				fVar6 = fVar7;
				if (fVar8 - fVar4 < 0.0) {
					fVar6 = -(fVar9 * fVar5);
				}
				fVar6 = fVar4 + fVar6;
				if (ABS(fVar8 - fVar4) <= fVar7) {
					fVar6 = fVar8;
				}
				if (this.wind == null) goto LAB_02cac330;
				fVar4 = UnityEngine_AudioSource.get_volume(this.wind);
				if (fVar6 != fVar4) {
					if (this.wind == null) goto LAB_02cac330;
					UnityEngine_AudioSource.set_volume(this.wind,fVar6);
				}
				if (this.wind == null) goto LAB_02cac330;
				fVar6 = UnityEngine_AudioSource.get_pitch(this.wind);
				if (0.002 < ABS(fVar6 + -0.9)) {
					__this_01 = this.wind;
					if (__this_01 == null) goto LAB_02cac330;
					fVar4 = UnityEngine_AudioSource.get_pitch(__this_01);
					fVar5 = UnityEngine_Time.get_unscaledDeltaTime();
					fVar6 = fVar5 * 0.1;
					if (0.9 - fVar4 < 0.0) {
						fVar6 = -(fVar5 * 0.1);
					}
					fVar6 = fVar4 + fVar6;
					if (ABS(0.9 - fVar4) <= fVar5 * 0.1) {
						fVar6 = 0.9;
					}
					UnityEngine_AudioSource.set_pitch(__this_01,fVar6);
				}
			}
			if (this.releasing == false) {
				fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
				if (0.5 < fVar6 - this.begunAt) {
					if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar2 = Wardraft_Combat_ScreenFx.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
					if (bVar1) {
						if (pWVar2 == null) goto LAB_02cac330;
						if (pWVar2.fade < 0.98) {
							Wardraft_CargoPlane_CloudFall.Release(this,1.4,method_02);
						}
					}
				}
				if (this.releasing == false) {
					fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
					if (60.0 < fVar6 - this.begunAt) {
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.LogWarning("[CloudFall] failsafe: letting go of the black");
						Wardraft_CargoPlane_CloudFall.Release(this,1.4,method_03);
						if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar2 = Wardraft_Combat_ScreenFx.Get();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
						if (bVar1) {
							if (pWVar2 == null) goto LAB_02cac330;
							Wardraft_Combat_ScreenFx.FadeTo(pWVar2,0.0,0.6);
						}
					}
					if (this.releasing == false) {
						return;
					}
				}
			}
			pUVar3 = this.wind;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar1) {
				if (this.wind == null) goto LAB_02cac330;
				fVar6 = UnityEngine_AudioSource.get_volume(this.wind);
				if (0.0001 < fVar6) {
					return;
				}
			}
			this.active = false;
			this.releasing = false;
			pUVar3 = this.wind;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.wind == null) {
		LAB_02cac330:
					ThrowNullReferenceException();
				}
				UnityEngine_AudioSource.Stop(this.wind);
			}
		}
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(this,0);
		return;
	}

	public static void HeadLook(Camera head, out int mask, out CameraClearFlags clear, out Color background)
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_CloudFall_o *x;
		UnityEngine_Camera_o *x_00;
		undefined8 uVar3;
		undefined8 uVar4;
		UnityEngine_Color_o UVar5;

		x = Wardraft_CargoPlane_CloudFall.instance;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_LoadingScreen.HeadLook(head,mask,clear,background);
		if (bVar1) goto LAB_02cac4c8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) goto LAB_02cac44c;
		if (x == null) goto LAB_02cac508;
		if (x.masked == false) {
		LAB_02cac44c:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(head,null);
			if (bVar1) {
				if (head == null) {
		LAB_02cac508:
					ThrowNullReferenceException();
				}
				iVar2 = UnityEngine_Camera.get_cullingMask(head);
				*mask = iVar2;
				iVar2 = UnityEngine_Camera.get_clearFlags(head);
				*clear = iVar2;
				UVar5 = UnityEngine_Camera.get_backgroundColor(head);
				background.r = UVar5.r;
				background.g = UVar5.g;
				background.b = UVar5.b;
				background.a = UVar5.a;
				goto LAB_02cac4c8;
			}
			uVar4 = 0x3f80000000000000;
			uVar3 = 0;
			*mask = -1;
			*clear = 1;
		}
		else {
			x_00 = x.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x_00,head);
			if (!bVar1) goto LAB_02cac44c;
			*mask = x.savedMask;
			*clear = x.savedClear;
			uVar4._0_4_ = (x.savedBg).b;
			uVar4._4_4_ = (x.savedBg).a;
			uVar3._0_4_ = (x.savedBg).r;
			uVar3._4_4_ = (x.savedBg).g;
		}
		background.b = (float)(int)uVar4;
		background.a = (float)(int)((ulong)uVar4 >> 0x20);
		background.r = (float)(int)uVar3;
		background.g = (float)(int)((ulong)uVar3 >> 0x20);
		LAB_02cac4c8:
		if ((*mask & 1) == 0) {
			*mask = -0x20001001;
		}
		if (*clear - 3U < 2) {
			*clear = 1;
		}
		return;
	}

	private void MaskCamera()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Loading_LoadingScreen_c *method_00;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar5;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		undefined8 uVar6;
		undefined8 extraout_x1_06;
		undefined8 extraout_x1_07;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Loading_LoadingScreen_o *__this_00;
		Wardraft_Combat_LocalPlayerLife_o *x;
		UnityEngine_Material_o *__this_01;
		UnityEngine_ILogger_o *pUVar11;
		float fVar12;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo,method);
		}
		uVar6 = 0;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar6 = extraout_x1_00;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
			method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Loading_LoadingScreen.Install(method_00);
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar1) {
				return;
			}
		}
		bVar1 = System_String.IsNullOrEmpty(null);
		if (((__this_00.active != false) && (__this_00.exploding == false)) && (__this_00.fadeOutAt < 0.0)) {
			return;
		}
		pMVar5 = extraout_x1_01;
		Wardraft_Loading_LoadingScreen.Build(__this_00,pMVar5);
		Wardraft_Loading_LoadingScreen.ClearWarm(__this_00,method_01);
		__this_00.completeAsked = false;
		__this_00.exploding = false;
		__this_00.guardBegun = false;
		__this_00.active = true;
		__this_00.mapReadySince = -1.0;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		__this_00.begunAt = fVar12;
		__this_00.readyAt = -1.0;
		__this_00.worstMs = 0.0;
		iVar2 = UnityEngine_Time.get_frameCount();
		__this_00.stageAt = __this_00.begunAt;
		__this_00.startFrame = iVar2;
		__this_00.shown = 0.0;
		__this_00.target = 0.02;
		__this_00.explodeAt = -1.0;
		__this_00.fadeOutAt = -1.0;
		__this_00.popPlayed = false;
		__this_00.tau = 1.4;
		__this_00.stage = 0;
		__this_00.floor = 0.02;
		__this_00.ceiling = 0.45;
		__this_00.pinPlayed = false;
		__this_00.whooshPlayed = false;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02858bbc;
			iVar2 = x._Respawns_k__BackingField;
		}
		else {
			iVar2 = 0;
		}
		__this_00.respawnsAtBegin = iVar2;
		__this_00.mapAtBegin = Wardraft_Maps_MapState._Current_k__BackingField;
		func_0x026009b8(&__this_00.mapAtBegin);
		__this_00.sawPending = Wardraft_Maps_MapState.Pending;
		if (__this_00.loadTuned == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_backgroundLoadingPriority();
			__this_00.savedPriority = iVar2;
			__this_00.loadTuned = true;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.set_backgroundLoadingPriority(1);
		iVar2 = UnityEngine_QualitySettings.get_asyncUploadBufferSize();
		pMVar5 = extraout_x1_03;
		if (iVar2 < 0x40) {
			UnityEngine_QualitySettings.set_asyncUploadBufferSize(0x40);
			UnityEngine_QualitySettings.set_asyncUploadPersistentBuffer(true);
			pMVar5 = extraout_x1_04;
		}
		Wardraft_Loading_LoadingScreen.Mask(__this_00,pMVar5);
		__this_00.placed = false;
		__this_00.sliding = false;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		__this_00.waitHeadSince = fVar12;
		__this_01 = __this_00.mat;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (__this_01 != null) {
			UnityEngine_Material.SetFloat(__this_01,Wardraft_Loading_LoadingScreen.FadeId,1.0);
			__this_00.fade = 1.0;
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00.submitsAtBegin = Wardraft_Loading_LoadingCompositorLayer.Submits;
			pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
			pWVar7.LayerFrames = 0;
			pWVar7.EyeQuadFrames = 0;
			__this_00.longestMs = 0.0;
			if (__this_00.quad != null) {
				UnityEngine_Renderer.set_enabled(__this_00.quad,false);
				Wardraft_Loading_LoadingScreen.TryPlace(__this_00,method_02);
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_PlayerReady.SyncNow();
				pSVar3 = System_String.Concat("[Loading] up: '",__this_00.line,"'");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar6 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar6 = extraout_x1_07;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar11 = UnityEngine_Debug.s_Logger;
				lVar8 = *(long *)pUVar11;
				uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar9 != 0) {
					piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar10 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar4 = (undefined8 *)(lVar8 + (long)(*piVar10 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pUVar11,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar4)(pUVar11,3,pSVar3,puVar4[1]);
				return;
			}
		}
		LAB_02858bbc:
		ThrowNullReferenceException();
	}

	private void MaskCameraOld()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Camera_o *pUVar3;
		UnityEngine_Camera_o **ppUVar4;
		UnityEngine_Color_o UVar5;

		if (this.masked == false) {
			pUVar3 = UnityEngine_Camera.get_main();
			ppUVar4 = &this.cam;
			*ppUVar4 = pUVar3;
			func_0x026009b8(ppUVar4,pUVar3);
			pUVar3 = *ppUVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar1) {
				if (*ppUVar4 != null) {
					iVar2 = UnityEngine_Camera.get_cullingMask(*ppUVar4);
					this.savedMask = iVar2;
					if (this.cam != null) {
						iVar2 = UnityEngine_Camera.get_clearFlags(this.cam);
						this.savedClear = iVar2;
						if (this.cam != null) {
							UVar5 = UnityEngine_Camera.get_backgroundColor(this.cam);
							pUVar3 = this.cam;
							(this.savedBg).r = UVar5.r;
							(this.savedBg).g = UVar5.g;
							(this.savedBg).b = UVar5.b;
							(this.savedBg).a = UVar5.a;
							if (pUVar3 != null) {
								UnityEngine_Camera.set_cullingMask(pUVar3,0);
								if (*ppUVar4 != null) {
									UnityEngine_Camera.set_clearFlags(*ppUVar4,2);
									if (*ppUVar4 != null) {
										UnityEngine_Camera.set_backgroundColor(*ppUVar4,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
										this.masked = true;
										return;
									}
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void RestoreCamera()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o *pUVar2;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		if (this.masked != false) {
			this.masked = false;
			pUVar2 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if (this.cam != null) {
					UnityEngine_Camera.set_cullingMask(this.cam,this.savedMask);
					if (this.cam != null) {
						UnityEngine_Camera.set_clearFlags(this.cam,this.savedClear);
						pUVar2 = this.cam;
						if (pUVar2 != null) {
							fStack_28 = (this.savedBg).b;
							fStack_24 = (this.savedBg).a;
							fStack_30 = (this.savedBg).r;
							fStack_2c = (this.savedBg).g;
							if (pcRam0000000005e19cd8 == (code *)0x0) {
								pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
							}
							(*pcRam0000000005e19cd8)(pUVar2,&fStack_30);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_CloudFall_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_CloudFall_o *x;

		Wardraft_CargoPlane_CloudFall.RestoreCamera(this,method);
		x = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_CargoPlane_CloudFall.instance = 0x0;
			pWVar4 = Wardraft_CargoPlane_CloudFall_TypeInfo.static_fields;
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

	public void .ctor()
	{
		this.rate = 0.5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

